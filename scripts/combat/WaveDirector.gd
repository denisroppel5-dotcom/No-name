class_name WaveDirector
extends Node
## Spawnt die Wellen im Endlos-Modus nach dem WavePlan.

signal wave_started(wave: int)
signal wave_cleared(wave: int)
signal boss_spawned(enemy: Enemy)
signal enemy_killed(enemy: Enemy)

const SCENES := {
	"slime": preload("res://scenes/combat/enemies/Slime.tscn"),
	"boar": preload("res://scenes/combat/enemies/Boar.tscn"),
	"bandit": preload("res://scenes/combat/enemies/Bandit.tscn"),
}

## Hier werden die Gegner hineingesetzt (die Arena).
var spawn_parent: Node2D
var hero: Hero
var wave := 0
var rng := RandomNumberGenerator.new()

var _batches: Array = []
var _batch_index := 0
var _batch_alive := 0
var _batch_size := 0
var _alive := 0
var _pause := -1.0
var _wave_pause: float = float(DataDB.get_value("endless.pause_between_waves_s"))

func start(first_wave: int) -> void:
	rng.randomize()
	_begin_wave(first_wave)

func _begin_wave(w: int) -> void:
	wave = w
	wave_started.emit(w)
	run_batches(WavePlan.build(w, rng))

## Startet die Schübe einer Welle (leere Schübe werden übersprungen).
func run_batches(batches: Array) -> void:
	_batches = batches.filter(func(b): return not (b as Array).is_empty())
	_batch_index = 0
	_alive = 0
	if _batches.is_empty():
		_finish_wave()
		return
	_spawn_next_batch()

func _finish_wave() -> void:
	wave_cleared.emit(wave)
	_pause = _wave_pause

func _spawn_next_batch() -> void:
	var batch: Array = _batches[_batch_index]
	_batch_index += 1
	_batch_size = batch.size()
	_batch_alive = batch.size()
	for entry in batch:
		_spawn(entry["type"], entry["boss_kind"])

func _spawn(type_id: String, kind: int) -> void:
	var e: Enemy = SCENES[type_id].instantiate()
	e.position = _spawn_point()
	spawn_parent.add_child(e)
	e.setup(type_id, wave, kind)
	e.target = hero
	e.killed.connect(_on_killed)
	_alive += 1
	if kind > 0:
		boss_spawned.emit(e)

func _spawn_point() -> Vector2:
	var r := hero.arena_rect.grow(-30)
	var min_dist := 3.0 * float(DataDB.get_value("meter_px"))
	for i in 20:
		var p: Vector2
		match rng.randi() % 4:
			0: p = Vector2(rng.randf_range(r.position.x, r.end.x), r.position.y)
			1: p = Vector2(rng.randf_range(r.position.x, r.end.x), r.end.y)
			2: p = Vector2(r.position.x, rng.randf_range(r.position.y, r.end.y))
			_: p = Vector2(r.end.x, rng.randf_range(r.position.y, r.end.y))
		if p.distance_to(hero.position) >= min_dist:
			return p
	return r.position

func _on_killed(e: Enemy) -> void:
	_alive -= 1
	_batch_alive -= 1
	enemy_killed.emit(e)
	if _batch_index < _batches.size() and _batch_alive <= int(_batch_size * 0.3):
		_spawn_next_batch()
	elif _batch_index >= _batches.size() and _alive <= 0:
		_finish_wave()

func _process(delta: float) -> void:
	if _pause >= 0.0:
		_pause -= delta
		if _pause < 0.0:
			_begin_wave(wave + 1)
