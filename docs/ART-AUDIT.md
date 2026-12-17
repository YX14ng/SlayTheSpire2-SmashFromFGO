# Auditoria de arte FGO

## Contrato vigente — 2026-12-16

`ART-CARD-IDENTITY.csv` cubre las **952 cartas actuales de los 13 personajes**. El auditor exige
exactamente una fila por carta localizada en inglés de cada proyecto de personaje descubierto:
una omisión, duplicado o fila retirada produce error. Se completaron 330 filas (Astolfo 80,
Kagetora 82, Shuten 80, U-Olga 84 y Morgan 4). Se retiró la fila de Artoria
`hope_will_camelot_unleashed`, cuya clase y localizaciones se eliminaron en `3b22e128`;
sus dos retratos duplicaban los de `avalon_core` y se retiraron del paquete.

Las siete cartas de memes compartidas conservan sus ilustraciones, textos y modelos en FGOCore.
Las etiquetas y los retratos de su ubicación anterior en Mash se retiraron del paquete.

Las 952 cartas se reparten entre 760 ilustraciones oficiales mapeadas, 21 Command Cards oficiales,
64 CharaGraph directos, 25 pinturas de los catálogos de Morgan y Kagetora y 82 ilustraciones
generadas con ChatGPT Images para U-Olga. Cada fila identifica la fuente y el tipo de arte.
Las 64 excepciones CharaGraph se enumeran por proyecto, carta y asset en
`assets/reference/card_art_exceptions.csv`. El auditor compara cada par normal y grande con
su referencia limpia, incluidas las cartas de comando y las excepciones.

Cada fila tiene la ruta de su fuente en `Backdrop`, incluidas las Command Cards. La revisión
completó 18 rutas de Commands y corrigió tres etiquetas históricas de Mordred: `arts_command`,
`buster_command` y `quick_command` usan las CEs 9301850, 9307770 y 9310900 de
`official_replacements_mordred.csv`. El sufijo del archivo no determina su fuente visual.

Morgan conserva la selección del commit `c356fe5e` (2026-08-16): las 23 pinturas de
`assets/reference/paintings_morgan.csv`, `fairy_queen_form` con `CHARA:704000a@2` y
`rain_witch_form` con CE `9308590`. Es una excepción concreta al criterio de julio de abajo.
Se actualizaron esas 25 filas y sus 50 referencias tras comprobar los PNG contra los OID LFS del
commit. Las pinturas se contrastan además con el nombre de archivo Commons exacto del catálogo.
Ya están disponibles los 23 originales de Morgan y los dos de Kagetora, comprobados contra
tamaño, SHA1 y dimensiones publicados por Commons, con SHA256 local y decodificación JPEG.
Las fuentes recuperadas son originales completos; no se usaron miniaturas.

Astolfo, Kagetora y Shuten usan `quick.png` como `card.png` normal/grande; el auditor comprueba
esa fuente explícita. Los otros personajes conservan su regla de Strike/primera carta.
`tools/audit_card_identity.ps1` delega en Python/Pillow, con el mismo contrato en ambas plataformas;
su ejecución en Windows sigue pendiente. Las fuentes de caché ausentes siguen siendo errores de
auditoría. La auditoría del 4 de octubre registró 958 filas/localizaciones, cero errores de inventario, pares,
dimensiones, fuentes, fallbacks, excepciones o referencias; 93 grupos compartidos entre personajes
se informan por reutilización de arte. Quince tests Python focalizados aprobados.

### U-Olga Marie v0.1.16 — 16 de diciembre de 2026

El [flujo de ilustración](ART-CARDS-CLAUDE.md) produjo 82 retratos aprobados. La categoría
`AI-generated illustration` identifica estos retratos. Cada fila conserva la ascensión, el motivo,
el SHA256 del original en `AssetId` y su ruta en `Backdrop`. Los PNG sin recomprimir están en
`assets/reference/illustrations/UOlgaMarieBeast/`. Las escenas y capturas del lote de octubre
quedan como fuentes históricas. Buster, Arts y Quick conservan las tres Command Cards de FGO.

Cada tamaño se exporta desde el original con Lanczos, ampliación o reducción proporcional y
recorte centrado a 500 × 380 o 1000 × 760. Para estas ilustraciones se conserva la compresión
sin pérdida de U-Olga con mipmaps, incluido el par de `directors_custody`. El retrato genérico
duplica `aim_and_take_down`. Las 172 texturas coincidieron en los dos ejecutables oficiales.
En las tres básicas la referencia de píxeles corresponde a la textura comprimida original.
Llamarada Solar usa la v8. Lluvia de Plasma ilustra el momento previo al ataque en las gradas.

### U-Olga: sello de energía y Refuerzo — v0.1.6 publicada

El contador, el coste de carta y el símbolo de texto usan `CommandSpell/cs_0002.png` del cliente
FGO, servido por [Atlas Academy](https://static.atlasacademy.io/JP/CommandSpell/cs_0002.png).
La identificación femenina se corroboró con la base de la maqueta de la protagonista femenina
mostrada por [Bandai Spirits](https://bandaihobby.hatenablog.com/entry/2020/01/17/113000),
comparando también el sello masculino `cs_0001`. No se eligió sólo por el número del asset.
Fuente conservada en `assets/reference/command_spells/`, con URL, SHA-256 y comparación.

Los tres PNG de energía son copias exactas del original 256² (SHA-256 `2559aff062858f8887f1bf90f672c8f16a86e7ea29f7494e98206db1e505e020`).
Los recursos `AtlasTexture` eligen el cuadrante superior izquierdo: 128² en HUD, 74² en cartas,
24² en texto. Los imports del atlas de carta y texto reducen el conjunto a 148² y 48²;
`patch_webp_imports.ps1` conserva esos tamaños necesarios para sus regiones. El sello queda fijo,
con núcleo blanco y halo rojo originales; el contador numérico usa un borde oscuro opaco.
No hay redibujo, generación por IA ni edición de los PNG originales.

La nueva opción Event `decree_buff_choice` reutiliza byte por byte los dos retratos aprobados de
Manipulación Estelar: captura `CAPTURE:vt33RAQp9kE:96.50`, misma receta y referencia limpia.
Esa actualización llevó a U-Olga a 85 modelos y sumó una fila al inventario de su época.
El auditor distingue títulos de modelo de subtítulos como `UI.NP.title`.

Sondas nativas MAIN/BETA: BaseLib convierte la escena a `NEnergyCounter`; `RefreshLabel` pasa
por 3/3, 0/3 y recuperación, con oscurecimiento y tamaños verificados. No es una partida real.
Evidencia y capturas: `/home/Fujimaru/Reports/sts2-uolga-seals-buffs-2026-10-04/`.

### U-Olga: selección de cartas revisada

El usuario eligió exclusivamente arte y escenas oficiales de FGO. Se revisaron sus 84 cartas:
80 cambian de imagen o encuadre; Buster/Arts/Quick y la CE de vínculo de `directors_custody`
conservan sus PNG. La selección final combina 47 capturas de animaciones originales, 25 escenas
o inserts de historia, cinco CEs pertinentes, cuatro CharaGraph ya autorizados y tres Commands.
Los cuatro retratos CharaGraph tienen ahora encuadres distintos y no requieren nuevas excepciones.

Las recetas vigentes son `assets/reference/ce/mapping_uolga_{pool,spine,choices}.csv`; registran
el motivo, el asset anterior y los recortes. `assets/reference/card_scene_sources.json` cataloga
73 fuentes con URL y SHA-256; los originales están en `assets/reference/scenes/uolga/`.
Las escenas de Nahui Mictlan y U-Summer se contrastaron con sus scripts originales, cuyos enlaces
constan en el catálogo. El NP de segunda apariencia procede del canal oficial de FGO, enlazado
desde `https://news.fate-go.jp/2025/10th_pickup/`. Las otras capturas son animaciones del cliente
grabadas por **bys Game ch**: se acredita la grabación, sin presentarla como un canal oficial.

Los inserts de dinero, documentos y objetos se componen sobre fondos oficiales mediante
`backgroundAssetId`. No son fanart, imágenes generadas ni capturas literales de esa composición.
Las referencias se regeneraron desde fuentes catalogadas antes de aplicar los retratos al mod.
El auditor valida también el hash del original de escenas/capturas y su correspondencia con
`Backdrop`; ninguna categoría queda exenta de la comparación con la referencia limpia.

Los 162 imports de imágenes modificadas, incluido el fallback normal/grande, usan compresión
sin pérdida; se mantienen mipmaps, rutas y tamaños 500×380 / 1000×760. El tamaño ampliado es una
salida de presentación: no inventa detalle por encima de la resolución original de FGO.
Evidencia, comparativa y paquete local: `/home/Fujimaru/Reports/sts2-uolga-card-art-2026-10-04/`.
La revisión artística está publicada como v0.1.4 en el ítem público de U-Olga; ver `STATUS.md`,
bloque 2026-10-04 (5). Evidencia: `/home/Fujimaru/Reports/sts2-workshop-uolga-art-2026-10-04/`.

Evidencia de procedencia, commits, comparaciones de recortes, hashes y recuperación:
`/home/Fujimaru/Reports/sts2-art-provenance-2026-09-11/`. Las comparaciones de recetas Windows/Pillow
admiten diferencias de interpolación medidas; la coincidencia de los PNG con Git/LFS es exacta.
Estos checks verifican inventario y procedencia; no sustituyen el playtest ni prueban toda la
apariencia del roster en el juego.

`tools/apply_character_identity_to_cards.ps1` no soporta los recortes curados de Morgan:
rechaza cualquier selección que lo incluya antes de escribir. No usar ese generador ni los
scripts antiguos de corrección para reconstruir Morgan con mappings de julio. Una actualización
de referencias debe partir de una selección revisada y su procedencia; copiar el árbol actual
sólo para obtener un auditor verde no demuestra identidad.

Woodwose usa el escudo oficial `SkillIcons/skill_00419.png`, ya empleado por Baluarte y Territory
Creation, para indicar su retención de Bloqueo. Receta Linux para ese par de iconos:

```bash
python3 tools/py/make_icons.py --mapping-csv assets/reference/icons/mapping_morgan_woodwose.csv --images-dir MorganBerserker/MorganBerserker/images
```

## Informe histórico — 2026-07-22

Estado de ese checkpoint: corregido, empaquetado y staged como v0.1.7; publicación pendiente.
Las cifras y la prohibición general de CharaGraph que siguen describen ese estado histórico.

## Alcance

Se revisaron los nueve personajes, sus pantallas de seleccion, modelos de combate, fondos,
629 retratos de carta y los iconos visibles de poderes y reliquias. La revision combino inventario
de archivos, dimensiones, rutas de recursos, hash SHA-256, mapas de procedencia y hojas de contacto.

El criterio de identidad exige que cada carta conserve la ilustracion oficial concreta elegida para
su tema. Ningun retrato puede usar CharaGraph, sprites ni fallbacks de modelo 2D como fuente. Las
Command Cards oficiales se conservan porque son diseños completos de carta, no modelos de combate.

## Resultado final

- Las nueve pantallas de seleccion y los nueve modelos de combate corresponden al personaje correcto.
- Los 629 retratos registrados tienen version normal y grande; no hay entradas sin imagen.
- Las 614 cartas con mapeo tematico muestran ahora su CE, item o escena oficial concreta como arte
  completo. Se retiro la segunda figura de combate que tapaba el sujeto y hacia que todas las cartas
  de un personaje repitieran la misma composicion.
- Los 26 retratos que antes usaban CharaGraph directo fueron reemplazados por ilustraciones oficiales
  tematicas. Se conservaron 15 Command Cards oficiales. El mapa completo de procedencia esta en
  `docs/ART-CARD-IDENTITY.csv`.
- Respaldos genericos sin mapeo explicito: 0. Las variantes nuevas y `Unleashed` reutilizan la
  fuente oficial de su carta o habilidad base cuando corresponde.
- Hay 101 grupos exactos entre modulos porque algunos mapeos reutilizan deliberadamente la misma CE
  oficial. Se registran como informacion: no son una capa equivocada ni una fuente ausente.
- Se reemplazaron los iconos elegidos por hash con 133 asignaciones explicitas de rostros, skills,
  Command Cards y CE personales oficiales. La procedencia esta en `docs/ART-ICON-SOURCES.csv`.
- Los fallbacks de carta, poder y reliquia ahora son especificos para cada personaje.
- `LordCamelotChargePower`, `KingsArrogancePower`, `TreasurePower` y `BabIlu` ya tienen
  recursos dedicados.
- `palingenesis` usa el Santo Grial oficial y ya no repite el arte de `black_grail`.
- Se elimino el recurso antiguo `form_oberon.png`, que no pertenecia al flujo visual actual.
- `Around Caliburn: Unleashed` usa una ilustracion oficial completa en lugar del CharaGraph de
  Castoria. Las cartas Arts/Buster/Quick de Mordred y Gilgamesh conservan el visor oficial de
  Command Cards de FGO.

## Modelos y formas

| Personaje | Recursos oficiales | Resultado |
|---|---|---|
| Mash | 800100, 800150, 800200 | Shielder, Ortinax y Paladin animados |
| Morgan | 505320, 704020, 704030 | Aesc, Reina y Reina del Invierno animadas |
| Artoria Caster | 504520, 704710, 704720 | Caster, Berserker de verano y Avalon animadas |
| Mordred | 100900 | Set animado oficial compartido por las tres formas; poderes e iconos las distinguen |
| Gilgamesh | 200200 | Modelo animado correcto |
| Okita | 102700 | Set animado oficial compartido por la forma final para evitar una referencia inexistente |
| Oberon | 2800100, 2800110, 2800120 | Rey y Príncipe del Invierno: curvas originales reconstruidas, cabeza corregida en v0.1.20 publicada; Vortigern conserva figura oficial completa estática con movimiento procedural |
| Siegfried | 100800 | Modelo animado correcto |
| Tiamat | 9935400, 9935410 | Femme Fatale y Beast II correctas |

Mordred y Okita reutilizan sus propios frames oficiales de manera intencional. Esto evita duplicar
cientos de texturas y reduce el riesgo de pantalla negra al combinar varios personajes FGO. No hay
ningun `FramesPath` concreto en `null` ni referencias a archivos de forma inexistentes.

## Validaciones finales

- Pares normal/grande faltantes: 0.
- Dimensiones incorrectas en retratos registrados: 0.
- Fallbacks `card.png` desincronizados: 0.
- Diferencias entre las 614 cartas mapeadas y sus referencias oficiales limpias: 0.
- Fuentes CharaGraph, sprites o fallbacks de modelo 2D en cartas: 0.
- Grupos exactos compartidos entre personajes: 101, todos permitidos por reutilizacion del mapeo.
- Fuentes oficiales registradas que no existen: 0.
- Composiciones mapeadas sin nombre oficial en el inventario: 0 de 614.
- Pares de iconos mapeados faltantes: 0 de 133.
- Rutas de formas rotas: 0.
- Marcadores `{Campo:diff()}` sin resolver: 0.
- Archivos JSON analizados como UTF-8: 250; errores: 0.
- Ambiguedades de localizacion simple: 0.

## Procedencia

Las imagenes oficiales proceden de los recursos de Fate/Grand Order catalogados por Atlas Academy.
`assets/reference/card_backgrounds/` conserva la referencia limpia de cada arte mapeado y no entra
en los paquetes. El auditor exige igualdad exacta entre esas referencias y las cartas publicables,
por lo que volver a pegar una figura encima rompe la validacion. Las Command Cards se regeneran
desde sus fuentes oficiales para impedir que un archivo viejo sobreviva a un cambio de mapa.
