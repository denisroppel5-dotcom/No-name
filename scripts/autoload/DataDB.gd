extends Node
## Lädt alle Spielwerte aus data/*.json. Zugriff per Punkt-Pfad: DataDB.get_value("endless.hp_growth")

const BALANCE_PATH := "res://data/balance.json"
const BUILDINGS_PATH := "res://data/buildings.json"

var balance: Dictionary = {}
var buildings: Dictionary = {}

func _init() -> void:
	balance = _load_json(BALANCE_PATH)
	buildings = _load_json(BUILDINGS_PATH)

func _load_json(path: String) -> Dictionary:
	var text := FileAccess.get_file_as_string(path)
	var parsed: Variant = JSON.parse_string(text)
	if parsed is Dictionary:
		return parsed
	push_error("DataDB: konnte %s nicht lesen" % path)
	return {}

func get_value(path: String) -> Variant:
	var node: Variant = balance
	for key in path.split("."):
		if node is Dictionary and (node as Dictionary).has(key):
			node = node[key]
		else:
			push_error("DataDB: unbekannter Pfad '%s'" % path)
			return null
	return node
