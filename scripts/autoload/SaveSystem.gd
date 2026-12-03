extends Node
## Speichert GameState.data als JSON im Gerätespeicher (im Web: Browser-Speicher).

const SAVE_PATH := "user://save.json"
const CURRENT_VERSION := 1

## Nur für Tests: anderer Pfad, damit der echte Spielstand unberührt bleibt.
var path_override: String = ""

func _ready() -> void:
	load_game()
	request_persistent_storage()

func _path() -> String:
	return path_override if path_override != "" else SAVE_PATH

func save() -> void:
	var path := _path()
	var tmp := path + ".tmp"
	var f := FileAccess.open(tmp, FileAccess.WRITE)
	if f == null:
		push_error("SaveSystem: kann nicht schreiben: %s" % tmp)
		return
	f.store_string(JSON.stringify(GameState.data, "\t"))
	f.close()
	DirAccess.rename_absolute(tmp, path)
	if OS.has_feature("web"):
		JavaScriptBridge.force_fs_sync()

func load_game() -> void:
	var path := _path()
	GameState.reset()
	if not FileAccess.file_exists(path):
		return
	var json := JSON.new()
	var ok := json.parse(FileAccess.get_file_as_string(path)) == OK
	var parsed: Variant = json.data if ok else null
	if not parsed is Dictionary:
		# Kaputte Datei behalten, damit nichts endgültig verloren geht.
		DirAccess.copy_absolute(path, path + ".bak")
		return
	GameState.data = migrate(parsed)

func migrate(d: Dictionary) -> Dictionary:
	var out: Dictionary = GameState.defaults()
	for key in d:
		# Untergeordnete Tabellen (z. B. Gebäude) zusammenführen, damit neue Gebäude Startwerte bekommen
		if out.get(key) is Dictionary and d[key] is Dictionary:
			for k2 in d[key]:
				out[key][k2] = d[key][k2]
		else:
			out[key] = d[key]
	# Spätere Versionen: hier Schritt für Schritt umbauen (if version < 2: ...).
	out["version"] = CURRENT_VERSION
	return out

## Bittet den Browser, den Spielstand nicht automatisch zu löschen.
func request_persistent_storage() -> void:
	if OS.has_feature("web"):
		JavaScriptBridge.eval("navigator.storage && navigator.storage.persist && navigator.storage.persist()", true)

func _notification(what: int) -> void:
	if what == NOTIFICATION_APPLICATION_PAUSED or what == NOTIFICATION_WM_CLOSE_REQUEST or what == NOTIFICATION_APPLICATION_FOCUS_OUT or what == NOTIFICATION_WM_WINDOW_FOCUS_OUT:
		if path_override == "":
			save()
