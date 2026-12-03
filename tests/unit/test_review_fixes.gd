extends GutTest
## Tests zu den Funden der Abschluss-Prüfung.

const ARENA: PackedScene = preload("res://scenes/combat/EndlessArena.tscn")
const BANDIT: PackedScene = preload("res://scenes/combat/enemies/Bandit.tscn")

func after_each() -> void:
	get_tree().paused = false

func _arena() -> Node2D:
	SaveSystem.path_override = "user://test_review.json"
	var a: Node2D = ARENA.instantiate()
	add_child_autofree(a)
	return a

func after_all() -> void:
	SaveSystem.path_override = ""
	GameState.reset()

func test_window_focus_out_pauses() -> void:
	var a := _arena()
	a.notification(Node.NOTIFICATION_WM_WINDOW_FOCUS_OUT)
	assert_true(get_tree().paused)

func test_page_hidden_pauses() -> void:
	var a := _arena()
	a.on_page_hidden()
	assert_true(get_tree().paused)

func test_death_freezes_fight() -> void:
	var a := _arena()
	a.hero.health.take_damage(99999)
	assert_true(get_tree().paused)

func test_joystick_resets_on_pause() -> void:
	var js := FloatingJoystick.new()
	js.screen_size_override = Vector2(720, 1280)
	add_child_autofree(js)
	var t := InputEventScreenTouch.new()
	t.index = 0
	t.position = Vector2(360, 1100)
	t.pressed = true
	js.handle_input(t)
	var d := InputEventScreenDrag.new()
	d.index = 0
	d.position = Vector2(460, 1100)
	js.handle_input(d)
	js.notification(Node.NOTIFICATION_PAUSED)
	assert_eq(js.get_direction(), Vector2.ZERO)

func test_bandit_does_not_flee_from_hero() -> void:
	var a := _arena()
	var b: Enemy = BANDIT.instantiate()
	a.add_child(b)
	b.setup("bandit", 1, 0)
	b.position = a.hero.position + Vector2(128, 0)  # 2 m
	var before := b.position.distance_to(a.hero.position)
	b.behave(0.2, a.hero)
	assert_true(b.position.distance_to(a.hero.position) <= before + 0.01)

func test_pwa_disabled() -> void:
	var cfg := ConfigFile.new()
	cfg.load("res://export_presets.cfg")
	assert_false(cfg.get_value("preset.0.options", "progressive_web_app/enabled", true))
