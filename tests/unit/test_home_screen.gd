extends GutTest

const MAIN: PackedScene = preload("res://scenes/main/Main.tscn")

func _home() -> Node:
	var h: Node = MAIN.instantiate()
	add_child_autofree(h)
	return h

func test_four_tabs_in_order() -> void:
	assert_eq(_home().tab_names(), ["Held", "Reisen", "Base", "Fortschritt"])

func test_starts_on_reisen() -> void:
	assert_eq(_home().current_tab(), "Reisen")

func test_select_tab_shows_only_that_page() -> void:
	var h := _home()
	h.select_tab("Base")
	assert_eq(h.current_tab(), "Base")
	assert_true(h.page("Base").visible)
	assert_false(h.page("Reisen").visible)

func test_reisen_has_wave_tower() -> void:
	var b: Button = _home().page("Reisen").find_child("WaveTower", true, false)
	assert_not_null(b)

func test_milestone_progress_uses_record() -> void:
	GameState.data["endless_record"] = 5
	var h := _home()
	h.select_tab("Fortschritt")
	var bar: ProgressBar = h.page("Fortschritt").find_child("Milestone_wave10", true, false)
	assert_eq(bar.value, 5.0)
	GameState.reset()
