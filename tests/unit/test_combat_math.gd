extends GutTest

func test_damage() -> void:
	assert_almost_eq(CombatMath.damage(10, 1, false, 1.5, 0), 10.0, 0.001)
	assert_almost_eq(CombatMath.damage(10, 1, false, 1.5, 100), 5.0, 0.001)
	assert_almost_eq(CombatMath.damage(10, 1, true, 1.5, 0), 15.0, 0.001)

func test_enemy_hp() -> void:
	assert_almost_eq(CombatMath.enemy_hp(1, 1), 30.0, 0.001)
	assert_almost_eq(CombatMath.enemy_hp(50, 1), 30.0 * pow(1.085, 49), 0.01)
	assert_gt(CombatMath.enemy_hp(100, 1), 90000.0)

func test_enemy_atk() -> void:
	assert_almost_eq(CombatMath.enemy_atk(1, 1), 6.0, 0.001)

func test_enemy_count() -> void:
	assert_eq(CombatMath.enemy_count(1), 6)
	assert_eq(CombatMath.enemy_count(10), 11)
	assert_eq(CombatMath.enemy_count(48), 30)
	assert_eq(CombatMath.enemy_count(200), 30)

func test_boss_kind() -> void:
	assert_eq(CombatMath.boss_kind(4), 0)
	assert_eq(CombatMath.boss_kind(5), 1)
	assert_eq(CombatMath.boss_kind(25), 2)
	assert_eq(CombatMath.boss_kind(50), 2)

func test_boss_mults() -> void:
	assert_almost_eq(CombatMath.boss_hp_mult(1), 10.0, 0.001)
	assert_almost_eq(CombatMath.boss_atk_mult(2), 3.0, 0.001)
	assert_almost_eq(CombatMath.boss_hp_mult(0), 1.0, 0.001)

func test_gold_for_wave() -> void:
	assert_eq(CombatMath.gold_for_wave(1), 10)
	assert_eq(CombatMath.gold_for_wave(10), 200)
