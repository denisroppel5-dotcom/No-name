class_name UiKit
## Kleine Helfer für einheitliche Comic-Optik der Platzhalter-UI.

const OUTLINE := Color(0.08, 0.08, 0.15)

static func label(text: String, size: int, color := Color.WHITE) -> Label:
	var l := Label.new()
	l.text = text
	l.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	l.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
	l.add_theme_font_size_override("font_size", size)
	l.add_theme_color_override("font_color", color)
	l.add_theme_color_override("font_outline_color", OUTLINE)
	l.add_theme_constant_override("outline_size", maxi(size / 5, 4))
	return l

static func button(text: String, color := Color(1, 0.75, 0.2)) -> Button:
	var b := Button.new()
	b.text = text
	b.custom_minimum_size = Vector2(420, 110)
	b.add_theme_font_size_override("font_size", 44)
	b.add_theme_color_override("font_color", Color.WHITE)
	b.add_theme_color_override("font_outline_color", OUTLINE)
	b.add_theme_constant_override("outline_size", 10)
	for state in ["normal", "hover", "pressed", "focus"]:
		var sb := StyleBoxFlat.new()
		sb.bg_color = color.darkened(0.15) if state == "pressed" else color
		sb.set_corner_radius_all(28)
		sb.set_border_width_all(6)
		sb.border_color = OUTLINE
		b.add_theme_stylebox_override(state, sb)
	return b

static func panel_box(color := Color(0.2, 0.25, 0.45, 0.92)) -> PanelContainer:
	var p := PanelContainer.new()
	var sb := StyleBoxFlat.new()
	sb.bg_color = color
	sb.set_corner_radius_all(32)
	sb.set_border_width_all(6)
	sb.border_color = OUTLINE
	sb.set_content_margin_all(40)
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
