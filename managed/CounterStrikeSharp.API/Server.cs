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

using System.Collections.Concurrent;
using System.Threading.Tasks;
using CounterStrikeSharp.API.Modules.Memory;
using CounterStrikeSharp.API.Modules.Utils;
using Microsoft.Extensions.Logging;

namespace CounterStrikeSharp.API
{
    public class Server
    {
        internal static void Initialize()
        {
            NativeAPI.AddListener("OnTick", (Delegate)(() => OnTick()));
            NativeAPI.AddListener("OnServerPreWorldUpdate", (Delegate)((bool simulating) => OnWorldUpdate()));
        }

        private static readonly ConcurrentQueue<Action> _onTickTaskQueue = new();
        private static readonly ConcurrentQueue<Action> _onWorldUpdateTaskQueue = new();

        // `meta unload`: the queued tasks belong to plugins that are being unloaded, and the
        // listeners that drain the queues are gone. Running them after a later `meta load`
        // would call into unloaded plugin code.
        internal static void ClearPendingTasks()
        {
            _onTickTaskQueue.Clear();
            _onWorldUpdateTaskQueue.Clear();
            GameThreadReleaseQueue.RearmAfterClear();
        }

        /// <summary>NextFrame and NextWorldUpdate tasks not run yet. For css_memstats.</summary>
        internal static (int NextFrame, int NextWorldUpdate) PendingTaskCounts =>
            (_onTickTaskQueue.Count, _onWorldUpdateTaskQueue.Count);

        internal static void OnTick()
        {
            ExecuteTickTasks(_onTickTaskQueue);
        }

        internal static void OnWorldUpdate()
        {
            ExecuteTickTasks(_onWorldUpdateTaskQueue);
        }

        private static void ExecuteTickTasks(ConcurrentQueue<Action> taskQueue)
        {
            int count = Math.Min(taskQueue.Count, CoreConfig.MaximumFrameTasksExecutedPerTick);
            for (int i = 0; i < count; i++)
            {
                if (!taskQueue.TryDequeue(out var task))
                    break;

                try
                {
                    task();
                }
                catch (Exception e)
                {
                    // TerminateSelf from a background thread queues TerminateWithReason here, and that
                    // throws this on purpose. FunctionReference skips it the same way.
                    if ((e.InnerException ?? e) is Core.Plugin.PluginTerminationException)
                        continue;

                    // Same throttle as FunctionReference: a NextFrame task that throws every
                    // tick would otherwise print a full stack 64 times a second.
                    var owner = FunctionReference.OwnerOf(task);
                    var decision = Core.Diagnostics.PluginDiagnostics.RecordError(owner,
                        owner + "|" + task.Method.Name + "|" + e.GetBaseException().GetType().Name);
                    // Null only off-server (unit tests); Instance is set before any tick runs.
                    var logger = Application.Instance?.Logger;
                    if (decision.LogFull)
                        logger?.LogError(e, "Error invoking callback");
                    else if (decision.LogSuppressionNotice)
                        logger?.LogError(
                            "Plugin '{Owner}' tick task '{Task}' still throwing {Error} ({Count}x total). Stack suppressed.",
                            owner, task.Method.Name, e.GetBaseException().GetType().Name, decision.TimesSeen);
                }
            }
        }


        /// <summary>
        /// Duration of a single game tick in seconds, based on a 64 tick server (hard coded in CS2).
        /// </summary>
        public static float TickInterval => 0.015625f;

        /// <summary>
        /// Executes a command on the server, as if it was entered from the console.
        /// </summary>
        /// <param name="command"></param>
        public static void ExecuteCommand(string command) => NativeAPI.IssueServerCommand(command);

        public static string MapName => NativeAPI.GetMapName();

        /// <summary>
        /// Returns the total time the server has been running in seconds.
        /// </summary>
        /// <remarks>Does not increment when server is hibernating</remarks>
        public static double TickedTime => NativeAPI.GetTickedTime();

        /// <summary>
        /// Returns the current map time in seconds, as an interval of the server's tick interval.
        /// e.g. 70.046875 would represent 70 seconds of map time and the 4483rd tick of the server (70.046875 / 0.015625).
        /// </summary>
        /// <remarks>Increments even when server is hibernating</remarks>
        public static float CurrentTime => FastNatives.CurrentTime();

        /// <summary>
        /// Returns the current map tick count.
        /// CS2 is a 64 tick server, so the value will increment by 64 every second.
        /// </summary>
        public static int TickCount => FastNatives.TickCount();

        /// <summary>
        /// Returns the total time the server has been running in seconds.
        /// </summary>
        /// <remarks>Increments even when server is hibernating</remarks>
        public static double EngineTime => NativeAPI.GetEngineTime();

        /// <summary>
        /// Returns the time spent on last server or client frame
        /// </summary>
        public static float FrameTime => NativeAPI.GetGameFrameTime();

        public static void PrecacheModel(string name) => NativeAPI.PrecacheModel(name);

        /// <summary>
        /// <inheritdoc cref="RunOnTick"/>
        /// Returns Task that completes once the synchronous task has been completed.
        /// </summary>
        public static Task RunOnTickAsync(int tick, Action task)
        {
            var functionReference = FunctionReference.Create(task, FunctionLifetime.SingleUse);
            NativeAPI.QueueTaskForFrame(tick, functionReference);
            return functionReference.CompletionTask;
        }

        /// <summary>
        /// Queue a task to be executed on the specified tick.
        /// See <see cref="TickCount"/> to retrieve the current tick.
        /// <remarks>Does not execute if the server is hibernating.</remarks>
        /// </summary>
        public static void RunOnTick(int tick, Action task)
        {
            RunOnTickAsync(tick, task);
        }

        /// <summary>
        /// <inheritdoc cref="NextFrame"/>
        /// Returns Task that completes once the synchronous task has been completed.
        /// </summary>
        public static Task NextFrameAsync(Action task)
        {
            var tcs = new TaskCompletionSource();

            _onTickTaskQueue.Enqueue(() =>
            {
                try
                {
                    task();
                    tcs.SetResult();
                }
                catch (Exception ex)
                {
                    tcs.SetException(ex);
                }
            });

            return tcs.Task;
        }

        /// <summary>
        /// <inheritdoc cref="NextFrame"/>
        /// <returns>A <see cref="Task{TResult}"/> that will be completed when the function has finished executing.</returns>
        /// </summary>
        public static Task<TResult> NextFrameAsync<TResult>(Func<TResult> task)
        {
            var tcs = new TaskCompletionSource<TResult>();

            _onTickTaskQueue.Enqueue(() =>
            {
                try
                {
                    TResult result = task();
                    tcs.SetResult(result);
                }
                catch (Exception ex)
                {
                    tcs.SetException(ex);
                }
            });

            return tcs.Task;
        }

        /// <summary>
        /// Queue a task to be executed on the next game frame.
        /// <remarks>Does not execute if the server is hibernating.</remarks>
        /// </summary>
        public static void NextFrame(Action task)
        {
            // Queued as is, not through NextFrameAsync: that stores an exception in a Task nobody
            // holds, so it was only reported when the GC finalized the Task (late or never), with the
            // owner guessed from the stack. Here ExecuteTickTasks logs it on the tick it happens.
            _onTickTaskQueue.Enqueue(task);
        }

        /// <summary>
        /// <inheritdoc cref="NextWorldUpdate"/>
        /// Returns Task that completes once the synchronous task has been completed.
        /// </summary>
        public static Task NextWorldUpdateAsync(Action task)
        {
            var tcs = new TaskCompletionSource();

            _onWorldUpdateTaskQueue.Enqueue(() =>
            {
                try
                {
                    task();
                    tcs.SetResult();
                }
                catch (Exception ex)
                {
                    tcs.SetException(ex);
                }
            });

            return tcs.Task;
        }

        /// <summary>
        /// <inheritdoc cref="NextWorldUpdate"/>
        /// <returns>A <see cref="Task{TResult}"/> that will be completed when the function has finished executing.</returns>
        /// </summary>
        public static Task<TResult> NextWorldUpdateAsync<TResult>(Func<TResult> task)
        {
            var tcs = new TaskCompletionSource<TResult>();

            _onWorldUpdateTaskQueue.Enqueue(() =>
            {
                try
                {
                    TResult result = task();
                    tcs.SetResult(result);
                }
                catch (Exception ex)
                {
                    tcs.SetException(ex);
                }
            });

            return tcs.Task;
        }

        /// <summary>
        /// Queue a task to be executed on the next pre world update.
        /// <remarks>Executes if the server is hibernating.</remarks>
        /// </summary>
        /// <param name="task"></param>
        public static void NextWorldUpdate(Action task)
        {
            // See NextFrame: queued as is so ExecuteTickTasks logs what it throws.
            _onWorldUpdateTaskQueue.Enqueue(task);
        }

        public static void PrintToChatAll(string message)
        {
            VirtualFunctions.ClientPrintAllFunc.Invoke(HudDestination.Chat, message, 0, 0, 0, 0, 0);
        }

        public static string GameDirectory => NativeAPI.GetGameDirectory();

        // Remembered per tick, not for the life of the process: the first answer is not always the
        // final one. A listen server read before the real game is created reports 1, and with that
        // cached GetPlayers only ever looked at slot 0 and bots were invisible. A new server restarts
        // its tick count, so a stale value lasts one tick at most. When globals are not there yet the
        // native throws and nothing is remembered.
        private static int s_maxPlayersTick = int.MinValue;
        private static int s_maxPlayers;

        public static int MaxPlayers
        {
            get
            {
                var tick = TickCount;
                if (tick == System.Threading.Volatile.Read(ref s_maxPlayersTick))
                    return s_maxPlayers;

                var maxPlayers = NativeAPI.GetMaxClients();
                s_maxPlayers = maxPlayers;
                System.Threading.Volatile.Write(ref s_maxPlayersTick, tick);
                return maxPlayers;
            }
        }

        public static bool IsMapValid(string mapName) => NativeAPI.IsMapValid(mapName);

        /// <summary>
        /// Map names listed in <c>maplist.txt</c> that the engine can load, or an empty array when there is no maplist.
        /// </summary>
        public static string[] GetMapList()
        {
            // CS2 keeps maplist.txt (and the maps, as .vpk) under game/csgo; GameDirectory is game/.
            // The old lookup only tried game/maplist.txt and then filtered on game/maps/<map>.bsp,
            // which never exists in CS2, so it threw or returned nothing.
            var mapListPath = new[] { Path.Join(GameDirectory, "csgo", "maplist.txt"), Path.Join(GameDirectory, "maplist.txt") }
                .FirstOrDefault(File.Exists);
            if (mapListPath == null) return [];

            return File.ReadAllLines(mapListPath)
                .Select(line => line.Trim())
                .Where(map => map.Length > 0 && !map.StartsWith("//") && IsMapValid(map))
                .ToArray();
        }

        public static void PrintToConsole(string s) => NativeAPI.PrintToServerConsole($"{s}\n\0");
    }
}
