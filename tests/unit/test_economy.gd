extends GutTest

func _state() -> Dictionary:
	return Economy.new_state()

func test_new_state_has_start_buildings() -> void:
	var s: Dictionary = _state()
	assert_eq(int(s["buildings"]["rathaus"]), 1)
	assert_eq(int(s["buildings"]["farm"]), 1)
	assert_eq(int(s["buildings"]["mine"]), 0)
	assert_eq(int(s["resources"]["wood"]), 250)

func test_production_grows_per_level() -> void:
	assert_almost_eq(Economy.production_per_hour("farm", 1)["food"], 60.0, 0.01)
	assert_almost_eq(Economy.production_per_hour("farm", 2)["food"], 78.0, 0.01)
	assert_eq(Economy.production_per_hour("farm", 0).size(), 0)

func test_upgrade_cost() -> void:
	var c: Dictionary = Economy.upgrade_cost("farm", 1)
	assert_eq(int(c["wood"]), 60)
	assert_eq(int(Economy.upgrade_cost("farm", 2)["wood"]), 102)  # 60 × 1,7
	assert_false(Economy.upgrade_cost("farm", 4).has("ore"))
	assert_true(Economy.upgrade_cost("farm", 5).has("ore"))

func test_tick_adds_resources() -> void:
	var s: Dictionary = _state()
	s["last_tick"] = 1000
	var gained: Dictionary = Economy.tick(s, 1000 + 3600)
	assert_almost_eq(float(gained["food"]), 60.0, 0.5)
	assert_almost_eq(float(s["resources"]["food"]), 160.0, 0.5)

func test_tick_capped_offline_hours() -> void:
	var s: Dictionary = _state()
	s["buildings"]["rathaus"] = 2  # Lager 1000, damit nur die 8-Stunden-Grenze greift
	s["last_tick"] = 0
	Economy.tick(s, 1)  # erster Tick setzt nur die Zeit
	Economy.tick(s, 1 + 100 * 3600)
	assert_almost_eq(float(s["resources"]["food"]), 100.0 + 60.0 * 8, 1.0)

func test_storage_cap() -> void:
	var s: Dictionary = _state()
	s["resources"]["wood"] = 490
	s["last_tick"] = 1000
	Economy.tick(s, 1000 + 3600)
	assert_eq(int(s["resources"]["wood"]), Economy.storage_cap(s))
	assert_eq(Economy.storage_cap(s), 500)

func test_upgrade_pays_and_levels() -> void:
	var s: Dictionary = _state()
	assert_true(Economy.upgrade(s, "steinbruch"))
	assert_eq(int(s["buildings"]["steinbruch"]), 1)
	assert_eq(int(s["resources"]["wood"]), 190)
	assert_eq(int(s["resources"]["stone"]), 230)

func test_cannot_upgrade_without_resources() -> void:
	var s: Dictionary = _state()
	s["resources"]["wood"] = 0
	var r: Dictionary = Economy.can_upgrade(s, "steinbruch")
	assert_false(r["ok"])
	assert_string_contains(r["reason"], "Holz")
	assert_false(Economy.upgrade(s, "steinbruch"))

func test_level_limited_by_rathaus() -> void:
	var s: Dictionary = _state()
	s["resources"] = {"food": 99999, "wood": 99999, "stone": 99999, "ore": 99999}
	var r: Dictionary = Economy.can_upgrade(s, "farm")
	assert_false(r["ok"])
	assert_string_contains(r["reason"], "Rathaus")

func test_mine_locked_until_rathaus_2() -> void:
	var s: Dictionary = _state()
	s["resources"] = {"food": 99999, "wood": 99999, "stone": 99999, "ore": 99999}
	assert_false(Economy.can_upgrade(s, "mine")["ok"])
	assert_true(Economy.upgrade(s, "rathaus"))
	assert_true(Economy.can_upgrade(s, "mine")["ok"])

func test_gold_from_market_goes_to_gold() -> void:
	var s: Dictionary = _state()
	s["buildings"]["markt"] = 1
	s["gold"] = 0
	s["last_tick"] = 1000
	Economy.tick(s, 1000 + 3600)
	assert_almost_eq(float(s["gold"]), 50.0, 0.5)

func test_defense_value() -> void:
	var s: Dictionary = _state()
	s["buildings"]["mauer"] = 2
	s["buildings"]["wachturm"] = 1
	assert_eq(Economy.defense(s), 35)
