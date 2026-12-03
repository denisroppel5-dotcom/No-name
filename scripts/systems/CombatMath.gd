class_name CombatMath
## Alle Kampf-Formeln aus dem GDD. Werte kommen aus data/balance.json.

static func _e(key: String) -> float:
	return float(DataDB.get_value("endless." + key))

static func damage(attack: float, mult: float, is_crit: bool, crit_dmg: float, defense: float) -> float:
	var crit := crit_dmg if is_crit else 1.0
	return attack * mult * crit * 100.0 / (100.0 + defense)

static func enemy_hp(wave: int, type_mult: float) -> float:
	return _e("base_hp") * pow(_e("hp_growth"), wave - 1) * type_mult

static func enemy_atk(wave: int, type_mult: float) -> float:
	return _e("base_atk") * pow(_e("atk_growth"), wave - 1) * type_mult

static func enemy_count(wave: int) -> int:
	var n := int(_e("count_base")) + int(_e("count_per_2_waves")) * (wave / 2)
	return mini(n, int(_e("count_max")))

## 0 = kein Boss, 1 = Boss, 2 = Großboss
static func boss_kind(wave: int) -> int:
	if wave % int(_e("bigboss_every")) == 0:
		return 2
	if wave % int(_e("boss_every")) == 0:
		return 1
	return 0

static func boss_hp_mult(kind: int) -> float:
	match kind:
		1: return _e("boss_hp_mult")
		2: return _e("bigboss_hp_mult")
	return 1.0

static func boss_atk_mult(kind: int) -> float:
	match kind:
		1: return _e("boss_atk_mult")
		2: return _e("bigboss_atk_mult")
	return 1.0

static func gold_for_wave(wave: int) -> int:
	return roundi(_e("gold_base") * pow(wave, _e("gold_exp")))
