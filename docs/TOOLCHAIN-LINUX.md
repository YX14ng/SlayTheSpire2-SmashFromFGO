# Herramientas FGO en Linux

Procedimiento verificado el 2026-09-09 y 2026-09-10 en Linux x86_64: Python 3.14.7 / Pillow 12.3.0,
SDK .NET 10.0.111 con runtime .NET 9.0.19, MegaDot 4.5.1-m.13. Las versiones del juego siguen
siendo el baseline del repo; consultar `Sts2Compatibility.props` antes de actualizarlas.

## Arte e importación

Usar los cinco productores de `tools/py/` para cartas, iconos, caras, selección de personaje y
command cards. [Argumentos, fidelidad y pruebas](../tools/py/README.md). Python/Pillow reemplaza
`System.Drawing`; `pwsh` sigue ejecutando auditores, builds y el parcheador de imports.

Elegir salidas y cachés explícitos al probar. Normalizar sólo imports afectados con
`pwsh -NoProfile -File tools/patch_webp_imports.ps1 -Dir <proyecto-de-prueba>` y comprobar la carga
desde el PCK exportado. El código de salida del editor no detecta por sí solo cada textura inválida.

## FBX con animaciones

Descargar **AssetStudioModCLI_net9_portable.zip** de la
[release oficial v0.19.0](https://github.com/aelurum/AssetStudioMod/releases/tag/v0.19.0).
El SHA256 publicado y comprobado de ese ZIP es
`4ee4befc2316885dcb4c2dc0a07c01967a6fba23fdfd1b44e0285799de6ac662`.
Extraer bajo `~/.local/share/sts2-tools/assetstudiomod-0.19.0/`, conservando `runtimes/`.
La carpeta resultante `AssetStudioModCLI_net9_portable/` debe contener `AssetStudio.dll` y
`runtimes/linux-x64/native/libAssetStudioFBXNative.so`. Conservar la licencia de upstream.

La biblioteca FBX necesita **libxml2.so.2**; `libxml2.so.16` no reemplaza esa ABI. En esta máquina
se usa una copia local de libxml2 2.9.14 del SteamLinuxRuntime_4 ya instalado, dentro de
`~/.local/share/sts2-tools/libxml2-2.9.14/`. No se modificó la biblioteca del sistema.
En otra máquina, usar una libxml2 compatible y comprobar sus dependencias con `ldd`.

```bash
python3 tools/export_fgo_animator.py /ruta/800100.bundle /ruta/salida/mash
python3 tools/export_fgo_animator.py /ruta/4000100.bundle /ruta/salida/4000100_anim
python3 tools/export_fgo_animator.py /ruta/4000120.bundle /ruta/salida/4000120_anim
```

El comando no descarga dependencias. Admite `--assetstudio-dir`, `--native-library-dir` y
`--artifacts-dir` para otras ubicaciones; sus defaults usan `XDG_DATA_HOME` o `~/.local/share`.
Compila el helper en `sts2-tools/assetstudio-animator-build/` y limita `LD_LIBRARY_PATH` al proceso
exportador. Devuelve el fallo del build/export. No ejecutar dos compilaciones del helper con la
misma carpeta de artefactos a la vez.

Resultado: `<salida>/Animator/chr/chr.fbx` y el atlas de textura. El helper del repo incluye los
`AnimationClip` que el filtro Animator del CLI upstream omite. La prueba real exportó Mash 800100
con 19 clips y U-Olga 4000110 (segunda apariencia) con 22; MegaDot importó ambos. U-Olga produjo además seis capturas
visuales de `wait` y `damage_01`. Confirmar siempre el personaje contra los metadatos de Atlas y
una imagen: [4000100 es U-Olga](https://api.atlasacademy.io/basic/JP/svt/4000100) y su
`extraAssets.spriteModel.ascension` usa claves internas `limitCount` 0..4, distintas de los
índices 1..4 de CharaGraph. La primera apariencia usa **4000100** (clave 0); la tercera,
**4000120** (claves 3/4). 4000110 (claves 1/2) es la segunda apariencia y no integra el par
aprobado para este mod. Verificado el 09-13 contra retratos, rigs y el
[constructor de assets de Atlas](https://github.com/atlasacademy/fgo-game-data-api/blob/master/app/core/nice/svt/asset.py).
Los bundles correctos exportan 24 y 22 clips respectivamente.

Corrección del informe del 09-09: [9937130 es Lahmu](https://api.atlasacademy.io/basic/JP/svt/9937130),
no U-Olga. Sus nueve clips y las 24 muestras de cambios de huesos (12 Mash + 12 Lahmu) siguen
siendo evidencia técnica válida para esos modelos. Las rutas históricas llamadas `uolga` se
conservan como evidencia con esta errata. Ninguna prueba sustituye la reproducción dentro del juego.

El csproj admite `-p:AssetStudioDir=<distribución>` y conserva el default Windows histórico. Para
el render de sprites y sus particularidades por modelo, seguir [WORKFLOW-FGO §3](WORKFLOW-FGO.md#3-animaciones-del-modelo-original-el-pipeline-estrella).

## Render de fotogramas (migración del 2026-09-10)

`render_fgo.py` utiliza el `render.gd` existente y detecta MegaDot por plataforma. Los ocho
`render_all*.ps1` y `probe_animation_clips.ps1` delegan en este comando; requieren PowerShell 7,
Python 3 y Pillow. Se conservan los grupos de modelos de cada wrapper y las ventanas del renderer.

```bash
python3 tools/render_fgo.py --preset mash --only 800100 --mode list
python3 tools/render_fgo.py --preset mash --mode render --output /ruta/staging/mash
python3 tools/render_fgo.py --preset uolga --mode render --output /ruta/staging/uolga
python3 tools/render_fgo.py --model 800100 --mode debug --debug-clips wait,damage_01 --debug-from 0 --debug-to 10 --debug-step 5
pwsh -NoProfile -File tools/render_all.ps1 -Mode render -Only 800100 -Output /ruta/staging/mash-base
```

Presets: `mash`, `morgan`, `artoria`, `new`, `tiamat`, `kagetora`, `shuten`, `astolfo`, `uolga`.
`--only` / `-Only` debe coincidir con un ID del grupo. Para otra extracción, usar `--model`.
Admite `--megadot`, `--extracted-dir` y `--bundles-dir`; cada entrada se resuelve bajo
`<extracted-dir>/<id>_anim/{Animator,FBX_Animator}/{chr,model}/`. Copia todos los atlas numerados
de la forma, preservando multi-atlas y el FBX conductor de las formas alternativas de Oberon.

Cada ejecución usa proyectos temporales separados por modelo. La salida debe estar vacía;
por defecto se crea `dist/animation-renders/<grupo>-<fecha>/`. Contiene `result.json`, comandos,
logs y `<id>/frames/` o `<id>/snapshots/`. `render` mide todas las formas seleccionadas y luego
guarda con su crop común. `save` requiere `--crop-file` explícito; no reutiliza el crop transitorio
del repo. El probe con `-SkipMeasure` exige también `-CropFile`.

U-Olga usa lienzo 3072×2048; si se ejecuta bajo Xvfb, reservar pantalla suficiente (por ejemplo
4096×3072). El helper `fgo_fbx_selectors.py` corrige únicamente la interpolación de sus selectores
binarios en la copia temporal del FBX7300 antes del import. `result.json` registra hashes de
fuente/copia, helper y datos del renderer. Los originales de caché permanecen intactos.

Desde 2026-10-04, U-Olga debe exportarse con `--bake-streamed-curves`: muestrea los coeficientes
cúbicos Unity a la frecuencia original antes de que AssetStudio pierda las tangentes. El modo
`render`/`save` comprueba `chr.export.json` y el hash del FBX; un export antiguo no sirve para
certificar uniones de manos, mangas y cuerpo. El importador se fija a ufbx y se desactivan
optimización y compresión de animaciones; sus tolerancias simplificaban demasiado este rig pequeño.
Desde 2026-10-06 se exige también para el rig animado de Oberon, según la reproducción de abajo.
La opción es explícita; no reexporta otros personajes. Rechaza legacy y clips dense sin validar.

Para reproducir sus dos formas, exportar a una carpeta nueva escribible y pasarla al renderer;
los enlaces históricos a `/mnt/Programs` pueden ser de sólo lectura:

```bash
python3 tools/export_fgo_animator.py \
  "$HOME/.local/share/sts2-tools/fgo-models/bundles/4000100.bundle" \
  /ruta/staging/extracted/4000100_anim --bake-streamed-curves
python3 tools/export_fgo_animator.py \
  "$HOME/.local/share/sts2-tools/fgo-models/bundles/4000120.bundle" \
  /ruta/staging/extracted/4000120_anim --bake-streamed-curves
python3 tools/render_fgo.py --preset uolga --mode render \
  --extracted-dir /ruta/staging/extracted \
  --bundles-dir "$HOME/.local/share/sts2-tools/fgo-models/bundles" \
  --output /ruta/staging/uolga-nuevo
```

Los modelos correctos son `4000100` (primera apariencia, Bestia) y `4000120` (tercera, Protectora).
Producción del 2026-10-04: 477 fotogramas de 2521×1500, todos visibles y ninguno tocando el borde,
con perfiles de reproducción en `animation_manifest.json`. El render selecciona ventanas de los
clips oficiales: no reproduce ataques completos con desplazamientos fuera del escenario y usa
una ventana corta de `spell03`. La animación de caída reutiliza el impacto de `damage_01`.
El render de U-Olga usa MSAA 4×, cobertura alfa y WebP sin pérdida; los imports del juego mantienen
768/1024 como límites normal/High. Para actualizar un paquete existente, `save --crop-file` conserva
su recorte verificado; un nuevo recorte requiere volver a calibrar las escenas.

**Oberon (2800100 y 2800110):** su cabeza se separaba al atacar por la misma pérdida de
coeficientes streamed. El bundle base contiene 24 clips; exportarlo con muestreo. Invierno no
contiene clips y debe exportarse como malla con el CLI upstream; el renderer toma `2800100`
como conductor y comprueba el `chr.export.json` de ese driver. Ejemplo con las herramientas
instaladas descritas al principio de esta guía y bundles ya identificados:

```bash
python3 tools/export_fgo_animator.py /ruta/bundles/2800100.bundle \
  /ruta/staging/extracted/2800100_anim --bake-streamed-curves
LD_LIBRARY_PATH="$HOME/.local/share/sts2-tools/libxml2-2.9.14" \
  dotnet "$HOME/.local/share/sts2-tools/assetstudiomod-0.19.0/AssetStudioModCLI_net9_portable/AssetStudioModCLI.dll" \
  /ruta/bundles/2800110.bundle -m animator --fbx-animation skip -g type \
  -o /ruta/staging/extracted/2800110_anim
python3 tools/render_fgo.py --model 2800100 --mode render \
  --extracted-dir /ruta/staging/extracted --bundles-dir /ruta/bundles \
  --output /ruta/staging/oberon-base
python3 tools/render_fgo.py --model 2800110 --mode render \
  --extracted-dir /ruta/staging/extracted --bundles-dir /ruta/bundles \
  --output /ruta/staging/oberon-invierno
```

Se mantiene el lienzo 2048×2048 y la escala original. `CROP_OVERRIDE` conserva los encuadres
publicados: base `(411,183,1524,1666)` e Invierno `(368,182,1567,1609)`. Cada forma produce
77 idle, 29 ataque, 29 habilidad y 15 impacto. Copiar esos 150 frames a normal y High sin
cambiar sus imports 768/1024 ni los SpriteFrames. Vortigern `2800120` conserva su presentación
estática/procedimental: no retargetearlo como parte de esta corrección.

Verificado: export antiguo con/sin optimización frente a curvas muestreadas, secuencias completas
y 600 texturas del PCK final en MegaDot; 13 tests del CLI. Evidencia del 2026-10-06 en
`Reports/sts2-oberon-head-2026-10-06/`. Esto no valida una partida ni todos los modelos del preset `new`.

**Cambio de comportamiento:** estos comandos generan staging y ya no borran/reemplazan carpetas
de personajes. Después de revisar el resultado, aplicar sólo los frames elegidos, regenerar los
recursos y ajustar pivotes/imports según WORKFLOW-FGO. Una selección inválida, timeout, error de
MegaDot, secuencia incompleta o snapshot solicitado sin frames produce un fallo verificable.
`result.json` debe indicar `status=complete`; también hay que revisar la imagen resultante.

El pase `list` y la importación son headless. Los demás requieren un display para el renderer;
en una sesión Linux sin display se puede usar Xvfb con OpenGL. Aquí se instaló Xvfb bajo
`~/.local/share/sts2-tools/xvfb/` sin modificar paquetes del sistema. El sandbox bloqueó sus
sockets; la prueba gráfica se ejecutó con acceso aprobado. MegaDot utilizó OpenGL/NVIDIA en esa
prueba: no se atribuye el resultado a un backend de software ni se exige esa GPU a otros usuarios.

Verificación: Mash 800100 produjo 152 WebP de 1110×1709 (78 idle, 27 attack, 30 cast, 17 hurt),
todos con contenido visible. Once tests de orquestación aprobaron tras añadir la regresión del
crop ancho de U-Olga; también se comprobó la propagación de fallos de los nueve adaptadores.
Los tests con renderer controlado no sustituyen el render real. Se comprobaron los adaptadores
con PowerShell en Linux y los renders nativos de Mash y las dos U-Olgas. No se re-renderizaron
todos los personajes ni se ejecutó Windows.

```bash
PYTHONPATH=tools python3 -m unittest discover -s tools/tests -p test_render_fgo.py -v
```

## Referencias y decompilación

Las referencias de compilación se guardan en `~/.local/share/sts2-compat/` y el repo las enlaza:

| Enlace | Contenido verificado |
|---|---|
| `.compat/sts2-main-0.111.1` | MAIN actual; referencia local pendiente, no usar otro motor como reemplazo |
| `.compat/sts2-beta-0.113.1` | BETA actual, commit `d09d48e5`; assemblies completos y `release_info.json` |
| `decompiled/` y `.compat/decompiled-beta-0.113.1` | BETA 0.113.1; 3888 archivos C# |

Los únicos targets son `main` y `beta`. Los enlaces/builds antiguos fueron archivados fuera del
repo; no son referencias activas. `audit_vanilla_contracts.ps1 -Branch beta` analiza esa rama;
`-Branch all` requiere ambos decompilados exactos.

`ilspycmd` 10.1.1.8388 ya está disponible en PATH mediante `~/.local/bin/ilspycmd`, apuntando a
`~/.dotnet/tools/ilspycmd`. Si falta en otra máquina, instalar la herramienta .NET oficial
[`ilspycmd`](https://github.com/icsharpcode/ILSpy/tree/master/ICSharpCode.ILSpyCmd) y agregar su
directorio a PATH. DecompilerServer MCP no está conectado en esta sesión; la CLI es el fallback operativo.

```bash
ilspycmd --version
readlink -f decompiled
dotnet msbuild FGOCore/FGOCore.csproj -p:Sts2TargetBranch=main -getProperty:Sts2DataDir,StagingPath,DeployToGame
ilspycmd --disable-updatecheck -p -o /ruta/decompilado-nuevo -r .compat/sts2-beta-0.113.1/data_sts2_windows_x86_64 .compat/sts2-beta-0.113.1/data_sts2_windows_x86_64/sts2.dll
```

Identificar versión y SHA256 del assembly antes de decompilar. Cada decompilado generado aquí
tiene `decompilation-source.json` con procedencia, comando y resultado. Los fixtures contienen
referencias de desarrollo, no instalaciones ejecutables completas del juego.

MAIN, los fixtures BETA y los decompilados ya no dependen de `/mnt/Programs`. Los caches históricos
`assets/reference/bundles` y `assets/reference/extracted` todavía apuntan a ese disco: verificar su
disponibilidad o descargar/copiar la entrada necesaria a una carpeta local y pasar esa ruta al helper.
Las muestras de validación se conservaron localmente, fuera del repo.

## Compilar

Compilar FGOCore primero y después el personaje, con `-p:Sts2TargetBranch=main` o `beta` y una
carpeta de staging explícita para pruebas. FGOCore y U-Olga pasaron Release en ambas ramas con
cero errores y cero advertencias. El primer restore necesitó descargar `Alchyr.Sts2.ModAnalyzers`;
un fallo de acceso a NuGet no demuestra un error de código.

Las compilaciones no validan combate ni aprueban una publicación. Los pendientes del mod y los
auditores que todavía fallan están registrados en [STATUS.md](STATUS.md).
