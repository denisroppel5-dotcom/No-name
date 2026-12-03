extends Node2D
## Der Endlos-Modus: baut Arena, Held, Joystick, HUD und Wellen zusammen.

const HERO := preload("res://scenes/combat/Hero.tscn")
const JOYSTICK := preload("res://scenes/ui/FloatingJoystick.tscn")
const MENU_SCENE := "res://scenes/main/Main.tscn"

var hero: Hero
var director: WaveDirector
var hud: Hud
var arena := Rect2()
var _waves_cleared := 0
var _gold := 0
var _over := false
var _pause_menu: Overlay
## Testlauf mit ?wave=N: zählt nicht für Rekord und Gold.
var _test_run := false

func _ready() -> void:
	var view := get_viewport_rect().size
	arena = Rect2(Vector2(16, 160), Vector2(view.x - 32, view.y - 180))
	hero = HERO.instantiate()
	hero.arena_rect = arena
	hero.position = arena.get_center()
	add_child(hero)
	var sword := SwordAttack.new()
	hero.add_child(sword)
	sword.hit.connect(func(t, amount, crit): DamageNumber.spawn(self, t.position, amount, crit))
	var ui := CanvasLayer.new()
	add_child(ui)
	var js: FloatingJoystick = JOYSTICK.instantiate()
	ui.add_child(js)
	hero.joystick = js
	hud = Hud.new()
	add_child(hud)
	hud.pause_pressed.connect(_pause)
	hero.health.changed.connect(hud.set_hp)
	hud.set_hp(hero.health.hp, hero.health.max_hp)
	hero.health.died.connect(_end_run)
	director = WaveDirector.new()
	director.spawn_parent = self
	director.hero = hero
	add_child(director)
	director.wave_started.connect(hud.set_wave)
	director.boss_spawned.connect(hud.show_boss)
	director.wave_cleared.connect(_on_wave_cleared)
	var start_wave := maxi(UiKit.url_int("wave", 1), 1)
	_test_run = start_wave > 1
	_waves_cleared = start_wave - 1
	director.start(start_wave)
	_listen_page_visibility()

func _draw() -> void:
	# Hintergrund: Holz außen, Arena aus gestampfter Erde mit Pflastersteinen, Palisade als Rand
	UiKit.draw_wood(self, Rect2(Vector2.ZERO, get_viewport_rect().size))
	draw_rect(arena, Color("a8825a"))
	for i in 60:
		var p := arena.position + Vector2(fmod(i * 173.0, arena.size.x), fmod(i * 311.0, arena.size.y))
		var r := 8.0 + fmod(i * 7.0, 9.0)
		draw_circle(p, r, Color("94704b"))
		draw_arc(p, r, 0, TAU, 16, Color("7d5c3c"), 2.0)
	draw_rect(arena, UiKit.WOOD_DARK, false, 14.0)
	draw_rect(arena.grow(-7), UiKit.GOLD.darkened(0.45), false, 3.0)

func _on_wave_cleared(w: int) -> void:
	_waves_cleared = w
	_gold += CombatMath.gold_for_wave(w)

func _notification(what: int) -> void:
	if what in [NOTIFICATION_APPLICATION_FOCUS_OUT, NOTIFICATION_APPLICATION_PAUSED, NOTIFICATION_WM_WINDOW_FOCUS_OUT]:
		_pause()

## Im Web: Safari meldet App-Wechsel nur über "visibilitychange".
var _js_visibility_cb: JavaScriptObject

func _listen_page_visibility() -> void:
	if not OS.has_feature("web"):
		return
	_js_visibility_cb = JavaScriptBridge.create_callback(func(_args):
		var doc := JavaScriptBridge.get_interface("document")
		if doc and doc.hidden:
			on_page_hidden())
	JavaScriptBridge.get_interface("document").addEventListener("visibilitychange", _js_visibility_cb)

func on_page_hidden() -> void:
	_pause()

func _pause() -> void:
	if _over or _pause_menu != null:
		return
	get_tree().paused = true
	_pause_menu = Overlay.new().build("Pause", ["Welle %d" % director.wave], [["resume", "Weiter", Color("4f7a2e")], ["quit", "Aufgeben", Color("8e2b1e")]])
	add_child(_pause_menu)
	_pause_menu.chosen.connect(func(id):
		_pause_menu.queue_free()
		_pause_menu = null
		get_tree().paused = false
		if id == "quit":
			_end_run())

func _end_run() -> void:
	if _over:
		return
	_over = true
	get_tree().paused = true  # Kampf einfrieren, nur das Ergebnisfenster läuft weiter
	if _test_run:
		var t := Overlay.new().build("Testlauf", ["Bis Welle %d" % _waves_cleared, "(zählt nicht als Rekord)"], [["menu", "Zur Burg"]])
		add_child(t)
		t.chosen.connect(func(_id): _leave(MENU_SCENE))
		return
	var result := RunResult.apply(GameState.data, _waves_cleared, _gold, Time.get_date_string_from_system())
	SaveSystem.save()
	var lines := ["Welle %d geschafft" % _waves_cleared, "+%d Gold" % _gold]
	if not result["new_record"]:
		lines.append("Rekord: Welle %d" % result["previous_record"])
	var title := "Neuer Rekord!" if result["new_record"] else "Besiegt!"
	var over := Overlay.new().build(title, lines, [["again", "Nochmal", Color("4f7a2e")], ["menu", "Zur Burg"]])
	add_child(over)
	if result["new_record"]:
		over.pulse_title()
	over.chosen.connect(func(id):
		_leave(scene_file_path if id == "again" else MENU_SCENE))

func _leave(scene: String) -> void:
	get_tree().paused = false
	get_tree().change_scene_to_file(scene)
