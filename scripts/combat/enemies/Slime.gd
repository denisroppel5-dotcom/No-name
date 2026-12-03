extends Enemy
## Schleim: läuft direkt auf den Helden zu und beißt.

var _cd := 0.0

func _ready() -> void:
	color = Color(0.35, 0.85, 0.3)

func behave(delta: float, h: Hero) -> void:
	_cd -= delta
	var reach := float(cfg["range_m"]) * float(DataDB.get_value("meter_px")) + radius
	if position.distance_to(h.position) > reach:
		move_towards(h.position, speed, delta)
	elif _cd <= 0.0:
		h.hurt(attack)
		_cd = float(cfg["attack_cd_s"])
