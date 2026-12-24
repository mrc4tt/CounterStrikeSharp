/**
 * =============================================================================
 * SourceMod
 * Copyright (C) 2004-2016 AlliedModders LLC.  All rights reserved.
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
 *
 * As a special exception, AlliedModders LLC gives you permission to link the
 * code of this program (as well as its derivative works) to "Half-Life 2," the
 * "Source Engine," the "SourcePawn JIT," and any Game MODs that run on software
 * by the Valve Corporation.  You must obey the GNU General Public License in
 * all respects for all other code used.  Additionally, AlliedModders LLC grants
 * this exception to all derivative works.  AlliedModders LLC defines further
 * exceptions, found in LICENSE.txt (as of this writing, version JULY-31-2007),
 * or <http://www.sourcemod.net/license.php>.
 *
 * This file has been modified from its original form, under the GNU General
 * Public License, version 3.0.
 */

#include "core/managers/con_command_manager.h"

#include "chat_manager.h"
#include "entitysystem.h"
#include "gameentitysystem.h"

#include <nlohmann/json.hpp>
#include <engine2/isource2server.h>
#include <engine2/ivengineserver2.h>
#include <schemasystem.h>
#include <schemasystem/schemasystem.h>

#include <algorithm>

#include "core/coreconfig.h"
#include "core/cstv_stoprecord_fix.h"
#include "core/log.h"
#include "core/memory.h"
#include "core/utils.h"
#include "interfaces/cs2_interfaces.h"
#include "metamod_oslink.h"
#include "scripting/callback_manager.h"
using json = nlohmann::json;

namespace counterstrikesharp {

json WriteTypeJson(json obj, CSchemaType* current_type)
{
    obj["name"] = current_type->m_sTypeName.Get();
    obj["category"] = current_type->m_eTypeCategory;

    if (current_type->m_eTypeCategory == SCHEMA_TYPE_ATOMIC)
    {
        obj["atomic"] = current_type->m_eAtomicCategory;

        if (current_type->m_eAtomicCategory == SCHEMA_ATOMIC_T)
        {
            auto atomicTType = static_cast<CSchemaType_Atomic_T*>(current_type);

            if (atomicTType->m_pAtomicInfo != nullptr)
            {
                obj["outer"] = atomicTType->m_pAtomicInfo->m_pszName;
            }
        }

        if (current_type->m_eAtomicCategory == SCHEMA_ATOMIC_T || current_type->m_eAtomicCategory == SCHEMA_ATOMIC_COLLECTION_OF_T)
        {
            auto atomicType = static_cast<CSchemaType_Atomic_T*>(current_type);

            if (atomicType->GetInnerType().Get() != nullptr)
            {
                obj["inner"] = WriteTypeJson(json::object(), atomicType->GetInnerType().Get());
            }
        }
    }
    else if (current_type->m_eTypeCategory == SCHEMA_TYPE_FIXED_ARRAY)
    {
        auto fixedArrayType = static_cast<CSchemaType_FixedArray*>(current_type);
        obj["inner"] = WriteTypeJson(json::object(), fixedArrayType->m_pElementType);
    }
    else if (current_type->m_eTypeCategory == SCHEMA_TYPE_POINTER)
    {
        auto ptrType = static_cast<CSchemaType_Ptr*>(current_type);
        obj["inner"] = WriteTypeJson(json::object(), ptrType->m_pObjectType);
    }

    return obj;
}

static void DumpSchemaCommand(const CCommand& args)
{
    std::ofstream output(utils::GamedataDirectory() + "/schema.json");

    std::vector<CSchemaClassInfo*> classes;
    std::vector<CSchemaEnumInfo*> enums;
    int unbound = 0;

    // A type scope also declares types it only knows by name: a field refers to them but no
    // module registered a binding, so m_pClassInfo / m_pEnumInfo is null (Attribute_t in the
    // global scope on 1.42.0.1). Reading m_nNumFields through that null took the server down.
    // The for loops also cover an empty map, where the old do/while read Element(InvalidIndex).
    auto collect = [&](CSchemaSystemTypeScope* pType) {
        if (!pType) return;

        auto& classMap = pType->m_DeclaredClasses.m_Map;
        for (auto index = classMap.FirstInorder(); index != classMap.InvalidIndex(); index = classMap.NextInorder(index))
        {
            auto* pDeclared = classMap.Element(index);
            if (pDeclared && pDeclared->m_pClassInfo) classes.push_back(pDeclared->m_pClassInfo);
            else
                ++unbound;
        }

        auto& enumMap = pType->m_DeclaredEnums.m_Map;
        for (auto index = enumMap.FirstInorder(); index != enumMap.InvalidIndex(); index = enumMap.NextInorder(index))
        {
            auto* pDeclared = enumMap.Element(index);
            if (pDeclared && pDeclared->m_pEnumInfo) enums.push_back(pDeclared->m_pEnumInfo);
            else
                ++unbound;
        }
    };

    collect(globals::schemaSystem->FindTypeScopeForModule(MODULE_PREFIX "server" MODULE_EXT));
    collect(globals::schemaSystem->GlobalTypeScope());

    json j;
    j["classes"] = json::object();
    j["enums"] = json::object();

    for (const auto& pClassInfo : classes)
    {
        short fieldsSize = pClassInfo->m_nNumFields;
        SchemaClassFieldData_t* pFields = pClassInfo->m_pFields;

        j["classes"][pClassInfo->m_pName] = json::object();
        if (pClassInfo->m_pBaseClasses)
        {
            j["classes"][pClassInfo->m_pName]["parent"] = pClassInfo->m_pBaseClasses->m_pClass->m_pName;
        }

        j["classes"][pClassInfo->m_pName]["fields"] = json::array();

        for (int i = 0; i < fieldsSize; ++i)
        {
            SchemaClassFieldData_t& field = pFields[i];

            j["classes"][pClassInfo->m_pName]["fields"].push_back({
                { "name", field.m_pName },
                { "type", WriteTypeJson(json::object(), field.m_pType) },
            });
        }
    }

    for (const auto& pEnumInfo : enums)
    {
        j["enums"][pEnumInfo->m_pName] = json::object();
        j["enums"][pEnumInfo->m_pName]["align"] = pEnumInfo->m_nSizeOf;
        j["enums"][pEnumInfo->m_pName]["items"] = json::array();

        for (int i = 0; i < pEnumInfo->m_nNumEnumerators; ++i)
        {
            auto& field = pEnumInfo->m_pEnumerators[i];

            j["enums"][pEnumInfo->m_pName]["items"].push_back({
                { "name", field.m_pName },
                { "value", field.m_nValue },
            });
        }
    }

    if (unbound > 0)
    {
        Msg("Skipped %d declared type(s) without a binding\n", unbound);
    }

    Msg("Schema dumped to %s\n", (utils::GamedataDirectory() + "/schema.json").c_str());
    output << std::setw(2) << j << std::endl;
}

ConCommandInfo::ConCommandInfo()
{
    callback_pre = globals::callbackManager.CreateCallback("");
    callback_post = globals::callbackManager.CreateCallback("");
}
ConCommandInfo::~ConCommandInfo()
{
    globals::callbackManager.ReleaseCallback(callback_pre);
    globals::callbackManager.ReleaseCallback(callback_post);
}
ConCommandInfo::ConCommandInfo(bool bNoCallbacks) {}

ConCommandManager::ConCommandManager()
    : m_DispatchConCommand(
          &ICvar::DispatchConCommand, this, &ConCommandManager::Hook_DispatchConCommand, &ConCommandManager::Hook_DispatchConCommand_Post)
{
}

ConCommandManager::~ConCommandManager() {}

void ConCommandManager::OnAllInitialized()
{
    // Heap objects owned by this manager instead of static CON_COMMANDs. A static ConCommand is
    // destroyed from exit(), after the engine has shut the cvar system down, and its destructor
    // segfaulted in libtier0 on every `quit` (upstream PR 1482). And ConVar_Unregister deletes
    // the SDK's static registration list, so a static CON_COMMAND never registered again after
    // `meta unload` + `meta load`. These register in their constructor (or with ConVar_Register
    // in Load) and unregister in their destructor, in OnShutdown.
    m_dumpSchemaCommand = new ConCommand("css_dump_schema", DumpSchemaCommand, "dump schema symbols");
    m_dumpLeaksCommand = new ConCommand("css_dump_leaks", DumpLeaksCommand, "dump css leaks");

    m_DispatchConCommand.Add(globals::cvars, "ICvar::DispatchConCommand");
    cstv_stoprecord_fix::Install();

    m_global_cmd.callback_pre = globals::callbackManager.CreateCallback("OnClientCommandGlobalPre");
    m_global_cmd.callback_post = globals::callbackManager.CreateCallback("OnClientCommandGlobalPost");

    if (globals::coreConfig->UnlockConCommands)
    {
        UnlockConCommands();
    }

    if (globals::coreConfig->UnlockConVars)
    {
        UnlockConVars();
    }
}

static uint64 flagsToRemove = (FCVAR_HIDDEN | FCVAR_DEVELOPMENTONLY);

void UnlockConVars()
{
    int unhiddenConVars = 0;

    for (ConVarRefAbstract ref(ConVarRef((uint16)0)); ref.IsValidRef(); ref = ConVarRefAbstract(ConVarRef(ref.GetAccessIndex() + 1)))
    {
        if (!ref.IsFlagSet(flagsToRemove)) continue;

        ref.RemoveFlags(flagsToRemove);
        unhiddenConVars++;
    }
}

void UnlockConCommands()
{
    int unhiddenConCommands = 0;

    ConCommandData* currentConCommand = nullptr;
    ConCommandData* invalidConCommand = globals::cvars->GetConCommandData(ConCommandRef());
    ConCommandRef ref = ConCommandRef((uint16)0);

    ConCommandData* data = g_pCVar->GetConCommandData(ConCommandRef());
    for (ConCommandRef ref = ConCommandRef((uint16)0); ref.GetRawData() != data; ref = ConCommandRef(ref.GetAccessIndex() + 1))
    {
        if (!ref.IsFlagSet(flagsToRemove)) continue;

        ref.RemoveFlags(flagsToRemove);
        unhiddenConCommands++;
    }
}

void ConCommandManager::OnShutdown()
{
    delete m_dumpSchemaCommand;
    delete m_dumpLeaksCommand;
    m_dumpSchemaCommand = nullptr;
    m_dumpLeaksCommand = nullptr;

    cstv_stoprecord_fix::Remove();
    m_DispatchConCommand.Remove(globals::cvars);

    globals::callbackManager.ReleaseCallback(m_global_cmd.callback_pre);
    globals::callbackManager.ReleaseCallback(m_global_cmd.callback_post);
    // Null the pointers so ~ConCommandInfo() does not ReleaseCallback (=
    // delete) the same callbacks a second time. m_global_cmd is a value member
    // of this manager: OnShutdown runs on Unload, then the member's destructor
    // runs at object/static teardown and would double-free -> "double free or
    // corruption (out)" on shutdown. ReleaseCallback(nullptr) is a safe no-op.
    m_global_cmd.callback_pre = nullptr;
    m_global_cmd.callback_post = nullptr;

    // Every command managed code added (core: css, css_plugins, admin commands; plugins' own)
    // and every command listener. Kept, they outlive `meta unload`: the engine commands stay
    // registered, and after `meta load` the new Application's AddCommand finds the name in
    // m_cmd_lookup and adds a second listener to it, so each core command ran twice.
    for (auto& [name, pInfo] : m_cmd_lookup)
    {
        if (!pInfo) continue;
        if (pInfo->owned_command)
        {
            // Unload runs ConVar_Unregister before OnShutdown, so the SDK list is gone and even
            // commands created before ConVar_Register can be freed now.
            delete pInfo->owned_command; // unregisters its callbacks
            pInfo->owned_command = nullptr;
        }
        else if (pInfo->command)
        {
            auto hCommand = globals::cvars->FindConCommand(name.c_str());
            if (hCommand.IsValidRef()) globals::cvars->UnregisterConCommandCallbacks(hCommand);
        }
        delete pInfo; // releases callback_pre / callback_post
    }
    m_cmd_lookup.clear();
    m_cmd_contexts.clear();

    for (auto* pCommand : m_deferredCommandDeletes)
        delete pCommand;
    m_deferredCommandDeletes.clear();
    m_sdkCommandsRegistered = false;
}

void CommandCallback(const CCommandContext& context, const CCommand& command)
{
    // This is handled by the global ICvar::DispatchConCommand hook
}

void ConCommandManager::AddCommandListener(const char* name, CallbackT callback, HookMode mode)
{
    if (name == nullptr)
    {
        if (mode == HookMode::Pre)
        {
            m_global_cmd.callback_pre->AddListener(callback);
        }
        else
        {
            m_global_cmd.callback_post->AddListener(callback);
        }
        return;
    }

    auto strName = std::string(name);
    ConCommandInfo* pInfo = m_cmd_lookup[strName];

    if (!pInfo)
    {
        pInfo = new ConCommandInfo();
        m_cmd_lookup[strName] = pInfo;

        ConCommandRef hExistingCommand = globals::cvars->FindConCommand(name);
        if (hExistingCommand.IsValidRef())
        {
            pInfo->command = globals::cvars->GetConCommandData(hExistingCommand);
        }
    }

    if (mode == HookMode::Pre)
    {
        pInfo->callback_pre->AddListener(callback);
    }
    else
    {
        pInfo->callback_post->AddListener(callback);
    }
}

void ConCommandManager::RemoveCommandListener(const char* name, CallbackT callback, HookMode mode)
{
    if (name == nullptr)
    {
        if (mode == HookMode::Pre)
        {
            m_global_cmd.callback_pre->RemoveListener(callback);
        }
        else
        {
            m_global_cmd.callback_post->RemoveListener(callback);
        }
        return;
    }

    auto strName = std::string(name);
    auto itListener = m_cmd_lookup.find(strName);
    ConCommandInfo* pInfo = itListener == m_cmd_lookup.end() ? nullptr : itListener->second;

    if (!pInfo)
    {
        return;
    }

    if (mode == HookMode::Pre)
    {
        pInfo->callback_pre->RemoveListener(callback);
    }
    else
    {
        pInfo->callback_post->RemoveListener(callback);
    }
}

bool ConCommandManager::AddValveCommand(const char* name, const char* description, bool server_only, int flags)
{
    ConCommandRef hExistingCommand = globals::cvars->FindConCommand(name);
    if (hExistingCommand.IsValidRef()) return false;

    auto conCommand = new ConCommand(strdup(name), CommandCallback, description ? strdup(description) : "", flags);

    ConCommandInfo* pInfo = m_cmd_lookup[std::string(name)];

    if (!pInfo)
    {
        pInfo = new ConCommandInfo();
        m_cmd_lookup[std::string(name)] = pInfo;
    }

    ReleaseOwnedCommand(pInfo); // a re-add after the engine dropped the old one
    pInfo->owned_command = conCommand;
    pInfo->owned_in_sdk_list = !m_sdkCommandsRegistered;
    pInfo->command = conCommand->GetRawData();
    pInfo->server_only = server_only;

    return true;
}

void ConCommandManager::ReleaseOwnedCommand(ConCommandInfo* pInfo)
{
    if (!pInfo->owned_command) return;

    // A command created before ConVar_Register is still referenced by the SDK's static
    // ConCommandRegList; freeing it here made the next ConVar_Unregister (first meta unload) walk a
    // freed object and segfault in libtier0. Its callbacks are already unregistered by the caller
    // or never registered, so only the delete is deferred.
    if (pInfo->owned_in_sdk_list) m_deferredCommandDeletes.push_back(pInfo->owned_command);
    else
        delete pInfo->owned_command;

    pInfo->owned_command = nullptr;
    pInfo->owned_in_sdk_list = false;
}

bool ConCommandManager::RemoveValveCommand(const char* name)
{
    auto hFoundCommand = globals::cvars->FindConCommand(name);

    if (!hFoundCommand.IsValidRef())
    {
        return false;
    }

    // find, not operator[]: operator[] inserts a default null entry for any name not
    // already present, growing the map unbounded with every command name the server sees.
    auto it = m_cmd_lookup.find(name);
    if (it == m_cmd_lookup.end() || !it->second)
    {
        globals::cvars->UnregisterConCommandCallbacks(hFoundCommand);
        return true;
    }

    // The ConCommand was leaked here before (one per command per plugin reload).
    globals::cvars->UnregisterConCommandCallbacks(hFoundCommand);
    ReleaseOwnedCommand(it->second);

    it->second->command = nullptr;

    return true;
}

HookResult ConCommandManager::ExecuteCommandCallbacks(
    const char* name, const CCommandContext& ctx, const CCommand& args, HookMode mode, CommandCallingContext callingContext)
{
    CSSHARP_CORE_TRACE("[ConCommandManager::ExecuteCommandCallbacks][{}]: {}", mode == Pre ? "Pre" : "Post", name);
    // find, not operator[]: this runs for EVERY command the server executes. operator[]
    // inserts a null entry for each unknown command name, growing the map without bound.
    ConCommandInfo* pInfo = nullptr;
    if (auto it = m_cmd_lookup.find(name); it != m_cmd_lookup.end())
    {
        pInfo = it->second;
    }

    HookResult result = HookResult::Continue;

    auto globalCallback = mode == HookMode::Pre ? m_global_cmd.callback_pre : m_global_cmd.callback_post;

    m_cmd_contexts[&args] = callingContext;

    if (globalCallback->GetFunctionCount() > 0)
    {
        globalCallback->ScriptContext().Reset();
        globalCallback->ScriptContext().Push(ctx.GetPlayerSlot().Get());
        globalCallback->ScriptContext().Push(&args);

        for (auto fnMethodToCall : globalCallback->SnapshotFunctions())
        {
            if (!fnMethodToCall) continue;
            fnMethodToCall(&globalCallback->ScriptContextStruct());

            auto hookResult = globalCallback->ScriptContext().GetResult<HookResult>();

            if (hookResult >= HookResult::Stop)
            {
                if (mode == HookMode::Pre)
                {
                    m_cmd_contexts.erase(&args);

                    return HookResult::Stop;
                }

                result = hookResult;
                break;
            }

            if (hookResult >= HookResult::Handled)
            {
                result = hookResult;
            }
        }
    }

    if (!pInfo)
    {
        m_cmd_contexts.erase(&args);
        return result;
    }

    auto pCallback = mode == HookMode::Pre ? pInfo->callback_pre : pInfo->callback_post;

    pCallback->Reset();
    pCallback->ScriptContext().Push(ctx.GetPlayerSlot().Get());
    pCallback->ScriptContext().Push(&args);

    for (auto fnMethodToCall : pCallback->SnapshotFunctions())
    {
        if (!fnMethodToCall) continue;
        fnMethodToCall(&pCallback->ScriptContextStruct());

        auto thisResult = pCallback->ScriptContext().GetResult<HookResult>();

        if (thisResult >= HookResult::Handled)
        {
            m_cmd_contexts.erase(&args);
            return thisResult;
        }
        else if (thisResult > result)
        {
            result = thisResult;
        }
    }

    m_cmd_contexts.erase(&args);

    return result;
}

KHook::Return<void>
ConCommandManager::Hook_DispatchConCommand(ICvar* pCvar, ConCommandRef cmd, const CCommandContext& ctx, const CCommand& args)
{
    const char* name = args.Arg(0);

    CSSHARP_CORE_TRACE("[ConCommandManager::Hook_DispatchConCommand]: {}", name);

    auto result = ExecuteCommandCallbacks(name, ctx, args, HookMode::Pre, CommandCallingContext::Console);
    if (result >= HookResult::Handled)
    {
        return { KHook::Action::Supersede };
    }

    // Cleared again in the post hook, which also runs when another hook superseded the command.
    if (name != nullptr && V_stricmp(name, "tv_stoprecord") == 0) cstv_stoprecord_fix::SetInStopRecord(true);

    return { KHook::Action::Ignore };
}

KHook::Return<void>
ConCommandManager::Hook_DispatchConCommand_Post(ICvar* pCvar, ConCommandRef cmd, const CCommandContext& ctx, const CCommand& args)
{
    const char* name = args.Arg(0);

    if (name != nullptr && V_stricmp(name, "tv_stoprecord") == 0) cstv_stoprecord_fix::SetInStopRecord(false);

    auto result = ExecuteCommandCallbacks(name, ctx, args, HookMode::Post, CommandCallingContext::Console);
    if (result >= HookResult::Handled)
    {
        return { KHook::Action::Supersede };
    }

    return { KHook::Action::Ignore };
}
bool ConCommandManager::IsValidValveCommand(const char* name)
{
    ConCommandRef pCmd = globals::cvars->FindConCommand(name);
    return pCmd.IsValidRef();
}

CommandCallingContext ConCommandManager::GetCommandCallingContext(CCommand* args)
{
    auto it = m_cmd_contexts.find(args);

    return it == m_cmd_contexts.end() ? CommandCallingContext::Console : it->second;
}

} // namespace counterstrikesharp
