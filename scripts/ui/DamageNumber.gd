class_name DamageNumber
extends Label
## Schwebende Schadenszahl. Weiß normal, gelb und größer bei Krit.

var _t := 0.0

static func spawn(parent: Node, pos: Vector2, amount: float, crit: bool) -> void:
	var d := DamageNumber.new()
	d.text = str(roundi(amount))
	d.add_theme_font_size_override("font_size", 44 if crit else 30)
	d.add_theme_color_override("font_color", Color(1, 0.85, 0.1) if crit else Color.WHITE)
	d.add_theme_color_override("font_outline_color", UiKit.OUTLINE)
	d.add_theme_constant_override("outline_size", 8)
	d.position = pos + Vector2(randf_range(-20, 10), -50)
	d.z_index = 10
	parent.add_child(d)

func _process(delta: float) -> void:
	_t += delta
	position.y -= 60 * delta
	modulate.a = 1.0 - _t / 0.7
	if _t >= 0.7:
		queue_free()
