#!/usr/bin/env bash
# Decompile the shipped Ptc.Core.dll into this directory and apply the fixups.
#
#   ./tools/regen.sh "/path/to/Mathcad Prime 12.0.0.1"
#
# The decompiled tree is regenerated in place. tools/, docs/, README.md and the
# git metadata are left alone; commit the result if it differs.
set -euo pipefail

MATHCAD_DIR="${1:?usage: tools/regen.sh <mathcad-install-dir>}"
DLL="$MATHCAD_DIR/Ptc.Core.dll"
[ -f "$DLL" ] || { echo "no Ptc.Core.dll in $MATHCAD_DIR" >&2; exit 1; }

ROOT="$(cd "$(dirname "$0")/.." && pwd)"
ILSPY="${ILSPY:-$HOME/.dotnet/tools/ilspycmd}"
[ -x "$ILSPY" ] || { echo "ilspycmd not found; dotnet tool install -g ilspycmd" >&2; exit 1; }

# Reference assemblies, so ILSpy resolves PresentationCore/PresentationFramework
# types instead of emitting `Nullable` with no type argument.
NETCORE_REF="${NETCORE_REF:-$(ls -d /usr/share/dotnet/packs/Microsoft.NETCore.App.Ref/8.0.*/ref/net8.0 2>/dev/null | tail -1 || true)}"
DESKTOP_REF="${DESKTOP_REF:-$(ls -d "$HOME"/.nuget/packages/microsoft.windowsdesktop.app.ref/8.0.*/ref/net8.0 2>/dev/null | tail -1 || true)}"

[ -n "$NETCORE_REF" ] || { echo "set NETCORE_REF to Microsoft.NETCore.App.Ref/8.0.x/ref/net8.0" >&2; exit 1; }
[ -n "$DESKTOP_REF" ] || { echo "set DESKTOP_REF to Microsoft.WindowsDesktop.App.Ref/8.0.x/ref/net8.0" >&2; exit 1; }

STAGE="$(mktemp -d)"
trap 'rm -rf "$STAGE"' EXIT

echo "decompiling $DLL"
"$ILSPY" -p -o "$STAGE" \
    -r "$NETCORE_REF" -r "$DESKTOP_REF" -r "$MATHCAD_DIR" "$DLL"

python3 "$ROOT/tools/postprocess.py" "$STAGE"

echo "replacing generated tree in $ROOT"
find "$ROOT" -mindepth 1 -maxdepth 1 \
    ! -name tools ! -name docs ! -name .git \
    ! -name README.md ! -name .gitignore ! -name Ptc.Core.pubkey.snk \
    -exec rm -rf {} +
cp -a "$STAGE"/. "$ROOT"/

echo "done; dotnet build -c Release Ptc.Core.csproj"
