extends Node
## Der aktuelle Spielstand. Wird von SaveSystem gespeichert und geladen.

const BASE_DEFAULTS := {
	"version": 1,
	"gold": 0,
	"endless_record": 0,
	"endless_record_date": "",
}

var data: Dictionary = {}

func _init() -> void:
	reset()

## Startwerte inkl. Burg (Gebäude, Ressourcen).
func defaults() -> Dictionary:
	var d: Dictionary = BASE_DEFAULTS.duplicate(true)
	var eco := Economy.new_state()
	for k in eco:
		if not d.has(k):
			d[k] = eco[k]
	return d

func reset() -> void:
	data = defaults()
