extends Node
## Der aktuelle Spielstand. Wird von SaveSystem gespeichert und geladen.

const DEFAULTS := {
	"version": 1,
	"gold": 0,
	"endless_record": 0,
	"endless_record_date": "",
}

var data: Dictionary = {}

func _init() -> void:
	reset()

func reset() -> void:
	data = DEFAULTS.duplicate(true)
