class_name RunResult
## Wertet einen beendeten Endlos-Lauf aus: Gold gutschreiben, Rekord prüfen.

static func apply(state: Dictionary, wave_reached: int, gold_earned: int, today: String) -> Dictionary:
	var previous := int(state.get("endless_record", 0))
	state["gold"] = int(state.get("gold", 0)) + gold_earned
	var is_record := wave_reached > previous
	if is_record:
		state["endless_record"] = wave_reached
		state["endless_record_date"] = today
	return {"new_record": is_record, "previous_record": previous}
