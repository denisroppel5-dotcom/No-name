extends Enemy
## Wildschwein: läuft langsam, warnt kurz (rot) und stürmt dann geradeaus.

enum State { WALK, WARN, CHARGE }
var _state := State.WALK
var _t := 0.0
var _dir := Vector2.ZERO
var _hit_this_charge := false

func _ready() -> void:
	color = Color(0.6, 0.4, 0.25)
	_t = randf_range(1.0, float(cfg.get("charge_cd_s", 3.0)) if cfg else 3.0)

func behave(delta: float, h: Hero) -> void:
	_t -= delta
	match _state:
		State.WALK:
			move_towards(h.position, speed, delta)
			if _t <= 0.0:
				_state = State.WARN
				_t = 0.6
		State.WARN:
			if _t <= 0.0:
				_state = State.CHARGE
				_dir = (h.position - position).normalized()
				_t = 0.8
				_hit_this_charge = false
		State.CHARGE:
			position += _dir * float(cfg["charge_speed_px"]) * delta
			if not _hit_this_charge and position.distance_to(h.position) < radius + Hero.RADIUS:
				h.hurt(attack)
				_hit_this_charge = true
			if _t <= 0.0:
				_state = State.WALK
				_t = float(cfg["charge_cd_s"])

func body_color() -> Color:
	if _state == State.WARN and _flash <= 0.0:
		return Color(1, 0.2, 0.2)
	return super.body_color()
