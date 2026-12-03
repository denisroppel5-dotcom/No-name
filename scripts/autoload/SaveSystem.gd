extends Node
## Speichert GameState.data als JSON im Gerätespeicher (im Web: Browser-Speicher).

const SAVE_PATH := "user://save.json"
const CURRENT_VERSION := 1

## Nur für Tests: anderer Pfad, damit der echte Spielstand unberührt bleibt.
var path_override: String = ""

var _js_visibility_cb: JavaScriptObject

func _ready() -> void:
	load_game()
	request_persistent_storage()
	_save_when_page_hidden()

## iPhone/Safari: beim Wegwischen der App kommt oft nur "visibilitychange" – dann sofort speichern.
func _save_when_page_hidden() -> void:
	if not OS.has_feature("web"):
		return
	_js_visibility_cb = JavaScriptBridge.create_callback(func(_args):
		var doc := JavaScriptBridge.get_interface("document")
		if doc and doc.hidden and path_override == "":
			save())
	JavaScriptBridge.get_interface("document").addEventListener("visibilitychange", _js_visibility_cb)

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
	if DirAccess.rename_absolute(tmp, path) != OK:
		# Fallback: direkt schreiben, falls Umbenennen auf diesem Gerät nicht klappt
		var g := FileAccess.open(path, FileAccess.WRITE)
		if g:
			g.store_string(JSON.stringify(GameState.data, "\t"))
			g.close()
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
	if int(_num(parsed.get("version", 1), 1)) > CURRENT_VERSION:
		# Stand aus einer neueren Spielversion: Kopie behalten, bevor er überschrieben wird.
		DirAccess.copy_absolute(path, path + ".newer.bak")
	GameState.data = migrate(parsed)

func migrate(d: Dictionary) -> Dictionary:
	var out: Dictionary = GameState.defaults()
	for key in d:
		if not out.has(key):
			out[key] = d[key]
		elif out[key] is Dictionary:
			# Untergeordnete Tabellen (z. B. Gebäude) zusammenführen, damit neue Gebäude Startwerte bekommen
			if d[key] is Dictionary:
				for k2 in d[key]:
					if not out[key].has(k2) or _same_kind(out[key][k2], d[key][k2]):
						out[key][k2] = d[key][k2]
		elif _same_kind(out[key], d[key]):
			out[key] = d[key]
	# Spätere Versionen: hier Schritt für Schritt umbauen (if version < 2: ...).
	out["version"] = CURRENT_VERSION
	return out

## Gleicher Werttyp? (Zahlen gelten untereinander als gleich, JSON kennt nur float)
func _same_kind(a: Variant, b: Variant) -> bool:
	var na := typeof(a) in [TYPE_INT, TYPE_FLOAT]
	var nb := typeof(b) in [TYPE_INT, TYPE_FLOAT]
	if na or nb:
		return na and nb
	return typeof(a) == typeof(b)

func _num(v: Variant, fallback: float) -> float:
	return float(v) if typeof(v) in [TYPE_INT, TYPE_FLOAT] else fallback

## Bittet den Browser, den Spielstand nicht automatisch zu löschen.
func request_persistent_storage() -> void:
	if OS.has_feature("web"):
		JavaScriptBridge.eval("navigator.storage && navigator.storage.persist && navigator.storage.persist()", true)

func _notification(what: int) -> void:
	if what == NOTIFICATION_APPLICATION_PAUSED or what == NOTIFICATION_WM_CLOSE_REQUEST or what == NOTIFICATION_APPLICATION_FOCUS_OUT or what == NOTIFICATION_WM_WINDOW_FOCUS_OUT:
		if path_override == "":
			save()
