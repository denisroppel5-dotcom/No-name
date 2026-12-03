extends Control
## Hauptbildschirm im Mittelalter-Look: Kopfzeile, Seite, Reiter unten
## (Held · Reisen · Base · Fortschritt).

const ARENA := "res://scenes/combat/EndlessArena.tscn"
const TABS := ["Held", "Reisen", "Base", "Fortschritt"]
const TAB_BAR_H := 104.0
const HEADER_H := 96.0

var _pages := {}
var _tab_buttons := {}
var _current := ""
var _title: Label
var _gold_label: Label

func _ready() -> void:
	set_anchors_preset(Control.PRESET_FULL_RECT)
	_build_header()
	var content := Control.new()
	content.set_anchors_preset(Control.PRESET_FULL_RECT)
	content.offset_top = HEADER_H
	content.offset_bottom = -TAB_BAR_H
	add_child(content)
	for t in TABS:
		var p: Control = call("_page_" + t.to_lower())
		p.name = "Page_" + t
		p.set_anchors_preset(Control.PRESET_FULL_RECT)
		p.visible = false
		content.add_child(p)
		_pages[t] = p
	_build_tab_bar()
	select_tab("Reisen")
	# Jede Sekunde Gold oben anzeigen, alle 30 s sicherheitshalber speichern
	var t := Timer.new()
	t.wait_time = 1.0
	t.autostart = true
	add_child(t)
	var secs := [0]
	t.timeout.connect(func():
		Economy.tick(GameState.data, int(Time.get_unix_time_from_system()))
		refresh_header()
		secs[0] += 1
		if secs[0] % 30 == 0:
			SaveSystem.save())

func _draw() -> void:
	UiKit.draw_wood(self, Rect2(Vector2.ZERO, size))

func tab_names() -> Array:
	return TABS.duplicate()

func current_tab() -> String:
	return _current

func page(t: String) -> Control:
	return _pages[t]

func select_tab(t: String) -> void:
	_current = t
	for k in TABS:
		_pages[k].visible = k == t
		var b: Button = _tab_buttons.get(k)
		if b:
			b.button_pressed = k == t
			var icon: IconBox = b.get_child(0)
			icon.color = UiKit.GOLD if k == t else UiKit.PARCHMENT.darkened(0.35)
			icon.queue_redraw()
	if _title:
		_title.text = t

# --- Aufbau -----------------------------------------------------------------

func _build_header() -> void:
	var bar := Panel.new()
	bar.set_anchors_preset(Control.PRESET_TOP_WIDE)
	bar.offset_bottom = HEADER_H
	var sb := StyleBoxFlat.new()
	sb.bg_color = UiKit.WOOD_DARK
	sb.border_width_bottom = 6
	sb.border_color = UiKit.GOLD.darkened(0.35)
	bar.add_theme_stylebox_override("panel", sb)
	add_child(bar)
	_title = UiKit.label("", 44, UiKit.GOLD)
	_title.set_anchors_preset(Control.PRESET_FULL_RECT)
	bar.add_child(_title)
	var gold := UiKit.label("", 26, UiKit.CREAM)
	gold.name = "GoldLabel"
	_gold_label = gold
	gold.horizontal_alignment = HORIZONTAL_ALIGNMENT_RIGHT
	gold.set_anchors_preset(Control.PRESET_FULL_RECT)
	gold.offset_right = -24
	bar.add_child(gold)
	refresh_header()

## Gold oben aktualisieren (der Markt produziert laufend).
func refresh_header() -> void:
	_gold_label.text = "Gold: %d" % int(GameState.data["gold"])

func _build_tab_bar() -> void:
	var bar := HBoxContainer.new()
	bar.set_anchors_preset(Control.PRESET_BOTTOM_WIDE)
	bar.offset_top = -TAB_BAR_H
	bar.add_theme_constant_override("separation", 0)
	add_child(bar)
	for t in TABS:
		var b := Button.new()
		b.toggle_mode = true
		b.tooltip_text = t
		b.size_flags_horizontal = Control.SIZE_EXPAND_FILL
		b.custom_minimum_size = Vector2(0, TAB_BAR_H)
		for state in ["normal", "hover", "focus"]:
			b.add_theme_stylebox_override(state, _tab_style(false))
		b.add_theme_stylebox_override("pressed", _tab_style(true))
		b.add_theme_stylebox_override("hover_pressed", _tab_style(true))
		var icon := IconBox.new()
		icon.kind = "tab"
		icon.id = t
		icon.set_anchors_preset(Control.PRESET_FULL_RECT)
		icon.offset_bottom = -22
		icon.mouse_filter = Control.MOUSE_FILTER_IGNORE
		b.add_child(icon)
		b.pressed.connect(select_tab.bind(t))
		bar.add_child(b)
		_tab_buttons[t] = b

func _tab_style(active: bool) -> StyleBoxFlat:
	var sb := StyleBoxFlat.new()
	sb.bg_color = UiKit.LEATHER if active else UiKit.WOOD_DARK
	sb.border_width_top = 8 if active else 4
	sb.border_width_left = 2
	sb.border_width_right = 2
	sb.border_color = UiKit.GOLD if active else UiKit.GOLD.darkened(0.5)
	sb.content_margin_bottom = 22  # Platz für den Home-Balken des iPhones
	return sb

func _scroll_page() -> Array:
	var scroll := ScrollContainer.new()
	scroll.horizontal_scroll_mode = ScrollContainer.SCROLL_MODE_DISABLED
	var m := MarginContainer.new()
	m.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	for side in ["left", "right", "top", "bottom"]:
		m.add_theme_constant_override("margin_" + side, 28)
	scroll.add_child(m)
	var box := VBoxContainer.new()
	box.add_theme_constant_override("separation", 22)
	m.add_child(box)
	return [scroll, box]

func _parchment(title: String, text: String) -> PanelContainer:
	var p := UiKit.panel_box()
	var v := VBoxContainer.new()
	v.add_theme_constant_override("separation", 10)
	p.add_child(v)
	var t := UiKit.ink_label(title, 36)
	v.add_child(t)
	if text != "":
		v.add_child(UiKit.ink_label(text, 24))
	return p

# --- Seiten -----------------------------------------------------------------

func _page_held() -> Control:
	var m := MarginContainer.new()
	for side in ["left", "right", "top", "bottom"]:
		m.add_theme_constant_override("margin_" + side, 20)
	m.add_child(HeroPage.new())
	return m

func _page_reisen() -> Control:
	var root := Control.new()
	var scroll := ScrollContainer.new()
	scroll.set_anchors_preset(Control.PRESET_FULL_RECT)
	scroll.horizontal_scroll_mode = ScrollContainer.SCROLL_MODE_DISABLED
	root.add_child(scroll)
	var map := WorldMap.new()
	map.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	scroll.add_child(map)
	# Karte startet unten (bei der Burg)
	scroll.ready.connect(func(): scroll.set_deferred("scroll_vertical", 100000))
	visibility_changed.connect(func(): scroll.set_deferred("scroll_vertical", scroll.scroll_vertical))
	# Infofeld unten
	var info := UiKit.panel_box()
	info.set_anchors_preset(Control.PRESET_BOTTOM_WIDE)
	info.offset_left = 16
	info.offset_right = -16
	info.offset_top = -230
	info.offset_bottom = -12
	root.add_child(info)
	var v := VBoxContainer.new()
	v.add_theme_constant_override("separation", 6)
	info.add_child(v)
	var title := UiKit.ink_label("", 34)
	var desc := UiKit.ink_label("", 22)
	var go := UiKit.button("Betreten", Color("4f7a2e"))
	go.name = "WaveTower"
	go.custom_minimum_size = Vector2(300, 76)
	go.size_flags_horizontal = Control.SIZE_SHRINK_CENTER
	go.pressed.connect(func(): get_tree().change_scene_to_file(ARENA))
	v.add_child(title)
	v.add_child(desc)
	v.add_child(go)
	var show_place := func(id: String):
		if id == "turm" or id == "heimat":
			var rec := int(GameState.data["endless_record"])
			title.text = "Turm der Wellen"
			desc.text = "Endlose Wellen, alle 5 Wellen ein Boss. " + ("Rekord: Welle %d" % rec if rec > 0 else "Noch kein Rekord.")
			go.visible = true
		else:
			for w in WorldMap.WORLDS:
				if w["id"] == id:
					title.text = w["name"]
					desc.text = w["desc"] + "\nDungeons öffnen bald."
			go.visible = false
	map.place_tapped.connect(show_place)
	show_place.call("turm")
	return root

func _page_base() -> Control:
	return BasePage.new()

func _page_fortschritt() -> Control:
	var sp := _scroll_page()
	var box: VBoxContainer = sp[1]
	var rec := int(GameState.data["endless_record"])
	var gold := int(GameState.data["gold"])
	var milestones := [
		["wave10", "Welle 10 im Turm", rec, 10],
		["wave25", "Welle 25 im Turm", rec, 25],
		["wave50", "Welle 50 im Turm", rec, 50],
		["gold1000", "1.000 Gold gesammelt", gold, 1000],
	]
	for m in milestones:
		var p := _parchment(m[1], "%d / %d" % [mini(m[2], m[3]), m[3]])
		var bar := UiKit.progress(mini(m[2], m[3]), m[3])
		bar.name = "Milestone_" + m[0]
		p.get_child(0).add_child(bar)
		box.add_child(p)
	box.add_child(_parchment("Bald mehr", "Artefakte, Base-Stufen, Dungeons … kommen mit den nächsten Phasen."))
	return sp[0]
