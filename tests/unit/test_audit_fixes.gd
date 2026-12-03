extends GutTest
## Tests zur Fehleranalyse (Update 3).

const TEST_PATH := "user://test_audit.json"
const MAIN: PackedScene = preload("res://scenes/main/Main.tscn")
const SLIME: PackedScene = preload("res://scenes/combat/enemies/Slime.tscn")

func before_each() -> void:
	SaveSystem.path_override = TEST_PATH
	for p in [TEST_PATH, TEST_PATH + ".bak", TEST_PATH + ".newer.bak"]:
		if FileAccess.file_exists(p):
			DirAccess.remove_absolute(p)
	GameState.reset()

func after_all() -> void:
	SaveSystem.path_override = ""
	GameState.reset()

func _write(text: String) -> void:
	var f := FileAccess.open(TEST_PATH, FileAccess.WRITE)
	f.store_string(text)
	f.close()

func test_wrong_types_in_save_fall_back_to_defaults() -> void:
	_write('{"version":1,"gold":null,"endless_record":"abc","buildings":{"farm":null,"mine":3},"resources":[1,2]}')
	SaveSystem.load_game()
	var d := GameState.data
	assert_eq(int(d["gold"]), 0)
	assert_eq(int(d["endless_record"]), 0)
	assert_eq(int(d["buildings"]["farm"]), 1)
	assert_eq(int(d["buildings"]["mine"]), 3)
	assert_true(d["resources"] is Dictionary)
	# Menü darf damit nicht abstürzen
	var h: Node = MAIN.instantiate()
	add_child_autofree(h)
	h.select_tab("Base")
	h.select_tab("Fortschritt")
	assert_eq(h.current_tab(), "Fortschritt")

func test_newer_save_version_is_backed_up() -> void:
	_write('{"version":99,"gold":5}')
	SaveSystem.load_game()
	assert_true(FileAccess.file_exists(TEST_PATH + ".newer.bak"))

func test_save_works_when_file_exists() -> void:
	GameState.data["gold"] = 1
	SaveSystem.save()
	GameState.data["gold"] = 2
	SaveSystem.save()
	SaveSystem.load_game()
	assert_eq(int(GameState.data["gold"]), 2)

func test_empty_batches_do_not_hang_wave() -> void:
	var arena := Node2D.new()
	add_child_autofree(arena)
	var hero: Hero = preload("res://scenes/combat/Hero.tscn").instantiate()
	arena.add_child(hero)
	var d := WaveDirector.new()
	d.spawn_parent = arena
	d.hero = hero
	arena.add_child(d)
	watch_signals(d)
	d.run_batches([[], [{"type": "slime", "boss_kind": 0}], []])
	var enemies := get_tree().get_nodes_in_group("enemy")
	assert_eq(enemies.size(), 1)
	(enemies[0] as Enemy).health.take_damage(1e9)
	assert_signal_emitted(d, "wave_cleared")

func test_sword_reaches_big_boss_by_its_edge() -> void:
	var arena := Node2D.new()
	add_child_autofree(arena)
	var hero: Hero = preload("res://scenes/combat/Hero.tscn").instantiate()
	arena.add_child(hero)
	hero.position = Vector2(300, 600)
	var sword := SwordAttack.new()
	hero.add_child(sword)
	var boss: Enemy = SLIME.instantiate()
	arena.add_child(boss)
	boss.setup("slime", 25, 2)
	# Rand des Bosses knapp in Reichweite, Mitte deutlich außerhalb
	boss.position = hero.position + Vector2(sword.range_px + boss.radius - 5, 0)
	assert_eq(sword.nearest_enemy(), boss)

func test_header_gold_updates() -> void:
	var h: Node = MAIN.instantiate()
	add_child_autofree(h)
	GameState.data["gold"] = 777.6
	h.refresh_header()
	assert_true(h.find_child("GoldLabel", true, false).text.contains("777"))

func test_enemy_does_not_redraw_every_frame() -> void:
	var e: Enemy = SLIME.instantiate()
	add_child_autofree(e)
	e.setup("slime", 1, 0)
	assert_false(e.needs_redraw())
	e.health.take_damage(1)
	assert_true(e.needs_redraw())
