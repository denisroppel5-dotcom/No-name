class_name SwordAttack
extends Node2D
## Hängt am Helden: greift im Stand automatisch den nächsten Gegner in Reichweite an.

signal hit(target: Node2D, amount: float, is_crit: bool)

var hero: Hero
var attack: float
var range_px: float
var _auto: AutoAttack
var _swing_time := 0.0
var _swing_dir := Vector2.RIGHT

func _ready() -> void:
	hero = get_parent() as Hero
	var w: Dictionary = DataDB.get_value("weapons.sword")
	attack = float(w["attack"])
	range_px = float(w["range_m"]) * float(DataDB.get_value("meter_px"))
	_auto = AutoAttack.new(float(w["attacks_per_sec"]), int(w["combo_every"]), float(w["combo_mult"]))

func nearest_enemy() -> Node2D:
	var best: Node2D = null
	var best_d := range_px + 10.0  # gemessen bis zum Rand des Gegners (große Bosse!)
	for e in get_tree().get_nodes_in_group("enemy"):
		var d := hero.global_position.distance_to((e as Node2D).global_position) - float(e.radius)
		if d < best_d and not e.health.is_dead():
			best_d = d
			best = e
	return best

func _physics_process(delta: float) -> void:
	if _swing_time > 0.0:
		_swing_time -= delta
		queue_redraw()
	var target := nearest_enemy()
	var mult := _auto.tick(delta, target != null and not hero.is_moving())
	if mult <= 0.0 or target == null:
		return
	var is_crit := randf() < hero.crit_chance
	var amount := CombatMath.damage(attack, mult, is_crit, hero.crit_damage, target.defense)
	target.health.take_damage(amount)
	hit.emit(target, amount, is_crit)
	_swing_dir = (target.global_position - hero.global_position).normalized()
	_swing_time = 0.12
	queue_redraw()

func _draw() -> void:
	if _swing_time <= 0.0:
		return
	var a := _swing_dir.angle()
	draw_arc(Vector2.ZERO, range_px * 0.8, a - 1.0, a + 1.0, 16, Color(1, 1, 1, 0.9), 10.0)
