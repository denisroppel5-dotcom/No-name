class_name HeroDoll
extends Control
## Großer gezeichneter Held (Platzhalter-Ritter). Später: angelegte Rüstungsteile sichtbar.

func _draw() -> void:
	var c := Vector2(size.x / 2, size.y * 0.92)
	var s := minf(size.x / 260.0, size.y / 420.0)
	var skin := Color("f2c29a")
	var tunic := Color("3f6fb5")
	# Schatten
	draw_circle(c + Vector2(0, 4 * s), 1.0, Color(0, 0, 0, 0))
	draw_colored_polygon(_ellipse(c, 90 * s, 18 * s), Color(0, 0, 0, 0.25))
	# Beine & Schuhe
	Art.box(self, Rect2(c.x - 38 * s, c.y - 120 * s, 30 * s, 100 * s), Color("6b4a2e"))
	Art.box(self, Rect2(c.x + 8 * s, c.y - 120 * s, 30 * s, 100 * s), Color("6b4a2e"))
	Art.box(self, Rect2(c.x - 44 * s, c.y - 26 * s, 40 * s, 24 * s), Color("3a2414"))
	Art.box(self, Rect2(c.x + 4 * s, c.y - 26 * s, 40 * s, 24 * s), Color("3a2414"))
	# Körper (Tunika) und Gürtel
	Art.poly(self, PackedVector2Array([c + Vector2(-60, -250) * s, c + Vector2(60, -250) * s, c + Vector2(52, -110) * s, c + Vector2(-52, -110) * s]), tunic)
	Art.box(self, Rect2(c.x - 54 * s, c.y - 140 * s, 108 * s, 16 * s), Color("5a3a22"), 3.0)
	Art.box(self, Rect2(c.x - 10 * s, c.y - 142 * s, 20 * s, 20 * s), Art.GOLD, 3.0)
	# Arme
	Art.box(self, Rect2(c.x - 86 * s, c.y - 245 * s, 28 * s, 110 * s), tunic)
	Art.box(self, Rect2(c.x + 58 * s, c.y - 245 * s, 28 * s, 110 * s), tunic)
	Art.circle(self, c + Vector2(-72, -128) * s, 16 * s, skin, 3.0)
	Art.circle(self, c + Vector2(72, -128) * s, 16 * s, skin, 3.0)
	# Schwert in der rechten Hand
	Art.poly(self, PackedVector2Array([c + Vector2(66, -140) * s, c + Vector2(78, -140) * s, c + Vector2(78, -300) * s, c + Vector2(72, -318) * s, c + Vector2(66, -300) * s]), Color("d8dde4"), 3.0)
	Art.box(self, Rect2(c.x + 52 * s, c.y - 146 * s, 40 * s, 10 * s), Art.GOLD, 3.0)
	# Kopf
	Art.circle(self, c + Vector2(0, -300) * s, 52 * s, skin)
	draw_circle(c + Vector2(-18, -305) * s, 6 * s, Art.OUT)
	draw_circle(c + Vector2(18, -305) * s, 6 * s, Art.OUT)
	draw_arc(c + Vector2(0, -285) * s, 16 * s, 0.3, PI - 0.3, 10, Art.OUT, 3.0)
	# Haare
	Art.poly(self, PackedVector2Array([c + Vector2(-54, -310) * s, c + Vector2(-40, -350) * s, c + Vector2(0, -362) * s, c + Vector2(40, -350) * s, c + Vector2(54, -310) * s, c + Vector2(30, -332) * s, c + Vector2(-20, -330) * s]), Color("7a4a1e"))

func _ellipse(c: Vector2, rx: float, ry: float) -> PackedVector2Array:
	var pts := PackedVector2Array()
	for i in 24:
		var a := TAU * i / 24.0
		pts.append(c + Vector2(cos(a) * rx, sin(a) * ry))
	return pts
