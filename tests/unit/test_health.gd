extends GutTest

func test_health_dies_once() -> void:
	var h: Health = Health.new()
	h.max_hp = 100
	h.hp = 100
	add_child_autofree(h)
	watch_signals(h)
	h.take_damage(150)
	h.take_damage(150)
	assert_signal_emit_count(h, "died", 1)
	assert_eq(h.hp, 0.0)

func test_heal_capped() -> void:
	var h: Health = Health.new()
	h.max_hp = 100
	h.hp = 100
	add_child_autofree(h)
	h.heal(50)
	assert_eq(h.hp, 100.0)
