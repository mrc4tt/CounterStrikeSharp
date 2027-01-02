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

#include "scripting/dotnet_host.h"

#include <dotnet/coreclr_delegates.h>
#include <dotnet/hostfxr.h>

#include <codecvt>
#include <locale>
#include <filesystem>

#ifdef WIN32
#ifndef NOMINMAX
#define NOMINMAX
#endif
#include <Windows.h>
#include <direct.h>

#define STR(s)        L##s
#define CH(c)         L##c
#define DIR_SEPARATOR L'\\'

#else
#define STR(s)        s
#define CH(c)         c
#define DIR_SEPARATOR '/'

#include <dlfcn.h>
#endif

#include <iostream>
#include <cstdlib>

#include "core/log.h"
#include "core/utils.h"

#include "utils/string.h"

std::wstring_convert<std::codecvt_utf8_utf16<wchar_t>> converter;

namespace {
hostfxr_initialize_for_runtime_config_fn init_fptr;
hostfxr_get_runtime_delegate_fn get_delegate_fptr;
hostfxr_close_fn close_fptr;
hostfxr_handle cxt;

bool load_hostfxr();
load_assembly_and_get_function_pointer_fn get_dotnet_load_assembly(const char_t* assembly);
} // namespace

namespace {
// Forward declarations
void* load_library(const char_t*);
void* get_export(void*, const char*);

#ifdef _WINDOWS
void* load_library(const char_t* path)
{
    HMODULE h = ::LoadLibraryW(path);
    return (void*)h;
}

void* get_export(void* h, const char* name)
{
    void* f = ::GetProcAddress((HMODULE)h, name);
    if (f == nullptr)
    {
        DWORD error = GetLastError();
        CSSHARP_CORE_WARN("GetProcAddress failed for '{0}': Error code {1}", name, error);
    }
    return f;
}
#else
void* load_library(const char_t* path) { return dlopen(path, RTLD_LAZY | RTLD_LOCAL); }
void* get_export(void* h, const char* name) { return dlsym(h, name); }
#endif

constexpr const char* kReleasesUrl = "https://github.com/mrc4tt/CounterStrikeSharp/releases";

#ifdef _WINDOWS
constexpr const char* kRuntimeZip = "counterstrikesharp-with-runtime-windows";
#else
constexpr const char* kRuntimeZip = "counterstrikesharp-with-runtime-linux";

// True when the .NET runtime will find libicu. It looks for libicuuc and libicui18n with the major
// version as suffix; a library it would find under another name only costs the fallback below.
bool has_icu()
{
    auto opens = [](const std::string& name) {
        void* h = dlopen(name.c_str(), RTLD_LAZY | RTLD_LOCAL);
        if (h != nullptr) dlclose(h);
        return h != nullptr;
    };

    for (int version = 200; version >= 50; --version)
    {
        const std::string suffix = ".so." + std::to_string(version);
        if (opens("libicuuc" + suffix) && opens("libicui18n" + suffix)) return true;
    }
    return opens("libicuuc.so") && opens("libicui18n.so");
}

// Without libicu the runtime ends the whole process ("Couldn't find a valid ICU package"), so the
// server died at start before anything here could say why. Start it in invariant mode instead and
// say what is missing. Anything the operator configured about this is left alone.
void prepare_globalization()
{
    for (const char* name :
         { "DOTNET_SYSTEM_GLOBALIZATION_INVARIANT", "DOTNET_SYSTEM_GLOBALIZATION_APPLOCALICU", "CLR_ICU_VERSION_OVERRIDE" })
        if (std::getenv(name) != nullptr) return;

    if (has_icu()) return;

    setenv("DOTNET_SYSTEM_GLOBALIZATION_INVARIANT", "1", 1);
    // Invariant mode refuses every named culture by default; plugins that create one would throw.
    setenv("DOTNET_SYSTEM_GLOBALIZATION_PREDEFINED_CULTURES_ONLY", "0", 0);
    CSSHARP_CORE_WARN("libicu is not installed: starting .NET without language support. Dates, numbers and sorting use one neutral "
                      "format, and css_lang does not know any language.");
    CSSHARP_CORE_WARN("To fix it, install libicu (Debian/Ubuntu: apt install libicu-dev) and restart the server.");
}
#endif

// Versions in dotnet/host/fxr, for the message about a runtime that does not match.
std::string list_runtimes(const std::filesystem::path& fxr_root)
{
    std::string found;
    std::error_code ec;
    for (const auto& entry : std::filesystem::directory_iterator(fxr_root, ec))
        found += (found.empty() ? "" : ", ") + entry.path().filename().string();
    return found.empty() ? "none" : found;
}

// <SnippetLoadHostFxr>
// Using the nethost library, discover the location of hostfxr and get exports
bool load_hostfxr()
{
    std::string base_dir = counterstrikesharp::utils::GetRootDirectory();
    namespace fs = std::filesystem;
    namespace css = counterstrikesharp;

    const fs::path fxr_root = fs::path(base_dir) / "dotnet" / "host" / "fxr";
    if (!fs::exists(fxr_root) || !fs::is_directory(fxr_root))
    {
        CSSHARP_CORE_CRITICAL("The .NET runtime is not installed: {} does not exist.", fxr_root.string());
        CSSHARP_CORE_CRITICAL("This is the download without the runtime. Install {}-<version>.zip from {}", kRuntimeZip, kReleasesUrl);
        return false;
    }

    const char* env_version = std::getenv("CSSHARP_HOSTFXR_VERSION");
    const std::string preferred_version = env_version ? std::string(env_version) : "10.0.3";

    if (!preferred_version.empty())
    {
        const fs::path preferred_path = fxr_root / preferred_version;
        if (fs::exists(preferred_path) && fs::is_directory(preferred_path))
        {
            CSSHARP_CORE_DEBUG("Using preferred hostfxr version {0}", preferred_version.c_str());

#if _WIN32
            const fs::path fxr_path = preferred_path / "hostfxr.dll";
            std::wstring buffer = css::widen(fxr_path.string());
            CSSHARP_CORE_DEBUG("Loading hostfxr from {0}", css::narrow(buffer).c_str());
#else
            const fs::path fxr_path = preferred_path / "libhostfxr.so";
            std::string buffer = fxr_path.string();
            CSSHARP_CORE_DEBUG("Loading hostfxr from {0}", buffer.c_str());
#endif

            void* lib = load_library(buffer.c_str());
            if (lib == nullptr)
            {
#ifdef _WINDOWS
                CSSHARP_CORE_CRITICAL("The .NET runtime could not be loaded: {} (error {})", css::narrow(buffer), ::GetLastError());
#else
                const char* reason = dlerror();
                CSSHARP_CORE_CRITICAL("The .NET runtime could not be loaded: {}", reason != nullptr ? reason : buffer);
#endif
                CSSHARP_CORE_CRITICAL(
                    "The dotnet/ folder is incomplete or for another system. Delete it and install {}-<version>.zip from {}", kRuntimeZip,
                    kReleasesUrl);
                return false;
            }

            CSSHARP_CORE_DEBUG("Successfully loaded hostfxr library, getting function exports...");

            init_fptr = (hostfxr_initialize_for_runtime_config_fn)get_export(lib, "hostfxr_initialize_for_runtime_config");
            if (init_fptr == nullptr)
            {
                CSSHARP_CORE_CRITICAL("unable to get export function: \"hostfxr_initialize_for_runtime_config\"");
                CSSHARP_CORE_CRITICAL("Possible causes:");
                CSSHARP_CORE_CRITICAL("  1. Wrong .NET runtime version (expected 10.0.x)");
                CSSHARP_CORE_CRITICAL("  2. Corrupted or missing hostfxr.dll");
                CSSHARP_CORE_CRITICAL("  3. Architecture mismatch (must be x64)");
                CSSHARP_CORE_CRITICAL("  4. Incompatible .NET runtime");
                return false;
            }
            get_delegate_fptr = (hostfxr_get_runtime_delegate_fn)get_export(lib, "hostfxr_get_runtime_delegate");
            if (!get_delegate_fptr)
            {
                CSSHARP_CORE_CRITICAL("unable to get export function: \"hostfxr_get_runtime_delegate\"");
                return false;
            }
            close_fptr = (hostfxr_close_fn)get_export(lib, "hostfxr_close");
            if (!close_fptr)
            {
                CSSHARP_CORE_CRITICAL("unable to get export function: \"hostfxr_close\"");
                return false;
            }

            return (init_fptr && get_delegate_fptr && close_fptr);
        }

        if (env_version)
        {
            CSSHARP_CORE_CRITICAL("CSSHARP_HOSTFXR_VERSION asks for .NET {}, installed: {} ({})", preferred_version,
                                  list_runtimes(fxr_root), fxr_root.string());
        }
        else
        {
            CSSHARP_CORE_CRITICAL("This version needs .NET {}, installed: {} ({})", preferred_version, list_runtimes(fxr_root),
                                  fxr_root.string());
            CSSHARP_CORE_CRITICAL("This update needs a newer runtime. Delete the dotnet/ folder and install {}-<version>.zip from {}",
                                  kRuntimeZip, kReleasesUrl);
        }
        return false;
    }

    CSSHARP_CORE_CRITICAL("No hostfxr version configured");
    return false;
}
// </SnippetLoadHostFxr>

// <SnippetInitialize>
// Load and initialize .NET Core and get desired function pointer for scenario
load_assembly_and_get_function_pointer_fn get_dotnet_load_assembly(const char_t* config_path)
{
    // Load .NET Core
    void* load_assembly_and_get_function_pointer = nullptr;
    int rc = init_fptr(config_path, nullptr, &cxt);
    if (rc != 0 || cxt == nullptr)
    {
        CSSHARP_CORE_CRITICAL(
            "The .NET runtime did not start (error 0x{:08x}). Delete the dotnet/ folder and install {}-<version>.zip from {}",
            static_cast<uint32_t>(rc), kRuntimeZip, kReleasesUrl);
        close_fptr(cxt);
        return nullptr;
    }

    // Get the load assembly function pointer
    rc = get_delegate_fptr(cxt, hdt_load_assembly_and_get_function_pointer, &load_assembly_and_get_function_pointer);
    if (rc != 0 || load_assembly_and_get_function_pointer == nullptr)
    {
        CSSHARP_CORE_ERROR("Get delegate failed: {0:x}", rc);
    }

    // close_fptr(cxt);
    return (load_assembly_and_get_function_pointer_fn)load_assembly_and_get_function_pointer;
}

} // namespace

CDotNetManager::CDotNetManager() {}

CDotNetManager::~CDotNetManager() {}

namespace {
typedef int(CORECLR_DELEGATE_CALLTYPE* custom_entry_point_fn)();

// Bootstrap.Run / Bootstrap.Shutdown, resolved once per process. CoreCLR cannot be shut down
// or started a second time, and after `meta unload` this .so stays mapped (the runtime holds
// its own dlopen of it for the InvokeNative P/Invoke), so these statics survive into the next
// `meta load`. That load reuses the running runtime and calls Run again instead of going
// through hostfxr, which would refuse a second initialization.
custom_entry_point_fn s_run_entry = nullptr;
custom_entry_point_fn s_shutdown_entry = nullptr;
} // namespace

bool CDotNetManager::Initialize()
{
    if (!s_run_entry)
    {
        const std::string base_dir = counterstrikesharp::utils::GetRootDirectory();

        CSSHARP_CORE_DEBUG("Loading .NET runtime...");

        if (!load_hostfxr())
        {
            CSSHARP_CORE_ERROR("Failed to initialize .NET runtime.");
            return false;
        }
        CSSHARP_CORE_DEBUG(".NET Runtime Initialised.");
#ifndef _WINDOWS
        prepare_globalization();
#endif
        namespace css = counterstrikesharp;
#if _WIN32
        const auto wide_str = std::wstring(css::widen(base_dir) + L"\\api\\CounterStrikeSharp.API.runtimeconfig.json");
        CSSHARP_CORE_DEBUG("Loading CSS API, Runtime config: {}", counterstrikesharp::narrow(wide_str).c_str());
#else
        std::string wide_str = std::string((base_dir + "/api/CounterStrikeSharp.API.runtimeconfig.json").c_str());
        CSSHARP_CORE_DEBUG("Loading CSS API, Runtime Config: {}", wide_str);
#endif

        const auto load_assembly_and_get_function_pointer = get_dotnet_load_assembly(wide_str.c_str());
        if (load_assembly_and_get_function_pointer == nullptr)
        {
            CSSHARP_CORE_ERROR("Failed to load CSS API.");
            return false;
        }

#if _WIN32
        const auto dotnetlib_path = std::wstring(css::widen(base_dir) + L"\\api\\CounterStrikeSharp.API.dll");
        CSSHARP_CORE_DEBUG("CSS API DLL: {}", counterstrikesharp::narrow(dotnetlib_path));
#else
        const std::string dotnetlib_path = std::string((base_dir + "/api/CounterStrikeSharp.API.dll").c_str());
#endif
        const auto dotnet_type = STR("CounterStrikeSharp.API.Bootstrap, CounterStrikeSharp.API");
        // Namespace, assembly name

        custom_entry_point_fn entry_point = nullptr;
        const int rc = load_assembly_and_get_function_pointer(dotnetlib_path.c_str(), dotnet_type, STR("Run"), UNMANAGEDCALLERSONLY_METHOD,
                                                              nullptr, reinterpret_cast<void**>(&entry_point));
        if (entry_point == nullptr)
        {
            // hostfxr's status code is the only clue to why this failed; it used to be dropped.
            const auto status = static_cast<uint32_t>(rc);
            const char* hint = "";
            switch (status)
            {
                case 0x80070002: // HRESULT_FROM_WIN32(ERROR_FILE_NOT_FOUND)
                case 0x80070003: // HRESULT_FROM_WIN32(ERROR_PATH_NOT_FOUND)
                    hint = " CounterStrikeSharp.API.dll or one of its dependencies is missing from api/.";
                    break;
                case 0x80131040: // FUSION_E_REF_DEF_MISMATCH
                case 0x80131513: // COR_E_MISSINGMETHOD
                case 0x80131522: // COR_E_TYPELOAD
                    hint = " api/ does not match this counterstrikesharp binary; deploy the native and managed halves from the same "
                           "build.";
                    break;
                default:
                    break;
            }

#if _WIN32
            const auto dllPathForLog = counterstrikesharp::narrow(dotnetlib_path);
#else
            const auto& dllPathForLog = dotnetlib_path;
#endif
            std::error_code ec;
            const bool dllExists = std::filesystem::exists(dotnetlib_path, ec);
            CSSHARP_CORE_ERROR("Trying to get entry point \"Bootstrap::Run\" but failed (status 0x{:08X}, {} {}).{}", status, dllPathForLog,
                               dllExists ? "exists" : "does not exist", hint);
            return false;
        }

        // Optional: an API assembly without it still loads, it just cannot be unloaded cleanly.
        load_assembly_and_get_function_pointer(dotnetlib_path.c_str(), dotnet_type, STR("Shutdown"), UNMANAGEDCALLERSONLY_METHOD, nullptr,
                                               reinterpret_cast<void**>(&s_shutdown_entry));
        if (s_shutdown_entry == nullptr) CSSHARP_CORE_WARN("Bootstrap::Shutdown not found; `meta unload` will not unload plugins.");

        s_run_entry = entry_point;
    }
    else
    {
        CSSHARP_CORE_INFO("Reusing the .NET runtime from the previous load.");
    }

    if (const int invoke_result_code = s_run_entry(); invoke_result_code == 0)
    {
        CSSHARP_CORE_ERROR("Bootstrap::Run return failure.");
        return false;
    }

    m_running = true;
    // Debug: the "Ready" line in mm_plugin.cpp is the one that says the start finished.
    CSSHARP_CORE_DEBUG("CounterStrikeSharp.API Loaded Successfully.");
    return true;
}

void CDotNetManager::UnloadPlugin(PluginContext* context) {}

void CDotNetManager::Shutdown()
{
    // CoreCLR cannot be unloaded; this only unloads the managed plugins (Bootstrap.Shutdown) so
    // nothing managed is left registered with the native side when it tears down. Must run while
    // the natives still work, i.e. first in Unload.
    if (!m_running) return;
    m_running = false;

    if (s_shutdown_entry && s_shutdown_entry() == 0) CSSHARP_CORE_ERROR("Bootstrap::Shutdown return failure.");
}

PluginContext* CDotNetManager::FindContext(std::string path) { return nullptr; }
