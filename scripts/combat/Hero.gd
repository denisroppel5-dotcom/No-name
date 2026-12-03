class_name Hero
extends CharacterBody2D
## Der Held. Platzhalter-Grafik: blauer Kreis mit dickem Umriss.

const RADIUS := 24.0

@onready var health: Health = $Health

var joystick: FloatingJoystick
var crit_chance: float
var crit_damage: float
var defense: float
var arena_rect := Rect2(Vector2.ZERO, Vector2(720, 1280))
var _hurt_flash := 0.0
var _speed: float = float(DataDB.get_value("hero.move_speed_px"))

func _ready() -> void:
	add_to_group("hero")
	crit_chance = float(DataDB.get_value("hero.crit_chance"))
	crit_damage = float(DataDB.get_value("hero.crit_damage"))
	defense = float(DataDB.get_value("hero.base_def"))
	health.reset(float(DataDB.get_value("hero.base_hp")))

func is_moving() -> bool:
	return joystick != null and joystick.get_direction() != Vector2.ZERO

func _physics_process(delta: float) -> void:
	var dir := joystick.get_direction() if joystick else Vector2.ZERO
	velocity = dir * _speed
	move_and_slide()
	position = position.clamp(arena_rect.position + Vector2.ONE * RADIUS, arena_rect.end - Vector2.ONE * RADIUS)
	if _hurt_flash > 0.0:
		_hurt_flash -= delta
		queue_redraw()

## Schaden durch Gegner (Verteidigung wird eingerechnet).
func hurt(raw_attack: float) -> void:
	health.take_damage(CombatMath.damage(raw_attack, 1.0, false, 1.0, defense))
	_hurt_flash = 0.15
	queue_redraw()

func _draw() -> void:
	var body := Color(1, 0.4, 0.4) if _hurt_flash > 0.0 else Color(0.25, 0.45, 0.85)
	draw_circle(Vector2.ZERO, RADIUS, body)
	draw_arc(Vector2.ZERO, RADIUS, 0, TAU, 40, Color(0.08, 0.08, 0.15), 4.0)
	# Ritterhelm als Platzhalter
	draw_arc(Vector2.ZERO, RADIUS - 4, PI, TAU, 20, UiKit.IRON, 8.0)
	draw_rect(Rect2(-12, -6, 24, 5), UiKit.INK)
	draw_circle(Vector2(0, -RADIUS - 2), 5, Color("c0392b"))
