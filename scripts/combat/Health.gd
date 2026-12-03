class_name Health
extends Node
## Lebenspunkte. Löst "died" genau einmal aus.

signal changed(hp: float, max_hp: float)
signal died

var max_hp: float = 100.0
var hp: float = 100.0
var _dead := false

func reset(new_max: float) -> void:
	max_hp = new_max
	hp = new_max
	_dead = false
	changed.emit(hp, max_hp)

func is_dead() -> bool:
	return _dead

func take_damage(amount: float) -> void:
	if _dead:
		return
	hp = maxf(hp - amount, 0.0)
	changed.emit(hp, max_hp)
	if hp <= 0.0:
		_dead = true
		died.emit()

func heal(amount: float) -> void:
	if _dead:
		return
	hp = minf(hp + amount, max_hp)
	changed.emit(hp, max_hp)
