extends Control
## Hauptbildschirm im Mittelalter-Look: Kopfzeile, Seite, Reiter unten
## (Held · Reisen · Base · Fortschritt).

const ARENA := "res://scenes/combat/EndlessArena.tscn"
const TABS := ["Held", "Reisen", "Base", "Fortschritt"]
const TAB_BAR_H := 140.0
const HEADER_H := 120.0

var _pages := {}
var _tab_buttons := {}
var _current := ""
var _title: Label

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
	_title = UiKit.label("", 52, UiKit.GOLD)
	_title.set_anchors_preset(Control.PRESET_FULL_RECT)
	bar.add_child(_title)
	var gold := UiKit.label("Gold: %d" % int(GameState.data["gold"]), 26, UiKit.CREAM)
	gold.horizontal_alignment = HORIZONTAL_ALIGNMENT_RIGHT
	gold.set_anchors_preset(Control.PRESET_FULL_RECT)
	gold.offset_right = -24
	bar.add_child(gold)

func _build_tab_bar() -> void:
	var bar := HBoxContainer.new()
	bar.set_anchors_preset(Control.PRESET_BOTTOM_WIDE)
	bar.offset_top = -TAB_BAR_H
	bar.add_theme_constant_override("separation", 0)
	add_child(bar)
	for t in TABS:
		var b := Button.new()
		b.text = t
		b.toggle_mode = true
		b.size_flags_horizontal = Control.SIZE_EXPAND_FILL
		b.custom_minimum_size = Vector2(0, TAB_BAR_H)
		b.add_theme_font_size_override("font_size", 30)
		b.add_theme_color_override("font_color", UiKit.CREAM.darkened(0.25))
		b.add_theme_color_override("font_pressed_color", UiKit.GOLD)
		b.add_theme_color_override("font_hover_pressed_color", UiKit.GOLD)
		b.add_theme_color_override("font_outline_color", UiKit.OUTLINE)
		b.add_theme_constant_override("outline_size", 8)
		for state in ["normal", "hover", "focus"]:
			b.add_theme_stylebox_override(state, _tab_style(false))
		b.add_theme_stylebox_override("pressed", _tab_style(true))
		b.add_theme_stylebox_override("hover_pressed", _tab_style(true))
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
	sb.content_margin_bottom = 30  # Platz für den Home-Balken des iPhones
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
	var sp := _scroll_page()
	var box: VBoxContainer = sp[1]
	box.add_child(_parchment("Dein Held", "Hier rüstest du später Helm, Brustpanzer, Schulterplatten, Hose, Schuhe, Waffe und Artefakte aus."))
	var grid := GridContainer.new()
	grid.columns = 3
	grid.add_theme_constant_override("h_separation", 16)
	grid.add_theme_constant_override("v_separation", 16)
	for slot in ["Helm", "Brust", "Schultern", "Hose", "Schuhe", "Waffe"]:
		var p := UiKit.panel_box(UiKit.PARCHMENT.darkened(0.1))
		p.custom_minimum_size = Vector2(200, 150)
		var l := UiKit.ink_label(slot + "\n(leer)", 26)
		l.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
		p.add_child(l)
		grid.add_child(p)
	box.add_child(grid)
	box.add_child(_parchment("Artefakte", "3 Plätze – kommen in Phase 4."))
	return sp[0]

func _page_reisen() -> Control:
	var sp := _scroll_page()
	var box: VBoxContainer = sp[1]
	var tower := _parchment("Turm der Wellen", "Endlose Wellen, alle 5 Wellen ein Boss.")
	var rec := int(GameState.data["endless_record"])
	tower.get_child(0).add_child(UiKit.ink_label("Rekord: Welle %d" % rec if rec > 0 else "Noch kein Rekord", 26))
	var go := UiKit.button("Betreten")
	go.name = "WaveTower"
	go.size_flags_horizontal = Control.SIZE_SHRINK_CENTER
	go.pressed.connect(func(): get_tree().change_scene_to_file(ARENA))
	tower.get_child(0).add_child(go)
	box.add_child(tower)
	box.add_child(UiKit.label("Welten", 40, UiKit.GOLD))
	var worlds := [["Sonnenwiese", "Stufe 1–10"], ["Pilzwald", "Stufe 10–20"], ["Wüstenruinen", "Stufe 20–30"], ["Frostgipfel", "Stufe 30–40"], ["Vulkanschmiede", "Stufe 40–50"], ["Schattenreich", "Stufe 50–60"]]
	for w in worlds:
		var p := _parchment(w[0], w[1] + " · 10 Dungeons · gesperrt (kommt in Phase 6)")
		p.modulate = Color(1, 1, 1, 0.75)
		box.add_child(p)
	return sp[0]

func _page_base() -> Control:
	var sp := _scroll_page()
	var box: VBoxContainer = sp[1]
	box.add_child(_parchment("Deine Burg", "Baue Farm, Sägewerk, Steinbruch, Mine und Markt, um Ressourcen zu sammeln. Mauern, Türme und Kaserne schützen dich vor Angreifern. Kommt in Phase 5."))
	var threat := _parchment("Bedrohung", "Füllt sich mit der Zeit. Ist der Balken voll, kommt ein Überfall.")
	threat.get_child(0).add_child(UiKit.progress(0, 100, Color("c0392b")))
	box.add_child(threat)
	var grid := GridContainer.new()
	grid.columns = 2
	grid.add_theme_constant_override("h_separation", 16)
	grid.add_theme_constant_override("v_separation", 16)
	for b in ["Rathaus", "Farm", "Sägewerk", "Steinbruch", "Mine", "Markt", "Mauer", "Wachturm"]:
		var p := UiKit.panel_box(UiKit.PARCHMENT.darkened(0.1))
		p.custom_minimum_size = Vector2(310, 110)
		var l := UiKit.ink_label(b + "\nnoch nicht gebaut", 24)
		l.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
		p.add_child(l)
		grid.add_child(p)
	box.add_child(grid)
	return sp[0]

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
