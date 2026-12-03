extends GutTest

func _plan(w: int) -> Array:
	var rng := RandomNumberGenerator.new()
	rng.seed = 42
	return WavePlan.build(w, rng)

func _flat(p: Array) -> Array:
	var out: Array = []
	for b in p:
		out.append_array(b)
	return out

func test_total_matches_count() -> void:
	for w in [1, 7, 10, 48]:
		assert_eq(_flat(_plan(w)).size(), CombatMath.enemy_count(w), "Welle %d" % w)

func test_boss_wave_has_one_boss() -> void:
	var p := _plan(5)
	var bosses := _flat(p).filter(func(e): return e["boss_kind"] == 1)
	assert_eq(bosses.size(), 1)
	assert_eq(p[-1].filter(func(e): return e["boss_kind"] == 1).size(), 1)

func test_bigboss_wave25() -> void:
	var bosses := _flat(_plan(25)).filter(func(e): return e["boss_kind"] == 2)
	assert_eq(bosses.size(), 1)

func test_early_waves_only_slimes() -> void:
	for w in [1, 2]:
		for e in _flat(_plan(w)):
			assert_eq(e["type"], "slime")

func test_batches() -> void:
	assert_eq(_plan(9).size(), 2)
	assert_eq(_plan(10).size(), 3)
