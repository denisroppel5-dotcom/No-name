class_name BasePage
extends Control
## Reiter Base: Ressourcenleiste, gezeichnete Burg, Gebäude-Reiter unten, Details mit "Verbessern".

var _castle: CastleView
var _res_labels := {}
var _tabs := {}
var _selected := "rathaus"
var _title: Label
var _info: Label
var _prod: Label
var _cost_box: HBoxContainer
var _upgrade: Button
var _reason: Label

func _ready() -> void:
	var v := VBoxContainer.new()
	v.set_anchors_preset(Control.PRESET_FULL_RECT)
	v.add_theme_constant_override("separation", 0)
	add_child(v)
	v.add_child(_resource_bar())
	_castle = CastleView.new()
	_castle.state = GameState.data
	_castle.size_flags_vertical = Control.SIZE_EXPAND_FILL
	_castle.custom_minimum_size = Vector2(0, 420)
	_castle.building_tapped.connect(select_building)
	v.add_child(_castle)
	v.add_child(_detail_panel())
	v.add_child(_building_tab_bar())
	select_building(_selected)
	var t := Timer.new()
	t.wait_time = 1.0
	t.autostart = true
	t.timeout.connect(_refresh)
	add_child(t)

func building_tabs() -> Array:
	return _tabs.keys()

func selected() -> String:
	return _selected

func upgrade_button() -> Button:
	return _upgrade

func select_building(id: String) -> void:
	_selected = id
	_castle.selected = id
	for k in _tabs:
		_tabs[k].button_pressed = k == id
	_refresh()

func press_upgrade() -> void:
	if Economy.upgrade(GameState.data, _selected):
		SaveSystem.save()
	_refresh()

# --- Aufbau ---

func _resource_bar() -> Control:
	var bar := PanelContainer.new()
	var sb := StyleBoxFlat.new()
	sb.bg_color = UiKit.WOOD_DARK
	sb.set_content_margin_all(8)
	bar.add_theme_stylebox_override("panel", sb)
	var h := HBoxContainer.new()
	h.alignment = BoxContainer.ALIGNMENT_CENTER
	h.add_theme_constant_override("separation", 6)
	bar.add_child(h)
	for res in ["food", "wood", "stone", "ore", "gold"]:
		var chip := HBoxContainer.new()
		chip.size_flags_horizontal = Control.SIZE_EXPAND_FILL
		var icon := IconBox.new()
		icon.kind = "res"
		icon.id = res
		icon.custom_minimum_size = Vector2(40, 40)
		chip.add_child(icon)
		var l := UiKit.label("0", 24)
		chip.add_child(l)
		_res_labels[res] = l
		h.add_child(chip)
	return bar

func _detail_panel() -> Control:
	var p := UiKit.panel_box()
	var v := VBoxContainer.new()
	v.add_theme_constant_override("separation", 6)
	p.add_child(v)
	_title = UiKit.ink_label("", 34)
	v.add_child(_title)
	_info = UiKit.ink_label("", 20)
	v.add_child(_info)
	_prod = UiKit.ink_label("", 22)
	v.add_child(_prod)
	var row := HBoxContainer.new()
	row.add_theme_constant_override("separation", 12)
	_cost_box = HBoxContainer.new()
	_cost_box.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	_cost_box.add_theme_constant_override("separation", 10)
	row.add_child(_cost_box)
	_upgrade = UiKit.button("Verbessern", Color("4f7a2e"))
	_upgrade.custom_minimum_size = Vector2(240, 80)
	_upgrade.add_theme_font_size_override("font_size", 32)
	_upgrade.pressed.connect(press_upgrade)
	row.add_child(_upgrade)
	v.add_child(row)
	_reason = UiKit.ink_label("", 20)
	_reason.add_theme_color_override("font_color", Color("8e2b1e"))
	v.add_child(_reason)
	return p

func _building_tab_bar() -> Control:
	var scroll := ScrollContainer.new()
	scroll.custom_minimum_size = Vector2(0, 120)
	scroll.vertical_scroll_mode = ScrollContainer.SCROLL_MODE_DISABLED
	var h := HBoxContainer.new()
	h.add_theme_constant_override("separation", 6)
	scroll.add_child(h)
	for id in Economy.order():
		var b := Button.new()
		b.toggle_mode = true
		b.custom_minimum_size = Vector2(112, 112)
		for st in ["normal", "hover", "focus"]:
			b.add_theme_stylebox_override(st, _tile_style(false))
		b.add_theme_stylebox_override("pressed", _tile_style(true))
		b.add_theme_stylebox_override("hover_pressed", _tile_style(true))
		var icon := IconBox.new()
		icon.kind = "building"
		icon.id = id
		icon.set_anchors_preset(Control.PRESET_FULL_RECT)
		icon.offset_bottom = -26
		icon.mouse_filter = Control.MOUSE_FILTER_IGNORE
		b.add_child(icon)
		var l := UiKit.label(Economy.building(id)["name"], 17)
		l.set_anchors_preset(Control.PRESET_BOTTOM_WIDE)
		l.offset_top = -28
		l.mouse_filter = Control.MOUSE_FILTER_IGNORE
		b.add_child(l)
		b.pressed.connect(select_building.bind(id))
		h.add_child(b)
		_tabs[id] = b
	return scroll

func _tile_style(active: bool) -> StyleBoxFlat:
	var sb := StyleBoxFlat.new()
	sb.bg_color = UiKit.LEATHER if active else UiKit.WOOD_DARK
	sb.set_border_width_all(4 if active else 2)
	sb.border_color = UiKit.GOLD if active else UiKit.GOLD.darkened(0.5)
	sb.set_corner_radius_all(10)
	return sb

# --- Aktualisieren ---

func _refresh() -> void:
	var s := GameState.data
	Economy.tick(s, int(Time.get_unix_time_from_system()))
	var cap := Economy.storage_cap(s)
	for res in _res_labels:
		var val := float(s["gold"]) if res == "gold" else float(s["resources"].get(res, 0.0))
		_res_labels[res].text = _short(val)
		_res_labels[res].add_theme_color_override("font_color", Color("ff9a7a") if res != "gold" and val >= cap else UiKit.CREAM)
	var id := _selected
	var b := Economy.building(id)
	var lvl := Economy.level(s, id)
	_title.text = "%s – Stufe %d" % [b["name"], lvl]
	_info.text = b["info"]
	var now := Economy.production_per_hour(id, lvl)
	var nxt := Economy.production_per_hour(id, lvl + 1)
	if id == "rathaus":
		_prod.text = "Lager: %d pro Rohstoff" % cap
	elif b.has("defense"):
		_prod.text = "Verteidigung der Burg: %d" % Economy.defense(s)
	elif not nxt.is_empty():
		var res: String = nxt.keys()[0]
		_prod.text = "%s pro Stunde: %d > %d" % [Economy.RES_NAMES[res], roundi(now.get(res, 0.0)), roundi(nxt[res])]
	else:
		_prod.text = ""
	for c in _cost_box.get_children():
		c.queue_free()
	var check := Economy.can_upgrade(s, id)
	if lvl < int(Economy.cfg()["max_level"]):
		var cost := Economy.upgrade_cost(id, lvl + 1)
		for res in cost:
			var icon := IconBox.new()
			icon.kind = "res"
			icon.id = res
			icon.custom_minimum_size = Vector2(32, 32)
			_cost_box.add_child(icon)
			var l := UiKit.ink_label(_short(cost[res]), 22)
			l.autowrap_mode = TextServer.AUTOWRAP_OFF
			if float(s["resources"].get(res, 0.0)) < float(cost[res]):
				l.add_theme_color_override("font_color", Color("8e2b1e"))
			_cost_box.add_child(l)
	_upgrade.text = "Bauen" if lvl == 0 else "Verbessern"
	_upgrade.disabled = not check["ok"]
	_upgrade.modulate = Color(1, 1, 1, 1.0 if check["ok"] else 0.5)
	_reason.text = check["reason"]
	_castle.queue_redraw()

static func _short(v: float) -> String:
	if v >= 10000:
		return "%.1fk" % (v / 1000.0)
	return str(int(v))
