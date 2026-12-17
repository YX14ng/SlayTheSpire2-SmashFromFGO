# Arte y producción

## Asignar y recortar arte oficial

1. Inventariar cartas/assets pedidos y leer sus efectos. Usar el catálogo CE y los mappings bajo
   `assets/reference/`; no deducir un assetId sólo por el nombre ni inventar entradas.
2. Reunir las CEs usadas por los personajes existentes antes de repartir lotes. Por carta registrar
   archivo destino, collectionNo, assetId, nombre, motivo y alternativas verificadas.
3. Deduplicar dentro del lote y contra el inventario global. Al elegir una alternativa, resolver
   de nuevo su assetId, nombre y pertinencia. Informar colisiones sin alternativa válida.
4. Verificar el arte visualmente y ajustar foco/crop. Una coincidencia por título no demuestra
   que la cara, silueta u objeto sigan legibles en el viewport de carta.
5. Guardar procedencia y recorte en el CSV correspondiente. Conservar las excepciones de fuentes
   aprobadas para cada mod; no sustituir assets oficiales por fanart o arte generado por defecto.

En Linux, el pipeline existente de recortes/iconos usa Python/Pillow en `tools/py/`. Consultar
`--help` del comando específico; por ejemplo:

```bash
python tools/py/make_card_art.py --help
python tools/py/audit_asset_coverage.py --root .
python tools/py/audit_card_identity.py --root .
```

Los scripts PowerShell que usan `System.Drawing` son la ruta Windows. PowerShell portable sigue
sirviendo para las auditorías que no dependen de esa API. No reemplazar un pipeline validado por
uno nuevo sólo por cambiar de agente.

## Modelos, escenas y paquete

Leer `docs/WORKFLOW-FGO.md` §3 para extracción y render de rigs y `docs/TOOLCHAIN-LINUX.md` para
dependencias. En Linux, `python3 tools/export_fgo_animator.py <bundle> <salida>` usa el helper
del repo con AssetStudioMod portable; no necesita GUI ni Wine. Comprobar clips y poses importadas,
no sólo que exista un FBX. El CLI upstream 0.19.0 y el helper tienen distinta selección de clips.

Renderizar con `tools/render_fgo.py` o sus adaptadores `render_all*.ps1` / `probe_animation_clips.ps1`.
Detectan MegaDot nativo y usan proyectos aislados; la salida queda en staging, sin instalar frames.
Verificar `result.json` (`status=complete`), inventario y apariencia antes de aplicar un render.
El pase visual requiere acceso gráfico; `--headless` sirve para importar/listar, no para certificar
fotogramas. Validar además la identidad del bundle en Atlas: el nombre de una carpeta de prueba
no prueba qué personaje contiene (9937130 es Lahmu). En U-Olga las apariencias elegidas son
4000100 (primera/Bestia) y 4000120 (tercera/Protectora). Las claves de `spriteModel.ascension`
son `limitCount` 0..4, no los índices 1..4 de CharaGraph: la clave 1 devuelve 4000110,
que corresponde a la segunda apariencia. Contrastar siempre el rig con el retrato aprobado.

Verificar el formato real de las descargas: un URL `.png` puede servir WebP. `make_icons.py`
convierte esas fuentes a PNG y conserva alfa; copiar bytes con otra extensión puede fallar en
MegaDot. Si quedó un `.import` inválido del intento previo, reimportar sólo el recurso afectado.

Comprobar alfa, cabeza, pies, pivote, `flip_h`, Bounds e intent markers usando dimensiones
importadas y escala real. Medir memoria por texturas descomprimidas; tamaño del PCK no es VRAM.
`FormVisuals` solicita la forma visible y carga alternativas bajo demanda.

Normalizar sólo imports nuevos/afectados con `tools/patch_webp_imports.ps1`, preservando assets
ajenos al cambio; después exportar el PCK. Verificar recursos y manifiesto interno, además de los
auditores visuales pertinentes. Registrar cualquier fallback, placeholder o playtest pendiente.
