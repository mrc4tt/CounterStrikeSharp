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

#pragma once

#include <vector>

#include "core/global_listener.h"
#include "core/globals.h"
#include "scripting/script_engine.h"

namespace counterstrikesharp {

class ScriptCallback
{
  public:
    ScriptCallback(const char* szName);
    ~ScriptCallback();
    void AddListener(CallbackT fnPluginFunction);
    bool RemoveListener(CallbackT fnPluginFunction);
    bool IsContextSafe();
    std::string GetName() { return m_name; }
    unsigned int GetFunctionCount() const { return m_functions.size(); }
    std::vector<CallbackT> GetFunctions() { return m_functions; }

    // The listeners as they are right now, for a dispatch loop that reads each one's result:
    // a listener may remove itself or others (or unload a plugin) while the loop runs, so the
    // loop must not walk m_functions itself. Same semantics as GetFunctions(), which copied the
    // vector on every event, usermessage, command and hooked call; up to kInline listeners this
    // stays on the stack.
    class FunctionSnapshot
    {
      public:
        static constexpr size_t kInline = 16;

        explicit FunctionSnapshot(const std::vector<CallbackT>& functions) : m_count(functions.size())
        {
            if (m_count <= kInline)
            {
                for (size_t i = 0; i < m_count; ++i)
                    m_inline[i] = functions[i];
                m_begin = m_inline;
            }
            else
            {
                m_heap = functions;
                m_begin = m_heap.data();
            }
        }
        // m_begin points into this object.
        FunctionSnapshot(const FunctionSnapshot&) = delete;
        FunctionSnapshot& operator=(const FunctionSnapshot&) = delete;

        const CallbackT* begin() const { return m_begin; }
        const CallbackT* end() const { return m_begin + m_count; }

      private:
        CallbackT m_inline[kInline];
        std::vector<CallbackT> m_heap;
        const CallbackT* m_begin;
        size_t m_count;
    };
    FunctionSnapshot SnapshotFunctions() const { return FunctionSnapshot(m_functions); }

    void Execute(bool bResetContext = true);
    void Reset();
    ScriptContextRaw& ScriptContext() { return m_script_context_raw; }
    fxNativeContext& ScriptContextStruct() { return m_root_context; }

  private:
    std::vector<CallbackT> m_functions;
    std::string m_name;
    ScriptContextRaw m_script_context_raw;
    fxNativeContext m_root_context;
};

class CallbackManager : public GlobalClass
{
  public:
    CallbackManager();

    ScriptCallback* CreateCallback(const char* szName);
    ScriptCallback* FindCallback(const char* szName);
    void ReleaseCallback(ScriptCallback* pCallback);
    bool TryAddFunction(const char* szName, CallbackT fnCallable);
    bool TryRemoveFunction(const char* szName, CallbackT fnCallable);
    void PrintCallbackDebug();
    // For css_memstats: live ScriptCallback objects, and the managed listeners attached to them.
    size_t GetCallbackCount() const { return m_managed.size(); }
    size_t GetListenerCount() const;

  private:
    std::vector<ScriptCallback*> m_managed;
};

class CallbackPair
{
  public:
    CallbackPair();
    CallbackPair(bool bNoCallbacks);
    ~CallbackPair();
    bool HasCallbacks() const { return pre->GetFunctionCount() > 0 || post->GetFunctionCount() > 0; }

    ScriptCallback* pre;
    ScriptCallback* post;
};

} // namespace counterstrikesharp
