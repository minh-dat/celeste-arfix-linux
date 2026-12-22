#!/bin/bash
# usage: build.sh <unmodified native Celeste folder> <0Harmony.dll 2.2.2, net45> <output folder>
# Needs Mono 6.12 (csc, mono, Mono.Cecil), e.g. the docker.io/library/mono:6.12 image.
# Writes Celeste.exe (patched), Celeste_ARFix.dll, 0Harmony.dll and the ini. The game folder is only read.
set -e
[ $# = 3 ] || { sed -n 2,4p "$0"; exit 1; }
G=$(realpath "$1"); H=$(realpath "$2"); mkdir -p "$3"; O=$(realpath "$3"); D=$(cd "$(dirname "$0")" && pwd)
[ "$G" != "$O" ] || { echo "output folder must not be the game folder"; exit 1; }
T=$(mktemp -d); trap 'rm -rf "$T"' EXIT
cp "$(find /usr/lib/mono -name Mono.Cecil.dll | head -1)" "$T/"
cp "$H" "$O/0Harmony.dll"; cp "$D/Celeste_ARFix.ini" "$O/"
csc -nologo -noconfig -nostdlib -langversion:latest -optimize -t:library -out:"$O/Celeste_ARFix.dll" \
  -r:"$G/mscorlib.dll" -r:"$G/System.dll" -r:"$G/System.Core.dll" -r:"$G/FNA.dll" -r:"$G/Celeste.exe" -r:"$O/0Harmony.dll" \
  "$D/src/Celeste_ARFix.cs" "$D/src/Boot.cs"
csc -nologo -out:"$T/Patcher.exe" -r:"$T/Mono.Cecil.dll" "$D/src/Patcher.cs"
mono "$T/Patcher.exe" "$G/Celeste.exe" "$O/Celeste_ARFix.dll" "$O/Celeste.exe" "$G"
