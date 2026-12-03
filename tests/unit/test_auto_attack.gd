extends GutTest

func _run(a: AutoAttack, steps: int, dt: float, can: bool) -> Array:
	var hits: Array = []
	for i in steps:
		var m := a.tick(dt, can)
		if m > 0.0:
			hits.append(m)
	return hits

func test_rate() -> void:
	var a := AutoAttack.new(1.6, 3, 1.5)
	assert_eq(_run(a, 100, 0.1, true).size(), 16)

func test_combo_every_third() -> void:
	var a := AutoAttack.new(1.6, 3, 1.5)
	var hits := _run(a, 40, 0.1, true)
	assert_eq(hits.slice(0, 6), [1.0, 1.0, 1.5, 1.0, 1.0, 1.5])

func test_no_attack_while_moving() -> void:
	var a := AutoAttack.new(1.6, 3, 1.5)
	assert_eq(_run(a, 5, 1.0, false).size(), 0)
