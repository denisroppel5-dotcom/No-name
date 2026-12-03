class_name UiKit
## Kleine Helfer für einheitliche Comic-Optik der Platzhalter-UI.

const OUTLINE := Color(0.16, 0.09, 0.04)
# Mittelalter-Palette
const WOOD_DARK := Color("3d2614")
const WOOD := Color("5a3a22")
const LEATHER := Color("7a4a2a")
const PARCHMENT := Color("f1deb4")
const INK := Color("2a1a0e")
const GOLD := Color("e8b33a")
const CREAM := Color("fff3d6")
const IRON := Color("8a8f99")

static func label(text: String, size: int, color := CREAM) -> Label:
	var l := Label.new()
	l.text = text
	l.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	l.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
	l.add_theme_font_size_override("font_size", size)
	l.add_theme_color_override("font_color", color)
	l.add_theme_color_override("font_outline_color", OUTLINE)
	l.add_theme_constant_override("outline_size", maxi(size / 5, 4))
	return l

static func button(text: String, color := LEATHER) -> Button:
	var b := Button.new()
	b.text = text
	b.custom_minimum_size = Vector2(420, 110)
	b.add_theme_font_size_override("font_size", 44)
	b.add_theme_color_override("font_color", CREAM)
	b.add_theme_color_override("font_pressed_color", GOLD)
	b.add_theme_color_override("font_hover_color", CREAM)
	b.add_theme_color_override("font_focus_color", CREAM)
	b.add_theme_color_override("font_outline_color", OUTLINE)
	b.add_theme_constant_override("outline_size", 10)
	for state in ["normal", "hover", "pressed", "focus"]:
		var sb := StyleBoxFlat.new()
		sb.bg_color = color.darkened(0.15) if state == "pressed" else color
		sb.set_corner_radius_all(14)
		sb.set_border_width_all(6)
		sb.border_color = GOLD.darkened(0.35) if state != "pressed" else GOLD
		sb.shadow_color = Color(0, 0, 0, 0.35)
		sb.shadow_size = 0 if state == "pressed" else 6
		sb.shadow_offset = Vector2(0, 4)
		b.add_theme_stylebox_override(state, sb)
	return b

static func panel_box(color := PARCHMENT) -> PanelContainer:
	var p := PanelContainer.new()
	var sb := StyleBoxFlat.new()
	sb.bg_color = color
	sb.set_corner_radius_all(10)
	sb.set_border_width_all(6)
	sb.border_color = WOOD_DARK
	sb.set_content_margin_all(24)
	p.add_theme_stylebox_override("panel", sb)
	return p

## Liest einen Zahl-Parameter aus der Web-Adresse (z. B. ?wave=50). Sonst default.
static func url_int(name: String, default: int) -> int:
	if not OS.has_feature("web"):
		return default
	var v: Variant = JavaScriptBridge.eval("new URLSearchParams(window.location.search).get('%s')" % name, true)
	if v == null or str(v) == "" or not str(v).is_valid_int():
		return default
	return int(str(v))

## Holzbrett-Hintergrund mit Maserung (für Control._draw).
static func draw_wood(ci: CanvasItem, rect: Rect2) -> void:
	ci.draw_rect(rect, WOOD)
	var plank := 96.0
	var y := rect.position.y
	var i := 0
	while y < rect.end.y:
		var c := WOOD if i % 2 == 0 else WOOD.darkened(0.06)
		ci.draw_rect(Rect2(rect.position.x, y, rect.size.x, plank), c)
		ci.draw_line(Vector2(rect.position.x, y), Vector2(rect.end.x, y), WOOD_DARK, 3.0)
		for k in 3:
			var gy := y + 22 + k * 24 + (i * 7) % 11
			ci.draw_line(Vector2(rect.position.x + 30 + (i * 53) % 90, gy), Vector2(rect.position.x + 260 + (i * 97) % 300, gy), WOOD.darkened(0.12), 2.0)
		y += plank
		i += 1

## Pergament-Text (dunkle Tinte statt heller Schrift).
static func ink_label(text: String, size: int) -> Label:
	var l := label(text, size, INK)
	l.add_theme_constant_override("outline_size", 0)
	l.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
	return l

static func progress(value: float, max_value: float, color := GOLD) -> ProgressBar:
	var b := ProgressBar.new()
	b.show_percentage = false
	b.max_value = max_value
	b.value = value
	b.custom_minimum_size = Vector2(0, 28)
	var bg := StyleBoxFlat.new()
	bg.bg_color = WOOD_DARK
	bg.set_corner_radius_all(8)
	bg.set_border_width_all(3)
	bg.border_color = INK
	var fg := StyleBoxFlat.new()
	fg.bg_color = color
	fg.set_corner_radius_all(8)
	b.add_theme_stylebox_override("background", bg)
	b.add_theme_stylebox_override("fill", fg)
	return b
