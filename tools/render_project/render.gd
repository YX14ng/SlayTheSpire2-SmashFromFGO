extends Node3D
# Renders FGO servant FBX animations to PNG frame sequences for the StS2 mod.
# Two-pass flow to avoid baked-in clipping:
#   PASS = "measure": renders selected frames, accumulates the union content rect
#                     across forms into crop_union.txt (no PNGs written).
#   PASS = "save":    renders selected frames cropped to the merged union rect.
# Run once per form in measure mode, then once per form in save mode.

const PASS := "list"   # Compatibilidad con wrappers viejos; CLI: -- --pass=debug
const FPS := 30
const OUT_DIR := "res://frames"
const CROP_FILE := "res://crop_union.txt"
# 1024px canvas at double the old camera size = same pixel density, 2x margin.
const CAM_SIZE := 43.8

# Selected frame windows per model: anim -> [from, to, step] (indices at 30fps).
const SELECT := {
	"800100": { "idle": [0, 155, 2], "attack": [27, 53, 1], "cast": [0, 59, 2], "hurt": [0, 16, 1] },
	"800150": { "idle": [0, 154, 2], "attack": [0, 20, 1], "cast": [0, 44, 2], "hurt": [0, 16, 1] },
	# Paladín: attack_b tiene root motion salvaje (estocada profunda) en los primeros ~15 frames
	# (src20-35) → la figura se agacha abajo-izquierda y la cabeza se "descoloca" vs el idle (reporte
	# del jugador). Ventana recortada a [38,66]: arranca en el empuje erguido del escudo y termina en
	# la pose firme, sin la estocada-teleport. (Antes: [20, 66, 1].)
	"800200": { "idle": [0, 156, 2], "attack": [38, 66, 1], "cast": [0, 64, 2], "hurt": [0, 16, 1] },
	# Morgan: los spell invocan el espejo gigante (llena el canvas) — cast recortado
	# al gesto previo a que aparezca el prop. Idle a 30fps (step 1): a 15fps el pelo
	# y la capa se ven entrecortados (feedback de playtest).
	"704020": { "idle": [0, 153, 1], "attack": [48, 68, 1], "cast": [0, 5, 1], "hurt": [0, 16, 1] },
	"505320": { "idle": [0, 153, 1], "attack": [28, 48, 1], "cast": [0, 7, 1], "hurt": [0, 16, 1] },
	"704030": { "idle": [0, 153, 1], "attack": [48, 68, 1], "cast": [0, 5, 1], "hurt": [0, 16, 1] },
	# Artoria: Castoria (504520, clips *_level_3) y las dos formas Berserker de
	# verano (704710 lv2 / 704720 lv3). attack de 704710 = attack_q (override):
	# attack_b/attack_a son surfs aereos con root motion salvaje. cast de 704720 =
	# el final del spell [76..96]: el resto invoca el piano de hielo gigante
	# (mismo caso que el espejo de Morgan). Idle a step 1 (30fps, regla Morgan).
	"504520": { "idle": [0, 153, 1], "attack": [28, 64, 1], "cast": [0, 72, 2], "hurt": [0, 16, 1] },
	"704710": { "idle": [0, 154, 1], "attack": [3, 33, 1], "cast": [0, 74, 2], "hurt": [0, 16, 1] },
	"704720": { "idle": [0, 154, 1], "attack": [20, 55, 1], "cast": [76, 87, 1], "hurt": [0, 16, 1] },
	# Tiamat (Beast II). VENTANAS PLACEHOLDER — medir tras el primer render exploratorio
	# (-Mode list/probe con render_all_tiamat.ps1). 9935400 (Femme Fatale humanoide) NO
	# tiene clip attack -> CLIP_OVERRIDE mapea attack->spell. 9935410 (Bestia) tiene 8
	# clips y 3 ATLAS de textura (multi-atlas NO soportado aun por _setup_meshes).
	"9935400": { "idle": [0, 153, 2], "attack": [0, 72, 2], "cast": [0, 42, 2], "hurt": [0, 16, 1] },
	"9935410": { "idle": [0, 153, 2], "attack": [0, 35, 1], "cast": [0, 42, 2], "hurt": [0, 16, 1] },
	# Personajes nuevos (forma única). Ventanas PRIMER PASE: idle = loop completo step 2 (15fps;
	# subir a step 1 si entrecortado, regla Morgan), attack/cast = clip completo step 2, hurt corto.
	# Refinar con -Mode probe/debug si attack/cast trae wind-up largo u off-canvas.
	"100800":  { "idle": [0, 201, 2], "attack": [33, 57, 2], "cast": [0, 44, 1], "hurt": [0, 16, 1] },
	"100900":  { "idle": [0, 153, 2], "attack": [0, 62, 2], "cast": [0, 44, 1], "hurt": [0, 16, 1] },
	"200200":  { "idle": [0, 153, 2], "attack": [0, 30, 1], "cast": [0, 44, 1], "hurt": [0, 16, 1] },
	"102700":  { "idle": [0, 153, 2], "attack": [0, 44, 2], "cast": [0, 44, 2], "hurt": [0, 14, 1] },
	"2800100": { "idle": [0, 153, 2], "attack": [0, 56, 2], "cast": [0, 56, 2], "hurt": [0, 14, 1] },
	"2800110": { "idle": [0, 153, 2], "attack": [0, 56, 2], "cast": [0, 56, 2], "hurt": [0, 14, 1] },
	"2800120": { "idle": [0, 153, 2], "attack": [0, 153, 2], "cast": [0, 153, 2], "hurt": [0, 14, 1] },
	# Kagetora conserva su Quick oficial. Kenshin usa una seleccion segura de attack_a
	# definida en FRAMES_OVERRIDE: preparacion en suelo [0..20] y disparo [56..70].
	# Se omite el tramo intermedio donde el rig separa cuerpo y armas fuera del recorte.
	"303800": { "idle": [0, 154, 2], "attack": [12, 47, 1], "cast": [0, 42, 2], "hurt": [0, 16, 1] },
	"901820": { "idle": [0, 154, 2], "attack": [0, 70, 2], "cast": [0, 42, 2], "hurt": [0, 16, 1] },
	# Shuten Douji: Assassin (dos ascensiones visuales) y Caster de verano.
	# Ventanas iniciales; se refinan con list/probe antes del render definitivo.
	"602100": { "idle": [0, 154, 2], "attack": [0, 57, 1], "cast": [0, 79, 2], "hurt": [0, 16, 1] },
	"504000": { "idle": [0, 154, 2], "attack": [0, 87, 2], "cast": [0, 119, 2], "hurt": [0, 16, 1] },
	# Astolfo Rider: Quick conserva la lanza y el movimiento terrestre; las ventanas se
	# recortan al gesto completo sin esperar los 155 frames vacíos del contenedor FBX.
	"400400": { "idle": [0, 154, 2], "attack": [8, 62, 1], "cast": [0, 59, 2], "hurt": [0, 16, 1] },
	# U-Olga, primera apariencia: gesto de mando Quick antes de la embestida que
	# saca las armas del lienzo. Spell incluye la risa y recuperación; idle a 30fps.
	"4000100": { "idle": [0, 154, 1], "attack": [0, 33, 1], "cast": [0, 60, 2], "hurt": [0, 16, 1] },
	# Protectora: barrido terrestre Buster y gesto elevado de spell03, antes del
	# cambio de torso/mano que pertenece a la segunda mitad de la secuencia original.
	"4000120": { "idle": [0, 154, 1], "attack": [0, 33, 1], "cast": [0, 33, 1], "hurt": [0, 16, 1] },
}
const CLIP_FOR := { "idle": "wait", "attack": "attack_b", "cast": "spell", "hurt": "damage_01" }
# Overrides de clip por modelo: el attack_q de la Berserker de verano es el
# unico ataque a nivel de piso (lanza las espadas telequineticamente + patada
# acrobatica); attack_b y attack_a son surfs aereos sobre la espada.
const CLIP_OVERRIDE := {
	"704710": { "attack": "attack_q" },
	# Clips completos de ataque de Gil/Okita son incompatibles o quedan casi estaticos.
	"200200": { "attack": "spell" },
	"102700": { "attack": "spell" },
	"100800": { "cast": "spell02" },
	# Tiamat Femme Fatale (9935400) no tiene clip de ataque (solo wait/spell/damage_01):
	# usar spell como stand-in de attack hasta portar/improvisar uno.
	"9935400": { "attack": "spell" },
	"303800": { "attack": "attack_q" },
	"901820": { "attack": "attack_a" },
	"602100": { "attack": "attack_q" },
	"400400": { "attack": "attack_q" },
	"4000100": { "attack": "attack_q" },
	"4000120": { "cast": "spell03" },
}
# Anims excluidas del union de crop: el attack_b de Aesc lanza fragmentos de corona
# hasta el borde del canvas; en el save esos fragmentos se recortan y la figura queda.
# El attack_q de 704710 lanza las espadas telequineticas por TODO el canvas
# (union 2048x2048 = recorte muerto) — mismo tratamiento: las espadas se cortan
# en el borde del crop durante el ataque, la figura queda intacta.
# 400400 (Astolfo) salió del skip 2026-08-09: su attack_q tiene movimiento TERRESTRE (galope con
# la lanza) y excluirlo dejaba a la FIGURA entera fuera del union — 54/55 frames de attack
# recortados EN el WebP (reporte Steam «cut out of frame»). Con props que sí se cortan en el
# borde (espadas voladoras de Aesc/704710) el skip sigue siendo correcto.
const MEASURE_SKIP := { "505320": ["attack"], "704710": ["attack"] }
# Mallas de props ocultadas por modelo (patrones, match por contiene).
const HIDE_MESHES := {}
# Modelos con VARIOS atlas de textura (1 mesh, N superficies, cada una su atlas). Para estos
# se preserva la textura importada por superficie en vez de pisar todo con un atlas unico; el
# staging copia los N atlas con su nombre original (<id>_01/_02/_03.png) para que el import resuelva.
const MULTI_ATLAS := ["9935410"]  # Tiamat Bestia (3 atlas)
# Vortigern agrega/reordena demasiados huesos para retargetear con seguridad las
# curvas de 2800100. Se conserva su puppet oficial completo en pose de reposo.
const STATIC_VISUALS := ["2800120"]
# Factor extra sobre la escala normalizada por cabeza, para modelos GIGANTES (superGiant)
# cuyo cuerpo desborda el canvas aunque la cabeza quede a tamano normal (la Bestia de Tiamat:
# alas/colas enormes respecto de la cabeza). <1 achica para que entre toda la figura.
const SCALE_MULT := { "9935410": 0.42 }
# Recortes de compatibilidad: conservan exactamente el canvas y el pivote ya publicado
# aunque el clip alternativo tenga armas/capas que amplien la union automatica.
const CROP_OVERRIDE := {
	"200200": Rect2i(711, 851, 538, 867),
	"100800": Rect2i(259, 0, 1604, 1905),
	# Ambas identidades comparten este recorte y plano de suelo publicados. Fijarlo
	# permite re-renderizar una sola forma sin recalcular un canvas incompatible.
	"303800": Rect2i(12, 0, 2036, 1712),
	"901820": Rect2i(12, 0, 2036, 1712),
	# Oberon: encuadres publicados, medidos contra idle0 y attack_b0/28.
	# Conservarlos al reconstruir curvas evita cambiar pivotes normal/High.
	"2800100": Rect2i(411, 183, 1524, 1666),
	"2800110": Rect2i(368, 182, 1567, 1609),
}
# Huesos colapsados a escala 0 en cada pose (mismo truco que FACE_POSE): las 4
# espadas teal del NP de Castoria viven DENTRO de la malla weapon (no se pueden
# ocultar por nodo) colgadas de joint_weaponA-D; en el juego solo aparecen en el
# NP (clips treasureArms). joint_sword es el baculo — NO tocarlo.
const HIDE_BONES := { "504520": ["joint_weaponA", "joint_weaponB", "joint_weaponC", "joint_weaponD"] }

# Los dos rigs de Kagetora traen pequenas piezas selectoras bajo el plano del suelo.
# No pertenecen a la silueta jugable, pero get_used_rect las contaria y haria que el
# recorte compartido quedase mucho mas grande. Medir solo hasta 16 px bajo el suelo.
const GROUND_CLAMP_MODELS := ["303800", "901820"]

const FACE_POSE := {
	"joint_open_eye": 1.0, "joint_close_eye": 0.0,
	"joint_open_mouth": 0.0, "joint_close_mouth": 1.0,
	"joint_eyebrow": 1.0, "joint_eyebrow_attack": 0.0,
	# Rigs nuevos de FGO usan selectores A/B en lugar de open/close genericos.
	"joint_eye_openA": 1.0, "joint_eye_closeA": 0.0, "joint_eye_closeB": 0.0,
	"joint_eyebrowA": 1.0, "joint_eyebrowB": 0.0,
	"joint_mouth_closeA": 1.0, "joint_mouth_closeB": 0.0,
	"joint_mouth_openA": 0.0, "joint_mouth_openB": 0.0,
	# Kagetora (303800) y Kenshin (901820) usan nombres de selector distintos.
	"joint_eye": 1.0, "joint_eye_normal": 1.0, "joint_eye_close": 0.0,
	"joint_eye_smile": 0.0, "joint_eye_ta": 0.0,
	"joint_eyebrow_normal": 1.0, "joint_eyebrow_anger": 0.0, "joint_eyebrow_smile": 0.0,
	"joint_mouth": 1.0, "joint_mouth_normal": 1.0, "joint_mouth_open": 0.0,
	"joint_mouth_shout": 0.0, "joint_mouth_smile": 0.0,
}
# Lista EXPLICITA de frames por modelo/anim (gana sobre la ventana [from,to,step] de
# SELECT). Las Berserker de verano (704710/704720) tienen un idle (wait) que agacha la
# cabeza ~94% del ciclo => ojos tapados por el flequillo "la mayor parte del tiempo"
# (los ojos renderizan perfecto, el problema es la pose). La cabeza solo esta arriba en
# la costura del loop (154->0, que ES el punto de loop natural del clip). Re-ventaneamos
# el idle a ese tramo cabeza-arriba: la secuencia se guarda 000,001,... en ESTE orden. OJO: ese
# tramo es solo la "subida" (NO un loop cerrado): al repetir 009->000 (=clip4->clip150, no
# adyacentes) la cabeza/ojos SALTABAN. Por eso artoria_frames_berserker.tres se patchea a MANO a
# PING-PONG, pero NO alcanzo: el bob entero salta + el flequillo tapa/destapa el ojo. FIX FINAL:
# el idle del .tres se RECORTA a los 3 frames del PICO cabeza-arriba (saved 005-007 = clip 0,1,2 =
# tex_6/7/8), casi-estatico, sin bob -> el ojo no salta. Un re-render deberia rendear solo el pico
# (override [0,1,2]) o re-recortar el .tres. El save usa contador secuencial (no el indice).
const FRAMES_OVERRIDE := {
	"704710": { "idle": [150, 151, 152, 153, 154, 0, 1, 2, 3, 4] },
	"704720": { "idle": [150, 151, 152, 153, 154, 0, 1, 2, 3, 4] },
	"901820": { "attack": [0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 56, 57, 58, 59, 60, 61, 62, 63, 64, 65, 66, 67, 68, 69, 70] },
}

var _model: Node3D
var _visual_model: Node3D
var _player: AnimationPlayer
var _skeleton: Skeleton3D
var _carrier_skeleton: Skeleton3D
var _face_neutral := {}
var _model_id := ""
var _pass := PASS
var _debug_clips: Array[String] = []
var _debug_from := 0
var _debug_to := -1
var _debug_step := 5
var _force_retarget := false
var _binary_selectors: Dictionary = {}

@onready var _canvas: SubViewport = get_viewport() as SubViewport

func _ready() -> void:
	_parse_command_line()
	_canvas.transparent_bg = true

	for f in DirAccess.get_files_at("res://"):
		if f.ends_with(".png") and not f.begins_with("debug"):
			# Multi-atlas: los atlas se llaman <id>_01/_02/_03.png — el id del modelo es sin el sufijo.
			var rx := RegEx.new()
			rx.compile("_\\d+$")
			_model_id = rx.sub(f.get_basename(), "")
			break
	print("MODEL: ", _model_id, "  PASS: ", _pass)
	if _model_id in ["400400", "4000100", "4000120"]:
		_canvas.size = Vector2i(3072, 2048)
	if _model_id in ["4000100", "4000120"]:
		_canvas.msaa_3d = Viewport.MSAA_4X
		var selector_data = JSON.parse_string(FileAccess.get_file_as_string("res://uolga_selectors.json"))
		if not selector_data is Dictionary or not selector_data.has(_model_id):
			push_error("Faltan los selectores binarios verificados de " + _model_id)
			get_tree().quit(2)
			return
		_binary_selectors = selector_data[_model_id]

	var packed: PackedScene = load("res://chr.fbx")
	_visual_model = packed.instantiate()
	_player = _visual_model.find_child("AnimationPlayer", true, false)

	if _player == null and ResourceLoader.exists("res://anim.fbx"):
		# Las ascensiones alternativas traen malla/rig pero no AnimationClips en el
		# export CLI. Conducimos su Skin con el esqueleto animado oficial de la forma
		# base del mismo Servant; los nombres e indices de hueso son compatibles.
		_model = Node3D.new()
		_model.add_child(_visual_model)
		var carrier: Node3D = load("res://anim.fbx").instantiate()
		_model.add_child(carrier)
		_player = carrier.find_child("AnimationPlayer", true, false)
		_carrier_skeleton = _find_body_skeleton(carrier)
		_skeleton = _find_body_skeleton(_visual_model)
		for child in carrier.find_children("*", "MeshInstance3D", true, false):
			(child as MeshInstance3D).visible = false
	else:
		_model = _visual_model
		_skeleton = _find_body_skeleton(_visual_model)
	add_child(_model)

	if _player == null:
		push_error("El FBX no contiene AnimationPlayer y no hay anim.fbx conductor")
		get_tree().quit(2)
		return

	if _pass == "list":
		for anim_name in _player.get_animation_list():
			var a := _player.get_animation(anim_name)
			print("CLIP: ", anim_name, " len=", a.length, " frames=", int(a.length * FPS))
		print("=== DONE ===")
		get_tree().quit(0)
		return

	if _pass == "listdeep":
		# Volcar las pistas de los clips de ojos para saber qué animan (hueso o blendshape).
		for anim_name in _player.get_animation_list():
			if anim_name.contains("eye"):
				var a := _player.get_animation(anim_name)
				for ti in range(a.get_track_count()):
					print("EYETRACK ", anim_name, " type=", a.track_get_type(ti), " path=", a.track_get_path(ti))
		# El Skeleton3D y sus huesos no se materializan hasta que el AnimationPlayer
		# reproduce una vez (mismo motivo por el que el probe sí los halla y un dump
		# en frio no). Reproducir wait + esperar un frame antes de volcar.
		_player.play(_find_animation("wait"))
		_player.seek(0.0, true)
		await RenderingServer.frame_post_draw
		for child in _model.find_children("*", "MeshInstance3D", true, false):
			print("MESH: ", child.name)
			var m := child as MeshInstance3D
			if m.mesh != null:
				for bs in range(m.mesh.get_blend_shape_count()):
					print("BLENDSHAPE: ", m.mesh.get_blend_shape_name(bs))
				# Volcado de superficie -> material -> textura (para multi-atlas: que superficie usa que atlas).
				for su in range(m.mesh.get_surface_count()):
					var mat := m.get_active_material(su)
					var mname := mat.resource_name if mat != null else "<null>"
					var tex := ""
					if mat is BaseMaterial3D and (mat as BaseMaterial3D).albedo_texture != null:
						tex = (mat as BaseMaterial3D).albedo_texture.resource_path
					print("  SURFACE ", su, " mat=", mname, " tex=", tex)
		for sk in _model.find_children("*", "Skeleton3D", true, false):
			print("SKELETON: ", sk.name, " bones=", (sk as Skeleton3D).get_bone_count())
			for b in range((sk as Skeleton3D).get_bone_count()):
				print("BONE: ", (sk as Skeleton3D).get_bone_name(b))
		print("=== DONE ===")
		get_tree().quit(0)
		return

	# Normaliza con la pose wait f0, no con la pose de reposo del FBX: en algunos
	# modelos (Morgan Berserker) el reposo es gigante y la pose real queda a media altura.
	var wait_clip := _find_animation("wait")
	_player.play(wait_clip)
	_player.pause()
	_player.seek(0.0, true)
	_sync_visual_pose()
	_capture_face_neutral()
	var head_raw := _head_position()
	var s := 15.0 / head_raw.y if head_raw != Vector3.INF and head_raw.y > 0.0001 else 1000.0
	if SCALE_MULT.has(_model_id):
		s *= float(SCALE_MULT[_model_id])
	_model.scale = Vector3.ONE * s
	print("SCALE: ", s)

	# Volcado de huesos en el contexto donde el esqueleto SI existe (el list pass
	# en frio devuelve 0 huesos). Solo en debug, para diagnosticar nombres de cara.
	if _pass == "debug" and _skeleton != null:
		print("RBONECOUNT: ", _skeleton.get_bone_count())
		for b in range(_skeleton.get_bone_count()):
			print("RBONE: ", _skeleton.get_bone_name(b))

	if _pass == "probe":
		_probe_motion()
		print("=== DONE ===")
		get_tree().quit(0)
		return

	_setup_meshes()
	_setup_camera()

	if _pass == "measure":
		await _measure()
	elif _pass == "check":
		await _check_frame()
	elif _pass == "debug":
		await _debug_snaps()
	elif _pass == "faceexp":
		await _face_experiment()
	else:
		await _save_cropped()
	print("=== DONE ===")
	get_tree().quit(0)

func _parse_command_line() -> void:
	for argument in OS.get_cmdline_user_args():
		if argument.begins_with("--pass="):
			_pass = argument.trim_prefix("--pass=")
		elif argument.begins_with("--debug-clips="):
			for clip in argument.trim_prefix("--debug-clips=").split(",", false):
				_debug_clips.append(clip)
		elif argument.begins_with("--debug-from="):
			_debug_from = int(argument.trim_prefix("--debug-from="))
		elif argument.begins_with("--debug-to="):
			_debug_to = int(argument.trim_prefix("--debug-to="))
		elif argument.begins_with("--debug-step="):
			_debug_step = maxi(1, int(argument.trim_prefix("--debug-step=")))
		elif argument == "--force-retarget":
			_force_retarget = true

func _check_frame() -> void:
	var clip := _find_animation("wait")
	_player.play(clip)
	_player.pause()
	await _pose_anchored(clip, 76, INF)
	_capture().save_webp(ProjectSettings.globalize_path("res://debug_check.webp"), true, 0.95)

# Experimento de diagnostico: en el frame idle 77 barre cada hueso de expresion de
# ojos por separado, prueba reproducir el clip eye_open, y baja el alpha scissor,
# para descubrir QUE realmente muestra los ojos del modelo de verano (704710).
func _face_experiment() -> void:
	var clip := _find_animation("wait")
	var frame := 77
	var eyes := ["joint_eye_normal", "joint_eye_close", "joint_eye_re", "joint_eye_smile"]
	# 0) eye_open clip encima de la pose body (test fresco, antes de tocar huesos)
	_player.play(clip); _player.pause()
	await _pose_anchored(clip, frame, INF)
	var eo := _find_animation("eye_open")
	if _player.has_animation(eo):
		_player.play(eo); _player.seek(_player.get_animation(eo).length, true)
		_player.play(clip); _player.seek(float(frame) / FPS, true)
		await RenderingServer.frame_post_draw
		_capture().save_webp(ProjectSettings.globalize_path("res://faceexp_eyeopen.webp"), true, 0.95)
		print("FACEEXP eyeopen")
	# 1) barrido de cada expresion de ojos (resto a 0)
	var configs := {
		"normal": "joint_eye_normal", "re": "joint_eye_re",
		"smile": "joint_eye_smile", "close": "joint_eye_close",
	}
	for cfg in configs:
		_player.play(clip); _player.seek(float(frame) / FPS, true)
		for j in eyes:
			var bi := _skeleton.find_bone(j)
			if bi >= 0: _skeleton.set_bone_pose_scale(bi, Vector3.ONE * (1.0 if j == configs[cfg] else 0.0))
		await RenderingServer.frame_post_draw
		_capture().save_webp(ProjectSettings.globalize_path("res://faceexp_%s.webp" % cfg), true, 0.95)
		print("FACEEXP ", cfg)
	# 2) todas las expresiones de ojos a 1 (por si el rig las quiere todas visibles)
	_player.play(clip); _player.seek(float(frame) / FPS, true)
	for j in eyes:
		var bi := _skeleton.find_bone(j)
		if bi >= 0: _skeleton.set_bone_pose_scale(bi, Vector3.ONE)
	await RenderingServer.frame_post_draw
	_capture().save_webp(ProjectSettings.globalize_path("res://faceexp_all1.webp"), true, 0.95)
	print("FACEEXP all1")
	# 3) alpha scissor bajo + normal=1 (por si la linea del ojo cae bajo el umbral 0.4)
	for child in _visual_model.find_children("*", "MeshInstance3D", true, false):
		var mi := child as MeshInstance3D
		if not mi.visible: continue
		for su in range(mi.get_surface_override_material_count()):
			var m := mi.get_surface_override_material(su) as StandardMaterial3D
			if m != null: m.alpha_scissor_threshold = 0.02
	_player.play(clip); _player.seek(float(frame) / FPS, true)
	for j in eyes:
		var bi := _skeleton.find_bone(j)
		if bi >= 0: _skeleton.set_bone_pose_scale(bi, Vector3.ONE * (1.0 if j == "joint_eye_normal" else 0.0))
	await RenderingServer.frame_post_draw
	_capture().save_webp(ProjectSettings.globalize_path("res://faceexp_lowalpha.webp"), true, 0.95)
	print("FACEEXP lowalpha")

# Guarda capturas sin recorte (canvas completo) del primer/medio/ultimo frame
# de cada ventana, para inspeccion visual.
func _debug_snaps() -> void:
	if not _debug_clips.is_empty():
		for clip_short in _debug_clips:
			var clip := _find_animation(clip_short)
			var animation := _player.get_animation(clip)
			var last_frame := int(animation.length * FPS)
			if _debug_to >= 0:
				last_frame = mini(last_frame, _debug_to)
			var picks := range(_debug_from, last_frame + 1, _debug_step)
			_player.play(clip)
			_player.pause()
			var anchor_z := INF
			for frame_idx in picks:
				anchor_z = await _pose_anchored(clip, frame_idx, anchor_z)
				var image := _capture()
				image.save_webp(ProjectSettings.globalize_path("res://debug_%s_%03d.webp" % [clip_short, frame_idx]), true, 0.9)
			print("DEBUG ", clip_short, ": ", picks)
		return
	for anim in SELECT[_model_id].keys():
		var clip := _find_animation(_clip_for(anim))
		_player.play(clip)
		_player.pause()
		var frames := _selected_frames(anim)
		# Todos los frames de la ventana (el step de SELECT controla la densidad).
		var picks := frames
		var anchor_z := INF
		for i in picks:
			anchor_z = await _pose_anchored(clip, i, anchor_z)
			var img := _capture()
			img.save_webp(ProjectSettings.globalize_path("res://debug_%s_%03d.webp" % [anim, i]), true, 0.9)
		print("DEBUG ", anim, ": ", picks)

# Imprime cuanto se mueve el esqueleto por frame en los clips de accion,
# para elegir las ventanas SELECT sin renderizar.
func _probe_motion() -> void:
	for clip_short in ["attack_a", "attack_b", "attack_q", "attack_ex", "spell", "damage_01"]:
		var clip := _find_animation(clip_short)
		_player.play(clip)
		_player.pause()
		var total := int(_player.get_animation(clip).length * FPS)
		var prev := {}
		for i in range(total):
			_player.seek(float(i) / FPS, true)
			var cur := {}
			var motion := 0.0
			for b in range(_skeleton.get_bone_count()):
				var p: Vector3 = _skeleton.get_bone_global_pose(b).origin
				cur[b] = p
				if prev.has(b):
					motion += prev[b].distance_to(p)
			prev = cur
			print("MOTION %s %d %.3f" % [clip_short, i, motion])

func _clip_for(anim: String) -> String:
	if CLIP_OVERRIDE.has(_model_id) and CLIP_OVERRIDE[_model_id].has(anim):
		return CLIP_OVERRIDE[_model_id][anim]
	return CLIP_FOR[anim]

func _selected_frames(anim: String) -> Array:
	if FRAMES_OVERRIDE.has(_model_id) and FRAMES_OVERRIDE[_model_id].has(anim):
		return FRAMES_OVERRIDE[_model_id][anim].duplicate()
	var w: Array = SELECT[_model_id][anim]
	var frames := []
	var i: int = w[0]
	while i <= w[1]:
		frames.append(i)
		i += w[2]
	return frames

func _pose_frame(clip: String, frame_idx: int) -> void:
	_player.seek(float(frame_idx) / FPS, true)
	_sync_visual_pose()
	_apply_face_pose()
	# El CLI corrige la interpolación de estas curvas antes de importar el FBX.
	# El valor fuente .001 significa oculto: colapsarlo a cero elimina píxeles
	# residuales. Conservar posición evita estirar vértices con pesos compartidos.
	for joint in _binary_selectors.get(clip, []):
		var idx := _skeleton.find_bone(joint)
		if idx >= 0:
			var scale := _skeleton.get_bone_pose_scale(idx).abs()
			if maxf(scale.x, maxf(scale.y, scale.z)) <= 0.0011:
				_skeleton.set_bone_pose_scale(idx, Vector3.ZERO)

func _sync_visual_pose() -> void:
	if (_model_id in STATIC_VISUALS and not _force_retarget) or _carrier_skeleton == null or _skeleton == null:
		return
	for dst_idx in range(_skeleton.get_bone_count()):
		var src_idx := _carrier_skeleton.find_bone(_skeleton.get_bone_name(dst_idx))
		if src_idx < 0:
			continue
		_skeleton.set_bone_pose_position(dst_idx, _carrier_skeleton.get_bone_pose_position(src_idx))
		_skeleton.set_bone_pose_rotation(dst_idx, _carrier_skeleton.get_bone_pose_rotation(src_idx))
		_skeleton.set_bone_pose_scale(dst_idx, _carrier_skeleton.get_bone_pose_scale(src_idx))

func _capture() -> Image:
	return _canvas.get_texture().get_image()

func _measure() -> void:
	var union := Rect2i()
	var first := true
	for anim in SELECT[_model_id].keys():
		if MEASURE_SKIP.has(_model_id) and anim in MEASURE_SKIP[_model_id]:
			continue
		var clip := _find_animation(_clip_for(anim))
		_player.play(clip)
		_player.pause()
		var anchor_z := INF
		for i in _selected_frames(anim):
			anchor_z = await _pose_anchored(clip, i, anchor_z)
			var captured := _capture()
			var r := captured.get_used_rect()
			if _model_id in GROUND_CLAMP_MODELS:
				var ground_limit := int(ceil((CAM_SIZE * 0.32 + CAM_SIZE * 0.5) / CAM_SIZE * 2048.0)) + 16
				r = captured.get_region(Rect2i(0, 0, 2048, ground_limit)).get_used_rect()
			if r.size.x == 0:
				continue
			union = r if first else union.merge(r)
			first = false
	print("UNION: ", union.position.x, " ", union.position.y, " ", union.size.x, " ", union.size.y)
	var fa := FileAccess.open(CROP_FILE, FileAccess.READ_WRITE if FileAccess.file_exists(CROP_FILE) else FileAccess.WRITE)
	fa.seek_end()
	fa.store_line("%d %d %d %d" % [union.position.x, union.position.y, union.size.x, union.size.y])
	fa.close()

func _merged_crop() -> Rect2i:
	if CROP_OVERRIDE.has(_model_id):
		return CROP_OVERRIDE[_model_id]
	var union := Rect2i()
	var first := true
	var fa := FileAccess.open(CROP_FILE, FileAccess.READ)
	while not fa.eof_reached():
		var parts := fa.get_line().split(" ", false)
		if parts.size() == 4:
			var r := Rect2i(int(parts[0]), int(parts[1]), int(parts[2]), int(parts[3]))
			union = r if first else union.merge(r)
			first = false
	fa.close()
	# Margen de seguridad, dentro del lienzo.
	union = union.grow(16).intersection(Rect2i(Vector2i.ZERO, _canvas.size))
	return union

func _save_cropped() -> void:
	var crop := _merged_crop()
	var ground_row_full := (CAM_SIZE * 0.32 + CAM_SIZE * 0.5) / CAM_SIZE * 2048.0
	print("CROP: ", crop.position.x, " ", crop.position.y, " ", crop.size.x, " ", crop.size.y)
	print("GROUND_ROW_IN_CROP: ", ground_row_full - crop.position.y)
	print("CAM_CENTER_COL_IN_CROP: ", _canvas.size.x * 0.5 - crop.position.x)
	for anim in SELECT[_model_id].keys():
		var clip := _find_animation(_clip_for(anim))
		var dir: String = OUT_DIR + "/" + anim
		DirAccess.make_dir_recursive_absolute(ProjectSettings.globalize_path(dir))
		_player.play(clip)
		_player.pause()
		var anchor_z := INF
		var n := 0
		for i in _selected_frames(anim):
			anchor_z = await _pose_anchored(clip, i, anchor_z)
			var img := _capture().get_region(crop)
			# U-Olga retains source colors; the runtime import applies its own size cap.
			var lossy := not _model_id in ["4000100", "4000120"]
			img.save_webp(ProjectSettings.globalize_path("%s/%03d.webp" % [dir, n]), lossy, 0.9)
			n += 1
		print("  ", anim, ": ", n, " frames")

func _pose_anchored(clip: String, frame_idx: int, anchor_z: float) -> float:
	_model.position = Vector3.ZERO
	_pose_frame(clip, frame_idx)
	var head := _head_position()
	var z := head.z if head != Vector3.INF else 0.0
	if anchor_z == INF:
		anchor_z = z
	_model.position = Vector3(0, 0, anchor_z - z)
	await RenderingServer.frame_post_draw
	return anchor_z

func _setup_meshes() -> void:
	var multi := _model_id in MULTI_ATLAS
	# Modelos de 1 textura: atlas unico cargado a mano. En multi-atlas (p.ej. la Bestia de
	# Tiamat, 3 atlas) cada superficie ya trae su textura resuelta por el import (los N atlas
	# se stagean con su nombre original) — se preserva por superficie.
	var atlas: Texture2D = null
	if not multi and ResourceLoader.exists("res://" + _model_id + ".png"):
		atlas = load("res://" + _model_id + ".png")
	var best_body := ""
	for child in _visual_model.find_children("*", "MeshInstance3D", true, false):
		var nm := String(child.name)
		if nm.begins_with("body") and nm > best_body:
			best_body = nm
	for child in _visual_model.find_children("*", "MeshInstance3D", true, false):
		var mi := child as MeshInstance3D
		var nm := String(mi.name)
		var show := not nm.begins_with("body") or nm == best_body
		if HIDE_MESHES.has(_model_id):
			for pat in HIDE_MESHES[_model_id]:
				if nm.contains(pat):
					show = false
		mi.visible = show
		if not show:
			continue
		var surf_count := mi.mesh.get_surface_count() if mi.mesh != null else mi.get_surface_override_material_count()
		for su in range(surf_count):
			var tex := atlas
			if multi:
				var src := mi.get_active_material(su)
				if src is BaseMaterial3D and (src as BaseMaterial3D).albedo_texture != null:
					tex = (src as BaseMaterial3D).albedo_texture
			var mat := StandardMaterial3D.new()
			mat.albedo_texture = tex
			mat.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
			mat.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA_SCISSOR
			mat.alpha_scissor_threshold = 0.4
			if _model_id in ["4000100", "4000120"]:
				mat.alpha_antialiasing_mode = BaseMaterial3D.ALPHA_ANTIALIASING_ALPHA_TO_COVERAGE
			mat.cull_mode = BaseMaterial3D.CULL_DISABLED
			mi.set_surface_override_material(su, mat)

func _find_body_skeleton(root: Node3D) -> Skeleton3D:
	var best_body: MeshInstance3D
	for child in root.find_children("*", "MeshInstance3D", true, false):
		var mesh := child as MeshInstance3D
		if not String(mesh.name).begins_with("body"):
			continue
		if best_body == null or String(mesh.name) > String(best_body.name):
			best_body = mesh
	if best_body != null and not best_body.skeleton.is_empty():
		var bound := best_body.get_node_or_null(best_body.skeleton) as Skeleton3D
		if bound != null:
			return bound
	return root.find_child("Skeleton3D", true, false) as Skeleton3D

func _setup_camera() -> void:
	var cam := Camera3D.new()
	cam.projection = Camera3D.PROJECTION_ORTHOGONAL
	cam.keep_aspect = Camera3D.KEEP_HEIGHT
	cam.size = CAM_SIZE
	var head := _head_position()
	var center := Vector3(0, CAM_SIZE * 0.32, head.z if head != Vector3.INF else 0.0)
	add_child(cam)
	cam.look_at_from_position(center + Vector3(100.0, 0, 0), center, Vector3.UP)
	cam.current = true

	var light := DirectionalLight3D.new()
	light.rotation_degrees = Vector3(-30, 20, 0)
	light.light_energy = 1.2
	add_child(light)
	var env := WorldEnvironment.new()
	var e := Environment.new()
	e.ambient_light_source = Environment.AMBIENT_SOURCE_COLOR
	e.ambient_light_color = Color(1, 1, 1)
	e.ambient_light_energy = 1.0
	env.environment = e
	add_child(env)

func _head_position() -> Vector3:
	if _skeleton == null:
		_skeleton = _model.find_child("Skeleton3D", true, false)
		if _skeleton == null:
			return Vector3.INF
	var idx := _skeleton.find_bone("joint_head")
	if idx < 0:
		# Rigs FGO mas viejos (p.ej. Kagetora 303800) nombran el pivote humano
		# joint_head_root; no confundirlo con joint_h_head_root (la montura).
		idx = _skeleton.find_bone("joint_head_root")
	if idx < 0:
		return Vector3.INF
	return (_skeleton.global_transform * _skeleton.get_bone_global_pose(idx)).origin

func _find_animation(clip: String) -> String:
	for anim_name in _player.get_animation_list():
		if anim_name == clip or anim_name.ends_with("|" + clip) or anim_name.ends_with("/" + clip):
			return anim_name
	# Modelos de verano/Castoria: clips con sufijo de ascension ("wait_level_3").
	# El prefijo con "_level" evita que "attack_b" agarre "attack_b02_level_3".
	for anim_name in _player.get_animation_list():
		if anim_name.begins_with(clip + "_level"):
			return anim_name
	for anim_name in _player.get_animation_list():
		if anim_name.begins_with(clip):
			return anim_name
	return clip

func _apply_face_pose() -> void:
	if _skeleton == null:
		return
	for joint in FACE_POSE.keys():
		var idx := _skeleton.find_bone(joint)
		if idx >= 0:
			var amount: float = FACE_POSE[joint]
			_skeleton.set_bone_pose_scale(idx, Vector3.ONE * amount)
			# Una malla skinned escalada exactamente a cero todavia rasteriza todos
			# sus vertices sobre un unico pixel. Alejar los selectores inactivos
			# evita esos ojos/bocas diminutos flotando fuera del personaje.
			if amount == 0.0:
				_skeleton.set_bone_pose_position(idx, Vector3(0.0, 1000.0, 0.0))
			elif _face_neutral.has(joint):
				var neutral: Dictionary = _face_neutral[joint]
				_skeleton.set_bone_pose_position(idx, neutral.position)
				_skeleton.set_bone_pose_rotation(idx, neutral.rotation)
	if HIDE_BONES.has(_model_id):
		for joint in HIDE_BONES[_model_id]:
			var idx := _skeleton.find_bone(joint)
			if idx >= 0:
				_skeleton.set_bone_pose_scale(idx, Vector3.ONE * 0.0001)

func _capture_face_neutral() -> void:
	if _skeleton == null:
		return
	for joint in FACE_POSE.keys():
		var idx := _skeleton.find_bone(joint)
		if idx >= 0:
			_face_neutral[joint] = {
				"position": _skeleton.get_bone_pose_position(idx),
				"rotation": _skeleton.get_bone_pose_rotation(idx),
			}
