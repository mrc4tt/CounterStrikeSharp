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

#include <optional>
#include <string_view>

// The Metamod build this plugin needs at runtime, beyond "plugin API 18".
//
// DynamicHook dispatch calls KHook::WasOriginalFunctionSkipped(), a virtual on Metamod's
// IKHook that only exists from build 1463 on. An older KHook-era Metamod passes the API 18
// gate, loads us, and then the first managed hook with a post callback calls a slot past the
// end of that vtable: a crash in play with nothing pointing at Metamod. So Load() refuses it.
//
// The build number is the "+<n>" suffix of the metamod_version convar ("2.0.0-dev+1467"), a
// commit count. A fork's count is never lower than the count of the upstream commit it is
// based on, so "below the minimum" is always a too-old build; a build without the suffix
// (tagged release, manual build) is unknown and is let through.
namespace counterstrikesharp::metamod_build {

inline constexpr int kMinimumBuild = 1463;

// "2.0.0-dev+1467" -> 1467, "2.0.0-dev+1467V" (VSP load) -> 1467. No "+<digits>" -> nullopt.
inline std::optional<int> Parse(std::string_view version)
{
    const auto plus = version.rfind('+');
    if (plus == std::string_view::npos) return std::nullopt;

    int build = 0;
    std::size_t digits = 0;
    for (std::size_t i = plus + 1; i < version.size() && version[i] >= '0' && version[i] <= '9'; ++i, ++digits)
    {
        if (digits >= 8) return std::nullopt;
        build = build * 10 + (version[i] - '0');
    }
    if (digits == 0) return std::nullopt;
    return build;
}

// True only for a build number that was read and is below the minimum.
inline bool IsTooOld(std::string_view version)
{
    const auto build = Parse(version);
    return build && *build < kMinimumBuild;
}

} // namespace counterstrikesharp::metamod_build
