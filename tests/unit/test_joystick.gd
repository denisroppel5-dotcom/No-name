extends GutTest

var js: FloatingJoystick

func before_each() -> void:
	js = FloatingJoystick.new()
	js.screen_size_override = Vector2(720, 1280)
	add_child_autofree(js)

func _touch(i: int, pos: Vector2, pressed: bool) -> void:
	var e := InputEventScreenTouch.new()
	e.index = i
	e.position = pos
	e.pressed = pressed
	js.handle_input(e)

func _drag(i: int, pos: Vector2) -> void:
	var e := InputEventScreenDrag.new()
	e.index = i
	e.position = pos
	js.handle_input(e)

func test_second_finger_ignored() -> void:
	_touch(0, Vector2(360, 1100), true)
	_drag(0, Vector2(460, 1100))
	_touch(1, Vector2(100, 1000), true)
	_drag(1, Vector2(100, 1200))
	assert_gt(js.get_direction().x, 0.9)

func test_dead_zone() -> void:
	_touch(0, Vector2(360, 1100), true)
	_drag(0, Vector2(365, 1100))
	assert_eq(js.get_direction(), Vector2.ZERO)

func test_touch_upper_area_ignored() -> void:
	_touch(0, Vector2(360, 200), true)
	_drag(0, Vector2(460, 200))
	assert_eq(js.get_direction(), Vector2.ZERO)

func test_release_resets() -> void:
	_touch(0, Vector2(360, 1100), true)
	_drag(0, Vector2(460, 1100))
	_touch(0, Vector2(460, 1100), false)
	assert_eq(js.get_direction(), Vector2.ZERO)
