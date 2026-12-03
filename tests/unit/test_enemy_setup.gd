extends GutTest

const SLIME: PackedScene = preload("res://scenes/combat/enemies/Slime.tscn")
const BOAR: PackedScene = preload("res://scenes/combat/enemies/Boar.tscn")

func test_slime_wave1() -> void:
	var e: Enemy = SLIME.instantiate()
	add_child_autofree(e)
	e.setup("slime", 1, 0)
	assert_almost_eq(e.health.max_hp, 30.0, 0.001)
	assert_almost_eq(e.attack, 6.0, 0.001)

func test_boar_boss_wave5() -> void:
	var e: Enemy = BOAR.instantiate()
	add_child_autofree(e)
	e.setup("boar", 5, 1)
	assert_almost_eq(e.health.max_hp, CombatMath.enemy_hp(5, 1.4) * 10.0, 0.01)

func test_killed_signal_once() -> void:
	var e: Enemy = SLIME.instantiate()
	add_child_autofree(e)
	e.setup("slime", 1, 0)
	watch_signals(e)
	e.health.take_damage(1000)
	e.health.take_damage(1000)
	assert_signal_emit_count(e, "killed", 1)
