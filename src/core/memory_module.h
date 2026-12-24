/**
 * =============================================================================
 * CS2Fixes
 * Copyright (C) 2023 Source2ZE
 * =============================================================================
 *
 * This program is free software; you can redistribute it and/or modify it under
 * the terms of the GNU General Public License, version 3.0, as published by the
 * Free Software Foundation.
 *
 * This program is distributed in the hope that it will be useful, but WITHOUT
 * ANY WARRANTY; without even the implied warranty of MERCHANTABILITY or FITNESS
 * FOR A PARTICULAR PURPOSE.  See the GNU General Public License for more
 * details.
 *
 * You should have received a copy of the GNU General Public License along with
 * this program.  If not, see <http://www.gnu.org/licenses/>.
 */

#pragma once
#include <cstdio>
#include <cstdint>
#include <mutex>
#include <unordered_map>
#include <optional>
#include <string>
#include <string_view>
#include <vector>

#if __linux__
#include <link.h>
#endif

#include "interface.h"
#include "tier0/tier0_strtools.h"
#undef snprintf

namespace counterstrikesharp::modules {

struct Section
{
    std::string m_szName;
    void* m_pBase;
    size_t m_iSize;
};

class SignatureIterator
{
  public:
    SignatureIterator(void* pBase, size_t iSize, const byte* pSignature, size_t iSigLength)
        : m_pBase((byte*)pBase), m_iSize(iSize), m_pSignature(pSignature), m_iSigLength(iSigLength)
    {
        m_pCurrent = m_pBase;
    }

    // Same contract as before: returns the first match at or after the previous one, and leaves
    // the cursor one byte past it so a repeated call finds overlapping matches too.
    //
    // The bounds are the fix. The old loop ran its index over the FULL size on every call while
    // comparing from the advanced cursor, so a second call read up to (cursor - base) bytes past
    // the end of the region - straight out of .data.rel.ro in FindVirtualTable's match loop - and
    // the inner while had no length guard of its own either.
    void* FindNext(bool allowWildcard)
    {
        if (m_iSigLength == 0 || m_iSize < m_iSigLength) return nullptr;

        byte* last = m_pBase + m_iSize - m_iSigLength;

        for (byte* current = m_pCurrent; current <= last; ++current)
        {
            size_t Matches = 0;
            while (Matches < m_iSigLength &&
                   (current[Matches] == m_pSignature[Matches] || (allowWildcard && m_pSignature[Matches] == '\x2A')))
            {
                Matches++;
            }

            if (Matches == m_iSigLength)
            {
                m_pCurrent = current + 1;
                return current;
            }
        }

        m_pCurrent = last + 1;
        return nullptr;
    }

  private:
    byte* m_pBase;
    size_t m_iSize;
    const byte* m_pSignature;
    size_t m_iSigLength;
    byte* m_pCurrent;
};

struct Segments
{
    Segments() = default;

    Segments(const Segments&) = default;
    Segments(Segments&&) = default;
    Segments& operator=(const Segments&) = default;
    Segments& operator=(Segments&&) = default;

    std::uintptr_t address{};
    // Length of the segment in the live mapping. Always set; `bytes` is not (see below).
    std::size_t size{};
    // The segment as it is in the file on disk, i.e. without anybody's detours. Empty until
    // CModule::LoadSegmentBytes ran: only the fallback scan reads it.
    std::vector<std::uint8_t> bytes{};
};

class CModule
{
  public:
#ifdef _WIN32
    CModule(std::string_view path, std::uint64_t base);
#else
    CModule(std::string_view path, struct dl_phdr_info* info);
#endif

    // Pattern scan, then the gamedata vtable fallback / cross-check (core/vtable_fallback.h).
    void* FindSignature(const char* signature);

    // Pattern scan only. For callers that judge the pattern itself: the updater's regression
    // check and the gamedata status report, which must not mistake a fallback for a match.
    void* ScanSignature(const char* signature);

    // How many places the pattern matches in the loaded module, counting up to `limit`. Unlike
    // ScanSignature it does not skip linker stubs, so it can read one high: use it to ask
    // "is this unique", next to a ScanSignature that found the address.
    std::size_t CountSignatureMatches(const char* signature, std::size_t limit) const;

    void* FindInterface(std::string_view name);

    void* FindSymbol(const std::string& name);

    void* FindVirtualTable(const std::string& name);

    Section* GetSection(const std::string_view name)
    {
        for (auto& section : m_sections)
            if (section.m_szName == name) return &section;

        return nullptr;
    }

    // Section that holds `address`, or nullptr when the address is outside this module's sections.
    const Section* FindSectionContaining(const void* address) const
    {
        const auto target = reinterpret_cast<std::uintptr_t>(address);
        for (const auto& section : m_sections)
        {
            const auto base = reinterpret_cast<std::uintptr_t>(section.m_pBase);
            if (section.m_iSize != 0 && target >= base && target < base + section.m_iSize) return &section;
        }

        return nullptr;
    }

    [[nodiscard]] bool IsInitialized() const { return m_bInitialized; }

    std::string m_pszModule{};
    std::string m_pszPath{};
    void* m_base{};
    size_t m_size{};

  private:
    bool m_bInitialized{};
    std::vector<Segments> m_vecSegments{};
    std::vector<Section> m_sections{};
    std::uintptr_t m_baseAddress{};
    std::unordered_map<std::string, std::uintptr_t> _symbols{};
    std::unordered_map<std::string, std::uintptr_t> _interfaces{};

    // ScanSignature results by signature text, misses included. The module's code does not change
    // while it is loaded, so a pattern resolves the same way every time; without this every binding,
    // the vtable cross-check and the updater rescanned the whole binary for a pattern already found.
    // WriteGamedataStatus scans every gamedata signature at load, so in practice a binding's first
    // invoke or hook on the game thread is a lookup here instead of a scan. Mutex: the updater may
    // scan from its own thread.
    std::unordered_map<std::string, void*> m_scanCache{};
    std::mutex m_scanCacheMutex{};

    void* ScanSignatureUncached(const char* signature);

    // Fills Segments::bytes from the file on disk, once, the first time a pattern is not found by
    // the host scanner. This used to happen in the constructor, for every engine module: 47
    // executable segments, 127 MB of heap held for the life of the server (libv8.so alone 22 MB),
    // although the copies are read only on that fallback path and most modules are never scanned
    // at all. Measured on 14202: 221 MB of RSS in the engine's allocator, two thirds of what
    // loading CounterStrikeSharp cost. Always from disk, never from the live mapping: by the time
    // this runs our own hooks are in, and a copy of patched code is what the fallback is there to
    // avoid. A module whose file cannot be read keeps empty bytes and is scanned live only.
    void LoadSegmentBytes();
    std::mutex m_segmentBytesMutex{};
    bool m_segmentBytesLoaded{};
    using fnCreateInterface = void* (*)(const char*);
    fnCreateInterface m_fnCreateInterface{};

#ifdef _WIN32
    void DumpSymbols();
#else
    void DumpSymbols(ElfW(Dyn) * dyn);
#endif

    std::optional<std::vector<std::uint8_t>>
    GetOriginalBytes(const std::vector<std::uint8_t>& disk_data, std::uintptr_t rva, std::size_t size);

    // Internal scanners over the on-disk bytes and the live mapping respectively. Both skip
    // matches that land in a linker stub (see IsStubAddress) and keep scanning.
    void* FindSignature(const std::vector<int16_t>& sigBytes, const char* signature) const;
    void* FindSignatureAlternative(const std::vector<int16_t>& sigBytes, const char* signature) const;

    template <typename Accept>
    static const std::uint8_t*
    ScanForSignature(const std::uint8_t* data, std::size_t size, const std::vector<int16_t>& sigBytes, Accept&& accept);

    // Counts live matches, stopping once `limit` have been seen. Used to tell a unique
    // signature from one that merely happens to resolve first.
    std::size_t CountSignatureMatches(const std::vector<int16_t>& sigBytes, std::size_t limit) const;

    // Logs when a signature matches more than one address. Resolution picks the first match, so
    // an ambiguous pattern silently yields "a" function rather than "the" function.
    void WarnIfAmbiguous(const char* signature, const std::vector<int16_t>& sigBytes) const;

    // True (and logged) when a match landed in a linker stub or a relocation table instead of
    // real code. Those are never a legitimate signature target, and calling one is fatal:
    // PLT0 of a BIND_NOW module jumps through an unfilled GOT slot straight to rip = 0.
    // Scanners skip such a match and keep going rather than ending the search on it.
    bool IsStubAddress(const void* address, const char* signature) const;
};

} // namespace counterstrikesharp::modules
