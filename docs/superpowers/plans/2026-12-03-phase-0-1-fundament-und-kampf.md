# Phase 0 + 1: Fundament & Kampf-Kern – Umsetzungsplan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Ziel:** Ein Godot-Projekt auf GitHub. Jede neue Version ist automatisch in Safari auf Denis' iPhone spielbar. Darin läuft ein Endlos-Modus: Held mit Schwert, 3 Gegnertypen, Boss alle 5 Wellen, gespeicherter Rekord. Grafik vorerst nur Platzhalter.

**Architektur:** Reine Spiellogik (Formeln, Wellen, Speichern) liegt in `scripts/systems` und `scripts/autoload` und kennt keine Grafik. Sie wird mit GUT getestet. Szenen (`scenes/`) nutzen diese Logik nur. Alle Zahlen stehen in `data/balance.json`.

**Tech Stack:** Godot 4 (neueste stabile 4.x, die Version steht in `.godot-version`), GDScript, GUT 9.x, GitHub Actions, GitHub Pages. Gespielt wird nur im Web: Safari auf dem iPhone, als Symbol auf dem Home-Bildschirm.

**Spec:** [docs/GDD.md](../../GDD.md), Abschnitte 2, 8, 10, 11 (Kampf), 13–16

## Global Constraints

- Hochformat, Basis-Auflösung 720×1280, Stretch-Modus `canvas_items`, Aspect `expand`, Ausrichtung nur Hochformat
- Alles, was man oft antippt, liegt im unteren 40 % des Bildschirms; oben nur Anzeigen
- Keine Monetarisierung, kein Server, Speicherstand nur lokal (`user://save.json`, Feld `version`)
- Alle Spielwerte in `data/*.json`, keine Zahlen fest im Code (Ausnahme: Testwerte)
- Spieltexte auf Deutsch
- Code-Bezeichner auf Englisch, GDScript mit Typangaben (`var hp: float`)
- Web-Export ohne Threads (`variant/thread_support=false`), damit GitHub Pages ohne besondere Header läuft
- Repo öffentlich, `main` ist immer spielbar; jede Aufgabe auf eigenem Branch mit PR
- Formeln (GDD §8): `LP(w)=30×1,085^(w−1)`, `Angriff(w)=6×1,065^(w−1)`, `Anzahl(w)=min(6+⌊w/2⌋,30)`, Boss jede 5. Welle (LP×10, Angriff×2,5), Großboss jede 25. (LP×25, Angriff×3), Gold pro Welle `10×w^1,3`
- Schaden (GDD §2): `Angriff × Faktor × Krit × 100/(100+Vert)`; Schwert: Angriff 10, 1,6 Angriffe/s, Reichweite 1,2 m, jeder 3. Treffer ×1,5
- Held Stufe 1: 100 LP, 0 Verteidigung, 5 % Krit-Chance, 150 % Krit-Schaden
- 1 m = 64 px

## Review Focus

1. **App geht in den Hintergrund mitten im Kampf** (Anruf, Home-Taste) → Spiel pausiert automatisch und zeigt beim Zurückkehren das Pausemenü. Umsetzung in Task 11, Prüfung in Task 12.
2. **Speicherdatei fehlt, ist kaputt, hat eine alte Version oder Safari hat den Browser-Speicher geleert** → Spiel startet mit neuem Spielstand statt abzustürzen, kaputte Datei wird als `save.bak` behalten. Tests in Task 3, Prüfung auf dem iPhone in Task 5.
3. **Zweiter Finger berührt den Bildschirm**, während der Joystick aktiv ist → der Joystick bleibt beim ersten Finger. Test in Task 7.
4. **iPhone mit Notch bzw. Dynamic Island** → Lebensbalken und Wellenanzeige liegen innerhalb des sicheren Bereichs. Umsetzung in Task 11, Prüfung in Task 12.
5. **Viele Gegner gleichzeitig** (30 Gegner + Projektile ab Welle ~48) → mindestens 50 FPS in Safari auf dem iPhone. Prüfung in Task 10 (Debug-Startwelle 50).

---

## Phase 0 – Fundament

### Task 1: Godot einrichten, Projekt anlegen, Git

**Files:**
- Create: `project.godot`, `.gitignore`, `.gitattributes`, `.godot-version`, `README.md`, `scenes/main/Main.tscn`, `scripts/main/Main.gd`

**Interfaces:**
- Produces: Hauptszene `res://scenes/main/Main.tscn`; der Befehl `godot` ist im Terminal verfügbar.

- [ ] **Step 1:** Denis fragen, ob Godot heruntergeladen werden darf (macOS-Universal-ZIP der neuesten stabilen 4.x von github.com/godotengine/godot/releases, ca. 150 MB, plus Export-Templates, ca. 1 GB). Nach dem Ja nach `/Applications/Godot.app` entpacken und als `godot` verlinken (`~/bin/godot` → `.../Contents/MacOS/Godot`).
- [ ] **Step 2:** Prüfen: `godot --version` gibt eine 4.x-Version aus. Diese Version in `.godot-version` schreiben.
- [ ] **Step 3:** `project.godot` anlegen. Name „No Name“, Hauptszene `Main.tscn`, Fenstergröße 720×1280, Stretch `canvas_items`/`expand`, `display/window/handheld/orientation=portrait`, Renderer `gl_compatibility` (nötig für Web und schwächere iPhones), `input_devices/pointing/emulate_touch_from_mouse=true`.
- [ ] **Step 4:** `Main.tscn` erstellen. Ein Label „Hallo No Name“ in der Mitte und die Version aus `.godot-version` klein am unteren Rand.
- [ ] **Step 5:** `.gitignore` (`.godot/`, `export/`, `build/`, `*.tmp`) und `.gitattributes` (`* text=auto eol=lf`) anlegen. Im README kurz erklären: Projekt öffnen, Tests starten, wie Denis testet.
- [ ] **Step 6:** Prüfen: `godot --headless --import --quit` läuft ohne Fehler durch.
- [ ] **Step 7:** `git init -b main`, die vorhandenen `docs/` und alle neuen Dateien committen: `chore: Godot-Projekt anlegen`.

### Task 2: Test-Framework und Datenladen (DataDB)

**Files:**
- Create: `addons/gut/` (GUT 9.x), `data/balance.json`, `scripts/autoload/DataDB.gd`, `tests/unit/test_data_db.gd`, `tools/run_tests.sh`
- Modify: `project.godot` (Autoload `DataDB`, Plugin GUT)

**Interfaces:**
- Produces: `DataDB.balance: Dictionary` (Inhalt von `balance.json`); `DataDB.get_value(path: String) -> Variant` mit Punkt-Pfad, z. B. `"endless.hp_growth"`; bei unbekanntem Pfad `push_error` und Rückgabe `null`.

- [ ] **Step 1:** GUT 9.x (passend zur Godot-Version) aus dem offiziellen Repo bitwes/Gut nach `addons/gut/` übernehmen. Download nach Rückfrage, wie in Task 1.
- [ ] **Step 2:** `data/balance.json` mit genau diesen Schlüsseln anlegen:

```json
{
  "hero": { "base_hp": 100, "base_def": 0, "crit_chance": 0.05, "crit_damage": 1.5, "move_speed_px": 220 },
  "weapons": { "sword": { "attack": 10, "attacks_per_sec": 1.6, "range_m": 1.2, "combo_every": 3, "combo_mult": 1.5 } },
  "endless": {
    "base_hp": 30, "hp_growth": 1.085, "base_atk": 6, "atk_growth": 1.065,
    "count_base": 6, "count_per_2_waves": 1, "count_max": 30,
    "boss_every": 5, "boss_hp_mult": 10, "boss_atk_mult": 2.5,
    "bigboss_every": 25, "bigboss_hp_mult": 25, "bigboss_atk_mult": 3,
    "gold_base": 10, "gold_exp": 1.3, "pause_between_waves_s": 2.0
  },
  "enemies": {
    "slime":  { "hp_mult": 1.0, "atk_mult": 1.0, "speed_px": 90,  "range_m": 0.8, "attack_cd_s": 1.2 },
    "boar":   { "hp_mult": 1.4, "atk_mult": 1.3, "speed_px": 60,  "charge_speed_px": 380, "charge_cd_s": 3.0 },
    "bandit": { "hp_mult": 0.8, "atk_mult": 0.9, "speed_px": 75,  "range_m": 5.0, "attack_cd_s": 1.8, "projectile_speed_px": 300 }
  },
  "meter_px": 64
}
```

- [ ] **Step 3:** Test schreiben (`tests/unit/test_data_db.gd`):
  - `test_loads_balance`: `DataDB.get_value("endless.hp_growth") == 1.085`
  - `test_nested_weapon`: `DataDB.get_value("weapons.sword.attack") == 10`
  - `test_unknown_path_returns_null`: `DataDB.get_value("gibt.es.nicht") == null`
- [ ] **Step 4:** `tools/run_tests.sh` anlegen: `godot --headless --import --quit && godot --headless -s addons/gut/gut_cmdln.gd -gdir=res://tests -ginclude_subdirs -gexit`. Ausführen; erwartet: FAIL, weil DataDB fehlt.
- [ ] **Step 5:** `DataDB.gd` umsetzen: lädt in `_ready()` `res://data/balance.json` per `JSON.parse_string`. Als Autoload eintragen.
- [ ] **Step 6:** `tools/run_tests.sh` ausführen; erwartet: alle Tests grün, Exit-Code 0.
- [ ] **Step 7:** Committen: `feat: GUT-Tests und DataDB`.

### Task 3: Spielstand (GameState + SaveSystem)

**Files:**
- Create: `scripts/autoload/GameState.gd`, `scripts/autoload/SaveSystem.gd`, `tests/unit/test_save_system.gd`
- Modify: `project.godot` (Autoloads; Reihenfolge DataDB → GameState → SaveSystem)

**Interfaces:**
- Produces:
  - `GameState.data: Dictionary` mit Startwerten `{ "version": 1, "gold": 0, "endless_record": 0, "endless_record_date": "" }`
  - `GameState.reset() -> void`
  - `SaveSystem.SAVE_PATH := "user://save.json"`, `SaveSystem.save() -> void`, `SaveSystem.load_game() -> void`
  - `SaveSystem.migrate(d: Dictionary) -> Dictionary`: hebt alte Versionen auf `CURRENT_VERSION = 1` und ergänzt fehlende Schlüssel mit Startwerten
  - `SaveSystem.path_override: String`: nur für Tests, damit nicht der echte Spielstand überschrieben wird

- [ ] **Step 1:** Tests schreiben:
  - `test_roundtrip`: `gold=123` setzen, `save()`, `reset()`, `load_game()` → `gold == 123`
  - `test_missing_file_gives_defaults`: Datei existiert nicht → `load_game()` → `endless_record == 0`, kein Fehler
  - `test_corrupt_file_keeps_backup`: Datei mit Inhalt `"{kaputt"` → `load_game()` → Startwerte aktiv **und** `<pfad>.bak` existiert
  - `test_migrate_adds_missing_keys`: `migrate({"version": 1, "gold": 5})` enthält `endless_record == 0` und `gold == 5`
- [ ] **Step 2:** Tests ausführen; erwartet: FAIL.
- [ ] **Step 3:** Umsetzen. Erst in eine `.tmp`-Datei schreiben, dann umbenennen, damit ein Absturz beim Speichern nichts zerstört. Automatisch speichern bei `NOTIFICATION_APPLICATION_PAUSED` und `NOTIFICATION_WM_CLOSE_REQUEST`.
- [ ] **Step 4:** Tests ausführen; erwartet: alle grün.
- [ ] **Step 5:** Committen: `feat: Spielstand speichern und laden`.

### Task 4: GitHub-Repo, CI und Web-Build auf GitHub Pages

**Files:**
- Create: `.github/workflows/ci.yml`, `.github/workflows/web.yml`, `export_presets.cfg` (Presets „Web“ und „iOS“)

**Interfaces:**
- Produces: öffentliche URL `https://<github-user>.github.io/no-name/`, auf der immer der aktuelle Stand von `main` läuft.

- [ ] **Step 1:** Denis bei GitHub anmelden lassen. Der Git-Push vom Mac braucht seine Anmeldung; das macht Denis selbst, Claude gibt nur die Befehle. Danach das öffentliche Repo `no-name` anlegen (nach Bestätigung durch Denis) und `main` pushen.
- [ ] **Step 2:** `export_presets.cfg`, Preset **Web**: `variant/thread_support=false`, Ausgabe `build/web/index.html`, `html/canvas_resize_policy=2`, PWA aktiviert (`progressive_web_app/enabled=true`, Ausrichtung Hochformat, Symbol vorerst Godot-Logo). Nur dieses eine Preset.
- [ ] **Step 3:** Lokal prüfen: `godot --headless --export-release "Web" build/web/index.html` erzeugt `index.html`, `.wasm` und `.pck`.
- [ ] **Step 4:** `ci.yml`: bei jedem Push und PR. Container `barichello/godot-ci:<Version aus .godot-version>`, führt `tools/run_tests.sh` aus und schlägt bei Testfehlern fehl.
- [ ] **Step 5:** `web.yml`: bei Push auf `main`. Gleicher Container; Web-Export; dann `actions/upload-pages-artifact` und `actions/deploy-pages`. Benötigte Rechte: `pages: write`, `id-token: write`.
- [ ] **Step 6:** In den GitHub-Einstellungen Pages auf „GitHub Actions“ stellen (Denis oder Claude per `gh`, nach Bestätigung).
- [ ] **Step 7:** Pushen. Prüfen: beide Workflows grün, die URL zeigt „Hallo No Name“.
- [ ] **Step 8:** Denis öffnet die URL in Safari auf dem iPhone → Teilen → „Zum Home-Bildschirm“ → das Symbol startet im Vollbild und im Hochformat.
- [ ] **Step 9:** Committen und pushen: `ci: Tests und Web-Build auf GitHub Pages`.

### Task 5: Web-App auf dem iPhone: Vollbild und sicherer Spielstand

**Files:**
- Create: `web/head_include.html` (wird im Web-Preset als `html/head_include` eingebunden), `docs/iphone-web-app.md` (Anleitung für Denis)
- Modify: `export_presets.cfg`, `scripts/autoload/SaveSystem.gd`

**Interfaces:**
- Consumes: `SaveSystem.save()`
- Produces: `SaveSystem.request_persistent_storage() -> void`. Ruft im Web einmalig `navigator.storage.persist()` über `JavaScriptBridge` auf; auf anderen Plattformen tut es nichts.

- [ ] **Step 1:** `head_include.html`: `apple-mobile-web-app-capable=yes`, `apple-mobile-web-app-status-bar-style=black-translucent`, `viewport-fit=cover`, Hintergrundfarbe passend zum Ladebildschirm, Apple-Touch-Icon (Platzhalter-Symbol 180×180).
- [ ] **Step 2:** `request_persistent_storage()` umsetzen und beim Spielstart aufrufen. Zusätzlich nach jedem Speichern `JavaScriptBridge.force_fs_sync()` aufrufen, damit der Spielstand sofort im Browser-Speicher liegt.
- [ ] **Step 3:** Pushen und warten, bis die Web-Version gebaut ist. Denis prüft auf dem iPhone über das Home-Bildschirm-Symbol:
  - Das Spiel startet im Vollbild, ohne Safari-Leiste, im Hochformat.
  - Testwert speichern (Debug-Knopf „Gold +100“, nur in Debug-Builds), App in der App-Übersicht wegwischen, neu öffnen: Das Gold ist noch da.
- [ ] **Step 4:** Anleitung `docs/iphone-web-app.md` für Denis: Link öffnen → Teilen → „Zum Home-Bildschirm“. Hinweis: **immer über das Symbol spielen, nicht im normalen Safari-Tab**. Safari kann Daten normaler Webseiten nach einigen Wochen ohne Besuch löschen; Home-Bildschirm-Apps sind davon ausgenommen.
- [ ] **Step 5:** Committen: `feat: Web-App-Vollbild und dauerhafter Spielstand`.

---

## Phase 1 – Kampf-Kern

### Task 6: Kampf-Formeln (rein, getestet)

**Files:**
- Create: `scripts/systems/CombatMath.gd` (`class_name CombatMath`, nur statische Funktionen), `tests/unit/test_combat_math.gd`

**Interfaces:**
- Consumes: `DataDB.get_value`
- Produces (alle `static`):
  - `damage(attack: float, mult: float, is_crit: bool, crit_dmg: float, defense: float) -> float`
  - `enemy_hp(wave: int, type_mult: float) -> float` und `enemy_atk(wave: int, type_mult: float) -> float`; beide enthalten Boss- und Großboss-Faktor **nicht**, das macht `boss_kind`
  - `enemy_count(wave: int) -> int`
  - `boss_kind(wave: int) -> int`: `0` = kein Boss, `1` = Boss, `2` = Großboss (Großboss hat Vorrang bei Welle 25, 50 …)
  - `boss_hp_mult(kind: int) -> float`, `boss_atk_mult(kind: int) -> float` (bei `0` jeweils 1.0)
  - `gold_for_wave(wave: int) -> int` (gerundet)

- [ ] **Step 1:** Tests schreiben:
  - `damage(10, 1, false, 1.5, 0) == 10`; `damage(10, 1, false, 1.5, 100) == 5`; `damage(10, 1, true, 1.5, 0) == 15`
  - `enemy_hp(1, 1) == 30`; `is_equal_approx(enemy_hp(50, 1), 30 * pow(1.085, 49))` (≈ 1.632); `enemy_hp(100, 1) > 90000`
  - `enemy_atk(1, 1) == 6`
  - `enemy_count(1) == 6`, `enemy_count(10) == 11`, `enemy_count(48) == 30`, `enemy_count(200) == 30`
  - `boss_kind(4) == 0`, `boss_kind(5) == 1`, `boss_kind(25) == 2`, `boss_kind(50) == 2`
  - `boss_hp_mult(1) == 10`, `boss_atk_mult(2) == 3`
  - `gold_for_wave(1) == 10`, `gold_for_wave(10) == 200` (10 × 10^1,3 ≈ 199,5 → gerundet 200)
- [ ] **Step 2:** Tests ausführen; erwartet: FAIL.
- [ ] **Step 3:** `CombatMath.gd` umsetzen. Alle Faktoren kommen aus `DataDB`.
- [ ] **Step 4:** Tests ausführen; erwartet: alle grün.
- [ ] **Step 5:** Committen: `feat: Kampf-Formeln`.

### Task 7: Held mit schwebendem Joystick

**Files:**
- Create: `scripts/combat/FloatingJoystick.gd`, `scenes/ui/FloatingJoystick.tscn`, `scripts/combat/Hero.gd`, `scenes/combat/Hero.tscn`, `scripts/combat/Health.gd`, `tests/unit/test_joystick.gd`, `tests/unit/test_health.gd`

**Interfaces:**
- Produces:
  - `FloatingJoystick` (Control): Signal `direction_changed(dir: Vector2)`; `get_direction() -> Vector2` (Länge 0–1, tote Zone 0,15); reagiert nur auf Berührungen im unteren 45 % des Bildschirms; merkt sich den `index` des ersten Fingers und ignoriert alle anderen
  - `Health` (Node): `max_hp: float`, `hp: float`, `take_damage(amount: float) -> void`, `heal(amount: float) -> void`, Signale `changed(hp, max_hp)` und `died()`; `died` wird genau einmal ausgelöst
  - `Hero` (CharacterBody2D): Kindknoten `Health`, Gruppe `"hero"`, Platzhalter-Grafik (blauer Kreis, Radius 24 px, dicker dunkler Umriss), Tempo aus `hero.move_speed_px`; `is_moving() -> bool`

- [ ] **Step 1:** Tests schreiben:
  - `test_second_finger_ignored`: Touch-Ereignisse simulieren: Finger 0 drückt bei (360, 1100) und zieht nach rechts, Finger 1 drückt bei (100, 1000) → `get_direction().x > 0.9`
  - `test_dead_zone`: Zug um 5 px → `get_direction() == Vector2.ZERO`
  - `test_touch_upper_area_ignored`: Druck bei y = 200 startet keinen Joystick
  - `test_health_dies_once`: `take_damage(150)` zweimal bei max_hp 100 → `died` genau einmal, `hp == 0`
  - `test_heal_capped`: `heal(50)` bei vollen LP → `hp == max_hp`
- [ ] **Step 2:** Tests ausführen; erwartet: FAIL.
- [ ] **Step 3:** Umsetzen. Der Joystick zeigt einen Ring (Radius 90 px) und einen Knopf, nur solange der Finger unten ist.
- [ ] **Step 4:** Tests ausführen; erwartet: alle grün.
- [ ] **Step 5:** Committen: `feat: Held mit schwebendem Joystick`.

### Task 8: Auto-Angriff mit dem Schwert

**Files:**
- Create: `scripts/systems/AutoAttack.gd` (reine Logik, `class_name AutoAttack`, RefCounted), `scripts/combat/SwordAttack.gd` (Node am Helden), `tests/unit/test_auto_attack.gd`

**Interfaces:**
- Consumes: `CombatMath.damage`, `Health.take_damage`, `Hero.is_moving()`
- Produces:
  - `AutoAttack.new(attacks_per_sec: float, combo_every: int, combo_mult: float)`
  - `AutoAttack.tick(delta: float, can_attack: bool) -> float`: gibt den Faktor des Treffers zurück (`0.0` = kein Angriff in diesem Frame, `1.0` = normal, `combo_mult` = Kombo); der Zähler läuft nur, solange `can_attack` wahr ist
  - `SwordAttack`: sucht den nächsten Knoten der Gruppe `"enemy"` innerhalb von `range_m × meter_px`; greift nur an, wenn der Held steht; würfelt Krit mit `hero.crit_chance`; ruft `enemy.get_node("Health").take_damage(...)` auf; Signal `hit(target: Node2D, amount: float, is_crit: bool)`

- [ ] **Step 1:** Tests schreiben:
  - `test_rate`: `AutoAttack.new(1.6, 3, 1.5)`, 100 × `tick(0.1, true)` (= 10 s) → genau 16 Treffer (der erste Treffer kommt sofort, sobald `can_attack` wahr wird, danach alle 0,625 s)
  - `test_combo_every_third`: Faktoren der ersten 6 Treffer == `[1, 1, 1.5, 1, 1, 1.5]`
  - `test_no_attack_while_moving`: `tick(1.0, false)` mehrmals → immer `0.0`
- [ ] **Step 2:** Tests ausführen; erwartet: FAIL.
- [ ] **Step 3:** Umsetzen. Sichtbarer Schwerthieb als Platzhalter: weißer Bogen, 0,1 s, in Richtung des Ziels.
- [ ] **Step 4:** Tests ausführen; erwartet: alle grün.
- [ ] **Step 5:** Committen: `feat: Auto-Angriff mit Schwert und Kombo`.

### Task 9: Gegner (Schleim, Wildschwein, Räuber) und Bosse

**Files:**
- Create: `scripts/combat/Enemy.gd` (Basis), `scripts/combat/enemies/Slime.gd`, `Boar.gd`, `Bandit.gd`, `scripts/combat/Projectile.gd`, `scenes/combat/enemies/*.tscn`, `scenes/combat/Projectile.tscn`, `tests/unit/test_enemy_setup.gd`

**Interfaces:**
- Consumes: `CombatMath.enemy_hp/enemy_atk/boss_hp_mult/boss_atk_mult`, `Health`, Gruppe `"hero"`
- Produces:
  - `Enemy.setup(type_id: String, wave: int, boss_kind: int) -> void`: setzt `Health.max_hp`, `attack` und die Größe (Boss ×1,8, Großboss ×2,5); Gruppe `"enemy"`; Signal `killed(enemy: Enemy)`
  - Verhalten:
    - **Schleim**: läuft direkt auf den Helden zu und beißt im Nahkampf
    - **Wildschwein**: läuft langsam, zeigt 0,6 s ein rotes Warnsignal und stürmt dann geradeaus
    - **Räuber**: hält ~4 m Abstand und wirft Projektile
  - Platzhalter-Farben: Schleim grün, Wildschwein braun, Räuber rot; dicker dunkler Umriss

- [ ] **Step 1:** Tests schreiben:
  - `test_slime_wave1`: `setup("slime", 1, 0)` → `max_hp == 30`, `attack == 6`
  - `test_boar_boss_wave5`: `setup("boar", 5, 1)` → `max_hp == CombatMath.enemy_hp(5, 1.4) * 10`
  - `test_killed_signal_once`: Gegner bekommt 2× tödlichen Schaden → `killed` genau einmal
- [ ] **Step 2:** Tests ausführen; erwartet: FAIL.
- [ ] **Step 3:** Umsetzen.
- [ ] **Step 4:** Tests ausführen; erwartet: alle grün.
- [ ] **Step 5:** Committen: `feat: drei Gegnertypen und Bosse`.

### Task 10: Wellen-Steuerung (WaveDirector)

**Files:**
- Create: `scripts/systems/WavePlan.gd` (rein: was wird wann gespawnt), `scripts/combat/WaveDirector.gd` (Node: spawnt in der Arena), `tests/unit/test_wave_plan.gd`

**Interfaces:**
- Consumes: `CombatMath.enemy_count`, `CombatMath.boss_kind`, `Enemy.setup`
- Produces:
  - `WavePlan.build(wave: int, rng: RandomNumberGenerator) -> Array[Array]`: Liste von Schüben (2 Schübe bis Welle 9, 3 ab Welle 10), jeder Schub ist eine Liste von `{ "type": String, "boss_kind": int }`
  - Mischung:
    - Welle 1–2 nur Schleime
    - ab Welle 3 Wildschweine (bis 30 %)
    - ab Welle 6 Räuber (bis 30 %)
    - in Boss-Wellen genau ein Boss-Eintrag im letzten Schub, Typ zufällig
  - `WaveDirector.start(first_wave: int) -> void`; Signale `wave_started(wave: int)`, `wave_cleared(wave: int)`, `boss_spawned(enemy: Enemy)`
  - Der nächste Schub kommt, wenn der vorige zu 70 % besiegt ist; zwischen Wellen `pause_between_waves_s`
  - Gespawnt wird am Arenarand, mindestens 3 m vom Helden entfernt
  - Debug: Startwelle über `OS.get_cmdline_user_args()` bzw. den URL-Parameter `?wave=50`, nur in Debug-Builds

- [ ] **Step 1:** Tests schreiben (RNG mit festem Seed):
  - `test_total_matches_count`: Für Welle 1, 7, 10, 48 ist die Summe aller Schub-Einträge == `enemy_count(w)`
  - `test_boss_wave_has_one_boss`: Welle 5 → genau ein Eintrag mit `boss_kind == 1`, und er steht im letzten Schub
  - `test_bigboss_wave25`: genau ein Eintrag mit `boss_kind == 2`
  - `test_early_waves_only_slimes`: Welle 1 und 2 → alle Typen `"slime"`
  - `test_batches`: Welle 9 → 2 Schübe, Welle 10 → 3 Schübe
- [ ] **Step 2:** Tests ausführen; erwartet: FAIL.
- [ ] **Step 3:** Umsetzen.
- [ ] **Step 4:** Tests ausführen; erwartet: alle grün.
- [ ] **Step 5:** Leistungsprüfung: Web-Build mit `?wave=50` in Safari auf dem iPhone öffnen. Mindestens 50 FPS mit der FPS-Anzeige aus dem Debug-Menü. Wenn nicht: Gegner-Kollisionen vereinfachen (Gegner untereinander nur per Abstoßung, nicht per Physik) und erneut prüfen.
- [ ] **Step 6:** Committen: `feat: Endlos-Wellen`.

### Task 11: Endlos-Bildschirm, HUD, Pause, Rekord

**Files:**
- Create: `scenes/combat/EndlessArena.tscn`, `scripts/combat/EndlessRun.gd`, `scenes/ui/Hud.tscn`, `scripts/ui/Hud.gd`, `scenes/ui/PauseMenu.tscn`, `scenes/ui/GameOver.tscn`, `scripts/systems/RunResult.gd`, `tests/unit/test_run_result.gd`, `data/i18n/de.csv`
- Modify: `scenes/main/Main.tscn` (Startbildschirm mit „SPIELEN“ und Rekordanzeige), `project.godot` (Übersetzung)

**Interfaces:**
- Consumes: `WaveDirector`, `Hero`, `Health`, `CombatMath.gold_for_wave`, `GameState`, `SaveSystem`
- Produces:
  - `RunResult.apply(state: Dictionary, wave_reached: int, gold_earned: int, today: String) -> Dictionary`: gibt `{ "new_record": bool, "previous_record": int }` zurück und ändert `state`: Gold dazu; Rekord und Datum nur, wenn `wave_reached > endless_record`
  - Als erreicht zählt die höchste **vollständig geschaffte** Welle
  - Gold gibt es für jede geschaffte Welle (`gold_for_wave`)
  - Beim Abbrechen über das Pausemenü wird alles verdiente Gold behalten
- HUD:
  - oben LP-Balken, „Welle N“ und Pause-Knopf, alles innerhalb des sicheren Bereichs (`DisplayServer.get_display_safe_area()`)
  - der Boss-Balken erscheint nur bei einem Boss
  - Schadenszahlen über Gegnern: weiß normal, gelb und größer bei Krit
- Game Over:
  - „Welle N erreicht“, „Neuer Rekord!“ mit kleiner Animation, verdientes Gold
  - Knöpfe [Nochmal] [Menü] im unteren Drittel
- Pause: automatisch bei `NOTIFICATION_APPLICATION_FOCUS_OUT` bzw. `NOTIFICATION_APPLICATION_PAUSED`; Menü [Weiter] [Aufgeben]

- [ ] **Step 1:** Tests schreiben:
  - `test_first_record`: State mit Rekord 0, `apply(state, 7, 300, "2026-12-10")` → `new_record == true`, `state.endless_record == 7`, `state.gold == 300`
  - `test_no_record_keeps_old`: Rekord 10, Welle 4 → `new_record == false`, Rekord bleibt 10, Gold wird trotzdem addiert
  - `test_equal_is_not_record`: Rekord 10, Welle 10 → `new_record == false`
- [ ] **Step 2:** Tests ausführen; erwartet: FAIL.
- [ ] **Step 3:** `RunResult` umsetzen. Danach die Szenen bauen und zusammenstecken: Menü → Arena → Game Over → Nochmal/Menü. Nach jedem Lauf `SaveSystem.save()`.
- [ ] **Step 4:** Tests ausführen; erwartet: alle grün.
- [ ] **Step 5:** Manuell im Godot-Editor prüfen (720×1280): einen Lauf bis Welle 6 spielen. Boss bei Welle 5 sichtbar, Boss-Balken erscheint; nach dem Tod zeigt Game Over den Rekord; das Menü zeigt den Rekord auch nach einem Neustart des Spiels.
- [ ] **Step 6:** Committen, PR öffnen, mergen (nach Denis' Test): `feat: Endlos-Modus spielbar mit Rekord`.

### Task 12: Abnahme auf dem iPhone

**Files:**
- Create: `docs/abnahme-phase-1.md` (Checkliste mit Ergebnissen)

- [ ] **Step 1:** Denis testet die Web-Version vom Home-Bildschirm-Symbol:
  - Joystick mit dem Daumen; zweiter Finger stört nicht
  - Held greift im Stand an
  - Welle 5 hat einen Boss
  - Rekord bleibt nach dem Schließen erhalten
  - Home-Taste mitten im Kampf → beim Zurückkommen ist das Spiel pausiert
  - nichts liegt unter der Notch bzw. der Dynamic Island
- [ ] **Step 2:** Denis' Eindrücke festhalten: Ist es zu leicht oder zu schwer? Fühlt sich das Schwert gut an? Jede Antwort wird ein GitHub-Issue. Balancing-Änderungen nur in `data/balance.json`.
- [ ] **Step 3:** Committen: `docs: Abnahme Phase 1`.
