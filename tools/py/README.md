# tools/py — pipeline de arte en Python (Pillow puro)

Port a Linux de los scripts de arte de `tools/*.ps1` que dependen de System.Drawing (GdiPlus),
que en este Linux revienta con *«The type initializer for Windows.Win32.PInvokeGdiPlus threw an
exception»*. Misma salida en tamaños, nombres de archivo, recorte y outline. Requiere Python 3.14
y Pillow 12 (ya instalados); no usa ImageMagick.

Todo se invoca como `python3 tools/py/<nombre>.py --help`. Los wrappers de `tools/py/` importan
`tools/py/fgoart/`, donde vive la lógica (`common.py` = helper compartido; un módulo por script).
Los argumentos son los del `.ps1` en kebab-case; `--root` apunta al repo (default: el del script).

## Tabla .ps1 → .py

| .ps1 | .py | Invocación |
|---|---|---|
| `make_card_art.ps1` | `make_card_art.py` | `--mapping-csv <csv> [--out-dir <card_portraits>] [--cache-dir] [--root]` → `<out>/<file>.png` 500×380 + `<out>/big/<file>.png` 1000×760. Acepta `cropX`/`cropY` (default 0.5 / 0.28) y `CHARA:<cid>`. |
| `make_icons.ps1` | `make_icons.py` | `[--images-dir <images>] [--cache-dir] [--mapping-csv kind,name,url]` → `powers/<id>.png` + `big/`, `relics/<id>.png` + `big/` + `<id>_outline.png`. Sin CSV usa las tablas de Mash del .ps1. |
| `make_face_icons.ps1` | `make_face_icons.py` | `[--source <png>] [--out-dir <charui>] [--face-x 210] [--face-y 95] [--side 180] [--out-size 128]` → `character_icon_char_name.png`, `map_marker_char_name.png`. |
| `make_astolfo_charui.ps1` | `make_charui.py` | `[--svt-id 400400] [--chara 400400b@2] [--mod-dir AstolfoRider/AstolfoRider] [--select-bg-name select_bg_astolfo.png] [--cache-dir]` → `images/charui/char_select_char_name{,_locked}.png`, `character_icon_char_name.png` y `map_marker_char_name.png` (128), `character/<select-bg-name>`, `mod_image.png` (256). |
| `make_command_cards.ps1` | `make_command_cards.py` | `--svt-id <id> --out-dir <card_portraits> --suffix <s> [--icon-scale 1.1] [--txt-scale 0.78] [--cache-dir] [--temp-dir]` → `<tipo>_<suffix>.png` 500×380 + `big/` 1000×760 (buster/arts/quick). |
| `audit_asset_coverage.ps1` | `audit_asset_coverage.py` | `[--root]` → exit 1 si falta algo o hay tamaños incorrectos. |
| `audit_card_identity.ps1` | `audit_card_identity.py` | `[--root]` → resumen + listas; exit 1 si hay problemas. Exige una fila por carta localizada de los proyectos descubiertos (958 cartas, 13 personajes en el checkpoint actual), fuentes y referencias normal/grande en todas las categorías. El `.ps1` delega al mismo auditor Python. |

Las descargas van a la misma caché que los `.ps1` (`assets/reference/ce/art` y
`assets/reference/ce/icons`), con rate-limit de 800 ms entre pedidos y sin volver a bajar lo que ya
existe. `--cache-dir` la redirige (útil para probar sin ensuciar `assets/`).

### Escenas y capturas de U-Olga

`mapping_uolga_pool.csv`, `mapping_uolga_spine.csv` y `mapping_uolga_choices.csv` son las
recetas vigentes de sus 81 cartas no Command. Se ejecutan con `make_card_art.py`; el lanzador
PowerShell detecta estas recetas y delega al mismo código (requiere Python/Pillow en Windows).
Las tres Command Cards se conservan en su pipeline existente.

- `SCENE:<id>` identifica un asset de historia; `CAPTURE:<video>:<segundos>` un fotograma.
  Ambos exigen una entrada en `assets/reference/card_scene_sources.json` con archivo original,
  URL y SHA-256. Las capturas registran autor de la grabación, tiempo y si el canal es oficial.
- `cropRect` contiene `x y ancho alto` en píxeles de la fuente, dentro de sus límites y con
  proporción 500:380. No aplica el desplazamiento GDI de las recetas CE históricas.
- `backgroundAssetId` compone un insert transparente sobre otro fondo oficial catalogado.
  Es una composición de assets originales, no una captura literal de esa pantalla.
- Ambas resoluciones se generan directamente desde la fuente. El auditor conserva la
  comparación normal/grande con la referencia limpia y valida además la procedencia catalogada.

Ejemplo: `python tools/py/make_card_art.py --mapping-csv assets/reference/ce/mapping_uolga_pool.csv
--out-dir <salida> --root .` (en una sola línea). Repetir para `spine` y `choices`; `card.png`
debe seguir a `aim_and_take_down.png` en ambas resoluciones. Ver `docs/ART-AUDIT.md`.

## Decisiones de fidelidad

- **Redondeo**: PowerShell castea `[int]` de un double con redondeo bancario (a par), no truncando.
  Todos los tamaños/offsets pasan por `common.ps_int` (= `round()` de Python, misma semántica).
  Ej.: ancho de la command card `[int](133/170*875)` = 685; `[int](17.5)` = 18; `[int](96.5)` = 96.
- **Filtro de resize**: los `.ps1` usan `InterpolationMode.HighQualityBicubic`, un bicúbico de
  convolución con prefiltrado al reducir. Pillow `BICUBIC` es lo mismo en espíritu (kernel que se
  ensancha al reducir); `LANCZOS` es más nítido y no corresponde. Elegido `BICUBIC`.
- **Corrimiento de medio píxel (`gdi_offset`)**: con el `PixelOffsetMode` por defecto, GdiPlus mapea
  el píxel destino `i` a la coordenada fuente `i·escala` (esquina); Pillow y
  `PixelOffsetMode.HighQuality` usan `(i+0,5)·escala−0,5` (centro). Diferencia: `0,5·(1−escala)` px
  fuente por eje (≈0 al reducir 512→500, +0,244 al ampliar 512→1000, ≈0,4 por capa en las command
  cards, donde cada `DrawImage` amplía ×5 y después se reduce). `common.resample_region` lo compensa
  pasando a `Image.resize` un `box` corrido sobre un lienzo con margen que incluye los vecinos reales
  del bitmap fuera del `srcRect` (GdiPlus también los lee) y transparente fuera del bitmap. Lo llevan
  `crop_card` (make_card_art), `draw_image` (make_command_cards, por capa) y `make_charui`;
  `make_face_icons` NO, porque su `.ps1` fija `PixelOffsetMode.HighQuality`. Medido contra las
  salidas del `.ps1` (interior, `inner=1`): big de `strike_mash` 2,35→0,97 de media y 4,2 %→0,35 % de
  px con diff >16; `defender` 1,95→0,62 / 2,4 %→0,01 %; `buster` Kagetora 3,23→0,89 / 6 %→0,06 %;
  command cards de Astolfo 4–6→0,9–1,0 / 11–17 %→≤0,04 %.
- **Outline**: `A > 16` → `(255,255,255,A)`, resto `(0,0,0,0)`. Verificado pixel a pixel idéntico
  contra `fou_amulet_outline.png` y `holy_grail_outline.png` de MashShielder (generados por el .ps1).
- **Gris de la pantalla locked**: la ColorMatrix del .ps1 es luma Rec.601 (0.299/0.587/0.114) en
  R=G=B con alpha intacto; Pillow `convert("L")` usa exactamente esos pesos. Diferencia máxima
  medida contra `AstolfoRider/.../char_select_char_name_locked.png`: 1/255.
- **Composición** (command cards): lienzo 32bppArgb transparente + SourceOver, offsets negativos
  recortados a mano (GdiPlus los acepta, Pillow no).

## Diferencias conocidas

1. **Residuo ≈1/255 y borde**: tras compensar el corrimiento (ver arriba) el interior difiere en
   media ≈1/255 tanto en 500×380 como en 1000×760, con máximos sobre contornos finos (el bicúbico de
   GdiPlus no es bit a bit el de Pillow). El borde de las salidas reales es asimétrico (alpha 236 en
   la columna 0, 255 en la fila 0); el port da ≈252 en ambos y no persigue esa asimetría.
2. **PNG no idéntico byte a byte**: el encoder de Pillow no es el de GdiPlus, así que los SHA256
   cambian aunque los píxeles coincidan. `audit_card_identity` compara hashes contra
   `assets/reference/card_backgrounds/`: si se regenera arte con estos scripts hay que regenerar
   también la referencia tras revisar la selección, procedencia y recorte. No copiar arte sobre
   la referencia sólo para silenciar un fallo; ver `docs/ART-AUDIT.md`.
3. `make_card_art.py` devuelve exit 1 si alguna fila falló (el .ps1 sólo imprimía `FALLOS:`). Las
   filas `PD:<pintura>` de `mapping_morgan.csv` fallan igual que en el .ps1: ese script nunca las
   manejó (las pinturas de dominio público se procesaron por otro camino).
4. `make_command_cards.py` baja (cacheadas en `<cache>/cmdcard/`, mismo rate-limit) las capas
   `card_{bg,icon,txt}_{buster,arts,quick}.png` del repo público del visor de Atlas:
   `https://raw.githubusercontent.com/atlasacademy/apps/master/packages/db/src/Assets/<capa>.png`
   (las importa `packages/db/src/Component/CommandCard.tsx`; en `static.atlasacademy.io` no
   existen). El .ps1 exigía tenerlas a mano. Si alguna no se puede bajar sale con 2 listándolas. La
   carta completa intermedia va a `--temp-dir` (default: temp del sistema, como `$env:TEMP`).
5. `make_charui.py` deriva `--select-bg-name` como `select_bg_<mod en minúsculas>.png` cuando el mod
   no es AstolfoRider; pasarlo explícito si el `.tscn` espera otro nombre. Igual que el .ps1, estira
   el retrato de command card entero a cuadrado (no recorta la cara).
6. `make_icons.py --mapping-csv` es una generalización (el .ps1 tiene las tablas de Mash
   hardcodeadas). Conserva los PNG originales byte a byte, pero convierte a PNG una fuente de otro
   formato: el CDN de `Shieldergold.png` sirve WebP y copiarlo sin conversión hace fallar el import
   de Godot. La conversión conserva dimensiones y píxeles RGBA decodificados; la caché no se modifica.
7. `audit_card_identity.py` contrasta el CSV con las cartas localizadas: omisiones, duplicados y
   filas retiradas fallan aunque todas las filas restantes tengan imágenes válidas. Los proyectos
   sin `images/card_portraits` se omiten sólo al comprobar fallbacks; sus cartas siguen sujetas al
   inventario y a los pares requeridos. Un `Project` del CSV no reconocido en `RESOURCES` corta con
   `error: proyecto desconocido …` en stderr y exit 2. Las categorías deben coincidir con `AssetId`;
   CharaGraph exige una tupla exacta en `card_art_exceptions.csv` y pinturas un archivo exacto en su
   catálogo. Todas las categorías comparan ambas referencias, incluidas las Command Cards.
8. Los `-replace`/`-like`/`-in` de PowerShell son case-insensitive; los ports replican eso
   (`re.IGNORECASE`, comparación en minúsculas).
9. `make_card_art.py` lee TODAS las filas del CSV como `Import-Csv` (el conteo `OK: n de N` es el
   mismo); una fila sin `file` cuenta como FALLO (`fila sin 'file'`) en vez de escribir `<out>/.png`
   como haría el .ps1.

## Cómo validar

Validación Linux del 2026-09-09: cinco productores, ocho invocaciones, 272 PNGs; 722 comprobaciones
de formatos, dimensiones, alfa y comparaciones contra los oráculos documentados. Import, normalización,
export PCK y carga de sus 272 texturas aprobados en MegaDot 4.5.1-m.13. Esto valida el pipeline;
los auditores del inventario existente todavía reportan faltantes y diferencias (ver `docs/STATUS.md`).

La regresión del formato de descarga se ejecuta desde la raíz con:

```bash
PYTHONPATH=tools/py python3 -m unittest discover -s tools/py/tests -v
```

Si un intento anterior dejó un `.png.import` con `valid=false`, forzar la reimportación de ese
recurso corregido (o regenerar sólo ese archivo de import antes de normalizarlo). Un `--import`
con exit 0 puede conservar el fallo previo; comprobar la carga real de la textura.

```bash
S=/ruta/de/prueba   # nunca la carpeta de un mod
printf 'file,assetId,cropX,cropY\nstrike_mash,9400470,,\n' > $S/map.csv
python3 tools/py/make_card_art.py --mapping-csv $S/map.csv --out-dir $S/cards --cache-dir $S/cache
python3 tools/py/make_icons.py --images-dir $S/images --cache-dir $S/icons
python3 tools/py/make_face_icons.py --source assets/reference/charui_src/chara_100900.png --out-dir $S/charui --face-x 256 --face-y 140
python3 tools/py/make_charui.py --mod-dir $S/AstolfoRider/AstolfoRider --cache-dir $S/cache
python3 tools/py/make_command_cards.py --svt-id 400400 --out-dir $S/cmd --suffix astolfo --cache-dir $S/cache
python3 tools/py/audit_asset_coverage.py; python3 tools/py/audit_card_identity.py
file $S/cards/*.png $S/cards/big/*.png     # 500x380 / 1000x760 RGBA
```

Para comparar contra una salida del `.ps1`, abrir ambas con Pillow y mirar
`ImageChops.difference(a, b)`: el interior debe dar diferencia media ~1/255; los outlines,
diferencia cero.

### Oráculos válidos (qué archivos del repo SÍ salieron del `.ps1`)

No todo lo que hay en los mods es salida directa de estos scripts; comparar sólo contra:

- **Retratos de carta** (`make_card_art`): `assets/reference/card_backgrounds/<mod>/{,big/}*.png`
  (referencia limpia), y los `images/card_portraits/{,big/}` de AstolfoRider (`mapping_astolfo.csv`)
  y KagetoraLancer (`mapping_kagetora.csv`). Las filas `PD:` de Morgan no aplican.
- **Command cards** (`make_command_cards`): `AstolfoRider/.../card_portraits/{buster,arts,quick}_astolfo.png`
  + `big/`, con las capas de GitHub de arriba.
- **Outline** (`make_icons`): `<mod>/images/relics/<id>_outline.png` a partir del `<id>.png` del
  mismo mod (0 px de diferencia en las 9 reliquias de Mash). Los `<id>.png` de reliquias de Mash NO:
  Atlas re-encodeó `6501`/`7998` y hoy la descarga difiere del PNG del mod (≈4,6k px, max 100), así
  que regenerar `make_icons` cambia esos PNG. Los `powers/` de Mash tampoco: los reemplazó otro
  pipeline (`np_charge_power.png` ≠ `skill_00601.png`); el oráculo de la copia es
  `assets/reference/ce/icons/skill_00601.png` (byte a byte).
- **Face icons** (`make_face_icons`): `MashShielder/.../charui/{character_icon,map_marker}_char_name.png`
  se hicieron con `--face-x 230 --face-y 160` (NO los defaults 210/95 del .ps1; recorte real
  x=140, y=70, lado 180). Con eso: media 0,6, max 15.
- **Charui de Astolfo** (`make_charui`): `char_select_char_name_locked.png` sirve para validar el gris
  (a partir del `char_select` del mod: max 1). `char_select_char_name.png` y `select_bg_astolfo.png`
  del mod están re-codificados (difieren de la descarga actual en max 1 sobre píxeles opacos): la
  copia se valida contra la descarga. Los iconos 128² del mod calzan con el port (`inner=2`: media
  1,0, max 64 en contornos). `mod_image.png` del mod es 512×724 (el CharaGraph pegado a mano), no el
  256² del .ps1: no es oráculo.
