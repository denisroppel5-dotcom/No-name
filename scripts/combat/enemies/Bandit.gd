extends Enemy
## Räuber: hält Abstand und wirft Projektile.

const PROJECTILE := preload("res://scenes/combat/Projectile.tscn")
var _cd := 1.0

func _ready() -> void:
	color = Color(0.9, 0.25, 0.25)

func behave(delta: float, h: Hero) -> void:
	var m := float(DataDB.get_value("meter_px"))
	var d := position.distance_to(h.position)
	# Nähert sich bis ~4 m und bleibt dann stehen (flieht nicht – sonst ist er mit dem Schwert kaum erreichbar).
	if d > 4.0 * m:
		move_towards(h.position, speed, delta)
	_cd -= delta
	if _cd <= 0.0 and d <= float(cfg["range_m"]) * m:
		_cd = float(cfg["attack_cd_s"])
		var p: Projectile = PROJECTILE.instantiate()
		p.position = position
		p.velocity = (h.position - position).normalized() * float(cfg["projectile_speed_px"])
		p.damage = attack
		get_parent().add_child(p)
