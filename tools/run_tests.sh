#!/usr/bin/env bash
# Führt alle GUT-Tests ohne Fenster aus. Exit-Code 0 = alles grün.
set -uo pipefail
cd "$(dirname "$0")/.."
GODOT="${GODOT:-godot}"
LOG="$(mktemp)"
"$GODOT" --headless --import --quit >/dev/null 2>&1 || true
"$GODOT" --headless -s addons/gut/gut_cmdln.gd -gdir=res://tests -ginclude_subdirs -gexit "$@" 2>&1 | tee "$LOG"
status=${PIPESTATUS[0]}
# GUT meldet Skript-Fehler nicht als Fehlschlag – hier selbst prüfen.
if grep -qE "SCRIPT ERROR|Nothing was run|Failed to load script" "$LOG"; then
	echo "FEHLER: Skriptfehler oder keine Tests ausgeführt."
	status=1
fi
rm -f "$LOG"
exit $status
