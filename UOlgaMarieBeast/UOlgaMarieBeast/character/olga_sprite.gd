extends AnimatedSprite2D

# El retorno al reposo pertenece al sprite, también con el suavizado desactivado.
func _ready() -> void:
	animation_finished.connect(_on_animation_finished)
	play("idle")

func _on_animation_finished() -> void:
	if animation != &"die":
		play("idle")
