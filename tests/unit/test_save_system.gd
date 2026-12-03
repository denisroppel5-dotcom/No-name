extends GutTest

const TEST_PATH := "user://test_save.json"

func before_each() -> void:
	SaveSystem.path_override = TEST_PATH
	_remove(TEST_PATH)
	_remove(TEST_PATH + ".bak")
	GameState.reset()

func after_all() -> void:
	_remove(TEST_PATH)
	_remove(TEST_PATH + ".bak")
	SaveSystem.path_override = ""
	GameState.reset()

func _remove(p: String) -> void:
	if FileAccess.file_exists(p):
		DirAccess.remove_absolute(p)

func test_roundtrip() -> void:
	GameState.data["gold"] = 123
	SaveSystem.save()
	GameState.reset()
	assert_eq(GameState.data["gold"], 0)
	SaveSystem.load_game()
	assert_eq(int(GameState.data["gold"]), 123)

func test_missing_file_gives_defaults() -> void:
	SaveSystem.load_game()
	assert_eq(int(GameState.data["endless_record"]), 0)

func test_corrupt_file_keeps_backup() -> void:
	var f := FileAccess.open(TEST_PATH, FileAccess.WRITE)
	f.store_string("{kaputt")
	f.close()
	SaveSystem.load_game()
	assert_eq(int(GameState.data["endless_record"]), 0)
	assert_true(FileAccess.file_exists(TEST_PATH + ".bak"))

func test_migrate_adds_missing_keys() -> void:
	var d := SaveSystem.migrate({"version": 1, "gold": 5})
	assert_eq(int(d["endless_record"]), 0)
	assert_eq(int(d["gold"]), 5)

func test_old_save_gets_buildings() -> void:
	var d := SaveSystem.migrate({"version": 1, "gold": 7, "endless_record": 3})
	assert_eq(int(d["buildings"]["rathaus"]), 1)
	assert_eq(int(d["gold"]), 7)

func test_buildings_merge_keeps_levels() -> void:
	var d := SaveSystem.migrate({"version": 1, "buildings": {"farm": 4}})
	assert_eq(int(d["buildings"]["farm"]), 4)
	assert_eq(int(d["buildings"]["rathaus"]), 1)
