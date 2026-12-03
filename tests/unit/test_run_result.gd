extends GutTest

func _state(record: int) -> Dictionary:
	return {"version": 1, "gold": 0, "endless_record": record, "endless_record_date": ""}

func test_first_record() -> void:
	var s := _state(0)
	var r := RunResult.apply(s, 7, 300, "2026-12-10")
	assert_true(r["new_record"])
	assert_eq(s["endless_record"], 7)
	assert_eq(s["endless_record_date"], "2026-12-10")
	assert_eq(s["gold"], 300)

func test_no_record_keeps_old() -> void:
	var s := _state(10)
	var r := RunResult.apply(s, 4, 50, "2026-12-10")
	assert_false(r["new_record"])
	assert_eq(r["previous_record"], 10)
	assert_eq(s["endless_record"], 10)
	assert_eq(s["gold"], 50)

func test_equal_is_not_record() -> void:
	var s := _state(10)
	assert_false(RunResult.apply(s, 10, 0, "2026-12-10")["new_record"])
