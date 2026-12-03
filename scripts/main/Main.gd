extends Control

func _ready() -> void:
	$Version.text = "Godot " + Engine.get_version_info().string
