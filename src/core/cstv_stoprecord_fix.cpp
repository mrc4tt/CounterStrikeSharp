/*
 *  This file is part of CounterStrikeSharp.
 *  CounterStrikeSharp is free software: you can redistribute it and/or modify
 *  it under the terms of the GNU General Public License as published by
 *  the Free Software Foundation, either version 3 of the License, or
 *  (at your option) any later version.
 *
 *  CounterStrikeSharp is distributed in the hope that it will be useful,
 *  but WITHOUT ANY WARRANTY; without even the implied warranty of
 *  MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
 *  GNU General Public License for more details.
 *
 *  You should have received a copy of the GNU General Public License
 *  along with CounterStrikeSharp.  If not, see <https://www.gnu.org/licenses/>. *
 */

#include "core/cstv_stoprecord_fix.h"

#include <cstdint>
#include <exception>

#include "core/coreconfig.h"
#include "core/gameconfig.h"
#include "core/globals.h"
#include "core/hooks.h"
#include "core/log.h"
#include "core/memory_module.h"

namespace counterstrikesharp::cstv_stoprecord_fix {
namespace {

constexpr const char* kGamedataKey = "CHLTVServerAsync_FlushPendingFrames";

// (this, final, unknown). final = 0: frames written by the flush stay in the frame list.
// final = 1: each frame is released after it is written, as at CSTV shutdown.
using FlushPendingFrames = int64_t (*)(void* pThis, uint8_t final, int64_t unk);

FlushPendingFrames g_flush = nullptr;
bool g_inStopRecord = false;
HookSet g_hooks;

KHook::Return<int64_t> DetourFlushPendingFrames(void* pThis, uint8_t final, int64_t unk)
{
    // Game thread only: tv_stoprecord calls the flush from inside its own dispatch. Every other
    // caller (auto-record start, the two interface entry points, shutdown) passes through.
    if (!g_inStopRecord || final != 0) return { KHook::Action::Ignore };

    // One flush per tv_stoprecord: the recall below comes back through this detour with final = 1.
    g_inStopRecord = false;
    return KHook::Recall(g_flush, KHook::Return<int64_t>{ KHook::Action::Ignore }, pThis, static_cast<uint8_t>(1), unk);
}

} // namespace

void Install()
{
    if (!globals::coreConfig->CstvStopRecordFixEnabled) return;

    const char* signature = globals::gameConfig->GetSignature(kGamedataKey);
    if (signature == nullptr || signature[0] == '\0' || modules::engine == nullptr)
    {
        CSSHARP_CORE_WARN(
            "CstvStopRecordFixEnabled is on, but gamedata has no '{}' for this platform: the CSTV stop-record fix is not active.",
            kGamedataKey);
        return;
    }

    g_flush = reinterpret_cast<FlushPendingFrames>(modules::engine->FindSignature(signature));
    if (g_flush == nullptr)
    {
        CSSHARP_CORE_WARN("CstvStopRecordFixEnabled is on, but '{}' was not found in the engine: the CSTV stop-record fix is not active.",
                          kGamedataKey);
        return;
    }

    try
    {
        g_hooks.AddFunction(reinterpret_cast<void*>(g_flush), &DetourFlushPendingFrames);
    }
    catch (const std::exception& e)
    {
        // Optional fix: a refused hook must not fail the whole plugin load.
        g_flush = nullptr;
        CSSHARP_CORE_WARN("CstvStopRecordFixEnabled is on, but '{}' could not be hooked ({}): the CSTV stop-record fix is not active.",
                          kGamedataKey, e.what());
        return;
    }

    CSSHARP_CORE_INFO(
        "CSTV stop-record fix is active (CstvStopRecordFixEnabled): tv_stoprecord releases CSTV delay frames as it writes them.");
}

void Remove()
{
    g_hooks.Clear();
    g_flush = nullptr;
    g_inStopRecord = false;
}

void SetInStopRecord(bool inStopRecord)
{
    if (g_flush != nullptr) g_inStopRecord = inStopRecord;
}

} // namespace counterstrikesharp::cstv_stoprecord_fix
