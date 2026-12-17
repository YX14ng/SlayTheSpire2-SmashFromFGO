extends CanvasLayer

signal closed(reached_impact: bool)

@onready var video: VideoStreamPlayer = $Background/Frame/Video
var deadline_ms: int

func _ready() -> void:
	# Release combat if a short NP clip stalls before reaching its impact.
	deadline_ms = Time.get_ticks_msec() + 6500
	video.finished.connect(_close.bind(true))
	video.play()
	if not video.is_playing():
		_close(false)

func _input(event: InputEvent) -> void:
	if not visible or not event.is_pressed() or event.is_echo():
		return
	if (event is InputEventMouseButton and event.button_index == MOUSE_BUTTON_LEFT
			or event is InputEventKey and event.keycode in [KEY_SPACE, KEY_ESCAPE]
			or event is InputEventJoypadButton and event.button_index in [JOY_BUTTON_A, JOY_BUTTON_B]
			or event is InputEventScreenTouch):
		get_viewport().set_input_as_handled()
		_close(false)

func _process(_delta: float) -> void:
	if Time.get_ticks_msec() >= deadline_ms:
		_close(false)

func _close(reached_impact: bool) -> void:
	if is_queued_for_deletion():
		return
	hide()
	video.stop()
	queue_free()
	closed.emit(reached_impact)
