class_name Overlay
extends CanvasLayer
## Einfaches Fenster mit Titel, Textzeilen und Knöpfen im unteren Drittel. Läuft auch, wenn das Spiel pausiert.

signal chosen(id: String)

func _init() -> void:
	layer = 20
	process_mode = Node.PROCESS_MODE_ALWAYS

func build(title: String, lines: Array, buttons: Array) -> Overlay:
	var dim := ColorRect.new()
	dim.color = Color(0, 0, 0, 0.55)
	dim.set_anchors_preset(Control.PRESET_FULL_RECT)
	add_child(dim)
	var box := VBoxContainer.new()
	box.set_anchors_preset(Control.PRESET_FULL_RECT)
	box.add_theme_constant_override("separation", 24)
	add_child(box)
	var spacer := Control.new()
	spacer.size_flags_vertical = Control.SIZE_EXPAND_FILL
	box.add_child(spacer)
	var t := UiKit.label(title, 72, Color(1, 0.85, 0.2))
	t.name = "Title"
	box.add_child(t)
	for line in lines:
		box.add_child(UiKit.label(line, 38))
	var spacer2 := Control.new()
	spacer2.size_flags_vertical = Control.SIZE_EXPAND_FILL
	box.add_child(spacer2)
	for b in buttons:
		var btn := UiKit.button(b[1], b[2] if b.size() > 2 else Color(1, 0.75, 0.2))
		btn.size_flags_horizontal = Control.SIZE_SHRINK_CENTER
		btn.pressed.connect(func(): chosen.emit(b[0]))
		box.add_child(btn)
	var bottom := Control.new()
	bottom.custom_minimum_size = Vector2(0, 90)
	box.add_child(bottom)
	return self

func pulse_title() -> void:
	var t: Label = find_child("Title", true, false)
	t.pivot_offset = t.size / 2
	var tw := create_tween().set_loops()
	tw.tween_property(t, "scale", Vector2(1.12, 1.12), 0.4)
	tw.tween_property(t, "scale", Vector2.ONE, 0.4)
