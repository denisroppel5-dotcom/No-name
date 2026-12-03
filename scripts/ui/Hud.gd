class_name Hud
extends CanvasLayer
## Anzeige oben: Lebensbalken, Welle, Pause. Boss-Balken nur bei Boss.

signal pause_pressed

var _hp_bar: ProgressBar
var _wave_label: Label
var _boss_bar: ProgressBar
var _boss: Enemy
var _fps: Label

func _ready() -> void:
	var root := Control.new()
	root.set_anchors_preset(Control.PRESET_FULL_RECT)
	root.mouse_filter = Control.MOUSE_FILTER_IGNORE
	add_child(root)
	_hp_bar = _bar(Color(0.3, 0.85, 0.35))
	_hp_bar.position = Vector2(24, 24)
	_hp_bar.size = Vector2(400, 40)
	root.add_child(_hp_bar)
	_wave_label = UiKit.label("Welle 1", 40)
	_wave_label.position = Vector2(430, 18)
	_wave_label.size = Vector2(180, 52)
	root.add_child(_wave_label)
	var pause := UiKit.button("II", Color(0.4, 0.5, 0.9))
	pause.custom_minimum_size = Vector2(80, 80)
	pause.position = Vector2(620, 10)
	pause.size = Vector2(80, 80)
	pause.pressed.connect(func(): pause_pressed.emit())
	root.add_child(pause)
	_boss_bar = _bar(Color(0.9, 0.2, 0.3))
	_boss_bar.position = Vector2(24, 104)
	_boss_bar.size = Vector2(672, 30)
	_boss_bar.visible = false
	root.add_child(_boss_bar)
	_fps = UiKit.label("", 20)
	_fps.position = Vector2(24, 140)
	_fps.visible = UiKit.url_int("fps", 0) == 1
	root.add_child(_fps)

func _bar(color: Color) -> ProgressBar:
	var b := ProgressBar.new()
	b.show_percentage = false
	var bg := StyleBoxFlat.new()
	bg.bg_color = Color(0.1, 0.1, 0.15, 0.8)
	bg.set_corner_radius_all(12)
	bg.set_border_width_all(4)
	bg.border_color = UiKit.OUTLINE
	var fg := StyleBoxFlat.new()
	fg.bg_color = color
	fg.set_corner_radius_all(12)
	b.add_theme_stylebox_override("background", bg)
	b.add_theme_stylebox_override("fill", fg)
	return b

func set_hp(hp: float, max_hp: float) -> void:
	_hp_bar.max_value = max_hp
	_hp_bar.value = hp

func set_wave(w: int) -> void:
	_wave_label.text = "Welle %d" % w

func show_boss(e: Enemy) -> void:
	_boss = e
	_boss_bar.visible = true

func _process(_delta: float) -> void:
	if _fps.visible:
		_fps.text = "%d FPS · %d Gegner" % [Engine.get_frames_per_second(), get_tree().get_nodes_in_group("enemy").size()]
	if _boss_bar.visible:
		if not is_instance_valid(_boss) or _boss.health.is_dead():
			_boss_bar.visible = false
		else:
			_boss_bar.max_value = _boss.health.max_hp
			_boss_bar.value = _boss.health.hp
