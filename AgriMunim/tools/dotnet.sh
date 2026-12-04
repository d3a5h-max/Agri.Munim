#!/bin/sh
# Runs the .NET SDK used by this project with the profile paths this machine allows to be written.
# Set DOTNET_EXE to override the SDK, AGRIMUNIM_FEED to override the offline package feed.
set -eu

winpath() {
    printf '%s' "$1" | tr '\\' '/'
}

find_sdk() {
    if [ -n "${DOTNET_EXE:-}" ]; then printf '%s\n' "$DOTNET_EXE"; return 0; fi
    if command -v dotnet >/dev/null 2>&1; then command -v dotnet; return 0; fi
    roots="${MINI_ROOT:-} ${MINI_MLAI_HOME:-}/sessions ${HOME:-} ${USERPROFILE:-}"
    for root in $roots; do
        for candidate in "$(winpath "$root")"/sdk/dotnet/dotnet.exe "$(winpath "$root")"/../sdk/dotnet/dotnet.exe; do
            if [ -x "$candidate" ]; then printf '%s\n' "$candidate"; return 0; fi
        done
    done
    for candidate in "$(winpath "${MINI_ROOT:-/nonexistent}")"/sdk/dotnet/dotnet.exe; do
        if [ -x "$candidate" ]; then printf '%s\n' "$candidate"; return 0; fi
    done
    return 1
}

DOTNET_EXE=$(find_sdk) || { echo "dotnet not found; set DOTNET_EXE" >&2; exit 1; }
session=$(cd "$(dirname "$DOTNET_EXE")/../.." && pwd)

export HOME="$session/home"
export USERPROFILE="$session/home"
export APPDATA="$session/home/AppData/Roaming"
export LOCALAPPDATA="$session/home/AppData/Local"
export NUGET_PACKAGES="$session/home/.nuget/packages"
export AGRIMUNIM_FEED="${AGRIMUNIM_FEED:-$session/feed}"
export DOTNET_CLI_TELEMETRY_OPTOUT=1
export DOTNET_NOLOGO=1
export DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1
export MSBUILDDISABLENODEREUSE=1

case "${1:-}" in
    build|test|restore|pack|publish|run|msbuild)
        exec "$DOTNET_EXE" "$@" -m:1 -nodeReuse:false -p:UseSharedCompilation=false
        ;;
    *)
        exec "$DOTNET_EXE" "$@"
        ;;
esac
