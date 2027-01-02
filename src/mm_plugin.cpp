/**
 * vim: set ts=4 sw=4 tw=99 noet :
 * ======================================================
 * Metamod:Source Sample Plugin
 * Written by AlliedModders LLC.
 * ======================================================
 *
 * This software is provided 'as-is', without any express or implied warranty.
 * In no event will the authors be held liable for any damages arising from
 * the use of this software.
 *
 * This sample plugin is public domain.
 */

#include "mm_plugin.h"

#include <cstdio>
#include <cstdlib>
#include <mutex>
#include <unordered_set>

#include "core/detours.h"
#include "core/dynamic_hook.h"
#include "core/fatal_reporter.h"
#include "core/crash_recorder.h"
#include "core/coreconfig.h"
#include "core/game_system.h"
#include "core/gameconfig.h"
#include "core/gameconfig_updater.h"
#include "core/vtable_fallback.h"
#include "core/global_listener.h"
#include "core/khook_original_return.h"
#include "core/khook_verified.h"
#include "core/log.h"
#include "core/metamod_build.h"
#include "core/managers/con_command_manager.h"
#include "core/managers/entity_manager.h"
#include "core/managers/event_manager.h"
#include "core/managers/chat_manager.h"
#include "core/managers/player_manager.h"
#include "core/tick_scheduler.h"
#include "core/timer_system.h"
#include "core/utils.h"
#include "entity2/entitysystem.h"
#include "gameentitysystem.h"
#include <engine2/isource2server.h>
#include <engine2/ivengineserver2.h>
#include "igameeventsystem.h"
#include "interfaces/cs2_interfaces.h"
#include <engine2/networkgameserverbase.h>
#include <engine2/inetworkserverservice.h>
#include "scripting/callback_manager.h"
#include "scripting/dotnet_host.h"
#include "scripting/script_engine.h"
#include "tier0/vprof.h"
#include "tier0/icommandline.h"
#include "tier0/utlstringtoken.h"
#include <convar.h>

DLL_IMPORT ICommandLine* CommandLine();

#define VERSION_STRING  "v" SEMVER " @ " GITHUB_SHA
#define BUILD_TIMESTAMP __DATE__ " " __TIME__

// Vtable of CGameEventManager, resolved at Load() and kept so the global KHook on
// LoadEventsFromFile can be removed again on Unload().
void* g_pCGameEventManagerVTable = nullptr;

counterstrikesharp::GlobalClass* counterstrikesharp::GlobalClass::head = nullptr;

// GameEntitySystem() is defined by the SDK (entity2/entitysystem.cpp), reading
// CGameResourceService::m_pEntityResourceManifestHandler: 80 linux / 88 windows,
// the same offset gamedata's "GameEntitySystem" carries.

// TODO: Workaround for windows, we __MUST__ have COUNTERSTRIKESHARP_API to handle it.
// like on windows it should be `extern "C" __declspec(dllexport)`, on linux it should be anything else.
DLL_EXPORT void InvokeNative(counterstrikesharp::fxNativeContext& context)
{
    if (context.nativeIdentifier == 0) return;

    if (context.nativeIdentifier != counterstrikesharp::hash_string_const("QUEUE_TASK_FOR_FRAME") &&
        context.nativeIdentifier != counterstrikesharp::hash_string_const("GET_SCHEMA_OFFSET") &&
        counterstrikesharp::globals::gameThreadId != std::this_thread::get_id())
    {
        counterstrikesharp::ScriptContextRaw scriptContext(context);
        scriptContext.ThrowNativeError("Invoked on a non-main thread");

        // Log once per offending native id. The throwing plugin gets the native
        // error on every call (that's the real signal); the core log only needs the
        // first occurrence -- a misbehaving plugin would otherwise flood the log.
        static std::mutex s_warnMutex;
        static std::unordered_set<uint64_t> s_warnedNatives;
        {
            std::lock_guard<std::mutex> lock(s_warnMutex);
            if (s_warnedNatives.insert(context.nativeIdentifier).second)
            {
                CSSHARP_CORE_CRITICAL("Native {} ({:x}) was invoked on a non-main thread (further occurrences suppressed)",
                                      counterstrikesharp::ScriptEngine::GetNativeName(context.nativeIdentifier), context.nativeIdentifier);
            }
        }
        return;
    }

    counterstrikesharp::ScriptEngine::InvokeNative(context);
}

PLUGIN_EXPOSE(CounterStrikeSharpMMPlugin, counterstrikesharp::gPlugin);

namespace counterstrikesharp {

CounterStrikeSharpMMPlugin gPlugin;

CounterStrikeSharpMMPlugin::CounterStrikeSharpMMPlugin()
    : m_GameFrame(&IServerGameDLL::GameFrame, this, nullptr, &CounterStrikeSharpMMPlugin::Hook_GameFrame),
      m_StartupServer(&INetworkServerService::StartupServer, this, nullptr, &CounterStrikeSharpMMPlugin::Hook_StartupServer),
      m_RegisterLoopMode(&IEngineServiceMgr::RegisterLoopMode, this, &CounterStrikeSharpMMPlugin::Hook_RegisterLoopMode, nullptr),
      m_FindService(&IEngineServiceMgr::FindService, this, nullptr, &CounterStrikeSharpMMPlugin::Hook_FindService),
      m_LoadEventsFromFile(&IGameEventManager2::LoadEventsFromFile, this, &CounterStrikeSharpMMPlugin::Hook_LoadEventsFromFile, nullptr)
{
}

#if 0
// Currently unavailable, requires hl2sdk work!
ConVar sample_cvar("sample_cvar", "42", 0);
#endif

bool CounterStrikeSharpMMPlugin::Load(PluginId id, ISmmAPI* ismm, char* error, size_t maxlen, bool late)
{
    PLUGIN_SAVEVARS();
    if (!KHook::__exported__khook)
    {
        snprintf(error, maxlen, "CounterStrikeSharp requires Metamod with KHook (plugin API 18)");
        return false;
    }
    // Any early return / throw below must not leave half-installed KHook patches
    // pointing into a plugin Metamod is about to unload.
    struct LoadGuard
    {
        bool succeeded = false;
        ~LoadGuard()
        {
            if (!succeeded)
            {
                StopGameSystems();
                HookSet::ClearAll();
                DynamicHook::ShutdownAll();
            }
        }
    } guard;
    try
    {
        ismm->AddListener(this, this);

        globals::ismm = ismm;
        globals::gameThreadId = std::this_thread::get_id();

        Log::Init();

        CSSHARP_CORE_DEBUG("Initializing with command line: {}", CommandLine()->GetCmdLine());
        const char* basePath = CommandLine()->ParmValue(CUtlStringToken("+css_basepath"), "/addons/counterstrikesharp");

        GET_V_IFACE_CURRENT(GetEngineFactory, globals::engineServer2, IVEngineServer2, SOURCE2ENGINETOSERVER_INTERFACE_VERSION);
        GET_V_IFACE_CURRENT(GetEngineFactory, globals::engine, IVEngineServer, INTERFACEVERSION_VENGINESERVER);
        GET_V_IFACE_CURRENT(GetEngineFactory, globals::cvars, ICvar, CVAR_INTERFACE_VERSION);
        GET_V_IFACE_CURRENT(GetEngineFactory, g_pGameResourceServiceServer, IGameResourceService,
                            GAMERESOURCESERVICESERVER_INTERFACE_VERSION);
        GET_V_IFACE_ANY(GetServerFactory, globals::server, IServerGameDLL, INTERFACEVERSION_SERVERGAMEDLL);
        GET_V_IFACE_ANY(GetServerFactory, globals::serverGameClients, IServerGameClients, INTERFACEVERSION_SERVERGAMECLIENTS);
        GET_V_IFACE_ANY(GetEngineFactory, globals::networkServerService, INetworkServerService, NETWORKSERVERSERVICE_INTERFACE_VERSION);
        GET_V_IFACE_ANY(GetEngineFactory, globals::schemaSystem, CSchemaSystem, SCHEMASYSTEM_INTERFACE_VERSION);
        GET_V_IFACE_ANY(GetEngineFactory, globals::gameEventSystem, IGameEventSystem, GAMEEVENTSYSTEM_INTERFACE_VERSION);
        GET_V_IFACE_ANY(GetEngineFactory, globals::engineServiceManager, IEngineServiceMgr, ENGINESERVICEMGR_INTERFACE_VERSION);
        GET_V_IFACE_ANY(GetEngineFactory, globals::networkMessages, INetworkMessages, NETWORKMESSAGES_INTERFACE_VERSION);
        GET_V_IFACE_ANY(GetServerFactory, globals::gameEntities, ISource2GameEntities, SOURCE2GAMEENTITIES_INTERFACE_VERSION);
        g_pCVar = globals::cvars;
        g_pSource2GameEntities = globals::gameEntities;

        // API 18 alone does not guarantee the IKHook slots we call: see core/metamod_build.h.
        {
            ConVarRefAbstract metamodVersion("metamod_version");
            if (metamodVersion.IsValidRef() && metamodVersion.IsConVarDataValid())
            {
                CBufferString version;
                metamodVersion.GetValueAsString(version, CSplitScreenSlot(0));
                if (metamod_build::IsTooOld(version.Get()))
                {
                    snprintf(error, maxlen, "CounterStrikeSharp requires Metamod build %d or newer, this is %s. Update Metamod:Source.",
                             metamod_build::kMinimumBuild, version.Get());
                    CSSHARP_CORE_CRITICAL("{}", error);
                    return false;
                }
                CSSHARP_CORE_DEBUG("Metamod version: {}", version.Get());
            }
        }
        interfaces::pGameResourceServiceServer = (CGameResourceService*)g_pGameResourceServiceServer;
        CSSHARP_CORE_DEBUG("pGameResourceServiceServer resolved: {}", (void*)interfaces::pGameResourceServiceServer);

        if (utils::RelativeDirectory(std::string(basePath)) == "NotFound")
        {
            CSSHARP_CORE_ERROR("Invalid base path: {}", basePath);
            return false;
        }
        CSSHARP_CORE_DEBUG("Current root directory: {}", utils::GetRootDirectory());

        // Now that the addons root is known, attach the file sink under a path the
        // server user owns (<root>/logs) instead of the engine's working directory.
        Log::AttachFileSink(utils::GetRootDirectory() + "/logs");

        auto coreconfig_path = std::string(utils::ConfigsDirectory() + "/core");
        // meta unload / meta load runs Load again in the same process: free the previous load's
        // config instead of leaking it. Nothing from that load is running any more.
        delete globals::coreConfig;
        globals::coreConfig = new CCoreConfig(coreconfig_path);
        char coreconfig_error[255] = "";

        if (!globals::coreConfig->Init(coreconfig_error, sizeof(coreconfig_error)))
        {
            CSSHARP_CORE_ERROR("Could not read \'{}\'. Error: {}", coreconfig_path, coreconfig_error);
            return false;
        }

        // Apply configured verbosity now that core.json is parsed. The earliest lines
        // (cmdline, root dir) already printed at the default info level; everything from
        // here on honors LogVerbosity. SPDLOG_LEVEL env still overrides if set.
        Log::SetLevelFromString(globals::coreConfig->LogVerbosity);
        Log::SetConsoleFormat(globals::coreConfig->ConsoleLogFormat);

        // The first line of a start, once the config has said how lines look.
#ifdef _WIN32
        CSSHARP_CORE_INFO("CounterStrikeSharp v{} starting (Windows)", SEMVER);
#else
        CSSHARP_CORE_INFO("CounterStrikeSharp v{} starting (Linux)", SEMVER);
#endif

        CSSHARP_CORE_DEBUG("CoreConfig loaded.");

        // Rolls back a gamedata update the previous start died with, before anything reads gamedata.
        update::CheckPreviousStart();

        // A failed update is logged inside and never fatal: the gamedata.json already on disk is
        // loaded below either way.
        if (globals::coreConfig->AutoUpdateEnabled)
        {
            update::TryUpdateGameConfig();
            if (globals::coreConfig->PluginGamedataAutoUpdate) update::TryUpdatePluginGamedata();
        }
        update::StartUpdateConfirmTimer();

        auto gamedata_path = std::string(utils::GamedataDirectory() + "/gamedata.json");
        delete globals::gameConfig; // previous meta load's, see coreConfig above
        globals::gameConfig = new CGameConfig(gamedata_path);
        char conf_error[255] = "";

        if (!globals::gameConfig->Init(conf_error, sizeof(conf_error)))
        {
            CSSHARP_CORE_ERROR("Could not read \'{}\'. Error: {}", gamedata_path, conf_error);
            return false;
        }

        // Operator overrides (gamedata/custom/*.json) on top of core gamedata.json, before anything
        // reads the config. Overridden signatures are checked against the binaries, hence the module
        // init here; it is idempotent and globals::Initialize() runs it again.
        modules::Initialize();
        globals::gameConfig->ApplyCustomOverrides(utils::GamedataDirectory() + "/custom", update::ServerGameVersion(),
                                                  update::ProbeSignature);

        // Before globals::Initialize(): its own signature scans should already get the fallback.
        gamedata::LoadVtableFallbacks(update::GamedataMatchesServerBuild());

        globals::Initialize();

        // Which gamedata signatures resolve on this CS2 build, for the hosting panel.
        update::WriteGamedataStatus();
        if (globals::coreConfig->GamedataReportEnabled) update::ReportGamedata();
        else if (globals::coreConfig->GamedataUploadEnabled)
            CSSHARP_CORE_WARN("GamedataUploadEnabled does nothing without GamedataReportEnabled: only the report's answer says which "
                              "files VibeSignatures does not know");

        CSSHARP_CORE_DEBUG("Globals loaded.");
        globals::mmPlugin = &gPlugin;

        CALL_GLOBAL_LISTENER(OnAllInitialized());

        on_activate_callback = globals::callbackManager.CreateCallback("OnMapStart");
        on_map_end_callback = globals::callbackManager.CreateCallback("OnMapEnd");
        on_metamod_all_plugins_loaded_callback = globals::callbackManager.CreateCallback("OnMetamodAllPluginsLoaded");

        m_GameFrame.Add(globals::server, "IServerGameDLL::GameFrame");
        m_StartupServer.Add(globals::networkServerService, "INetworkServerService::StartupServer");
        m_RegisterLoopMode.Add(globals::engineServiceManager, "IEngineServiceMgr::RegisterLoopMode");
        m_FindService.Add(globals::engineServiceManager, "IEngineServiceMgr::FindService");

        // CGameEventManager is instantiated by the engine after we load, so hook every
        // instance sharing the class vtable rather than a specific object (the KHook
        // equivalent of SourceHook's DVP hook). AddGlobal() dereferences its argument to
        // get the vtable, hence the address-of on the vtable pointer.
        g_pCGameEventManagerVTable = modules::server->FindVirtualTable("CGameEventManager");
        if (g_pCGameEventManagerVTable != nullptr)
        {
            m_LoadEventsFromFile.AddGlobal((IGameEventManager2*)&g_pCGameEventManagerVTable, "IGameEventManager2::LoadEventsFromFile");
        }
        else
        {
            CSSHARP_CORE_ERROR("Failed to find the CGameEventManager vtable, game events will not be available.");
        }

        // `meta load` after an earlier `meta unload` in the same process: the engine is already
        // up, so the hooks that normally attach these (StartupServer for the entity listener,
        // the CGameEventManager::Init detour for the FireEvent hook) will not fire again until
        // the next map, and entity and game events would be dead until then.
        if (globals::entitySystem)
        {
            globals::entitySystem->RemoveListenerEntity(&globals::entityManager.entityListener);
            globals::entitySystem->AddListenerEntity(&globals::entityManager.entityListener);
        }
        if (globals::gameEventManager) globals::eventManager.OnAllInitialized_Post();

        if (!InitGameSystems())
        {
            CSSHARP_CORE_ERROR("Failed to initialize GameSystem!");
            return false;
        }

        CSSHARP_CORE_DEBUG("Initialized GameSystem.");

        // Not a load failure on purpose: game systems and virtual hooks are registered by now and
        // LoadGuard does not undo those, so returning false here would let Metamod unload the .so
        // under live engine callbacks. Keep running without managed code, but make it impossible
        // to miss — a single error line scrolled past and the server looked "up" with no plugins.
        if (!globals::dotnetManager.Initialize())
        {
            CSSHARP_CORE_ERROR(
                "NO PLUGINS ARE LOADED: CounterStrikeSharp could not start .NET. The lines above say why and how to fix it.");
        }

        // Install AFTER the .NET runtime so our SIGABRT handler runs first (prints the
        // culprit) then chains to the CLR's handler (keeps its crash dump). Lets a
        // garbage-collected-delegate FailFast name the suspect plugin as the LAST
        // console line instead of an anonymous "Process terminated".
        fatal::InstallHandler();
        // Same ordering reason: runs first on a stop signal, then the CLR's / engine's handler.
        update::InstallStopSignalMarker();

        CSSHARP_CORE_DEBUG("Hooks added.");

        // The last line of a start. Plugin totals are in the table the managed side printed just
        // above.
        const int engineHooks = hooks::LogHookSummary();
        CSSHARP_CORE_INFO("Ready: {} engine hooks installed", engineHooks);

        // Used by Metamod Console Commands
        g_pCVar = globals::cvars;
        ConVar_Register(FCVAR_RELEASE | FCVAR_CLIENT_CAN_EXECUTE | FCVAR_GAMEDLL);
        globals::conCommandManager.SetSdkCommandsRegistered(true);

        guard.succeeded = true;
        return true;
    }
    catch (const std::exception& exception)
    {
        snprintf(error, maxlen, "Failed to initialize CounterStrikeSharp hooks: %s", exception.what());
        return false;
    }
}

static bool s_bLevelShutdownOccurred = false;

KHook::Return<void> CounterStrikeSharpMMPlugin::Hook_StartupServer(INetworkServerService*,
                                                                   const GameSessionConfiguration_t& config,
                                                                   ISource2WorldSession*,
                                                                   const char*)
{
    CSSHARP_CORE_DEBUG("Hook_StartupServer fired (pGameResourceServiceServer={})", (void*)interfaces::pGameResourceServiceServer);
    globals::entitySystem = interfaces::pGameResourceServiceServer->GetGameEntitySystem();
    // The entity system can still be null here (seen under emulation); dereferencing it kills
    // the server. Leave it null instead: Hook_GameFrame lazy-initializes it and registers the
    // listener once the engine has created it.
    if (globals::entitySystem)
    {
        // Remove before adding to prevent double-registration when workshop addon changes
        // trigger a second StartupServer within the same map session (ss_dead cycle).
        globals::entitySystem->RemoveListenerEntity(&globals::entityManager.entityListener);
        globals::entitySystem->AddListenerEntity(&globals::entityManager.entityListener);
    }
    else
    {
        CSSHARP_CORE_WARN("Hook_StartupServer: entity system not created yet, deferring to GameFrame");
    }

    // Workshop ss_dead reload cycles fire Hook_StartupServer without a
    // preceding OnLevelShutdown. We pass that distinction down so that:
    //   levelShutdown=true  -> fires OnLevelEnd (PlayerManager etc.) and
    //                          resets timer tick state. Genuine changelevel.
    //   levelShutdown=false -> ONLY resets timer tick state. No OnLevelEnd,
    //                          which is what avoids the PlayerManager
    //                          disconnect -> stale .NET callbacks -> SEGV
    //                          chain on ss_dead reloads.
    // Tick-state reset must be unconditional so universal_time math in
    // OnGameFrame doesn't desync across the cycle (otherwise pending one-off
    // timers stall arbitrarily long).
    globals::timerSystem.OnStartupServer(s_bLevelShutdownOccurred);
    s_bLevelShutdownOccurred = false;

    update::NoteMapStart(globals::getGlobalVars()->mapname.ToCStr());

    on_activate_callback->ScriptContext().Reset();
    on_activate_callback->ScriptContext().Push(globals::getGlobalVars()->mapname.ToCStr());
    on_activate_callback->Execute();

    return { KHook::Action::Ignore };
}
bool CounterStrikeSharpMMPlugin::Unload(char* error, size_t maxlen)
{
    // Tear the KHook function detours down FIRST (every manager's HookSet: Host_Say,
    // FireOutputInternal; the CGameEventManager::Init detour; managed DynamicHooks),
    // so no engine call path can re-enter this .so while the managers below release
    // their script callbacks. Leaving any of them installed means the next engine
    // call after unload jumps into freed code and crashes the server on Metamod reload.
    // The game system cannot be removed from the engine, only told to stop (see
    // CGameSystem::sm_Active): without this, the next ServerPreEntityThink after
    // `meta unload` executed a released callback and segfaulted the server.
    // Managed plugins first, while every native they call to unregister themselves still works.
    globals::dotnetManager.Shutdown();
    globals::tickScheduler.clear();

    // A clean unload is not a crash: keep a pending gamedata update (core/gamedata_update_guard.h).
    update::StopUpdateConfirmTimer(true);

    StopGameSystems();
    HookSet::ClearAll();
    globals::ShutdownHooks();
    DynamicHook::ShutdownAll();

    // Mirror of ConVar_Register in Load. Before the managers' OnShutdown: commands created
    // before ConVar_Register (ConCommandManager's css_dump_* in OnAllInitialized) sit in the
    // SDK's static registration list, which UnregisterAll walks; OnShutdown deletes them, so
    // walking the list afterwards would read freed objects. Unregistering here invalidates their
    // refs, and the deletes later are no-ops. Also resets the SDK's "registered" flag, so the
    // next `meta load` registers again.
    ConVar_Unregister();

    // Fire OnShutdown on every registered manager — the mirror of the
    // CALL_GLOBAL_LISTENER(OnAllInitialized()) done in Load(). Without this the
    // managers' teardown (KHook Remove() calls + callback releases in
    // each manager's OnShutdown) never ran, leaking hooks and script callbacks on
    // every Metamod unload/reload. Run before removing our own virtual hooks below
    // so teardown happens in reverse order of init.
    CALL_GLOBAL_LISTENER(OnShutdown());

    m_GameFrame.Remove(globals::server);
    m_StartupServer.Remove(globals::networkServerService);
    m_RegisterLoopMode.Remove(globals::engineServiceManager);
    m_FindService.Remove(globals::engineServiceManager);
    if (g_pCGameEventManagerVTable != nullptr)
    {
        m_LoadEventsFromFile.RemoveGlobal((IGameEventManager2*)&g_pCGameEventManagerVTable);
        // The vtable was resolved out of server.so on Load. Clear it so a later
        // Load re-resolves rather than reusing a stale address, and so a second
        // Unload cannot RemoveGlobal a vtable that is no longer hooked.
        g_pCGameEventManagerVTable = nullptr;
    }

    globals::callbackManager.ReleaseCallback(on_activate_callback);
    globals::callbackManager.ReleaseCallback(on_map_end_callback);
    globals::callbackManager.ReleaseCallback(on_metamod_all_plugins_loaded_callback);
    on_activate_callback = nullptr;
    on_map_end_callback = nullptr;
    on_metamod_all_plugins_loaded_callback = nullptr;

    // After every Remove/RemoveGlobal above and in the managers' OnShutdown.
    hooks::DetachAll();

    return true;
}

// Lets a crash handler (AcceleratorCS2) find the flight recorder, see core/crash_recorder.h.
void* CounterStrikeSharpMMPlugin::OnMetamodQuery(const char* iface, int* ret)
{
    if (iface && strcmp(iface, CSS_CRASH_CONTEXT_INTERFACE) == 0)
    {
        if (ret) *ret = META_IFACE_OK;
        return crash::Get();
    }

    if (ret) *ret = META_IFACE_FAILED;
    return nullptr;
}

void CounterStrikeSharpMMPlugin::AllPluginsLoaded()
{
    /* This is where we'd do stuff that relies on the mod or other plugins
     * being initialized (for example, cvars added and events registered).
     */
    on_metamod_all_plugins_loaded_callback->ScriptContext().Reset();
    on_metamod_all_plugins_loaded_callback->Execute();

    if (globals::entityManager.Func_OnTakeDamage)
    {
        globals::entityManager.Func_OnTakeDamage->AddHook(&OnTakeDamageProxy);
    }
}

KHook::Return<void> CounterStrikeSharpMMPlugin::Hook_GameFrame(IServerGameDLL*, bool simulating, bool bFirstTick, bool bLastTick)
{
    /**
     * simulating:
     * ***********
     * true  | game is ticking
     * false | game is not ticking
     */
    // VPROF_BUDGET("CS#::Hook_GameFrame", "CS# On Frame");

    // Fallback init for environments where Hook_StartupServer silently never
    // fires -- e.g. CS2 under FEX-Emu on aarch64, where the detour x86_64
    // trampoline on INetworkServerService::StartupServer can fail to install
    // or invoke. See GH roflmuffin/CounterStrikeSharp#1320. Without this
    // fallback, globals::entitySystem stays nullptr and every entity-touching
    // native throws "Entity system yet is not initialized".
    if (!globals::entitySystem && interfaces::pGameResourceServiceServer)
    {
        auto* pEntitySystem = interfaces::pGameResourceServiceServer->GetGameEntitySystem();
        if (pEntitySystem)
        {
            globals::entitySystem = pEntitySystem;
            // Remove+Add for parity with Hook_StartupServer's idempotent registration.
            globals::entitySystem->RemoveListenerEntity(&globals::entityManager.entityListener);
            globals::entitySystem->AddListenerEntity(&globals::entityManager.entityListener);
            CSSHARP_CORE_WARN("entitySystem lazy-initialized from Hook_GameFrame "
                              "(Hook_StartupServer never fired -- FEX-Emu / hook failure?)");
        }
    }

    // Free DynamicHooks that were removed from inside a hook callback last frame.
    DynamicHook::CollectRetired();
    crash::OnGameFrame();
    globals::timerSystem.OnGameFrame(simulating);

    // Reused across frames so the scheduler drain does not allocate a vector per
    // frame. Function-local static: Hook_GameFrame only ever runs on the game thread.
    static std::vector<std::function<void()>> s_frameCallbacks;

    const int tickcount = globals::getGlobalVars()->tickcount;
    globals::tickScheduler.getCallbacks(tickcount, s_frameCallbacks);
    if (!s_frameCallbacks.empty())
    {
        CSSHARP_CORE_TRACE("Executing frame specific tasks of size: {0} on tick number {1}", s_frameCallbacks.size(), tickcount);

        for (auto& callback : s_frameCallbacks)
        {
            callback();
        }

        // Release the callables (and anything they captured) now rather than holding
        // them rooted until the next frame overwrites the slot. Capacity is kept.
        s_frameCallbacks.clear();
    }

    return { KHook::Action::Ignore };
}

// Potentially might not work
void CounterStrikeSharpMMPlugin::OnLevelInit(
    char const* pMapName, char const* pMapEntities, char const* pOldLevel, char const* pLandmarkName, bool loadGame, bool background)
{
    CSSHARP_CORE_TRACE("name={0},mapname={1}", "LevelInit", pMapName);

    m_has_level_initialized = true;
}

KHook::Return<void> CounterStrikeSharpMMPlugin::Hook_RegisterLoopMode(IEngineServiceMgr*,
                                                                      const char* pszLoopModeName,
                                                                      ILoopModeFactory* pLoopModeFactory,
                                                                      void** ppGlobalPointer)
{
    if (strcmp(pszLoopModeName, "game") == 0)
    {
        bool expected = false;
        if (globals::gameLoopInitialized.compare_exchange_strong(expected, true))
        {
            CALL_GLOBAL_LISTENER(OnGameLoopInitialized());
        }
    }

    return { KHook::Action::Ignore };
}

KHook::Return<IEngineService*> CounterStrikeSharpMMPlugin::Hook_FindService(IEngineServiceMgr*, const char* serviceName)
{
    IEngineService* pService = hooks::OriginalReturnOr<IEngineService*>(nullptr);

    return { KHook::Action::Ignore, pService };
}

KHook::Return<int>
CounterStrikeSharpMMPlugin::Hook_LoadEventsFromFile(IGameEventManager2* pGameEventManager, const char* filename, bool bSearchAll)
{
    ExecuteOnce(globals::gameEventManager = pGameEventManager);

    return { KHook::Action::Ignore, 0 };
}

void CounterStrikeSharpMMPlugin::OnLevelShutdown()
{
    CSSHARP_CORE_TRACE("name={0}", "LevelShutdown");

    // A genuine level shutdown: the next Hook_StartupServer fires OnLevelEnd (native
    // TIMER_FLAG_NO_MAPCHANGE timers, PlayerManager). Set before the early return so a
    // late load (no LevelInit seen) still gets it. a6068d93 rewrote this function and
    // dropped the line, so OnLevelEnd never fired on a changelevel after it.
    s_bLevelShutdownOccurred = true;

    if (!m_has_level_initialized)
    {
        return;
    }

    m_has_level_initialized = false;

    if (on_map_end_callback && on_map_end_callback->GetFunctionCount())
    {
        on_map_end_callback->ScriptContext().Reset();
        on_map_end_callback->Execute();
    }
}

bool CounterStrikeSharpMMPlugin::Pause(char* error, size_t maxlen) { return true; }

bool CounterStrikeSharpMMPlugin::Unpause(char* error, size_t maxlen) { return true; }

const char* CounterStrikeSharpMMPlugin::GetLicense() { return "GNU GPLv3"; }

const char* CounterStrikeSharpMMPlugin::GetVersion() { return VERSION_STRING; }

const char* CounterStrikeSharpMMPlugin::GetDate() { return BUILD_TIMESTAMP; }

const char* CounterStrikeSharpMMPlugin::GetLogTag() { return "CSSHARP"; }

const char* CounterStrikeSharpMMPlugin::GetAuthor() { return "Miksen"; }

const char* CounterStrikeSharpMMPlugin::GetDescription() { return "Counter Strike .NET Scripting Runtime forked"; }

const char* CounterStrikeSharpMMPlugin::GetName() { return "CounterStrikeSharp"; }

const char* CounterStrikeSharpMMPlugin::GetURL() { return "https://github.com/mrc4tt/CounterStrikeSharp"; }
} // namespace counterstrikesharp
