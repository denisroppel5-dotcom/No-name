extends GutTest

func before_each() -> void:
	GameState.reset()

func after_each() -> void:
	GameState.reset()

func _page() -> BasePage:
	var p := BasePage.new()
	p.size = Vector2(720, 1040)
	add_child_autofree(p)
	return p

func test_has_tab_per_building() -> void:
	var p := _page()
	assert_eq(p.building_tabs().size(), 8)

func test_select_and_upgrade() -> void:
	var p := _page()
	p.select_building("steinbruch")
	assert_eq(p.selected(), "steinbruch")
	p.press_upgrade()
	assert_eq(int(GameState.data["buildings"]["steinbruch"]), 1)

func test_upgrade_button_disabled_when_poor() -> void:
	GameState.data["resources"]["wood"] = 0.0
	var p := _page()
	p.select_building("steinbruch")
	assert_true(p.upgrade_button().disabled)
