#!/bin/bash
# Baut die Web-Version aus Unity in den Ordner web/ (wird so veröffentlicht).
set -e
U="${UNITY:-/Applications/Unity/Hub/Editor/6000.6.12f1/Unity.app/Contents/MacOS/Unity}"
ROOT="$(cd "$(dirname "$0")/.." && pwd)"
V="$(date +%Y%m%d%H%M)"
rm -rf "$ROOT/web"
"$U" -batchmode -nographics -quit -projectPath "$ROOT/unity" -executeMethod NoName.EditorTools.Build.WebGL \
  -out "$ROOT/web" -buildVersion "$V" -logFile "$ROOT/build/unity-build.log"
test -f "$ROOT/web/Build/web.wasm.unityweb"
echo "$V" > "$ROOT/web/version.txt"
touch "$ROOT/web/.nojekyll"
du -sh "$ROOT/web"; echo "Version $V"
