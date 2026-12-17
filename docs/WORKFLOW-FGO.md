# Playbook: cómo crear un personaje de FGO para Slay the Spire 2

Playbook actualizado para el monorepo (2026-09-10). Elegir las secciones pertinentes al trabajo:
un personaje nuevo recorre diseño, implementación y producción; una corrección usa sólo su alcance.
Las instrucciones del usuario y las decisiones aprobadas mandan sobre propuestas históricas. El diseño
vigente define el comportamiento esperado; el motor identificado determina los contratos técnicos.

Las fuentes canónicas de las skills están en [`../skills/`](../skills/). El flujo de ejecución y
recuperación está en §8. `STATUS` aporta el estado reciente; las entradas viejas son antecedentes.

---

## 0. Prerequisitos (una sola vez por máquina)

- **.NET 9+ SDK** (`dotnet --list-sdks`).
- **MegaDot** (https://megadot.megacrit.com/): identificar la versión admitida por el juego y la ruta efectiva de `GodotPath`; consultar `release_info.json` y los imports del csproj. `MegaDot/` y `MegaDotLinux/` son ubicaciones locales posibles, no garantías de instalación.
- **BaseLib/RitsuLib**: baseline de compilación en `Sts2Compatibility.props`, requisitos de runtime en los manifiestos. Verificar compatibilidad con las versiones instaladas por Workshop; una versión posterior no se acepta ni se rechaza sólo por diferir del pin. No duplicar dependencias instaladas entre `mods/` y Workshop.
- Templates: `dotnet new install Alchyr.Sts2.Templates`.
- **AssetStudioMod 0.19.0 portable + helper del repo** para FBX con animaciones en Linux. Instalación, dependencias nativas y comandos en [TOOLCHAIN-LINUX.md](TOOLCHAIN-LINUX.md). La GUI de Windows sigue siendo una alternativa.
- Identificar las referencias por rama y versión antes de decompilar o compilar. `decompiled/` puede ser un enlace a BETA. Usar DecompilerServer si está expuesto, o el decompilado/herramientas locales disponibles; consultar [entorno y validación](../skills/sts2-fgo-mod-development/references/project-guardrails.md).

## 1. Crear el proyecto

```
dotnet new alchyrsts2charmod -n <NombreMod> -o <repo>\<NombreMod> -M <Autor>
```
- Editar `Directory.Build.props`: ruta de MegaDot.
- Reutilizar los pins de `Sts2Compatibility.props` y verificar los mínimos del manifiesto.
- El `id` del manifest NO se cambia nunca.
- `dotnet build` debe fallar SOLO con errores STS001 de localización = setup correcto.

## 2. Conseguir los assets del servant (Atlas Academy, sin login)

ID del servant: buscar en https://apps.atlasacademy.io/db (Mash=800100; trajes tienen ID propio).

| Asset | URL |
|---|---|
| Catálogo del servant | `api.atlasacademy.io/nice/JP/servant/<collectionNo>?lore=true` (skills, NPs, trajes, charagraphs) |
| Bundle del modelo de batalla | `static.atlasacademy.io/JP/Servants/<id>/<id>` (UnityFS sin cifrar) |
| Atlas de texturas | `static.atlasacademy.io/JP/Servants/<id>/textures/<id>.png` |
| Charagraphs | `static.atlasacademy.io/JP/CharaGraph/<id>/<id>a.png` |
| Arte de CE (cartas) | `static.atlasacademy.io/JP/CharaGraph/<ceAssetId>/<ceAssetId>a.png` (512×875) |
| Iconos de skill | `static.atlasacademy.io/JP/SkillIcons/skill_XXXXX.png` |
| Iconos de item | `static.atlasacademy.io/JP/Items/<id>.png` |
| Catálogo de CEs | `api.atlasacademy.io/export/JP/basic_equip_lang_en.json` → extraer TSV con `tools/` |

⚠️ La API rate-limitea: `Start-Sleep -Milliseconds 800` entre requests en loops.

**Regla de LORE (obligatoria):** al investigar el lore/voz/kit de un personaje, buscá en fuentes
**japonesas Y chino simplificado a la vez para corroborar** (no una sola): JP = Wikipedia日本語,
TYPE-MOON Wiki/typemoon.wiki, ニコニコ大百科, pixiv百科, 円谷プロ (tokusatsu); 中文 = Mooncell `fgo.wiki`,
Moegirl `mzh.moegirl.org.cn`, Baidu百科, zh.wikipedia. El **japonés es la línea base** del que derivan
diseño y traducciones. Las **frases/voces se escriben ORIGINALES** (inspiradas en la personalidad
canónica, NO transcripciones del juego). Reutilizar fuentes verificadas cuando sigan aplicando y
registrar qué se corroboró. El japonés se registra en `docs/VOICE-LINES.md`; no depender de un workflow
guardado en una sesión antigua para recuperar la procedencia.

**Descargar bundles**: `tools/fetch_fgo_bundle.ps1 -Ids <id>[,<id>...] [-Texture]` → baja a
`assets/reference/bundles/<id>.bundle`, verifica el magic `UnityFS` y rate-limitea (las bundles
están **gitignoradas** — son binarios descargables on-demand). Para hallar/verificar IDs:
los mappings existentes y la query `api.atlasacademy.io/basic/JP/svt/search?name=<nombre>`.

**Gotchas de assets (aprendidos con Tiamat, 2026-06-13):**
- **`manifest.json` nuevo**: AA ahora sirve `…/Servants/<id>/manifest.json` listando los paths, pero
  el patrón viejo `…/Servants/<id>/<id>` (sin extensión) SIGUE devolviendo el UnityFS — el fetch script vale.
- **Texturas en `/textures/`** (no la raíz) y un modelo puede tener **VARIOS atlas** (`<id>_01/_02/_03.png`).
  ⚠️ `render.gd:_setup_meshes` aplica UN atlas a todas las superficies → un modelo multi-atlas NO
  renderiza bien sin agregar mapeo surface→atlas (pendiente; bloquea p.ej. la forma Bestia de Tiamat).
- **Enemies/jefes**: una entidad puede tener DOS svtIds — uno `enemyCollectionDetail` (la "ficha",
  puppet a veces INCOMPLETO: solo wait/spell/damage) y otro `type=enemy` (la instancia de combate, clips
  completos). Verificar los AnimationClips reales (UnityPy `pip install unitypy`, o el pass `list`) antes
  de elegir. Caso Tiamat: 9935400=ficha (3 clips, sin attack) vs 9935410=combate (8 clips).
- **Jefes gigantes (`superGiant`)**: pueden SÍ tener puppet extraíble (Tiamat Beast 9935410 lo tiene);
  no asumir que no. La escala gigante la normaliza el renderer por `joint_head`.

## 3. Animaciones del modelo original (el pipeline estrella)

1. **Exportar rig y clips**: en Linux ejecutar `python3 tools/export_fgo_animator.py <id>.bundle <salida>`; genera `<salida>/Animator/chr/chr.fbx` y sus texturas. El helper selecciona `Animator` y `AnimationClip` explícitamente: el CLI upstream 0.19.0 omite los clips en su filtro Animator aunque se pida `--fbx-animation=all`. Validado con Mash 800100 (19 clips y 152 frames) y U-Olga 4000110 (segunda apariencia; 22 clips y seis snapshots), importados en MegaDot. Confirmar identidad con metadatos e imagen: 9937130 es Lahmu, identificado incorrectamente como U-Olga en la prueba inicial. [Dependencias y reproducción](TOOLCHAIN-LINUX.md). Alternativa Windows: GUI → Load bundle → seleccionar Animator `chr` + TODOS los AnimationClips → **"Export Animator + selected AnimationClips"**. El tamaño del FBX por sí solo no demuestra animación: comprobar clips y poses antes de renderizar.
2. **Renderizar** con `tools/render_project/` (proyecto Godot que corre MegaDot):
   - Editar `render.gd`: dict `SELECT` con las ventanas de frames por modelo (medirlas tras un primer render explorando), `CLIP_FOR` (wait→idle, attack_b→attack, spell→cast, damage_01→hurt).
   - Secuencia: measure ×N formas (acumula crop común) → save ×N → revisión de frames → copia al mod. `python3 tools/render_fgo.py --preset mash --mode render` ejecuta esa secuencia en proyectos aislados y guarda frames/logs en staging. Los ocho `render_all*.ps1` y `probe_animation_clips.ps1` son adaptadores del mismo comando; admiten `-MegaDot`, `-ExtractedDir`, `-BundlesDir` y `-Output`. Ya no editan `const PASS` ni reemplazan automáticamente frames del mod. Para reutilizar una medición: `--mode save --crop-file <crop_union.txt>`. [Comandos y límites](TOOLCHAIN-LINUX.md).
   - Conocimiento embebido en render.gd (NO retocar sin entender):
     - Cámara mira por el eje **X** (los puppets FGO son planos mirando de costado).
     - **Cara**: FGO muestra/oculta ojos/boca/cejas escalando huesos (`joint_open_eye`=1, `joint_close_eye`=0, `joint_close_mouth`=1, `joint_open_mouth`=0, cejas) — algunos modelos usan nombres alternativos (`joint_eyeA-D`, o un SELECTOR de expresión `joint_eye_normal/close/re/smile` + `joint_mouth_*` en los costumes de verano) cuya pose de reposo ya está bien. ⚠️ La visibilidad del ojo NO siempre es escala de hueso: si la cara muestra cejas/boca pero NO ojos, casi seguro es la POSE de la cabeza (ver gotcha del idle cabizbajo), no la cara — verificá renderizando el frame 0 antes de tocar `FACE_POSE`.
     - **Escala normalizada por el hueso de la cabeza** (15.0/head_raw.y) — los AABB de mesh mienten (capas/mascotas los inflan).
     - **Root motion**: solo se cancela el desplazamiento horizontal (anclar Z de la cabeza al frame 0); el vertical es animación real.
     - **Lienzo 2048×2048 + crop común** medido con `get_used_rect()`; U-Olga usa 3072×2048 para conservar los aros completos sin reducir la densidad vertical. Medir pivotes por forma después del import.
     - Salida WebP: U-Olga usa `save_webp(..., false, ...)` sin pérdida; los demás modelos conservan el perfil anterior con pérdida a 0,9. El import del mod aplica después su compresión y límite de tamaño.
     - Frames en blanco durante dashes = normal (ventanas con hash para detectar la acción real).
2.bis. **Gotchas de modelos nuevos** (aprendidos con Artoria 2026-06-12):
   - **Uniones de U-Olga y Oberon**: exportar sus clips con `export_fgo_animator.py --bake-streamed-curves`; el export antiguo pierde coeficientes cúbicos Unity y puede separar manos o cabeza del cuerpo. `render`/`save` exige metadatos cuyo hash corresponda al FBX animado y fija ufbx sin optimización/compresión de animación. Invierno `2800110` usa la malla sin clips y el driver `2800100`: se valida este último. Desactivar sólo el optimizador no arregla la cabeza de Oberon. Los crops publicados de ambas formas están en `CROP_OVERRIDE`; conservarlos al regenerar frames para mantener pivotes y escala normal/High. Ver [toolchain Linux](TOOLCHAIN-LINUX.md) y evidencia en `FINDINGS.md`.
   - **Selectores binarios de U-Olga (4000100/4000120)**: el FBX7300 exportado lleva claves de escala .001/1 con flags cúbicos8456. Godot interpola valores negativos entre ellas y muestra piernas/capas invertidas. `render_fgo.py` aplica `fgo_fbx_selectors.py` únicamente a la copia temporal de estos dos rigs: flags4 lineales en curvas XYZ binarias, preservando todos los demás bytes. Contrasta las listas con `uolga_selectors.json` y registra hashes. El renderer colapsa sólo los valores ocultos ≤.0011 a cero, **sin mover huesos**: moverlos lejos puede estirar vértices con pesos compartidos. No aplicar el umbral.5 ni forzar todas las escalas a1.
   - Algunos modelos nombran los clips con sufijo de ascensión (`wait_level_3`, no `wait`) — `_find_animation` de render.gd ya matchea por prefijo `clip + "_level"`.
   - **Props del NP dentro de la malla `weapon`** (no como malla separada): no se pueden ocultar por nodo — colapsarlos por HUESO con `HIDE_BONES` (escala 0.0001, mismo truco que FACE_POSE). Castoria: las 4 espadas teal cuelgan de `joint_weaponA-D` (`joint_sword` es el báculo). El pass `list` imprime CLIP/MESH/BONE para identificarlos.
   - **Elegir el clip de ataque mirando los snaps, no solo el probe**: attack_b/attack_a de la Berserker de verano son surfs aéreos con root motion salvaje (la figura sale del canvas); attack_q era el único a nivel de piso. `CLIP_OVERRIDE` por modelo.
   - Si un clip llena el canvas entero (espadas telequinéticas, piano de hielo del spell de 704720), la unión queda 2048×2048 = recorte muerto → `MEASURE_SKIP` esa anim (los props se cortan en el borde, la figura queda) o recortar la ventana ANTES de que aparezca el prop (precedente: espejo de Morgan).
   - **Idle (wait) que agacha la cabeza ⇒ "sin ojos la mayor parte del tiempo"** (aprendido con la Berserker de verano 704710/704720, 2026-06-13): su `wait` es un cabeceo que baja la cabeza ~94% del ciclo (el flequillo tapa los ojos); la cabeza solo está arriba en la costura del loop (`154→0`). Los ojos renderizan PERFECTO (verificar con frame 0/154) — no es bug de cara. Fix: `FRAMES_OVERRIDE` (lista explícita de frames por modelo/anim, gana sobre `SELECT`) re-ventanea el idle al tramo cabeza-arriba CRUZANDO `154→0` (p.ej. `[150,151,152,153,154,0,1,2,3,4]`): el save numera 000,001… en ese orden y loopea sin salto porque cruza el punto de loop natural del clip. El idle queda corto (10 frames) ⇒ bajarle la velocidad en el `.tres` (≈14fps) para un cabeceo calmo. El pass `list` ahora vuelca CLIP/MESH/**BONE**/EYETRACK/BLENDSHAPE (reproduce wait antes de volcar, si no el esqueleto da 0 huesos); el pass `debug` vuelca `RBONE`; existe un pass `faceexp` + `crop_face.gd` para barrer/ampliar la cara cuando el rig es raro. Para pases especializados como `faceexp`, invocar el renderer en un proyecto aislado; el runner común expone sólo los modos documentados y ya no usa `Set-Pass`.
3. **SpriteFrames**: `tools/make_frames_tres.ps1` genera los `.tres` (idle loop **30fps**, attack 30, cast 15, hurt/die 30; die = hurt). ⚠️ El idle a 15fps (step 2) se ve ENTRECORTADO en modelos con pelo/capa fluidos (feedback de playtest con Morgan) — renderizar idle con step 1 y speed 30.
4. **Escena** `<char>_visuals.tscn`: Control + `Visuals`(Node2D) + AnimatedSprite2D (`flip_h = true`, el juego espeja al jugador) + script `mash_sprite.gd` (volver a idle al terminar) + Bounds + markers. BaseLib detecta el AnimatedSprite2D y rutea las señales con animaciones llamadas **idle/attack/cast/hurt/die**. Para centrar X no alcanza con `CAM_CENTER`: medir el centro alfa de todos los frames `idle`, aplicar el factor real de `process/size_limit` y la escala del sprite, e invertir la compensación por `flip_h`. Para apoyar los pies, usar `SpriteY = (sourceHeight/2 - alphaBottom) * min(1, sizeLimit/max(sourceSize)) * spriteScale`; recalcular también `Bounds`, `IntentPosition` y `CenterPos` con el alto importado. Cada forma con un lienzo distinto necesita su propio `SpriteX/SpriteY`.
5. **Cambio de forma en combate**: un `.tres` por forma + swap de `sprite.SpriteFrames` vía `NCombatRoom.Instance.GetCreatureNode(creature).FindChild("Sprite")` (ver `FormVisuals.cs`). ⚠️ `ResourceLoader.Load` sincrónico de un `.tres` con cientos de WebP congela el hilo de simulación y puede cortar el heartbeat multijugador. Usar siempre `ResourceLoader.LoadThreadedRequest(path, "SpriteFrames", useSubThreads: true)`. `FormVisuals` solicita sólo la forma visible de cada personaje y carga alternativas bajo demanda, tanto en solitario como en co-op; libera referencias al salir del combate. La **starter relic** debe ejecutar `FormSwitch.Enter<FormaInicial>(null, creature, null)` en `BeforeCombatStartLate`: fija la pasiva inicial y dispara la carga sin contar como cambio de forma.
6. Al agregar texturas o cambiar imports, **normalizar sólo los imports afectados** con `tools/patch_webp_imports.ps1` antes del publish: `compress/mode=1`, `lossy_quality=0.85`, `mipmaps/generate=true`, límite general de 1024 y **`process/size_limit=768` para `character/frames*`**. Los frames RGBA8 con mipmaps ocupan memoria según sus dimensiones descomprimidas, no según el tamaño del PCK. Al cambiar el límite, multiplicar la escala previa por `oldEffectiveMax / newEffectiveMax` para conservar exactamente el tamaño visible; `oldEffectiveMax = min(sourceMax, oldLimit)`. Recalcular además el pivote X/Y cuando cambie el lienzo importado. Luego publicar de nuevo.

## 4. Arte de cartas (CEs oficiales)

Para ilustraciones nuevas encargadas con IA, seguir la [guía de Claude y ChatGPT Images](ART-CARDS-CLAUDE.md).
Incluye la plantilla de trabajo, el ejemplo aprobado de Llamarada Solar y la revisión a tamaño de carta.

1. TSV del catálogo: regex sobre `basic_equip_lang_en.json` → `collectionNo \t assetId \t nombre`.
2. **Matcheo temático**: seguir [arte y producción](../skills/sts2-fgo-mod-development/references/art-workflow.md): efecto → CE real → alternativas → deduplicación global → inspección del recorte. Los JS en `.claude/workflows/` son históricos y requieren el host de Claude; usar herramientas disponibles, sin ejecutarlos en Codex.
3. En Linux usar `python tools/py/make_card_art.py --help` y pasar el CSV/rutas que declara ese comando. En Windows también existe `tools/make_card_art.ps1 -MappingCsv <csv>` (System.Drawing). Ambos producen `card_portraits/<id>.png` (500×380) + `big/` (1000×760); verificar foco y dimensiones.
4. Iconos de powers = iconos de skill FGO; reliquias = iconos de item (con `_outline` = silueta blanca del alpha): `tools/make_icons.ps1`. ⚠️ Para powers que son ESTADOS del juego original (Maldición, quemadura, veneno…) usar el icono de **estado** real (`static.atlasacademy.io/JP/BuffIcons/bufficon_XXX.png` — Curse = `bufficon_521`; sacarlo del campo `buffs[].icon` del JSON de un servant que lo aplique), NO un icono de skill: los jugadores de FGO reconocen el estado (feedback de playtest).
   En Linux los equivalentes de iconos y caras están en `tools/py/`; consultar sus argumentos.
5. Pantalla de selección: bg = escena Control con arte atenuado; `char_select_*.png` = charagraph (+ gris para locked); icono/marker = recorte de cara con `tools/make_face_icons.ps1` (calibrar -FaceX/-FaceY mirando el resultado: el centro de la cara NUNCA es donde uno cree).
6. **Tienda y fogata** (si no se hace, sale el Ironclad placeholder): override `CustomMerchantAnimPath` y `CustomRestSiteAnimPath`. Mercader = Node2D + AnimatedSprite2D con anim `idle` (BaseLib la encuentra recursivamente; también acepta un `.png` directo). Fogata = igual PERO necesita `ControlRoot` (Control hijo directo) + `%Hitbox` (unique name); reticle y thought-bubbles se autogeneran del Hitbox. Usar `flip_h = true` para mirar al mercader/fogata. **No negar automáticamente el pivote X de combate**: si las tres escenas tienen el mismo espejo del sprite y ningún padre con escala X negativa, usan el mismo pivote. Verificado para U-Olga contra la cadena real MAIN/BETA y BaseLib 3.4.5; `NRestSiteCharacter.FlipX` sólo afecta sus hijos `SpineSprite`/`ControlRoot`, no al `AnimatedSprite2D` hermano. Esto corrige la recomendación anterior de negar X, sin recalibrar los otros personajes.
7. **Fuentes del paquete**: usar arte oficial o excepciones de procedencia/licencia ya aprobadas
   para ese personaje. No incorporar fanart sin autorización verificable. Para
   cartas y pantallas elegir `CharaGraph`, CE, Command Card, iconos o capturas del cliente oficial de
   FGO servidos por Atlas Academy. Registrar `assetId`, nombre y foco de recorte en un CSV bajo
   `assets/reference/ce/`; `tools/make_card_art.ps1` acepta `cropX`/`cropY` opcionales para conservar
   la cara o el objeto principal sin recurrir a otra fuente.
   El inventario debe cubrir cada carta localizada actual exactamente una vez. Registrar las
   excepciones CharaGraph por proyecto/carta/asset en `assets/reference/card_art_exceptions.csv`;
   para pinturas, conservar el archivo Commons exacto de su catálogo. Contrato y selecciones
   curadas: [ART-AUDIT.md](ART-AUDIT.md). El auditor PowerShell de identidad usa el mismo
   Python/Pillow que Linux y compara referencias normal/grande de todas las categorías, incluidas
   Command Cards. No regenerar los recortes de Morgan con los scripts de julio.

## 4.5 Arquitectura: cómo encarar el próximo personaje

**Un mod por personaje + FGOCore como mod-librería compartido.** NUNCA un mod general con varios personajes:
- El pck por personaje pesa ~120 MB (frames de animación) — un mod general cargaría todo siempre.
- Un personaje con una excepción al registrarse tira abajo el mod entero (radio de explosión).
- Multijugador sincroniza mods por versión: mods chicos y estables = menos fricción.
- El `id` del manifest es inmutable: no hay vuelta atrás de un mod general.

**FGOCore** (`FGOCore/` en este repo) contiene lo compartido: Carga NP y niveles de NP,
**Críticos v2** (banco 0–100, reserva 50, ×1,5 por carta, `CritReady` y recompensa Quick
posresolución), formas, retención de Bloqueo, Maldición, Alzarse, Overcharge, atributos FGO,
Evasión, Sello de Habilidad, Certero/Sure Hit, vínculo por run y las cartas meme incoloras.
`FgoCombatState` guarda flags/contadores efímeros de turno o combate en powers ocultos sincronizados;
usar eso en vez de campos privados cuando guardar/cargar deba conservar el uso. Los hooks de preview
(`ModifyDamage*`, `ModifyBlock*`) sólo calculan: nunca consumen cargas.

⚠️ **CAMBIO DE API PÚBLICA DE FGOCORE**: preparar FGOCore y todos los personajes consumidores
en la misma pasada, descubiertos desde los csproj/manifiestos actuales. Un DLL
viejo contra una API nueva produce `MissingMethodException`/`ReflectionTypeLoadException` y el mod
puede omitirse silenciosamente. Los iconos core viven en su PCK; los modelos propios que extienden
clases core re-overridean sus rutas. Los manifests usan dependencias con `min_version`, los proyectos
referencian `FGOCore.dll` con `Private=false` y el orden es FGOCore primero. Migrar un modelo entre
mods cambia su ID y rompe runs activas que lo contengan.

Checklist del personaje nuevo: copiar `MashShielder/` como plantilla → cambiar id/nombres → borrar contenido Mash-específico → seguir §2-§4 para assets → mecánicas nuevas sobre las bases de FGOCore.

## 4.6 Diseño de pools (estilo JeanneAlter — estándar desde el rediseño v2, 2026-06-11)

Análisis fuente: `assets/reference/jeanne_anatomy.json` (anatomía del mod JeanneAlter, la
referencia del usuario) y `pools_audit.json`. Reglas que TODO pool nuevo cumple:

1. **Básicas de comando Buster/Arts/Quick** en cada personaje (1⚡: 10 daño / 6 + 30 NP /
   6 + 30 estrellas; arte = retrato `card_servant_1.png` de Atlas con 3 bandas de crop).
   Mazo inicial estilo QAABB sesgado a la identidad (Mash más Defender, Morgan más Buster).
2. **Conectividad ≥90% en comunes**: cada común lee o escribe ≥1 recurso propio. Las
   comunes son ENGRANAJES DE CONVERSIÓN, no vanilla-with-numbers. Pares espejo a 0⚡
   (50 NP ↔ 50 estrellas) garantizan que ningún medidor se estanque.
3. **Denominaciones fijas** 10/20/30/50/100 (básica=30, gate=50, umbral/payoff=100).
4. **Starter relic = motor**: convierte eventos universales en recursos del kit
   (golpe-totalmente-bloqueado→estrellas en Mash; perder-Vida→estrellas en Morgan),
   SIEMPRE con cap de 3 procs/turno (reset en `BeforeSideTurnStart` y sólo si
   `participants.Contains(Owner)`). Los riders del pool se calibran contra ese flujo garantizado.
5. **Glow dorado** (`ShouldGlowGoldInternal`) en TODA carta condicional — hace visibles
   los hilos en la mano.
6. **Los poderes engordan hilos existentes**, no abren nuevos.
7. **Pipeline**: para personaje nuevo o rediseño grande, alternativas y revisión por balance,
   implementabilidad, fidelidad y diversión → validar hechos y arbitrar según decisiones del
   usuario → implementación por lotes coordinados → loc/paridad/SimpleLoc → paquete y validación.
   Para un ajuste pequeño, evaluar sólo sus interacciones. Ver [panel de diseño](../skills/sts2-deckbuilder-design/references/design-panel.md).
   El código determina lo que el texto describe; el diseño aprobado determina si ese código es correcto.
   Retirar una carta de recompensas puede usar `CardRarity.Event`, conservando clase e ID mientras
   existan saves que los necesiten; borrar el modelo exige una migración deliberada.

## 5. Gotchas de código (LA LISTA QUE DUELE — leer antes de escribir cartas)

| Gotcha | Detalle |
|---|---|
| **Semántica de hooks** | `ModifyDamageAdditive`/`ModifyBlockAdditive` = **DELTA** (default 0). `ModifyHpLost*`/`ModifyHandDraw`/`ModifyCardPlayCount` = **ABSOLUTO** (default devuelve el input). Devolver 0 "para no cambiar nada" en los absolutos ANULA TODO EL DAÑO del combate. Verificar SIEMPRE el default en `AbstractModel.cs`. |
| **PowerVar names** | `PowerVar<XPower>(n)` se llama `"XPower"` (typeof completo). Usar SIEMPRE el ctor con nombre: `new PowerVar<XPower>("X", n)` para que `!X!` en localización y `DynamicVars["X"]` funcionen. Los accessors azucarados (`.Vulnerable`) buscan `"VulnerablePower"`. |
| **BOM** | PowerShell 5.1 `Set-Content -Encoding utf8` escribe BOM → Godot no parsea `.tscn`/`.tres` EN RUNTIME ("Parse Error: Expected '['"; el import headless NO lo detecta, el log del juego SÍ). Escribir siempre con `[IO.File]::WriteAllText(..., UTF8Encoding($false))`. |
| **IDs con mayúsculas seguidas** | El splitter parte `QP`→`Q_P`, `IV`→`I_V`. Nombrar clases `InsufficientQp`, `FouBeastIv`. |
| **Localización de powers** | Necesitan `description` Y `smartDescription`. Diálogos del Architect van en `ancients.json`. Formato: claves planas con puntos. |
| **SimpleLoc** | `#texto` activa; `!Var!`=diff; `*Palabra` dorado termina en `[\s*.,|}]` ASCII → **en chino cerrar explícito** `*词*`; `-quitar-+agregar+` al mejorar; UN `(s)` plural por variable y por frase. ⚠️ **ESCAPES OBLIGATORIOS**: un `+`/`-` LITERAL se escribe `/+` `/-` (los PARES se interpretan como upgrade-swap y COMEN texto — bug real del vínculo: `（+2，精英+3）`→`{IfUpgraded...}`); un paréntesis tras `!var!` se escapa `/(` (dispara el pluralize). Correr `tools/audit_simpleloc.ps1` ANTES de cada publish (corre los regex reales del decompilado; los hits de pares de upgrade y `carta(s)` intencionales son la baseline). |
| **Bloqueo retenido** | El juego elige UN solo preventer de limpieza de Bloqueo → todos los preventers propios deben delegar en un helper de tope compartido (ver `BlockRetention`). |
| **GDScript** | `var x := DICT[key] + ...` no infiere tipo → tipar explícito. No pipear la corrida del renderer por `Select-Object -First` (mata el proceso a mitad de render). |
| **PS 5.1 + exes** | stderr de exes + `$ErrorActionPreference=Stop` + redirecciones = aborto espurio. Leer archivos UTF-8 con `-Encoding UTF8`. |
| **Enums del juego** | `CharacterGender`: Masculine/Feminine/Neutral. `RelicRarity`: sin "Boss" — los de jefe son `Ancient`. |
| **Cartas incoloras** | `[Pool(typeof(ColorlessCardPool))]` agrega la carta al pool compartido. Las cartas cuyo efecto usa NP implementan `INpDependentCard` también en los pools de personaje, para filtrar las ofertas cuando se mezclan pools. |
| **VFX inexistente = carta congelada** | `WithHitFx("vfx/...")` con un path que no existe → NRE en `VfxCmd.PlayVfx` → la PlayCardAction aborta y la carta queda flotando en pantalla sin terminar de resolverse. Validar SIEMPRE contra el catálogo real: `grep '"vfx/' decompiled/` (no existe `vfx_attack_pierce`; para perforante usar `vfx_dramatic_stab`). |
| **Log del juego** | Leer el log actual antes de diagnosticar un fallo observado: en Windows `%APPDATA%\SlayTheSpire2\logs\godot.log`; en Linux descubrir `user://` de Godot o el prefijo Proton. Si una carta "se cuelga", buscar `completed with exception`. Confirmar fecha y versión. |
| **PowerShell aplana arrays** | `@(@("a","b"))` con UN solo par interior SE APLANA → `foreach ($pair in ...)` itera strings y `$pair[0]` es el PRIMER CARÁCTER (corrupción real: `额`→`外` ×13). Coma unaria obligatoria: `@(, @("a","b"))`. Y los .ps1 con CJK necesitan BOM para PS 5.1. |
| **Iconos de ESTADOS** | Powers que son estados del juego original (Maldición, quemadura…) usan `static.atlasacademy.io/JP/BuffIcons/bufficon_XXX.png` (sacarlo de `buffs[].icon` del JSON de un servant que lo aplique; Curse=521, estrellas=320, crit=325), NO SkillIcons — los jugadores de FGO reconocen el estado. |
| **Sesiones interrumpidas** | Inventariar archivos y comparar entradas del checkpoint antes de retomar. Un resultado nulo o una tarea interrumpida no equivale a cero hallazgos. `resumeFromRunId` era propio de Claude Workflow; en Codex usar el estado comprobado del árbol y las herramientas de colaboración disponibles (§8). |

## 6. Patrones de implementación probados (copiar de este repo)

- **Recurso estilo Carga NP**: power contador + helper estático con tope (`NpCharge.cs`); cartas NP con `IsPlayable`/`ShouldGlowGoldInternal` + consumo total con escalado por tier (`ConsumeAllForNpCard`).
- **Generación de carta al llegar al máximo** (ulti): marcador re-armable removido al gastar (`CamelotManifestedPower` + `TryManifestUlt`).
- **Formas/stances**: power base con pasivas como flags + helper `Forms.Enter<T>` + swap de visual.
- **Intercepción** (counter al bloquear): `AfterDamageReceived` + `result.WasFullyBlocked`.
- **Cobertura multijugador**: `ModifyHpLostBeforeOsty` (anular HP del aliado) + `AfterDamageReceivedLate` (re-infligir a la tanque).
- **X-cost**: `HasEnergyCostX` + `ResolveEnergyXValue()`. Coste al mejorar: `EnergyCost.UpgradeBy(-1)`. Exhaust: `CanonicalKeywords => [CardKeyword.Exhaust]`.
- **Generar cartas**: `CombatState.CreateCard<T>(Owner)` + `UpgradeInternal()` + `AddGeneratedCardToCombat`. Descarte con selección: `CardSelectCmd.FromHandForDiscard`.
- **Sistema de 好感度/vínculo por run** (`MashBond.cs` + `BondPower.cs`): contador en una RELIQUIA starter (las reliquias viven toda la run; los powers mueren al fin del combate).
  - **Persistencia**: propiedad con `[SavedProperty]` (ns `MegaCrit.Sts2.Core.Saves.Runs`) + setter con `AssertMutable()` — sobrevive guardar/continuar. Patrón copiado de `BookOfFiveRings` del juego base.
  - **Contador visible en el icono**: `ShowCounter => true` + `DisplayAmount` (mostrar el NIVEL, no los puntos) + `InvokeDisplayAmountChanged()` en el setter.
  - **Fuentes de puntos**: `AfterCombatVictory(CombatRoom room)` con `room.RoomType` (Monster/Elite/Boss → +2/+3/+5) y `AfterRoomEntered(AbstractRoom room)` filtrando `RoomType.Event/Shop/RestSite` (+1). Victoria y entrada son hooks distintos → sin doble conteo.
  - **Bonos al subir de nivel** (inmediatos, p. ej. +Vida máx): en el mismo `AddPoints` comparando nivel antes/después; `CreatureCmd.GainMaxHp` funciona fuera de combate.
  - **Bonos de inicio de combate** (NP/Bloqueo inicial, capstone): `BeforeCombatStartLate()` leyendo el nivel actual; un power de display (`StackType.Counter`, stacks = nivel, sin hooks) para verlo en combate.
  - Umbrales calibrados a ~100 pts por run de 3 actos: `[5,12,20,30,40,52,64,76,88,100]` → Nv10 se alcanza recién al final.
  - **Multijugador**: el juego escala los monstruos a HP ×jugadores×1.1–1.3 (`MultiplayerScalingModel`, también bloqueo/powers enemigos) — los bonos DEFENSIVOS personales de un tanque deben escalar también: ×(1 + 0.5×(jugadores−1)) vía `Owner.RunState.Players.Count`. Los bonos ofensivos/de economía NO (la fuerza del equipo ya escala con la cantidad de jugadores).
- **REGLA — icono de la reliquia starter de mecánica**: SIEMPRE el icono de la clase del servant (Saber/Lancer/Shielder/…), en la variante que corresponda a sus estrellas de rareza en FGO: **1–3★ = bronce, 4★ = plata, 5★ = oro**. (Mash usa `Shieldergold.png`.)
- **Iconos del wiki fandom**: `static.wikia.nocookie.net` sirve **WebP aunque la URL diga .png** (GDI+ explota con "Parameter is not valid") — agregar `&format=original` a la URL. Los iconos de clase se llaman `<Clase><variante>.png` (p. ej. `Shieldergold.png`); buscarlos con la API: `fategrandorder.fandom.com/api.php?action=query&list=allimages&aiprefix=<Clase>`.

## 7. Localización en cinco idiomas

Carpetas obligatorias: `eng` (base), `esp` (español latino, distinto de `spa`=España), `zhs`
(chino simplificado), `kor` y `rus`. Mapa completo en `LocManager.cs` del decompilado. Ejecutar
`tools/audit_localization_parity.ps1` para paridad de archivos, claves y `!Variables!`, y después
`tools/audit_simpleloc.ps1`. Terminología CN: usar Mooncell (玛修, 宝具值, 格挡, 黑桶...).

## 8. Ciclo de trabajo

`dotnet build` copia el código compilado y el manifiesto a `dist/<Id>/`.
`dotnet publish -c Release` requiere PowerShell 7 (`pwsh` en el PATH) y exporta los recursos
con MegaDot a un PCK temporal. Antes de reemplazar los archivos del mod en staging, comprueba
que el exportador terminó correctamente y que el paquete pasa `tools/audit_pck_packages.ps1`.
El deploy al juego requiere la opción explícita. Para cambios en escenas, comprobar su carga
en el motor y revisar `godot.log` después del playtest.


### 8.1 Alcance, colaboración y recuperación

1. Identificar el pedido y los cambios existentes. Cargar `STATUS` reciente, decisiones y diseño
   pertinentes; ampliar documentación según el área. No relanzar diseño para corregir código
   que se aparta de un acta aprobada.
2. Para una tarea pequeña, resolver localmente. Un pool o cierre amplio solicita lectores
   independientes cuando haya herramientas de colaboración; darles archivos, contrato y salida
   acotados. Repartir escrituras sólo con propiedad explícita de archivos y contratos compartidos.
3. El integrador controla archivos comunes, loc final, builds y staging. Limitar concurrencia
   a la capacidad real del host, contando al coordinador. Conservar modelos/esfuerzos elegidos por
   el usuario; el rol del trabajo no se fija al nombre de un modelo antiguo.
4. Recoger cada resultado con estado completo/incompleto/falló, cobertura, artefactos, comandos,
   referencias usadas y pendientes. Completar trabajo faltante; no convertir ausencia de resultado
   en review limpia. Verificar hallazgos contra el árbol antes de aplicar correcciones.
5. Al retomar, comparar base Git y archivos relevantes (incluidos los nuevos) con las entradas
   del checkpoint. Reutilizar sólo evidencia que siga aplicando y ejecutar lo pendiente.
6. Verificar según el tipo de cambio. Un documento no requiere publish; un JSON del mod sí
   necesita llegar al PCK. Distinguir implementación, review, build, paquete y runtime.

Detalles y herramientas de Codex: [coordinación y recuperación](../skills/sts2-fgo-mod-development/references/collaboration.md).
Los registros técnicos duraderos van a los docs habituales; prompts, backups y logs de evaluación
de skills se guardan fuera del repo. Las publicaciones externas respetan el pedido del usuario.

### 8.2 Mantener las skills instaladas

`skills/sts2-fgo-mod-development/` y `skills/sts2-deckbuilder-design/` son las fuentes canónicas.
`python tools/sync_fgo_skills.py` compara archivos con `~/.codex/skills` y `~/.claude/skills`;
`--apply` copia los cambios y conserva archivos extra del destino. Volver a ejecutar la comparación
y validar las skills después. `--target-root <directorio>` permite validar una instalación aislada.
Preservar políticas de invocación y configuración de modelos ajenas al cambio.
