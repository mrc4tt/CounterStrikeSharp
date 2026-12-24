#!/usr/bin/env bash
# Re-baseline the ApiCompat contract assembly on a fork release.
#
# managed/CounterStrikeSharp.API validates its public surface against
# ApiCompat/<tag>.dll. A baseline that lags behind the latest release does not
# protect members added since: they can be removed again without failing the
# build, and every plugin compiled against that release breaks at load.
#
# Usage: eng/rebaseline-apicompat.sh [tag]        (default: latest v* release tag)
#        eng/rebaseline-apicompat.sh --check      (exit 1 when the baseline lags)
#
# Downloads the release's linux zip, takes addons/counterstrikesharp/api/
# CounterStrikeSharp.API.dll, replaces the old baseline, repoints
# ApiCompatContractAssembly and deletes CompatibilitySuppressions.xml (its
# entries describe differences against the old baseline). Commit the result.
set -euo pipefail

REPO="mrc4tt/CounterStrikeSharp"
ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
API_DIR="${ROOT}/managed/CounterStrikeSharp.API"
CSPROJ="${API_DIR}/CounterStrikeSharp.API.csproj"

latest_tag() {
    git -C "$ROOT" tag --list 'v*' | grep -E '^v[0-9]+\.[0-9]+\.[0-9]+$' | sort -V | tail -n 1
}

current_baseline() {
    grep -oP '<ApiCompatContractAssembly>\.\\ApiCompat\\\K[^<]+(?=\.dll</ApiCompatContractAssembly>)' "$CSPROJ"
}

CURRENT="$(current_baseline)"
if [[ -z "$CURRENT" ]]; then
    echo "error: no ApiCompatContractAssembly in ${CSPROJ}" >&2
    exit 2
fi

if [[ "${1:-}" == "--check" ]]; then
    LATEST="$(latest_tag)"
    if [[ "$CURRENT" != "$LATEST" ]]; then
        echo "ApiCompat baseline is ${CURRENT}, latest release is ${LATEST}: run eng/rebaseline-apicompat.sh"
        exit 1
    fi
    echo "ApiCompat baseline is ${CURRENT} (latest release)"
    exit 0
fi

TAG="${1:-$(latest_tag)}"
if [[ ! "$TAG" =~ ^v[0-9]+\.[0-9]+\.[0-9]+$ ]]; then
    echo "error: '${TAG}' is not a release tag (vX.Y.Z)" >&2
    exit 2
fi
if [[ "$TAG" == "$CURRENT" ]]; then
    echo "ApiCompat baseline is already ${TAG}"
    exit 0
fi

WORK="$(mktemp -d)"
trap 'rm -rf "$WORK"' EXIT

ZIP="counterstrikesharp-linux-${TAG#v}.zip"
echo "Downloading ${ZIP} from release ${TAG}..."
gh release download "$TAG" -R "$REPO" -p "$ZIP" -D "$WORK"
unzip -q -j "${WORK}/${ZIP}" 'addons/counterstrikesharp/api/CounterStrikeSharp.API.dll' -d "$WORK"

cp "${WORK}/CounterStrikeSharp.API.dll" "${API_DIR}/ApiCompat/${TAG}.dll"
rm -f "${API_DIR}/ApiCompat/${CURRENT}.dll"
sed -i "s|<ApiCompatContractAssembly>.\\\\ApiCompat\\\\${CURRENT}.dll</ApiCompatContractAssembly>|<ApiCompatContractAssembly>.\\\\ApiCompat\\\\${TAG}.dll</ApiCompatContractAssembly>|" "$CSPROJ"
rm -f "${API_DIR}/CompatibilitySuppressions.xml"

if [[ "$(current_baseline)" != "$TAG" ]]; then
    echo "error: failed to repoint ApiCompatContractAssembly in ${CSPROJ}" >&2
    exit 1
fi

echo "ApiCompat baseline: ${CURRENT} -> ${TAG}"
echo "Next: dotnet build ${CSPROJ#"${ROOT}"/} (must pass), then commit the csproj, the removed"
echo "      CompatibilitySuppressions.xml and the baseline (*.dll is gitignored):"
echo "      git add -f ${API_DIR#"${ROOT}"/}/ApiCompat/${TAG}.dll"
