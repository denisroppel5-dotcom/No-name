class_name WorldMap
extends Control
## Gemalte Weltkarte (unten Start mit Burg und Turm der Wellen, darüber die 6 Welten).

signal place_tapped(id: String)

const START_H := 300.0
const BAND_H := 360.0
const WORLDS := [
	{"id": "sonnenwiese", "name": "Sonnenwiese", "desc": "Grüne Hügel, Blumen und Windmühlen. Schleime, Wildschweine und Räuber. Stufe 1–10."},
	{"id": "pilzwald", "name": "Pilzwald", "desc": "Riesenpilze und leuchtende Sporen. Spinnen und Waldgeister. Stufe 10–20."},
	{"id": "wuestenruinen", "name": "Wüstenruinen", "desc": "Sand, Pyramiden und Oasen. Skorpione und Mumien. Stufe 20–30."},
	{"id": "frostgipfel", "name": "Frostgipfel", "desc": "Schnee, Eishöhlen und Polarlicht. Eiswölfe und Yetis. Stufe 30–40."},
	{"id": "vulkanschmiede", "name": "Vulkanschmiede", "desc": "Lava, Ketten und Ambosse. Feuerkobolde und Magmagolems. Stufe 40–50."},
	{"id": "schattenreich", "name": "Schattenreich", "desc": "Schwebende Inseln unter violettem Sternenhimmel. Geisterritter. Stufe 50–60."},
]

var _press := Vector2.INF

func _init() -> void:
	custom_minimum_size = Vector2(0, START_H + BAND_H * WORLDS.size())
	mouse_filter = Control.MOUSE_FILTER_PASS

func band_rect(i: int) -> Rect2:
	var y := size.y - START_H - BAND_H * (i + 1)
	return Rect2(0, y, size.x, BAND_H)

func tower_pos() -> Vector2:
	return Vector2(size.x * 0.72, size.y - 70)

func _gui_input(event: InputEvent) -> void:
	var pressed := false
	var pos := Vector2.ZERO
	if event is InputEventScreenTouch:
		pressed = event.pressed
		pos = event.position
	elif event is InputEventMouseButton and event.button_index == MOUSE_BUTTON_LEFT:
		pressed = event.pressed
		pos = event.position
	else:
		return
	if pressed:
		_press = pos
	elif _press != Vector2.INF and pos.distance_to(_press) < 24:
		_press = Vector2.INF
		place_tapped.emit(place_at(pos))

func place_at(pos: Vector2) -> String:
	if pos.distance_to(tower_pos() + Vector2(0, -70)) < 110:
		return "turm"
	for i in WORLDS.size():
		if band_rect(i).has_point(pos):
			return WORLDS[i]["id"]
	return "heimat"

func _draw() -> void:
	var w := size.x
	# Start: Heimat-Burg und Turm der Wellen
	var start := Rect2(0, size.y - START_H, w, START_H)
	draw_rect(start, Color("7fbf55"))
	Art.building(self, "rathaus", Vector2(w * 0.28, size.y - 50), 0.75)
	Art.tower(self, tower_pos(), 1.3)
	_banner(Vector2(w * 0.28, size.y - 30), "Deine Burg", 22)
	_banner(tower_pos() + Vector2(0, 30), "Turm der Wellen", 22)
	for i in WORLDS.size():
		call("_world_" + str(i), band_rect(i))
	# Weg durch alle Welten
	var pts := PackedVector2Array([Vector2(w * 0.5, size.y - 40)])
	for i in WORLDS.size():
		var r := band_rect(i)
		pts.append(Vector2(w * (0.35 if i % 2 == 0 else 0.65), r.end.y - 60))
		pts.append(Vector2(w * (0.65 if i % 2 == 0 else 0.35), r.position.y + 90))
	for k in pts.size() - 1:
		draw_dashed_line(pts[k], pts[k + 1], Color(0.25, 0.15, 0.05, 0.8), 6.0, 16.0)
	for i in WORLDS.size():
		var r := band_rect(i)
		_banner(Vector2(w / 2, r.position.y + 44), WORLDS[i]["name"], 34)
		# Schloss-Symbol: Dungeons kommen später
		var lp := Vector2(w - 60, r.position.y + 44)
		Art.circle(self, lp, 24, Color("3d2614"), 3.0)
		draw_arc(lp + Vector2(0, -8), 9, PI, TAU, 10, Art.GOLD, 4.0)
		draw_rect(Rect2(lp.x - 10, lp.y - 6, 20, 16), Art.GOLD)
		# Trennkante
		draw_line(Vector2(0, r.end.y), Vector2(w, r.end.y), Color(0, 0, 0, 0.35), 4.0)

func _banner(c: Vector2, text: String, fs: int) -> void:
	var font := ThemeDB.fallback_font
	var tw := font.get_string_size(text, HORIZONTAL_ALIGNMENT_LEFT, -1, fs).x
	var r := Rect2(c.x - tw / 2 - 22, c.y - fs * 0.85, tw + 44, fs * 1.4)
	var mid := r.position.y + r.size.y / 2
	Art.poly(self, PackedVector2Array([Vector2(r.position.x - 16, r.position.y), Vector2(r.end.x + 16, r.position.y), Vector2(r.end.x, mid), Vector2(r.end.x + 16, r.end.y), Vector2(r.position.x - 16, r.end.y), Vector2(r.position.x, mid)]), UiKit.PARCHMENT, 3.0)
	draw_string(font, Vector2(c.x - tw / 2, c.y + fs * 0.35), text, HORIZONTAL_ALIGNMENT_LEFT, -1, fs, UiKit.INK)

func _ground(r: Rect2, top: Color, bottom: Color) -> void:
	draw_rect(Rect2(r.position, Vector2(r.size.x, r.size.y / 2)), top)
	draw_rect(Rect2(r.position + Vector2(0, r.size.y / 2), Vector2(r.size.x, r.size.y / 2)), bottom)

func _rng(i: int) -> RandomNumberGenerator:
	var g := RandomNumberGenerator.new()
	g.seed = 1000 + i
	return g

func _world_0(r: Rect2) -> void:  # Sonnenwiese
	_ground(r, Color("9fd36a"), Color("86c454"))
	var g := _rng(0)
	for k in 40:
		var p := r.position + Vector2(g.randf() * r.size.x, 90 + g.randf() * (r.size.y - 100))
		draw_circle(p, 5, [Color("ffffff"), Color("ffd84a"), Color("ff7aa8")][k % 3])
	# Windmühle
	var m := r.position + Vector2(r.size.x * 0.82, r.size.y * 0.8)
	Art.poly(self, PackedVector2Array([m + Vector2(-30, 0), m + Vector2(-20, -100), m + Vector2(20, -100), m + Vector2(30, 0)]), Color("f1deb4"))
	for a in 4:
		var d := Vector2.from_angle(a * PI / 2 + 0.4) * 70
		draw_line(m + Vector2(0, -100), m + Vector2(0, -100) + d, Art.OUT, 10.0)
		draw_line(m + Vector2(0, -100), m + Vector2(0, -100) + d, Art.WOODC, 6.0)
	for k in 4:
		Art.tree(self, r.position + Vector2(60 + k * 120, r.size.y * 0.55 + (k % 2) * 40), 1.0)
	# Schleim
	Art.circle(self, r.position + Vector2(r.size.x * 0.2, r.size.y * 0.85), 18, Color("5ed14a"), 3.0)

func _world_1(r: Rect2) -> void:  # Pilzwald
	_ground(r, Color("2f5d3a"), Color("3a7046"))
	var g := _rng(1)
	for k in 30:
		draw_circle(r.position + Vector2(g.randf() * r.size.x, 80 + g.randf() * (r.size.y - 90)), 3, Color(0.7, 1, 0.8, 0.8))
	for k in 5:
		var p := r.position + Vector2(70 + k * 140, r.size.y * (0.75 + (k % 2) * 0.15))
		var s := 0.8 + (k % 3) * 0.3
		Art.box(self, Rect2(p.x - 10 * s, p.y - 50 * s, 20 * s, 50 * s), Color("efe3c8"), 3.0)
		Art.poly(self, PackedVector2Array([p + Vector2(-50, -45) * s, p + Vector2(-30, -85) * s, p + Vector2(0, -95) * s, p + Vector2(30, -85) * s, p + Vector2(50, -45) * s]), Color("d63a2f"))
		draw_circle(p + Vector2(-18, -70) * s, 7 * s, Color.WHITE)
		draw_circle(p + Vector2(16, -62) * s, 6 * s, Color.WHITE)

func _world_2(r: Rect2) -> void:  # Wüstenruinen
	_ground(r, Color("f0cf86"), Color("e6bd6a"))
	var p := r.position + Vector2(r.size.x * 0.3, r.size.y * 0.85)
	Art.poly(self, PackedVector2Array([p + Vector2(-120, 0), p + Vector2(0, -170), p + Vector2(120, 0)]), Color("d9a84e"))
	Art.poly(self, PackedVector2Array([p + Vector2(0, -170), p + Vector2(120, 0), p + Vector2(40, 0)]), Color("bf8f3a"), 2.0)
	var q := r.position + Vector2(r.size.x * 0.75, r.size.y * 0.8)
	Art.box(self, Rect2(q.x - 8, q.y - 70, 16, 70), Color("4f9a40"), 3.0)
	Art.box(self, Rect2(q.x - 30, q.y - 50, 14, 30), Color("4f9a40"), 3.0)
	Art.box(self, Rect2(q.x + 16, q.y - 60, 14, 26), Color("4f9a40"), 3.0)
	for k in 3:
		Art.box(self, Rect2(r.position.x + 480 + k * 40, r.position.y + r.size.y * 0.55, 22, 60 - k * 15), Color("cdb38a"), 3.0)

func _world_3(r: Rect2) -> void:  # Frostgipfel
	_ground(r, Color("cfe6f5"), Color("eef7fc"))
	for k in 3:
		var p := r.position + Vector2(120 + k * 240, r.size.y * 0.9)
		Art.poly(self, PackedVector2Array([p + Vector2(-140, 0), p + Vector2(0, -210 + (k % 2) * 40), p + Vector2(140, 0)]), Color("8fb3cc"))
		Art.poly(self, PackedVector2Array([p + Vector2(-48, -140 + (k % 2) * 30), p + Vector2(0, -210 + (k % 2) * 40), p + Vector2(48, -140 + (k % 2) * 30)]), Color.WHITE, 3.0)
	var g := _rng(3)
	for k in 30:
		draw_circle(r.position + Vector2(g.randf() * r.size.x, 70 + g.randf() * (r.size.y - 80)), 3, Color.WHITE)

func _world_4(r: Rect2) -> void:  # Vulkanschmiede
	_ground(r, Color("5a2a1e"), Color("3d1d14"))
	var p := r.position + Vector2(r.size.x * 0.5, r.size.y * 0.92)
	Art.poly(self, PackedVector2Array([p + Vector2(-200, 0), p + Vector2(-50, -190), p + Vector2(50, -190), p + Vector2(200, 0)]), Color("4a3a36"))
	Art.poly(self, PackedVector2Array([p + Vector2(-50, -190), p + Vector2(-20, -120), p + Vector2(10, -150), p + Vector2(50, -190)]), Color("ff7a1a"), 3.0)
	draw_line(p + Vector2(-20, -120), p + Vector2(-60, 0), Color("ff9a2a"), 10.0)
	for k in 5:
		draw_circle(p + Vector2(-30 + k * 15, -210 - k * 12), 10 + k * 2, Color(0.3, 0.3, 0.3, 0.6))
	Art.box(self, Rect2(r.position.x + 60, r.position.y + r.size.y * 0.75, 70, 30), Color("5c6670"), 3.0)

func _world_5(r: Rect2) -> void:  # Schattenreich
	_ground(r, Color("2a1745"), Color("3b2160"))
	var g := _rng(5)
	for k in 50:
		draw_circle(r.position + Vector2(g.randf() * r.size.x, 70 + g.randf() * (r.size.y - 80)), 2 + g.randf() * 2, Color(1, 0.95, 0.7, 0.9))
	for k in 3:
		var p := r.position + Vector2(130 + k * 230, r.size.y * (0.6 + (k % 2) * 0.2))
		Art.poly(self, PackedVector2Array([p + Vector2(-80, 0), p + Vector2(80, 0), p + Vector2(30, 60), p + Vector2(0, 90), p + Vector2(-35, 55)]), Color("5a4a7a"))
		draw_rect(Rect2(p.x - 80, p.y - 8, 160, 10), Color("6fae45"))
	Art.circle(self, r.position + Vector2(r.size.x * 0.85, r.size.y * 0.35), 30, Color("b48cff"), 3.0)
