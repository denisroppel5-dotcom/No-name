class_name Economy
## Burg-Wirtschaft: Gebäude, Produktion (auch offline), Lager, Ausbau. Werte aus data/buildings.json.

const RES_NAMES := {"food": "Nahrung", "wood": "Holz", "stone": "Stein", "ore": "Erz", "gold": "Gold"}
const STORED := ["food", "wood", "stone", "ore"]

static func cfg() -> Dictionary:
	return DataDB.buildings

static func building(id: String) -> Dictionary:
	return cfg()["buildings"][id]

static func order() -> Array:
	return cfg()["order"]

static func new_state() -> Dictionary:
	var b := {}
	for id in order():
		b[id] = int(building(id)["start_level"])
	var r := {}
	for k in cfg()["start_resources"]:
		r[k] = float(cfg()["start_resources"][k])
	return {"buildings": b, "resources": r, "last_tick": 0, "gold": 0}

static func level(state: Dictionary, id: String) -> int:
	return int(state["buildings"].get(id, 0))

static func production_per_hour(id: String, lvl: int) -> Dictionary:
	var out := {}
	if lvl <= 0:
		return out
	var prod: Dictionary = building(id)["produces"]
	for res in prod:
		out[res] = float(prod[res]) * pow(float(cfg()["production_growth"]), lvl - 1)
	return out

static func total_production(state: Dictionary) -> Dictionary:
	var out := {}
	for id in order():
		var p := production_per_hour(id, level(state, id))
		for res in p:
			out[res] = float(out.get(res, 0.0)) + float(p[res])
	return out

static func storage_cap(state: Dictionary) -> int:
	return int(float(cfg()["storage_base"]) * pow(float(cfg()["storage_growth_per_rathaus"]), level(state, "rathaus") - 1))

## Rechnet die Produktion seit dem letzten Tick ein. Gibt die Zugewinne zurück.
static func tick(state: Dictionary, now: int) -> Dictionary:
	var last := int(state.get("last_tick", 0))
	state["last_tick"] = now
	if last <= 0 or now <= last:
		return {}
	var hours := minf((now - last) / 3600.0, float(cfg()["offline_cap_hours"]))
	var cap := float(storage_cap(state))
	var gained := {}
	var prod := total_production(state)
	for res in prod:
		var add := float(prod[res]) * hours
		if res == "gold":
			state["gold"] = float(state.get("gold", 0)) + add
			gained[res] = add
		else:
			var before := float(state["resources"].get(res, 0.0))
			var after := minf(before + add, maxf(cap, before))
			state["resources"][res] = after
			gained[res] = after - before
	return gained

static func upgrade_cost(id: String, target_level: int) -> Dictionary:
	var g := pow(float(cfg()["cost_growth"]), target_level - 1)
	var out := {}
	var base: Dictionary = building(id)["cost"]
	for res in base:
		out[res] = roundi(float(base[res]) * g)
	if target_level >= 5:
		out["ore"] = roundi(float(base.get("wood", 0)) * 0.2 * g)
	return out

static func can_upgrade(state: Dictionary, id: String) -> Dictionary:
	var lvl := level(state, id)
	var rh := level(state, "rathaus")
	if lvl >= int(cfg()["max_level"]):
		return {"ok": false, "reason": "Höchste Stufe erreicht"}
	var need := int(building(id)["unlock_rathaus"])
	if id != "rathaus" and rh < need:
		return {"ok": false, "reason": "Benötigt Rathaus Stufe %d" % need}
	if id != "rathaus" and lvl + 1 > rh:
		return {"ok": false, "reason": "Erst das Rathaus ausbauen"}
	var cost := upgrade_cost(id, lvl + 1)
	for res in cost:
		if float(state["resources"].get(res, 0.0)) < float(cost[res]):
			return {"ok": false, "reason": "Zu wenig %s" % RES_NAMES[res]}
	return {"ok": true, "reason": ""}

static func upgrade(state: Dictionary, id: String) -> bool:
	if not can_upgrade(state, id)["ok"]:
		return false
	var lvl := level(state, id)
	var cost := upgrade_cost(id, lvl + 1)
	for res in cost:
		state["resources"][res] = float(state["resources"][res]) - float(cost[res])
	state["buildings"][id] = lvl + 1
	return true

static func defense(state: Dictionary) -> int:
	var d := 0
	for id in order():
		d += level(state, id) * int(building(id).get("defense", 0))
	return d
