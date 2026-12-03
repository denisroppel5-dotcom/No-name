class_name Projectile
extends Node2D
## Gegner-Geschoss. Trifft nur den Helden.

var velocity := Vector2.ZERO
var damage := 0.0
var _life := 3.0
var _hero: Hero

func _physics_process(delta: float) -> void:
	position += velocity * delta
	_life -= delta
	if not is_instance_valid(_hero):
		_hero = get_tree().get_first_node_in_group("hero") as Hero
	var h := _hero
	if h and not h.health.is_dead() and position.distance_to(h.position) < Hero.RADIUS + 8:
		h.hurt(damage)
		queue_free()
	elif _life <= 0.0:
		queue_free()

func _draw() -> void:
	draw_circle(Vector2.ZERO, 8, Color(1, 0.85, 0.3))
	draw_arc(Vector2.ZERO, 8, 0, TAU, 16, Color(0.08, 0.08, 0.15), 3.0)
