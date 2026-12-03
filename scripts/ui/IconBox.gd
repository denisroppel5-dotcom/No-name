class_name IconBox
extends Control
## Zeichnet ein Symbol: kind = "res" (Ressource), "building" oder "tab".

var kind := "res"
var id := ""
var color := Color.WHITE

func _draw() -> void:
	var c := size / 2
	var s := minf(size.x, size.y)
	match kind:
		"res": Art.resource_icon(self, id, c, s * 0.38)
		"building": Art.building_icon(self, id, c, s)
		"tab": Art.tab_icon(self, id, c, s / 64.0, color)
