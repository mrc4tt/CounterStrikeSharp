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

namespace counterstrikesharp::cstv_stoprecord_fix {

// Always on, no setting. With tv_delay above 0, tv_stoprecord makes the engine expand
// every frame still held in the CSTV delay buffer and keep all of them until they age out of the
// delay window: about 2 GB in ten seconds at tv_delay 105 with 20 players, in 1 GiB allocator arenas
// that are only partly returned. The engine's flush routine has a "final" mode, used at CSTV shutdown,
// that releases each frame once it is written; this makes tv_stoprecord use it. The price: CSTV
// viewers watching with a delay may lose the picture for up to tv_delay seconds after a stop.
//
// The hook is on engine code, not on the running CSTV server, so it does not matter whether CSTV is
// enabled by +tv_enable 1, a cfg or later from the console, and without CSTV it is never reached.
//
// Install() hooks the flush routine (gamedata key CHLTVServerAsync_FlushPendingFrames, library engine).
// Without the key, or when it does not resolve, the fix stays off and one line is logged.
void Install();
void Remove();

// Set by ConCommandManager around the dispatch of tv_stoprecord: only that caller is changed.
void SetInStopRecord(bool inStopRecord);

} // namespace counterstrikesharp::cstv_stoprecord_fix
