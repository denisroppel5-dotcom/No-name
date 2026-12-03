extends Control
## Startbildschirm: Titel, Rekord, Spielen-Knopf unten.

const ARENA := "res://scenes/combat/EndlessArena.tscn"

func _ready() -> void:
	var box := VBoxContainer.new()
	box.set_anchors_preset(Control.PRESET_FULL_RECT)
	box.add_theme_constant_override("separation", 24)
	add_child(box)
	var top := Control.new()
	top.custom_minimum_size = Vector2(0, 220)
	box.add_child(top)
	box.add_child(UiKit.label("NO NAME", 110, Color(1, 0.85, 0.2)))
	var rec := int(GameState.data["endless_record"])
	var rec_text := "Rekord: Welle %d" % rec if rec > 0 else "Noch kein Rekord"
	box.add_child(UiKit.label(rec_text, 40))
	box.add_child(UiKit.label("Gold: %d" % int(GameState.data["gold"]), 32, Color(1, 0.9, 0.5)))
	var spacer := Control.new()
	spacer.size_flags_vertical = Control.SIZE_EXPAND_FILL
	box.add_child(spacer)
	var play := UiKit.button("SPIELEN", Color(0.3, 0.8, 0.4))
	play.size_flags_horizontal = Control.SIZE_SHRINK_CENTER
	play.pressed.connect(func(): get_tree().change_scene_to_file(ARENA))
	box.add_child(play)
	var v := UiKit.label("v0.1 · Godot " + Engine.get_version_info().string, 18)
	box.add_child(v)
	var bottom := Control.new()
	bottom.custom_minimum_size = Vector2(0, 60)
	box.add_child(bottom)
