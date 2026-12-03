class_name Art
## Gezeichnete Comic-Grafiken (Platzhalter bis echte Bilder kommen). Alles mit dickem dunklem Umriss.

const OUT := Color("2a1a0e")
const STONE := Color("b8b0a0")
const STONE_D := Color("8e8676")
const ROOF := Color("b5452f")
const WOODC := Color("8a5a32")
const GRASS := Color("6fae45")
const GOLD := Color("e8b33a")

static func poly(ci: CanvasItem, pts: PackedVector2Array, fill: Color, w := 4.0) -> void:
	ci.draw_colored_polygon(pts, fill)
	var closed := pts.duplicate()
	closed.append(pts[0])
	ci.draw_polyline(closed, OUT, w, true)

static func box(ci: CanvasItem, r: Rect2, fill: Color, w := 4.0) -> void:
	poly(ci, PackedVector2Array([r.position, Vector2(r.end.x, r.position.y), r.end, Vector2(r.position.x, r.end.y)]), fill, w)

static func circle(ci: CanvasItem, c: Vector2, rad: float, fill: Color, w := 4.0) -> void:
	ci.draw_circle(c, rad, fill)
	ci.draw_arc(c, rad, 0, TAU, 32, OUT, w, true)

static func crenels(ci: CanvasItem, x0: float, x1: float, y: float, h: float, fill: Color) -> void:
	var n := maxi(int((x1 - x0) / (h * 1.6)), 2)
	var step := (x1 - x0) / n
	for i in n:
		if i % 2 == 0:
			box(ci, Rect2(x0 + i * step, y - h, step, h), fill, 3.0)

static func flag(ci: CanvasItem, base: Vector2, s: float, col := Color("c0392b")) -> void:
	ci.draw_line(base, base + Vector2(0, -40 * s), OUT, 4.0 * s)
	poly(ci, PackedVector2Array([base + Vector2(0, -40 * s), base + Vector2(28 * s, -32 * s), base + Vector2(0, -24 * s)]), col, 3.0)

## Turm mit Zinnen und spitzem Dach.
static func tower(ci: CanvasItem, c: Vector2, s: float, roof := true) -> void:
	var w := 50.0 * s
	var h := 110.0 * s
	box(ci, Rect2(c.x - w / 2, c.y - h, w, h), STONE)
	for i in 3:
		ci.draw_line(Vector2(c.x - w / 2, c.y - h + (i + 1) * h / 4), Vector2(c.x + w / 2, c.y - h + (i + 1) * h / 4), STONE_D, 2.0)
	box(ci, Rect2(c.x - 7 * s, c.y - h * 0.65, 14 * s, 22 * s), OUT, 2.0)
	if roof:
		poly(ci, PackedVector2Array([Vector2(c.x - w / 2 - 8 * s, c.y - h), Vector2(c.x, c.y - h - 55 * s), Vector2(c.x + w / 2 + 8 * s, c.y - h)]), ROOF)
		flag(ci, Vector2(c.x, c.y - h - 55 * s), s * 0.8)
	else:
		crenels(ci, c.x - w / 2, c.x + w / 2, c.y - h, 12 * s, STONE)

static func tree(ci: CanvasItem, c: Vector2, s: float, col := Color("3f8a3a")) -> void:
	box(ci, Rect2(c.x - 5 * s, c.y - 20 * s, 10 * s, 20 * s), WOODC, 3.0)
	circle(ci, c + Vector2(0, -34 * s), 22 * s, col, 3.0)

## --- Gebäude der Burg ---------------------------------------------------------

static func building(ci: CanvasItem, id: String, c: Vector2, s: float) -> void:
	match id:
		"rathaus":
			box(ci, Rect2(c.x - 70 * s, c.y - 90 * s, 140 * s, 90 * s), STONE)
			crenels(ci, c.x - 70 * s, c.x + 70 * s, c.y - 90 * s, 14 * s, STONE)
			tower(ci, c + Vector2(-70 * s, 0), s * 0.9)
			tower(ci, c + Vector2(70 * s, 0), s * 0.9)
			poly(ci, PackedVector2Array([c + Vector2(-20 * s, 0), c + Vector2(-20 * s, -40 * s), c + Vector2(0, -55 * s), c + Vector2(20 * s, -40 * s), c + Vector2(20 * s, 0)]), WOODC)
			flag(ci, c + Vector2(0, -90 * s - 14 * s), s * 1.2, GOLD)
		"farm":
			for i in 3:
				var r := Rect2(c.x - 75 * s + i * 52 * s, c.y - 30 * s, 46 * s, 30 * s)
				box(ci, r, Color("d9b340"), 3.0)
				for k in 4:
					ci.draw_line(Vector2(r.position.x + 6 * s + k * 11 * s, r.end.y - 4 * s), Vector2(r.position.x + 6 * s + k * 11 * s, r.position.y + 6 * s), Color("a8842a"), 2.0)
			box(ci, Rect2(c.x - 30 * s, c.y - 80 * s, 60 * s, 45 * s), Color("b5452f"))
			poly(ci, PackedVector2Array([c + Vector2(-38 * s, -80 * s), c + Vector2(0, -108 * s), c + Vector2(38 * s, -80 * s)]), Color("7a2e20"))
		"saegewerk":
			box(ci, Rect2(c.x - 45 * s, c.y - 55 * s, 90 * s, 55 * s), WOODC)
			poly(ci, PackedVector2Array([c + Vector2(-55 * s, -55 * s), c + Vector2(0, -85 * s), c + Vector2(55 * s, -55 * s)]), Color("6b4226"))
			for i in 3:
				circle(ci, c + Vector2(50 * s + i * 0, -8 * s - i * 14 * s), 8 * s, Color("c49a6c"), 2.0)
			circle(ci, c + Vector2(-50 * s, -40 * s), 18 * s, Color("cfd3da"), 3.0)
		"steinbruch":
			for p in [Vector2(-40, 0), Vector2(0, -8), Vector2(36, 2), Vector2(-15, -40), Vector2(22, -36)]:
				poly(ci, PackedVector2Array([c + (p + Vector2(-22, 0)) * s, c + (p + Vector2(-12, -26)) * s, c + (p + Vector2(14, -30)) * s, c + (p + Vector2(24, 0)) * s]), STONE)
			ci.draw_line(c + Vector2(50, -60) * s, c + Vector2(20, -20) * s, WOODC, 6 * s)
			ci.draw_line(c + Vector2(40, -66) * s, c + Vector2(62, -52) * s, Color("707a85"), 7 * s)
		"mine":
			poly(ci, PackedVector2Array([c + Vector2(-80, 0) * s, c + Vector2(-40, -80) * s, c + Vector2(30, -95) * s, c + Vector2(80, 0) * s]), Color("8a7a66"))
			poly(ci, PackedVector2Array([c + Vector2(-22, 0) * s, c + Vector2(-22, -40) * s, c + Vector2(0, -55) * s, c + Vector2(22, -40) * s, c + Vector2(22, 0) * s]), Color("1e140b"))
			box(ci, Rect2(c.x - 26 * s, c.y - 46 * s, 52 * s, 8 * s), WOODC, 3.0)
			box(ci, Rect2(c.x + 30 * s, c.y - 22 * s, 34 * s, 20 * s), Color("707a85"), 3.0)
			circle(ci, c + Vector2(40, 0) * s, 6 * s, OUT, 1.0)
			circle(ci, c + Vector2(56, 0) * s, 6 * s, OUT, 1.0)
		"markt":
			box(ci, Rect2(c.x - 55 * s, c.y - 40 * s, 110 * s, 40 * s), WOODC)
			for i in 5:
				var col := Color("c0392b") if i % 2 == 0 else Color("f1deb4")
				poly(ci, PackedVector2Array([c + Vector2(-60 + i * 24, -40) * s, c + Vector2(-60 + i * 24, -70) * s, c + Vector2(-36 + i * 24, -70) * s, c + Vector2(-36 + i * 24, -40) * s]), col, 3.0)
			circle(ci, c + Vector2(-25, -50) * s, 9 * s, GOLD, 2.0)
			circle(ci, c + Vector2(20, -50) * s, 9 * s, Color("e07b39"), 2.0)
		"mauer":
			box(ci, Rect2(c.x - 90 * s, c.y - 45 * s, 180 * s, 45 * s), STONE)
			crenels(ci, c.x - 90 * s, c.x + 90 * s, c.y - 45 * s, 14 * s, STONE)
			for i in 4:
				ci.draw_line(Vector2(c.x - 90 * s, c.y - 15 * s - i * 0), Vector2(c.x + 90 * s, c.y - 15 * s), STONE_D, 2.0)
		"wachturm":
			tower(ci, c, s, false)
			flag(ci, c + Vector2(0, -110 * s - 12 * s), s)

## Kleines Symbol eines Gebäudes für die Reiter (in ein Quadrat der Größe size).
static func building_icon(ci: CanvasItem, id: String, center: Vector2, size: float) -> void:
	var scales := {"rathaus": 0.3, "farm": 0.42, "saegewerk": 0.45, "steinbruch": 0.6, "mine": 0.42, "markt": 0.5, "mauer": 0.33, "wachturm": 0.42}
	var lift := {"rathaus": 0.32, "farm": 0.3, "saegewerk": 0.3, "steinbruch": 0.25, "mine": 0.28, "markt": 0.25, "mauer": 0.2, "wachturm": 0.42}
	building(ci, id, center + Vector2(0, size * lift[id]), size / 100.0 * scales[id] * 2.2)

## --- Ressourcen ---------------------------------------------------------------

static func resource_icon(ci: CanvasItem, res: String, c: Vector2, r: float) -> void:
	match res:
		"food":
			circle(ci, c, r, Color("e0a84a"), 3.0)
			ci.draw_arc(c + Vector2(0, r * 0.2), r * 0.55, PI * 1.1, PI * 1.9, 10, Color("a8742a"), 3.0)
		"wood":
			box(ci, Rect2(c.x - r, c.y - r * 0.5, r * 2, r), WOODC, 3.0)
			circle(ci, c + Vector2(r, 0), r * 0.5, Color("c49a6c"), 3.0)
		"stone":
			poly(ci, PackedVector2Array([c + Vector2(-r, r * 0.6), c + Vector2(-r * 0.6, -r * 0.7), c + Vector2(r * 0.5, -r * 0.8), c + Vector2(r, r * 0.6)]), STONE, 3.0)
		"ore":
			poly(ci, PackedVector2Array([c + Vector2(-r, r * 0.6), c + Vector2(-r * 0.4, -r * 0.8), c + Vector2(r * 0.6, -r * 0.6), c + Vector2(r, r * 0.6)]), Color("6b7a8f"), 3.0)
			circle(ci, c + Vector2(-r * 0.2, 0), r * 0.25, Color("9fd3f0"), 1.0)
		"gold":
			circle(ci, c, r, GOLD, 3.0)
			ci.draw_arc(c, r * 0.6, 0, TAU, 20, Color("b8862a"), 2.0)

## --- Reiter-Symbole -----------------------------------------------------------

static func tab_icon(ci: CanvasItem, tab: String, c: Vector2, s: float, col: Color) -> void:
	match tab:
		"Held":  # Ritterhelm
			poly(ci, PackedVector2Array([c + Vector2(-22, 20) * s, c + Vector2(-22, -6) * s, c + Vector2(-14, -20) * s, c + Vector2(0, -26) * s, c + Vector2(14, -20) * s, c + Vector2(22, -6) * s, c + Vector2(22, 20) * s]), col, 3.0)
			box(ci, Rect2(c.x - 16 * s, c.y - 4 * s, 32 * s, 6 * s), OUT, 1.0)
			ci.draw_line(c + Vector2(0, 2) * s, c + Vector2(0, 20) * s, OUT, 3.0)
			poly(ci, PackedVector2Array([c + Vector2(-4, -26) * s, c + Vector2(0, -40) * s, c + Vector2(4, -26) * s]), Color("c0392b"), 2.0)
		"Reisen":  # Karte mit Weg und X
			poly(ci, PackedVector2Array([c + Vector2(-26, -20) * s, c + Vector2(-8, -26) * s, c + Vector2(8, -20) * s, c + Vector2(26, -26) * s, c + Vector2(26, 20) * s, c + Vector2(8, 26) * s, c + Vector2(-8, 20) * s, c + Vector2(-26, 26) * s]), col, 3.0)
			ci.draw_dashed_line(c + Vector2(-18, 14) * s, c + Vector2(10, -6) * s, OUT, 3.0, 5.0)
			ci.draw_line(c + Vector2(8, -16) * s, c + Vector2(20, -4) * s, Color("c0392b"), 4.0)
			ci.draw_line(c + Vector2(20, -16) * s, c + Vector2(8, -4) * s, Color("c0392b"), 4.0)
		"Base":  # Burg
			box(ci, Rect2(c.x - 26 * s, c.y - 8 * s, 52 * s, 30 * s), col, 3.0)
			box(ci, Rect2(c.x - 30 * s, c.y - 26 * s, 16 * s, 48 * s), col, 3.0)
			box(ci, Rect2(c.x + 14 * s, c.y - 26 * s, 16 * s, 48 * s), col, 3.0)
			crenels(ci, c.x - 30 * s, c.x - 14 * s, c.y - 26 * s, 6 * s, col)
			crenels(ci, c.x + 14 * s, c.x + 30 * s, c.y - 26 * s, 6 * s, col)
			box(ci, Rect2(c.x - 7 * s, c.y + 6 * s, 14 * s, 16 * s), OUT, 1.0)
		"Fortschritt":  # Pokal
			poly(ci, PackedVector2Array([c + Vector2(-18, -24) * s, c + Vector2(18, -24) * s, c + Vector2(12, 0) * s, c + Vector2(0, 6) * s, c + Vector2(-12, 0) * s]), col, 3.0)
			ci.draw_arc(c + Vector2(-18, -14) * s, 8 * s, PI * 0.5, PI * 1.5, 8, OUT, 3.0)
			ci.draw_arc(c + Vector2(18, -14) * s, 8 * s, -PI * 0.5, PI * 0.5, 8, OUT, 3.0)
			box(ci, Rect2(c.x - 4 * s, c.y + 6 * s, 8 * s, 10 * s), col, 2.0)
			box(ci, Rect2(c.x - 14 * s, c.y + 16 * s, 28 * s, 8 * s), col, 3.0)
