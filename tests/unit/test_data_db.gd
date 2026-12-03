extends GutTest

func test_loads_balance() -> void:
	assert_eq(DataDB.get_value("endless.hp_growth"), 1.085)

func test_nested_weapon() -> void:
	assert_eq(DataDB.get_value("weapons.sword.attack"), 10.0)

func test_unknown_path_returns_null() -> void:
	assert_null(DataDB.get_value("gibt.es.nicht"))
	assert_push_error("unbekannter Pfad")
