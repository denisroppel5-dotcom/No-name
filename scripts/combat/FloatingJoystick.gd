class_name FloatingJoystick
extends Control
## Schwebender Joystick: erscheint dort, wo der Daumen im unteren Bereich aufsetzt.
## Folgt nur dem ersten Finger, weitere Finger werden ignoriert.

signal direction_changed(dir: Vector2)

const RADIUS := 90.0
const DEAD_ZONE := 0.15
const ACTIVE_AREA := 0.45  # unterer Anteil des Bildschirms

## Nur für Tests: feste Bildschirmgröße statt Viewport.
var screen_size_override := Vector2.ZERO

var _finger := -1
var _origin := Vector2.ZERO
var _knob := Vector2.ZERO
var _dir := Vector2.ZERO

func _ready() -> void:
	set_anchors_preset(Control.PRESET_FULL_RECT)
	mouse_filter = Control.MOUSE_FILTER_IGNORE

func _input(event: InputEvent) -> void:
	handle_input(event)

func _notification(what: int) -> void:
	# Während der Pause kommt das Loslassen nicht an – deshalb zurücksetzen.
	if what == NOTIFICATION_PAUSED:
		_finger = -1
		_set_dir(Vector2.ZERO)
		queue_redraw()

func get_direction() -> Vector2:
	return _dir

func _screen_size() -> Vector2:
	if screen_size_override != Vector2.ZERO:
		return screen_size_override
	return get_viewport_rect().size

func handle_input(event: InputEvent) -> void:
	if event is InputEventScreenTouch:
		var t := event as InputEventScreenTouch
		if t.pressed and _finger == -1:
			if t.position.y >= _screen_size().y * (1.0 - ACTIVE_AREA):
				_finger = t.index
				_origin = t.position
				_knob = t.position
				_set_dir(Vector2.ZERO)
		elif not t.pressed and t.index == _finger:
			_finger = -1
			_set_dir(Vector2.ZERO)
	elif event is InputEventScreenDrag:
		var d := event as InputEventScreenDrag
		if d.index != _finger:
			return
		var offset := (d.position - _origin).limit_length(RADIUS)
		_knob = _origin + offset
		var v := offset / RADIUS
		_set_dir(Vector2.ZERO if v.length() < DEAD_ZONE else v)
	queue_redraw()

func _set_dir(v: Vector2) -> void:
	if v != _dir:
		_dir = v
		direction_changed.emit(v)

func _draw() -> void:
	if _finger == -1:
		return
	draw_circle(_origin, RADIUS, Color(1, 1, 1, 0.18))
	draw_arc(_origin, RADIUS, 0, TAU, 48, Color(0.1, 0.1, 0.2, 0.6), 4.0)
	draw_circle(_knob, 38, Color(1, 1, 1, 0.75))
	draw_arc(_knob, 38, 0, TAU, 32, Color(0.1, 0.1, 0.2, 0.9), 4.0)
