class_name CastleView
extends Control
## Gezeichnete Burg. Gebäude erscheinen mit ihrer Stufe; nicht gebaute als Bauplatz. Tippen wählt ein Gebäude.

signal building_tapped(id: String)

## Position (Anteil der Fläche) und Grundgröße jedes Gebäudes.
const SPOTS := {
	"rathaus": [Vector2(0.5, 0.52), 1.0],
	"mauer": [Vector2(0.5, 0.72), 1.0],
	"wachturm": [Vector2(0.17, 0.66), 0.9],
	"saegewerk": [Vector2(0.15, 0.36), 0.8],
	"mine": [Vector2(0.84, 0.36), 0.85],
	"farm": [Vector2(0.2, 0.95), 0.85],
	"markt": [Vector2(0.52, 0.95), 0.85],
	"steinbruch": [Vector2(0.84, 0.95), 0.85],
}

var state: Dictionary
var selected := ""

func _ready() -> void:
	mouse_filter = Control.MOUSE_FILTER_STOP

func spot(id: String) -> Vector2:
	return SPOTS[id][0] * size

func _gui_input(event: InputEvent) -> void:
	var pos := Vector2.INF
	if event is InputEventScreenTouch and not event.pressed:
		pos = event.position
	elif event is InputEventMouseButton and event.button_index == MOUSE_BUTTON_LEFT and not event.pressed:
		pos = event.position
	if pos == Vector2.INF:
		return
	var best := ""
	var best_d := 110.0
	for id in SPOTS:
		var d := pos.distance_to(spot(id) + Vector2(0, -40))
		if d < best_d:
			best_d = d
			best = id
	if best != "":
		building_tapped.emit(best)

func _draw() -> void:
	var w := size.x
	var h := size.y
	# Himmel (warmer Abend) und Hügel
	draw_rect(Rect2(0, 0, w, h), Color("f2c98a"))
	draw_rect(Rect2(0, 0, w, h * 0.25), Color("f6dcaa"))
	Art.circle(self, Vector2(w * 0.85, h * 0.1), 26, Color("ffe9a8"), 0.0)
	draw_colored_polygon(PackedVector2Array([Vector2(0, h * 0.3), Vector2(w * 0.3, h * 0.2), Vector2(w * 0.6, h * 0.27), Vector2(w, h * 0.18), Vector2(w, h), Vector2(0, h)]), Color("8cc260"))
	draw_colored_polygon(PackedVector2Array([Vector2(0, h * 0.45), Vector2(w * 0.5, h * 0.4), Vector2(w, h * 0.46), Vector2(w, h), Vector2(0, h)]), Art.GRASS)
	# Weg
	draw_colored_polygon(PackedVector2Array([Vector2(w * 0.44, h), Vector2(w * 0.47, h * 0.55), Vector2(w * 0.53, h * 0.55), Vector2(w * 0.58, h)]), Color("caa36e"))
	for i in 6:
		Art.tree(self, Vector2(w * (0.04 + i * 0.19), h * 0.22 + (i % 2) * 14), 0.7, Color("4f9a40"))
	# Gebäude von hinten nach vorne
	var ids := SPOTS.keys()
	ids.sort_custom(func(a, b): return spot(a).y < spot(b).y)
	for id in ids:
		_draw_building(id)

func _draw_building(id: String) -> void:
	var lvl := Economy.level(state, id)
	var c := spot(id)
	var s: float = SPOTS[id][1] * (0.85 + 0.03 * lvl)
	if id == selected:
		draw_circle(c + Vector2(0, -6), 75 * s, Color(1, 0.85, 0.3, 0.45))
	if lvl > 0:
		Art.building(self, id, c, s)
		if id == "wachturm":
			Art.building(self, id, Vector2(size.x - c.x, c.y), s)
	else:
		# Bauplatz: gestrichelter Umriss mit Plus
		draw_arc(c + Vector2(0, -30), 42, 0, TAU, 24, Color(1, 1, 1, 0.75), 4.0)
		draw_line(c + Vector2(-14, -30), c + Vector2(14, -30), Color(1, 1, 1, 0.85), 6.0)
		draw_line(c + Vector2(0, -44), c + Vector2(0, -16), Color(1, 1, 1, 0.85), 6.0)
	# Stufen-Abzeichen
	var badge := c + Vector2(48 * s, -12)
	Art.circle(self, badge, 17, Art.GOLD if lvl > 0 else Color("9a8f80"), 3.0)
	var font := ThemeDB.fallback_font
	var txt := str(lvl)
	var ts := font.get_string_size(txt, HORIZONTAL_ALIGNMENT_CENTER, -1, 22)
	draw_string(font, badge + Vector2(-ts.x / 2, 8), txt, HORIZONTAL_ALIGNMENT_LEFT, -1, 22, Art.OUT)
