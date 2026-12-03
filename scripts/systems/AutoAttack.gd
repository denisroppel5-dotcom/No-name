class_name AutoAttack
extends RefCounted
## Takt des automatischen Angriffs inkl. Kombo (jeder n-te Treffer stärker).

var interval: float
var combo_every: int
var combo_mult: float
var _timer := 0.0
var _count := 0

func _init(attacks_per_sec: float, p_combo_every: int, p_combo_mult: float) -> void:
	interval = 1.0 / attacks_per_sec
	combo_every = p_combo_every
	combo_mult = p_combo_mult

## Gibt den Faktor des Treffers zurück (0 = kein Angriff in diesem Frame).
func tick(delta: float, can_attack: bool) -> float:
	if not can_attack:
		_timer = maxf(_timer - delta, 0.0)
		return 0.0
	_timer -= delta
	if _timer > 0.0:
		return 0.0
	_timer += interval
	_count += 1
	return combo_mult if _count % combo_every == 0 else 1.0
