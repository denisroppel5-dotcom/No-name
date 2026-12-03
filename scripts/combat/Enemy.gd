class_name Enemy
extends Node2D
## Basis aller Gegner. Bewegung ohne Physik-Engine (nur Abstoßung untereinander), damit 30+ Gegner flüssig laufen.

signal killed(enemy: Enemy)

const BASE_RADIUS := 22.0

@onready var health: Health = $Health

var type_id := ""
var boss_kind := 0
var attack := 0.0
var defense := 0.0
var speed := 0.0
var radius := BASE_RADIUS
var color := Color.GREEN
var cfg: Dictionary = {}
var _flash := 0.0
var _dying := 0.0
## Der Held (wird beim Spawnen gesetzt; sonst einmal gesucht).
var target: Hero
## Pixel pro Meter, einmal gelesen statt jedes Bild.
var meter: float = float(DataDB.get_value("meter_px"))
var _redraw := false

func setup(p_type: String, wave: int, p_boss_kind: int) -> void:
	type_id = p_type
	boss_kind = p_boss_kind
	cfg = DataDB.get_value("enemies." + p_type)
	health.reset(CombatMath.enemy_hp(wave, float(cfg["hp_mult"])) * CombatMath.boss_hp_mult(p_boss_kind))
	attack = CombatMath.enemy_atk(wave, float(cfg["atk_mult"])) * CombatMath.boss_atk_mult(p_boss_kind)
	speed = float(cfg["speed_px"])
	radius = BASE_RADIUS * [1.0, 1.8, 2.5][p_boss_kind]
	if not health.died.is_connected(_on_died):
		health.died.connect(_on_died)
		health.changed.connect(func(_h, _m):
			_flash = 0.1
			_redraw = true)
	add_to_group("enemy")

func is_boss() -> bool:
	return boss_kind > 0

func hero() -> Hero:
	if not is_instance_valid(target):
		target = get_tree().get_first_node_in_group("hero") as Hero
	return target

## Muss neu gezeichnet werden? (Nur bei Treffer-Blitz, Sterben oder Zustandswechsel – spart Rechenzeit.)
func needs_redraw() -> bool:
	return _redraw or _flash > 0.0 or _dying > 0.0

func mark_redraw() -> void:
	_redraw = true

func _on_died() -> void:
	remove_from_group("enemy")
	killed.emit(self)
	_dying = 0.25

func _physics_process(delta: float) -> void:
	if needs_redraw():
		queue_redraw()
		_redraw = _flash > 0.0  # einmal nach dem Blitz noch normal zeichnen
	if _flash > 0.0:
		_flash -= delta
	if _dying > 0.0:
		_dying -= delta
		scale = Vector2.ONE * maxf(_dying / 0.25, 0.01)
		if _dying <= 0.0:
			queue_free()
		return
	var h := hero()
	if h == null or h.health.is_dead():
		return
	behave(delta, h)
	_separate()
	position = position.clamp(h.arena_rect.position + Vector2.ONE * radius, h.arena_rect.end - Vector2.ONE * radius)

## Wird von den Gegnertypen überschrieben.
func behave(_delta: float, _h: Hero) -> void:
	pass

func move_towards(target: Vector2, spd: float, delta: float) -> void:
	position += (target - position).normalized() * spd * delta

func _separate() -> void:
	for o in get_tree().get_nodes_in_group("enemy"):
		if o == self:
			continue
		var diff := position - (o as Enemy).position
		var min_d := radius + (o as Enemy).radius
		if absf(diff.x) >= min_d or absf(diff.y) >= min_d:
			continue  # schneller Vorab-Test
		var d := diff.length()
		if d > 0.01 and d < min_d:
			position += diff / d * (min_d - d) * 0.5

func body_color() -> Color:
	return Color.WHITE if _flash > 0.0 else color

func _draw() -> void:
	draw_circle(Vector2.ZERO, radius, body_color())
	draw_arc(Vector2.ZERO, radius, 0, TAU, 40, Color(0.08, 0.08, 0.15), 4.0 if boss_kind == 0 else 6.0)
	draw_circle(Vector2(-radius * 0.35, -radius * 0.2), radius * 0.15, Color.WHITE)
	draw_circle(Vector2(radius * 0.35, -radius * 0.2), radius * 0.15, Color.WHITE)
	if boss_kind > 0:
		# kleine Krone für Bosse
		var y := -radius - 6
		draw_colored_polygon(PackedVector2Array([Vector2(-14, y), Vector2(-14, y - 14), Vector2(-7, y - 6), Vector2(0, y - 16), Vector2(7, y - 6), Vector2(14, y - 14), Vector2(14, y)]), Color(1, 0.8, 0.1))
