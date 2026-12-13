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

#pragma once

#include <map>
#include <string>
#include <vector>

#include "core/global_listener.h"
#include "core/globals.h"
#include "playerslot.h"
#include "scripting/script_engine.h"
#include "core/khook_verified.h"

struct CaseInsensitiveComparator
{
    bool operator()(const std::string& lhs, const std::string& rhs) const
    {
        return std::lexicographical_compare(lhs.begin(), lhs.end(), rhs.begin(), rhs.end(), [](char a, char b) {
            return std::tolower(a) < std::tolower(b);
        });
    }
};

namespace counterstrikesharp {

void UnlockConVars();
void UnlockConCommands();

class ScriptCallback;

enum CommandCallingContext
{
    Console = 0,
    Chat = 1,
};

class ConCommandInfo
{
    friend class ConCommandManager;

  public:
    ConCommandInfo();
    ConCommandInfo(bool bNoCallbacks);
    ~ConCommandInfo();

  public:
    void HookChange(CallbackT callback, bool post);
    void UnhookChange(CallbackT callback, bool post);
    ScriptCallback* GetCallback() { return callback_pre; }

  private:
    ConCommandData* command;
    // The ConCommand AddValveCommand created, if any. Deleting it unregisters the callbacks
    // (ConCommand::~ConCommand -> UnRegisterConCommand). Its name/description strdups are not
    // freed: the engine keeps those pointers in its ConCommandData ("name should be static data").
    ConCommand* owned_command = nullptr;
    // Created before ConVar_Register: the SDK parked a pointer to it in its static
    // ConCommandRegList, which ConVar_Unregister walks. Such a command may only be freed after that.
    bool owned_in_sdk_list = false;
    // Null until set: the ConCommandInfo(bool) constructor creates no callbacks (m_global_cmd gets
    // its pair in OnAllInitialized), and the destructor releases whatever is here.
    ScriptCallback* callback_pre = nullptr;
    ScriptCallback* callback_post = nullptr;
    bool server_only = false;
};

class ConCommandManager : public GlobalClass
{
    friend class ConCommandInfo;

  public:
    ConCommandManager();
    ~ConCommandManager();
    void OnAllInitialized() override;
    void OnShutdown() override;

    void AddCommandListener(const char* name, CallbackT callback, HookMode mode);
    void RemoveCommandListener(const char* name, CallbackT callback, HookMode mode);
    bool IsValidValveCommand(const char* name);
    bool AddValveCommand(const char* name, const char* description, bool server_only, int flags);
    bool RemoveValveCommand(const char* name);
    KHook::Return<void> Hook_DispatchConCommand(ICvar* pCvar, ConCommandRef cmd, const CCommandContext& ctx, const CCommand& args);
    KHook::Return<void> Hook_DispatchConCommand_Post(ICvar* pCvar, ConCommandRef cmd, const CCommandContext& ctx, const CCommand& args);

    hooks::Virtual<ICvar, void, ConCommandRef, const CCommandContext&, const CCommand&> m_DispatchConCommand;
    HookResult ExecuteCommandCallbacks(
        const char* name, const CCommandContext& ctx, const CCommand& args, HookMode mode, CommandCallingContext callingContext);

    CommandCallingContext GetCommandCallingContext(CCommand* args);

  private:
    std::vector<ConCommandInfo*> m_cmd_list;
    std::map<std::string, ConCommandInfo*, CaseInsensitiveComparator> m_cmd_lookup;
    std::map<const CCommand*, CommandCallingContext> m_cmd_contexts;
    ConCommandInfo m_global_cmd = ConCommandInfo(true);
    ConCommand* m_dumpSchemaCommand = nullptr;
    ConCommand* m_dumpLeaksCommand = nullptr;

    // Commands removed while their pointer was still in the SDK's registration list; freed in
    // OnShutdown, after ConVar_Unregister. Bounded by the commands created during Load.
    std::vector<ConCommand*> m_deferredCommandDeletes;
    bool m_sdkCommandsRegistered = false;
    void ReleaseOwnedCommand(ConCommandInfo* pInfo);

  public:
    // ConVar_Register / ConVar_Unregister ran (mm_plugin): commands created from now on are
    // registered directly instead of through the SDK's static list.
    void SetSdkCommandsRegistered(bool registered) { m_sdkCommandsRegistered = registered; }
};

void DumpLeaksCommand(const CCommand& args);

} // namespace counterstrikesharp
