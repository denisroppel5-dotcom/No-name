#!/bin/bash
# Führt die Unity-Tests aus (EditMode). Exit 0 = alles grün.
U="${UNITY:-/Applications/Unity/Hub/Editor/6000.6.12f1/Unity.app/Contents/MacOS/Unity}"
ROOT="$(cd "$(dirname "$0")/.." && pwd)"
mkdir -p "$ROOT/build"
"$U" -batchmode -nographics -projectPath "$ROOT/unity" -runTests -testPlatform EditMode \
  -testResults "$ROOT/build/unity-tests.xml" -logFile "$ROOT/build/unity-test.log"
code=$?
grep -E "error CS" "$ROOT/build/unity-test.log" | sort -u | head -20
python3 - "$ROOT/build/unity-tests.xml" <<'PY'
import sys, xml.etree.ElementTree as ET
try:
    t = ET.parse(sys.argv[1])
except Exception as e:
    print("Keine Testergebnisse:", e); sys.exit(0)
r = t.getroot()
print("Tests:", r.get("total"), "bestanden:", r.get("passed"), "fehlgeschlagen:", r.get("failed"))
for tc in t.iter("test-case"):
    if tc.get("result") != "Passed":
        m = tc.find(".//message")
        print("FAIL", tc.get("fullname"), "-", (m.text or "").strip()[:300] if m is not None else "")
PY
exit $code
