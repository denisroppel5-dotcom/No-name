class_name HeroPage
extends Control
## Reiter Held: der Held groß in der Mitte, Ausrüstungsplätze links und rechts, Werte darunter.

const LEFT := ["Helm", "Schultern", "Brust"]
const RIGHT := ["Waffe", "Hose", "Schuhe"]

func _ready() -> void:
	var v := VBoxContainer.new()
	v.set_anchors_preset(Control.PRESET_FULL_RECT)
	v.add_theme_constant_override("separation", 12)
	add_child(v)
	var row := HBoxContainer.new()
	row.size_flags_vertical = Control.SIZE_EXPAND_FILL
	row.add_theme_constant_override("separation", 8)
	v.add_child(row)
	row.add_child(_slot_column(LEFT))
	var doll := HeroDoll.new()
	doll.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	row.add_child(doll)
	row.add_child(_slot_column(RIGHT))
	var stats := UiKit.panel_box()
	var sv := VBoxContainer.new()
	stats.add_child(sv)
	var hp := int(DataDB.get_value("hero.base_hp"))
	var atk := int(DataDB.get_value("weapons.sword.attack"))
	sv.add_child(UiKit.ink_label("Lebenspunkte %d   ·   Angriff %d   ·   Krit %d %%" % [hp, atk, roundi(float(DataDB.get_value("hero.crit_chance")) * 100)], 24))
	var art := HBoxContainer.new()
	art.alignment = BoxContainer.ALIGNMENT_CENTER
	art.add_theme_constant_override("separation", 14)
	var art_l := UiKit.ink_label("Artefakte:", 24)
	art_l.autowrap_mode = TextServer.AUTOWRAP_OFF
	art.add_child(art_l)
	for i in 3:
		art.add_child(_slot_box("", 70))
	sv.add_child(art)
	v.add_child(stats)

func _slot_column(names: Array) -> VBoxContainer:
	var col := VBoxContainer.new()
	col.alignment = BoxContainer.ALIGNMENT_CENTER
	col.add_theme_constant_override("separation", 14)
	for n in names:
		col.add_child(_slot_box(n, 130))
	return col

func _slot_box(label: String, s: float) -> PanelContainer:
	var p := PanelContainer.new()
	p.custom_minimum_size = Vector2(s, s)
	var sb := StyleBoxFlat.new()
	sb.bg_color = UiKit.WOOD_DARK
	sb.set_border_width_all(4)
	sb.border_color = UiKit.GOLD.darkened(0.4)
	sb.set_corner_radius_all(12)
	p.add_theme_stylebox_override("panel", sb)
	if label != "":
		var l := UiKit.label(label + "\nleer", 20, UiKit.CREAM.darkened(0.3))
		p.add_child(l)
	return p
