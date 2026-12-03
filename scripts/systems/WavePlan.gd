class_name WavePlan
## Plant, welche Gegner in einer Welle in welchem Schub erscheinen.

static func _pick_type(wave: int, rng: RandomNumberGenerator) -> String:
	var boar_share := clampf((wave - 2) * 0.05, 0.0, 0.3) if wave >= 3 else 0.0
	var bandit_share := clampf((wave - 5) * 0.05, 0.0, 0.3) if wave >= 6 else 0.0
	var r := rng.randf()
	if r < boar_share:
		return "boar"
	if r < boar_share + bandit_share:
		return "bandit"
	return "slime"

static func build(wave: int, rng: RandomNumberGenerator) -> Array:
	var total := CombatMath.enemy_count(wave)
	var kind := CombatMath.boss_kind(wave)
	var batch_count := 2 if wave < 10 else 3
	var batches: Array = []
	for i in batch_count:
		batches.append([])
	var normal := total - (1 if kind > 0 else 0)
	for i in normal:
		batches[i % batch_count].append({"type": _pick_type(wave, rng), "boss_kind": 0})
	if kind > 0:
		var types := ["slime", "boar", "bandit"]
		batches[-1].append({"type": types[rng.randi() % types.size()], "boss_kind": kind})
	return batches
