#!/usr/bin/env bash
# Checks that a plugin compiled against upstream's CounterStrikeSharp.API package runs on this fork:
# everything public in that package must exist here with the same signature.
#
# The ApiCompat check in the build is a different one: it compares with this fork's last release.
#
# Usage: eng/check-upstream-api.sh [version]      (default: upstream's latest stable release on NuGet)
# Exit:  0 nothing missing, 1 something is missing, 2 the check could not run
set -euo pipefail

ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
API="${ROOT}/managed/CounterStrikeSharp.API"
FEED="https://api.nuget.org/v3-flatcontainer/counterstrikesharp.api"
WORK="$(mktemp -d)"
trap 'rm -rf "$WORK"' EXIT

VERSION="${1:-$(curl -fsSL "${FEED}/index.json" | grep -oE '"[0-9]+\.[0-9]+\.[0-9]+"' | tr -d '"' | sort -V | tail -n 1)}"
[[ -n "$VERSION" ]] || { echo "error: no upstream version found" >&2; exit 2; }

curl -fsSL -o "${WORK}/up.zip" "${FEED}/${VERSION}/counterstrikesharp.api.${VERSION}.nupkg" || exit 2
unzip -q "${WORK}/up.zip" 'lib/*' -d "$WORK" || exit 2
UPSTREAM="$(find "${WORK}/lib" -name CounterStrikeSharp.API.dll | head -n 1)"

dotnet publish -c Release -v q -o "${WORK}/fork" "${API}/CounterStrikeSharp.API.csproj" >"${WORK}/build.log" 2>&1 || { tail -n 20 "${WORK}/build.log"; exit 2; }
dotnet tool install --tool-path "${WORK}/tools" Microsoft.DotNet.ApiCompat.Tool --version 10.0.103 >/dev/null || exit 2

# Without the assemblies both sides refer to, the tool silently skips differences in types it cannot resolve.
REFS="$(dotnet --list-runtimes | sed -nE 's|^Microsoft.NETCore.App (10[^ ]*) \[(.*)\]$|\2/\1|p' | tail -n 1),${WORK}/fork"

# CP0003 is the assembly version, which a local build does not set.
"${WORK}/tools/apicompat" --left "$UPSTREAM" --right "${WORK}/fork/CounterStrikeSharp.API.dll" \
    --left-assembly-references "$REFS" --right-assembly-references "$REFS" \
    --noWarn CP0003 >"${WORK}/result.txt" 2>&1 || true
# long here, ulong upstream: the same 8 bytes to a compiled plugin, and no flag uses the top bit.
sed -i "/^CP0010: .*'ConVarFlags' changed from 'ulong' to 'long'/d" "${WORK}/result.txt"

if grep -qE 'ran successfully|^API compatibility errors' "${WORK}/result.txt" && ! grep -q '^CP[0-9]' "${WORK}/result.txt"; then
    echo "Nothing missing: plugins compiled against upstream ${VERSION} find everything here."
    exit 0
fi

grep -q 'CP[0-9]' "${WORK}/result.txt" || { cat "${WORK}/result.txt"; exit 2; }
echo "Missing or different compared with upstream ${VERSION}:"
grep 'CP[0-9]' "${WORK}/result.txt" | sed "s| exists on .*||; s|${WORK}/||g; s|${ROOT}/||g"
exit 1
