# FINDINGS — hallazgos técnicos verificados

Conclusiones de alta densidad (no historial). **Verificado** = visto en código/log/decompilado;
lo no verificado se marca *(probable)* / *(a confirmar)*. Decisiones cerradas → [DECISIONS.md](DECISIONS.md).

## Shuten: sufijos de Estilo, debuffs y reporte de selección (verificado, 2026-10-08)

Los sufijos literales `[Assassin]`, `[Caster]` y sus variantes de comando/NP abren tags en
`MegaLabelHelper.ParseBbcode`. Al terminar el contenedor `[center]`, el parser espera el cierre
del Estilo y falla. El log Windows MAIN 0.107.1 registra 595 excepciones de ese tipo. Las 375
descripciones afectadas usan ahora `/(Estilo)`: SimpleLoc escapa el paréntesis y el resultado es
texto literal `(Estilo)`, sin tocar etiquetas válidas. La prueba nativa del baseline falla en
750 variantes base/mejorada; el candidato pasa las 80 cartas en cinco idiomas y ambas mejoras.

Para consultar si el enemigo tiene un debuff, usar `TypeForCurrentAmount`, excluyendo
`IResourcePower`: `StrengthPower.Type` es Buff incluso con Fuerza negativa. Agarre de Vísceras
captura esa condición antes de aplicar su propio Débil; Copa de Medianoche comparte el predicado.
El baseline y el candidato se contrastaron con Fuerza positiva/negativa, Weak y recursos.

El reporte de botón ausente **no queda reproducido**: su log contiene dos partidas individuales
iniciadas con Shuten y una sala multijugador con un solo participante que marca Listo dos veces,
sin excepción de selección. Vanilla oculta ConfirmButton al confirmar; un lobby de un solo
participante no puede empezar, pero esa condición sola no oculta el botón. La captura mide
1646×1079 y el log indica 1920×1080: un recorte de la derecha es plausible, no confirmado.
No se fuerza la visibilidad ni se modifica el arranque. BaseLib 3.4.7 y RitsuLib 0.6.7 del reporte
fueron inspeccionados; no se encontró la causa en los targets de selección examinados.

El mismo log contiene 20 ArgumentException del bridge Godot/MonoMod al añadir FgoSpriteMotion.
El guard existente desactiva suavizado y el combate continúa; su aviso menciona Linux aunque
la sesión es Windows. Esa incompatibilidad visual queda pendiente aparte, sin cambio de FGOCore.
Evidencia con datos del jugador sólo fuera del repositorio:
`/home/Fujimaru/Reports/sts2-shuten-start-design-2026-10-08/`.

## Oberon: cabeza separada por curvas del export antiguo (verificado, 2026-10-06)

El frame `attack/014.webp` publicado corresponde a `attack_b` 28 y desplaza la cabeza hacia
el torso en 2800100/2800110. El defecto ya está en la imagen, antes de la escena o del
suavizado de FGOCore. Prueba controlada con el mismo bundle/clip/fotograma: export sin muestreo
con optimizador activo falla; desactivarlo sigue fallando; muestrear los coeficientes streamed
originales a 30 fps y conservar la precisión del import devuelve cabeza y cuerpo a su unión.
No hizo falta mover huesos, cambiar la escala ni sustituir el ataque.

`2800110` aporta la malla/textura de Invierno sin clips. Su conductor es el FBX `2800100`,
por lo que `render_fgo.py` valida el hash/comprobante de muestreo del **driver**, no de la malla
sin animación. Los dos FBX temporales reciben ufbx y optimización/compresión desactivadas.
La regresión del CLI rechaza comprobantes ausentes o de otro FBX para ambas formas.

El crop publicado se reconstruyó comparando el alfa de idle 0 y ataque 0/28:
`(411,183,1524,1666)` base y `(368,182,1567,1609)` Invierno. Queda fijado en `CROP_OVERRIDE`;
recalcularlo al corregir el movimiento habría alterado la posición/tamaño importados. Las
ventanas siguen siendo 77 idle, 29 ataque, 29 habilidad y 15 impacto; caída reutiliza impacto.
Se reemplazaron esos 300 frames en normal/High. Los antiguos frames no referenciados no se borraron.

Oberon v0.1.20 local conserva DLL, escenas, SpriteFrames, Vortigern y perfiles de importación.
El PCK cambia sólo el manifiesto y 600 texturas comprimidas. Prueba gráfica del PCK: 3.826
comprobaciones, ocho capturas, 600 texturas; revisión visual de las ocho secuencias fuente.
No constituye prueba de combate completo o cooperativo. Evidencia y bundles/exports identificados:
`/home/Fujimaru/Reports/sts2-oberon-head-2026-10-06/`.

## Tooltips de powers: SimpleLoc y números vanilla (verificado, 2026-10-04)

`!Variable!` se transforma en `{Variable:diff()}`. `HighlightDifferencesFormatter` sólo admite
`DynamicVar`; pasar un int/decimal produce texto sin resolver. `PowerModel` aporta `Amount`
como decimal, por lo que los powers de U-Olga usan `{Amount}`. `AuthorityPower` aporta Turns y
Magnitude mediante `LocString.Add(DynamicVar)`; `GuardianGutsPower` hace lo mismo con Floor.
Se comprobó `Model.HoverTips` (fila de poderes) y `GetDumbHoverTip` (tooltip de cartas) con los
parches reales de BaseLib, los 26 powers y cinco idiomas, en MAIN 0.107.1 y BETA 0.111.0.
El baseline falló; las mismas comprobaciones pasan en el candidato. Un NCard renderizado sin
abrir su tooltip no cubre este contrato. Evidencia: `Reports/sts2-uolga-seals-buffs-2026-10-04/`.

## Uniones del rig de U-Olga perdidas al exportar/importar (verificado, 2026-10-04)

La mano de Protectora se separaba de la manga en `spell03`, incluso en el fotograma fuente
anterior a StS2. Se confirmaron dos pérdidas independientes de precisión:

- El optimizador de animación de MegaDot reducía posiciones pequeñas del rig antes de su
  normalización visual. En `spell03`, la pista de posición de `joint_shoulder_R_all` quedó con
  una clave y la de `joint_hand_R_all` con diez; desactivándolo se conservan 75 en ambas. La
  diferencia se vio en una importación y render nativos, no sólo en una lectura del FBX.
- `AssetStudio.ModelConverter` conserva tiempos/valores de las curvas streamed, pero descarta
  sus coeficientes cúbicos. Las tangentes automáticas del FBX no reconstruyen el movimiento
  relativo entre mano y brazo. Desactivar sólo el optimizador mejora el resultado pero deja
  separación. Muestrear el polinomio Unity en los 30 fotogramas/s originales antes de convertir
  elimina esa separación en el gesto revisado, sin recolocar huesos a mano.

`export_fgo_animator.py --bake-streamed-curves` habilita el muestreo en memoria y escribe
`chr.export.json` con hashes de bundle/FBX. El renderer exige ese comprobante para guardar
U-Olga y fija importador ufbx y optimización/compresión de animación desactivadas. Los selectores
0,001/1 mantienen la corrección existente sobre la copia temporal; las listas verificadas no
cambiaron. La opción de muestreo rechaza clips legacy/dense no validados, intervalos incompletos
y tiempos inválidos. No modifica los bundles ni los exports anteriores.

Ambas formas se regeneraron con MSAA 4×, cobertura alfa y WebP fuente sin pérdida: 477 frames,
2521×1500, sin contacto con los bordes. Los 954 imports normal/High conservan límites 768/1024,
las duraciones y los pivotes anteriores. Pruebas: 70 de curvas con AssetStudio real, 12 del CLI
y 341 del PCK en MegaDot gráfico. Se inspeccionaron secuencias de ataque/habilidad extraídas del
PCK, además del caso de la mano. Estas pruebas no equivalen a una partida ni a igualdad píxel
por píxel con FGO. Evidencia: `/home/Fujimaru/Reports/sts2-uolga-animation-polish-2026-10-04/`.

## Parte de Batalla, relojes por copia y cifras de elección (verificado, 2026-09-13)

- Parte de Batalla devolvía los 30 NP de Confiscación con Expuesta 3 y podía cobrarlos otra vez
  al reciclarse en el mismo turno. El contrato aprobado conserva sus pagos y limita cada copia a
  una jugada por turno personal. La marca `[SavedProperty]` se reclama antes del primer `await`
  y se comprueba también en `OnPlay`, porque repetición/autoplay pueden evitar la validación de
  entrada. Un clon nuevo reinicia la marca; `FromSerializable` restaura después las propiedades
  guardadas. El turno extra de un compañero no debe renovar el uso del dueño.
- Un contador acumulable fusionaba varias copias de Tres, Dos, Uno en un solo premio. El poder
  usa ahora `PowerInstanceType.Instanced`, como `TheBombPower`, y vence en `BeforeHandDraw` del
  tercer/segundo turno siguiente. `Creature.BeforeTurnStart` fija `AmountOnTurnStart` antes de
  los hooks: excluir su valor cero evita contar un inicio en el que autoplay acaba de aplicarlo.
  La instancia se retira antes de solicitar NP, para no reaparecer ante listeners reentrantes.
- Las opciones de Cálculo y Decreto deben calcularse con la carta, `CardPlay` y objetivo
  originales. Usar `BlockVar` otra vez sobre el resultado duplicaría Destreza/Frágil; se conserva
  la cifra en una `DynamicVar` ordinaria. En área, Anti-Amenaza exige una cifra por enemigo.
  BETA añade `CardPlay` a `Hook.ModifyDamage`; MAIN carece de ese parámetro. La selección exacta
  de firma está inventariada y el `compatibility_probe` inicializa su delegate en las tres
  combinaciones MAIN→MAIN, MAIN→BETA y BETA→BETA. La cifra es una previsión al abrir la elección,
  no una reserva del estado de combate mientras otro jugador actúa.

Estas conclusiones se apoyan en los motores 0.107.1/0.111.0 y sondas con las DLL reales y efectos
controlados. No sustituyen una partida ni una reconexión cooperativa; tampoco certifican ausencia
de infinitos en todo el pool. Evidencia: `/home/Fujimaru/Reports/sts2-uolga-card-changes-2026-09-13/`.

## Los hooks de animación por estado del juego son Spine-only: no corren para los FGO (verificado, 2026-09-02)

- StS2 0.111.0 agregó «low HP idle animations for all playable characters» (changelog oficial) y con
  eso `CharacterModel.AnimationStates` / `IsLowHealth` protegidos y la firma nueva
  `GenerateAnimator(MegaSprite controller, Creature creature)`. Parecía un punto de extensión
  aprovechable para los 12 personajes.
- **No lo es.** `NCreature` sólo llama `GenerateAnimator` dentro de `if (HasSpineAnimation)`
  (`decompiled/MegaCrit.Sts2.Core.Nodes.Combat/NCreature.cs:501`), y
  `NCreatureVisuals.HasSpineAnimation => SpineBody != null` (`NCreatureVisuals.cs:191`), con
  `SpineBody` construido desde un esqueleto Spine real y puesto en `null` si no hay data.
- Las escenas FGO son `Node2D` + `AnimatedSprite2D` + `SpriteFrames` (raster), y el repo no tiene una
  sola referencia a `MegaSprite`/`SpineBody`. Entonces `SpineBody == null` → `GenerateAnimator`,
  `AnimationStates`, `IsLowHealth` y `AnimState.lowHealthIdleAnim` **nunca se ejecutan** para nuestros
  personajes. Lo mismo vale para `CustomCharacterModel.SetupCustomAnimationStates(MegaSprite)` de
  BaseLib, idéntico en 3.4.5.
- **Consecuencias**: (a) no choca ni reemplaza a `FgoAnimationSmoothing`, que opera sobre
  `AnimatedSprite2D` en otra capa; (b) el dilema MAIN-1-arg vs BETA-2-args de `GenerateAnimator` es
  irrelevante — aunque se puenteara, nunca se invoca; (c) replicar el efecto exige una animación
  `idle_lowhp` en los `SpriteFrames` más un listener de HP propio: es trabajo de pipeline de arte
  (re-render de 12 personajes × formas), no adopción de API.
- **No re-investigar**: cualquier hook de animación del juego tipado sobre `MegaSprite` está fuera de
  alcance mientras los personajes sean raster.

## La lista de visibles de RitsuLib es GLOBAL (2026-08-23; presentación cambiada 2026-09-25)

- Reporte del usuario: jugando Tiamat aparecían **dos medidores de NP y dos de Estrellas**. No es
  del mod de Tiamat: son **dos filas** dibujando los mismos dos recursos. El log lo muestra literal:
  `FGO_CORE_NODEATTACHMENT_COMBAT_COUNTER_ROW` y `REMILIA_NODEATTACHMENT_BLOOD_POOL_ROW`, las dos
  `NCombatUi -> NSecondaryResourceCounterRow` (Remilia v1.0.2, workshop `3747515571`).
- **Mecanismo**: `SecondaryResourceVisibility.GetCombatUiDefinitions` arma UN snapshot con los
  recursos de **todos** los mods y `SecondaryResourceUiRuntime.RegisterCombatUpdater` se lo pasa
  igual a **cada** fila registrada. `NSecondaryResourceCounterRow.Refresh` deduplica por ID sólo
  *dentro* de una fila, así que dos filas × dos definiciones = cuatro contadores. Con Tiamat activa,
  el Blood Pool de Remilia no es visible y su fila termina mostrando exactamente NP + Estrellas;
  ambas se anclan al `EnergyCounterContainer` (nosotros con offset −72 px, Remilia se *reparenta*
  adentro) y quedan pegadas.
- **Regla para filas propias**: recortar `context.VisibleDefinitions` a **sus** IDs antes del
  `Refresh`/`Bind`. El filtro `OwnVisibleDefinitions` anterior evitaba dibujar Blood Pool jugando
  Remilia, pero no impedía que la fila ajena dibujara nuestros recursos.
- **Cambio del 09-25 pedido por el usuario:** FGOCore retira su fila y muestra los powers nativos
  bajo la Vida. Retirar sólo la fila no basta: RitsuLib 0.5.10 y 0.6.2 hacen visible todo saldo
  positivo aunque no haya `AlwaysShowInCombatUiForCharacter`. Un prefix acotado a nuestros dos
  IDs en `SecondaryResourceVisibility.IsVisibleInCombatUi(definition, player, retain)` devuelve
  false y deja intactos los recursos de otros mods. Se verificó el contrato real en ambas versiones
  y el filtrado público/retenido en la sonda nativa; no requiere modificar Remilia.

## Paridad de idiomas no detecta una clave ausente en todos ellos (verificado, 2026-09-25)

- `CardRewardAlternative.Title` construye `card_reward_ui.OPTION_<OptionId>.name`. U-Olga registraba
  `UOLGA_DUPE` sin aportar la clave en ninguna tabla: el botón mostraba el identificador en crudo.
- Añadida la opción a las cinco tablas compartidas de FGOCore. `audit_vanilla_contracts.ps1` ahora
  deriva los IDs `_DUPE` de las fuentes y exige una entrada no vacía en Core o el personaje;
  también verifica que los términos Buster/Arts/Quick se conserven en los títulos localizados.

## Una forma final no debe manifestar una NP inferior a la forma que reemplaza (verificado, 2026-08-04)

- Paladín es una forma permanente obtenida por una carta rara: conserva las pasivas completas de
  Shielder y Ortinax y elimina la penalización defensiva. Su tooltip sólo nombraba ambas pasivas,
  por lo que el jugador no podía consultar allí los umbrales y valores heredados. La descripción
  ahora explicita los cuatro efectos y sus números en los cinco idiomas.
- `LordChaldeasUnleashed` otorgaba 35 de Baluarte, mientras la NP anterior de Shielder otorgaba 30,
  3 de Fuerza, 12 de Intercepción y, en cooperativo, 12 de Baluarte más 6 de Intercepción a cada
  aliado. El cambio de forma perdía todos esos efectos por apenas 5 de Bloqueo. Lord Chaldeas ahora
  preserva Fuerza, Intercepción, soporte cooperativo y mejora de carta, y mantiene sus 35 de
  Baluarte como incremento propio de Paladín.
- Cuando una forma cambia automáticamente una carta o NP, la comparación debe incluir efectos
  persistentes, duración, aliados, mejoras, hover tips y localización; comparar sólo el número
  principal puede ocultar una degradación estricta del payoff final.

## Consumidores vanilla cerrados y referencias dinámicas necesitan un gate propio (verificado, 2026-08-01)

- `ColorfulPhilosophers.CardPoolColorOrder` enumera sólo los cinco pools vanilla. RitsuLib 0.5.10
  amplía la lista exclusivamente para pools que implementan `IModColorfulPhilosophersCardPool`;
  ninguno de los doce FGO lo declaraba. Los doce ya optan al contrato y FGOCore aporta las 24
  claves (`title`/`description`) en cada uno de los cinco idiomas, construidas desde el
  `EnergyColorName` real. El audit del PCK confirma que las 120 claves llegaron al paquete.
- `NMapPointHistoryEntry.GetSmallHitSfx/GetBigHitSfx` usa un switch cerrado sobre los cinco tipos
  vanilla y devuelve una lista vacía para cualquier personaje custom. El replay de historial FGO
  quedaba silencioso. Dos postfixes limitados a assemblies que referencian FGOCore agregan los clips
  vanilla `slash_attack.mp3` y `heavy_attack.mp3` sólo cuando el resultado original está vacío.
- `tools/audit_vanilla_contracts.ps1` convierte esta clase de investigación en un gate repetible:
  454 comprobaciones sobre los doce mazos y los decompilados MAIN/BETA, fingerprints de ocho
  consumidores sensibles, localización derivada del ID y un inventario cerrado de reflexión.
  La matriz lo ejecuta antes de compilar, por lo que un cambio de contrato vanilla obliga a revisar
  el hardening correspondiente.
- El `compatibility_probe` ya no resuelve sólo miembros de `sts2`: valida tipos y miembros de
  `sts2`, BaseLib, RitsuLib, FGOCore, Harmony y Godot, además de todos los destinos Harmony y el
  campo privado de Orobas. El lote actual resolvió 1.837 tipos, 2.275 miembros y 21 destinos en
  MAIN/BETA (24 al cargar el artefacto universal MAIN sobre BETA), sin referencias inexistentes.

## Las reliquias Ancient con visuales o tablas por personaje necesitan registro custom (verificado, 2026-08-01)

- `SeaGlass.Title` usa `SEA_GLASS.<Character.Id.Entry>.title`; el juego sólo incluye esas claves
  para sus cinco personajes. Orobas puede asignarle cualquier personaje desbloqueado, incluidos
  los Servants, por lo que consultar el título custom termina en `LocException`. FGOCore devuelve
  `SEA_GLASS.title` para los doce prefijos FGO, sin tocar los casos vanilla.
- `ArchaicTooth` sólo ofrece una opción si el mazo contiene una clave de su tabla de
  trascendencias. Los doce mods registran ahora el par carta inicial→carta Ancient mediante el
  contrato oficial de RitsuLib; `ITranscendenceCard` se conserva como fallback compatible. La
  reliquia conserva mejora y encantamiento al crear la carta destino.
- `YummyCookie.IconBaseName` cae a `ironclad` para cualquier tipo desconocido. RitsuLib 0.5.10
  parchea las tres superficies visuales de reliquia por personaje; cada Servant registra el icono,
  contorno y arte grande de su starter identitaria. La sonda de compatibilidad exige en adelante
  el overload compartido y los doce contratos de trascendencia.

## Touch of Orobas convierte starters custom sin mapeo en Circlet (verificado, 2026-08-01)

- El juego busca la **primera** reliquia de rareza `Starter`. Su tabla sólo conoce las cinco
  iniciales vanilla; cualquier ID restante cae explícitamente a `Circlet`.
- BaseLib intercepta esa consulta para `CustomRelicModel`, pero su implementación base de
  `GetUpgradeReplacement()` devuelve `null`; cuando un mod no lo sobrescribe, BaseLib deja correr
  la tabla vanilla y reaparece el mismo Circlet.
- Los doce personajes FGO registran ahora el par starter→reemplazo mediante el contrato oficial de
  RitsuLib y conservan el override anterior como fallback compatible. Las Ancient reinstalan
  cualquier forma o contador que dependía de la starter eliminada. Gilgamesh agrega
  `EaSwordOfRupture`; Tiamat agrega `SeaOfLifeGenesis`.
- `RelicCmd.Replace` no copia propiedades guardadas. FGOCore preserva `NpLevel` y `DupePity` cuando
  origen y destino implementan `INpLevelStore`; su único parche de Orobas restante recalcula una
  elección Circlet ya preparada por una versión anterior usando el mapa oficial de RitsuLib.

## Una variante HD debe preservar ruta lógica, escala y carga asíncrona (verificado, 2026-08-01)

- Los 12 personajes reúnen 21 recursos animados y 3.324 fotogramas. La variante de 1024 px puede
  vivir bajo `character/quality_high/` sin duplicar lógica: FGOCore conserva la ruta de 768 px como
  identidad estable y resuelve la alternativa sólo al crear el modelo de combate.
- Copiar el arte fuente no basta. El import de cada frame HD necesita su propio `.import`, mipmaps,
  compresión VRAM y límite de 1024 px; la escala visual debe multiplicarse por `768/1024`. Cuando la
  fuente no llega a 1024 px —Gilgamesh mide 867 px— el factor correcto es `768/867`.
- Los personajes de una sola forma no pasan naturalmente por `FormPower`. Un postfix después de
  crear los nodos aliados identifica el `SpriteFrames` registrado y aplica la misma selección
  asíncrona; las formas guardadas siguen teniendo prioridad para que una partida reanudada no vuelva
  brevemente al modelo inicial.
- Precargar todas las formas hermanas también es demasiado costoso: Mash, Tiamat y Mordred pueden
  reservar varios GiB antes del primer turno, especialmente con la variante HD. Se solicita sólo la
  forma visible, tanto en solitario como en cooperativo; los cambios posteriores siguen siendo
  asíncronos y conservan el sprite anterior hasta terminar. Al salir del combate se vacían las
  referencias fuertes de FGOCore para que tienda, evento y descanso no hereden esas texturas. Si
  falla la detección, falta el recurso o no hay margen de VRAM, el resultado sigue siendo 768 px.
- `tools/audit_visual_quality.py` compara rutas, registros, hashes e imports para evitar variantes
  incompletas, escalas no registradas y assets huérfanos. Vortigern es una imagen estática ya servida
  a resolución fuente, por lo que no necesita una copia HD artificial.

## El filtro del exportador puede omitir el manifiesto sin fallar (verificado, 2026-07-31)

- `dotnet publish` y MegaDot pueden terminar con código 0 aunque `export_presets.cfg` excluya el
  manifiesto real del mod. Shuten y Astolfo usaban `exclude_filter="<ModId>.json,..."`, por lo que
  sus PCK nuevos contenían recursos y localización pero no el JSON interno.
- El filtro correcto excluye únicamente el placeholder `ModTemplate.json`. Después del cambio, los
  manifiestos internos de los 13 PCK coinciden por SHA-256 con sus JSON externos.
- Un gate de publicación debe abrir cada PCK y comprobar manifiesto, cinco idiomas y escenas
  compiladas de tienda/descanso; el exit code del exportador no demuestra que el contenido esté
  completo.

## Cobertura debe separar preview, confirmación y expiración (verificado, 2026-07-31)

- `ModifyHpLostBeforeOsty` también corre durante previews. `CoverPower` guardaba allí el objetivo y
  el daño candidato, de modo que una consulta de UI podía reemplazar el estado de una resolución
  real antes de `AfterModifyingHpLostBeforeOsty`; el resultado era una transferencia omitida o
  dirigida con un monto ajeno.
- El camino seguro usa `BeforeDamageReceived` para registrar sólo resoluciones reales, mantiene
  `ModifyHpLostBeforeOsty` como lectura pura y deja que `AfterModifyingHpLostBeforeOsty` confirme
  únicamente al Cover que realmente cambió el monto. Stacks por resolución/objetivo cubren daño
  reentrante y varias Mash; `DamageResult.BlockedDamage` permite transferir sólo lo que atravesó el
  Bloqueo del aliado. El guard estático sigue cortando Coberturas mutuas.
- En cooperativo, `!participants.Contains(Owner)` no equivale a «terminó el turno enemigo»: un turno
  extra de otro jugador también excluye al owner y retiraba la defensa antes de la siguiente volea.
  Cobertura, Provocación y Pared Absoluta ahora expiran con `Owner.Side != side`, el mismo contrato
  de `FlameBarrierPower` vanilla.
- Verificación: orden de `CreatureCmd.Damage` contrastado con el decompilado; auditoría de contextos
  con 0 hallazgos; los 13 proyectos compilan sin advertencias en MAIN y BETA y pasan los tres probes
  de enlace runtime.

## `PlaceholderCharacterModel` también hereda al Guerrero en tienda/fogata (verificado, 2026-07-30)

- BaseLib implementa `CustomMerchantAnimPath` y `CustomRestSiteAnimPath` en
  `PlaceholderCharacterModel` mediante `PlaceholderID`, cuyo valor por defecto es `ironclad`. Tener
  una escena `*_merchant.tscn` o `*_rest.tscn` dentro del PCK no basta: si el modelo no sobrescribe
  ambas propiedades, el juego nunca la solicita y muestra al Guerrero.
- La auditoría encontró seis afectados: Mordred, Gilgamesh, Okita, Oberon, Siegfried y Tiamat. Los
  primeros cinco tenían escenas estáticas pero desconectadas; Tiamat no tenía escenas. Después de
  conectar/crear las rutas, los 12 personajes tienen presentación propia y reposo animado.
- Gate reproducible: `tools/audit_character_presentation.py` deriva los 12 modelos desde el código,
  exige ambas rutas, comprueba que las escenas existan, que usen `AnimatedSprite2D` con `idle`, que
  la fogata tenga `ControlRoot`/`Hitbox` y que el suavizado compartido cubra su namespace `res://`.
- El suavizado temporal debe ser sólo presentación: mezclar brevemente el fotograma anterior y
  modificar `AnimatedSprite2D.Offset` evita tocar `Position`/`Scale` (fuente de verdad de
  `FormVisuals`) y no altera la velocidad o duración que BaseLib usa para resolver ataques, casteos,
  daño y muerte.

## Una excepción que anula todo el contador puede hacer que el poder parezca roto (verificado, 2026-07-30)

- La Hoja de Tilo hacía que el primer ataque que alcanzaba a Siegfried cada turno ignorara toda la
  Sangre de Dragón. Contra enemigos de un solo ataque, cada turno anulaba exactamente el único golpe
  en el que el jugador podía observar la defensa; las acumulaciones funcionaban en código, pero no
  tenían efecto visible en ese patrón común.
- La excepción conserva el punto débil narrativo si atraviesa sólo 1 Escama: con 2 acumulaciones el
  primer golpe se reduce en 1 y los posteriores en 2. Así toda acumulación adicional tiene valor sin
  eliminar la debilidad de la espalda.
- Los hooks `ModifyHpLost*` deben seguir siendo lecturas puras. El feedback visual correcto vive en
  `AfterModifyingHpLostBeforeOsty`, que el motor invoca únicamente en la resolución real y sólo para
  los modelos que cambiaron el daño entero; no parpadea durante previews.
- Un contador visible de reliquia necesita explicar qué representa. En la Hoja de Tilo muestra nivel
  NP, no cantidad de Escamas: cada nivel suma 100 al máximo de Carga NP y 15% al daño NP.

## Mejoras repetidas necesitan suelos explícitos (verificado, 2026-07-30)

Actualización 2026-09-25: Card Upgrader 0.4.3 es una ruleta de deltas persistentes distinta de
Infinite Upgrades. Su descuento se retira antes de `UpgradeInternal` y se repone después;
FGOCore necesita `HarmonyAfter("cardupgrader")` en el prefix y `HarmonyBefore("cardupgrader")`
en el postfix. Sin orden explícito, Cierre de Ejercicio podía terminar con coste 1 en vivo y
0 tras reconstruir la carta. Reproducido en ambos órdenes con los parches reales y corregido.
Los perfiles de U-Olga excluyen variables que sólo imprimen constantes; un `PowerVar` por sí
solo no prueba que modificarlo cambie el efecto. Ver `CARD-UPGRADER-COMPATIBILITY.md`.

- `Infinite Upgrades` v1.0.0 sólo parchea `CardModel.MaxUpgradeLevel` a `int.MaxValue`. Cada mejora
  vuelve a ejecutar `OnUpgrade`; al cargar una partida, `CardModel.FromSerializable` lo reproduce una
  vez por nivel guardado. No existe una API especial del mod que las cartas deban implementar.
- `CardEnergyCost.UpgradeBy` ya limita la Energía a 0, pero `DynamicVar.UpgradeValueBy` no tiene
  suelo: costes repetidos de NP, Estrellas, Sake, Deuda o Ráfaga pueden volverse negativos; divisores
  pueden llegar a 0. Todo reductor repetible necesita un suelo semántico explícito.
- La compatibilidad vive en FGOCore y sólo actúa desde la segunda mejora sobre cartas de los 12
  assemblies FGO. Se ejecuta igualmente durante preview, carga y combate, por lo que el resultado es
  determinista y no agrega estado nuevo al guardado.
- Un coste reducido a 0 sigue siendo un pago válido. `NpCharge.Spend` y `CritStars.Spend` deben
  devolver `true` sin exigir que exista el power ni mutarlo; un coste negativo es inválido tanto en
  `CanPay` como en `Spend`. Antes, varias conversiones de Mash, Morgan, Mordred, Okita y Astolfo eran
  jugables a 0 pero abortaban su recompensa o tomaban la rama de fallo.
- `RafagaCost` es la excepción semántica y conserva suelo 1: Velocidad Cegadora ya cuesta 0 Energía,
  gana 1 Energía y roba 1, de modo que eliminar también su segundo coste habilita un ciclo
  determinista. El diseño de Okita fija expresamente Ráfaga en 1-3 de Aliento.

## Preview y guardado exigen separar cálculo de consumo (verificado, 2026-07-29)

- `ModifyDamageAdditive*` puede ejecutarse para preview antes de la resolución real. Mutar un campo
  desde ese hook consume cargas al pasar el cursor, recalcular intención o reconstruir la carta.
  Shuten hacía esto en dos powers de daño; ahora el hook sólo calcula y `AfterDamageGiven` confirma
  el gasto después del resultado.
- Campos privados como `_usedThisTurn` o `_triggersThisCombat` no forman parte del estado guardable y
  pueden reactivarse al continuar una partida. `FgoCombatState` codifica flags/contadores en powers
  ocultos sincronizados: estado de turno se limpia antes del setup/robo del participante y estado de
  combate permanece hasta que termina el combate.
- La migración cubre los 12 personajes. No se migraron variables puramente transitorias de una
  resolución en curso, como un target pendiente o una guardia de reentrancia.

## Cobertura visual y VFX ahora tienen gates reproducibles (verificado, 2026-07-29)

- `tools/audit_asset_coverage.ps1` deriva modelos desde la localización inglesa y exige retrato
  normal/grande de cada carta, iconos de cada power/reliquia, outlines y un set completo de UI.
- `tools/audit_vfx_paths.ps1` compara cada ruta usada por los mods contra el catálogo extraído del
  decompilado; una ruta inexistente es error porque `VfxCmd.PlayVfx` puede abortar la resolución.
- Cierre actual: 12 personajes, 867 cartas, 257 powers, 122 reliquias y 0 rutas VFX inválidas.

## Tienda/fogata también requieren compensar `process/size_limit` (verificado, 2026-07-22)

- Mash usaba el mismo frame fuente de 1926 px en combate, tienda y fogata. Al limitarlo a 768 px,
  combate recibió una escala compensada pero `mash_merchant.tscn` y `mash_rest.tscn` conservaron
  `scale=0.5`; el personaje quedó `1926/768 = 2.5078` veces más pequeño y sus pies flotaban sobre
  el ancla. La escala equivalente es `0.5 * 1926/768 = 1.253906`; la posición `y=-327.7` no cambia
  porque ya corresponde al encuadre original compensado. Regla: cualquier cambio de límite de
  importación debe actualizar combate, tienda y fogata, no sólo la escena `*_visuals.tscn`.

## `PlayerChoiceContext` debe atravesar toda la cadena de helpers (verificado, 2026-07-22)

- Conservar el contexto solo en `OnPlay` no alcanza: un helper intermedio que crea
  `BlockingPlayerChoiceContext` separa powers, robos o recursos de la resolucion sincronizada que
  inicio la carta. El mismo riesgo aparece en callbacks de listeners que otorgan otro recurso.
- Se agregaron overloads aditivos y se conservaron todas las firmas antiguas. La migracion cubre
  NP, estrellas globales y de Artoria, Maldicion, Lahmu, Aliento/Tos, Deuda, Tesoro, Sueno, Sello y
  ventanas NP. Los listeners viejos siguen funcionando mediante interfaces complementarias.
- Auditoria sintactica reproducible:
  `dotnet run --project tools/choice_context_audit/ChoiceContextAudit.csproj -- .`. Con `--fix`
  inserta el contexto solo dentro de metodos que ya reciben `PlayerChoiceContext`; tambien entiende
  `PlayerChoiceContext?` y conserva un fallback bloqueante.
- Resultado de cierre: 481 llamadas corregidas, segunda pasada con 0 hallazgos. En metodos con
  contexto opcional y varias operaciones se crea un unico fallback y se reutiliza, evitando
  resoluciones hermanas con contextos distintos.

## Pies y anclas verticales con `process/size_limit` (verificado, 2026-07-19)

- MAIN 0.107.1 y BETA 0.109.0 contienen las mismas escenas `combat/creature`,
  `creature_state_display` y `health_bar`; el desplazamiento no era un cambio de layout de BETA.
- La corrección anterior usaba `y = (sourceHeight/2 - alphaBottom) * spriteScale`. Esa fórmula sólo
  sirve con `process/size_limit=0`. Con frames reducidos a 768/1024, el offset interno se achica y el
  `Sprite.Position.Y` queda intacto, elevando al personaje. La fórmula completa es
  `y = (sourceHeight/2 - alphaBottom) * min(1, sizeLimit/max(sourceSize)) * spriteScale`.
- Se recalcularon `Sprite.Position.Y`, `Bounds.offset_top`, `IntentPosition` y `CenterPos` en las
  nueve escenas. Gilgamesh conserva sus valores porque sus frames de 538x867 no superan el límite
  de 1024. `FormVisuals.RegisterFramesWithSpritePosition` guarda X/Y por `FramesPath`, por lo que
  Mash, Morgan, Artoria, Okita y Tiamat tampoco recuperan el desplazamiento al cambiar de forma.

## Centrado horizontal de modelos animados (verificado, 2026-07-18)

- La barra de vida se posiciona desde `Bounds.GlobalPosition.X`; con `Bounds` simétrico, su centro es
  el origen de la criatura. El `AnimatedSprite2D`, en cambio, usa un lienzo transparente asimétrico
  y `flip_h = true`, por lo que un pivote calculado antes del espejo desplaza la figura al lado
  contrario. Morgan Aesc reproducía exactamente el desvío de la captura.
- `process/size_limit` también importa: Godot reduce el offset interno de la textura, pero no la
  propiedad `Sprite.Position`. Para sprites espejados, el pivote correcto es
  `x = (alphaCenterX - sourceWidth/2) * min(1, sizeLimit/max(sourceSize)) * spriteScale`, medido sobre
  todos los frames de `idle` con alfa >= 16. No usar directamente el bbox del WebP original.
- Mash, Morgan, Artoria y Tiamat tienen lienzos diferentes por forma. `FormVisuals` registra un
  pivote por `FramesPath` y lo aplica en el mismo frame que cambia `SpriteFrames`; así una
  transformación no recupera el desplazamiento anterior. Las nueve escenas base también llevan su
  pivote corregido. La corrección vertical del 2026-07-19 amplió este registro de X a X/Y.

## v0.109.0–v0.110.1 BETA — compatibilidad dual

- La comparación completa de `sts2.dll` entre BETA 0.109.0 y 0.110.1 confirmó que
  `AbstractModel`, `AttackCommand` y `Hook` no cambiaron. `CreatureCmd` conserva las firmas usadas
  por FGOCore. Por eso siguen vigentes los puentes universales descritos debajo.
- BETA 0.110.1 sí cambia APIs ajenas al código FGO: varios métodos públicos de `CombatManager`
  reciben ahora `CombatId?`, y `CardPileCmd.DrawWithoutBlockingOnOtherPlayers` agrega el
  `CardModel source`. Ninguno de los 13 proyectos invoca esas firmas directamente.
- Las escenas objetivo de los hardenings de tienda, fogata, recompensas y Darv conservan sus
  métodos; los targets Harmony continúan resolviendo en 0.110.1.
- La copia de referencia BETA mínima necesita `Sentry.dll` y `Sentry.Godot.dll`: `Sentry.dll` ya
  existía como referencia y 0.110.1 agrega `Sentry.Godot.dll`. Un inicializador los toca al cargar
  `sts2.dll`. La matriz valida las fixtures MAIN/BETA completas antes de compilar para no confundir
  una dependencia ausente con una incompatibilidad de los mods.

- `AbstractModel.ModifyDamageAdditive`, `ModifyDamageMultiplicative` y `ModifyDamageCap` agregan
  `CardPlay?`; FGOCore conserva los overrides MAIN y un patch Harmony BETA los invoca sin duplicar DLL.
- `AttackCommand.FromCard(CardModel)` pasa a `FromCard(CardModel, CardPlay?)`; usar siempre
  `FromCardFgoCompatibility` de FGOCore.
- Las sobrecargas de `CreatureCmd.Damage` con carta agregan `CardPlay?`. `CreatureCmd.LoseBlock`
  pasa de `(Creature, decimal)` a `(PlayerChoiceContext, Creature, decimal, Creature?)`.
  `CreatureCmdCompatibility` selecciona la firma disponible en runtime.
- **Bloqueo de cambio de turno (2026-07-22)**: la sobrecarga completa de `CreatureCmd.Damage`
  también pasa de 6 a 7 parámetros aunque `cardSource` sea `null`. Las llamadas directas de
  `CursePower` y `BlackGrailPower` lanzaban `MissingMethodException` en BETA al comenzar un turno;
  el turno enemigo quedaba detenido antes de ejecutar sus intenciones. El mismo riesgo existía en
  Morgan (`FaeBloodPactPower`), Okita (`Rafaga`) y Oberon (`DebtPower`/`VortigernPower`). Toda llamada
  completa debe pasar por `CreatureCmdCompatibility.Damage`; las sobrecargas estables de cinco
  parámetros con `dealer` explícito pueden seguir directas. Los hooks `AfterSideTurnStart` deben
  filtrar con `participants.Contains(Owner)`, como `PoisonPower` vanilla, para respetar turnos extra
  en multijugador.
- **Un build por rama no demuestra un DLL universal (2026-07-31)**: `PoisonedBanquet` de Shuten
  todavía llamaba directamente la sobrecarga MAIN completa de seis parámetros. MAIN y BETA
  compilaban por separado porque el compilador elegía una firma válida en cada referencia, pero el
  DLL MAIN conservaba el token eliminado y lanzaba `MissingMethodException` al ejecutar la carta en
  BETA. La sonda debe recorrer y resolver contra el host todas las referencias a `sts2` de FGOCore y
  de los doce personajes; cargar sólo FGOCore no alcanza porque los cuerpos de métodos se enlazan de
  forma diferida. `PoisonedBanquet` usa ahora `CreatureCmdCompatibility.Damage` preservando `dealer`,
  `cardSource` y `CardPlay` nulos, sin cambiar la atribución del daño.
- **Participantes de turno (2026-07-22)**: `CombatSide.Player` no implica que todos los jugadores
  participen. En cooperativo, los turnos extra omiten a los otros personajes de `participants`; un
  guard basado solo en `side` resetea sus contadores, consume poderes temporales o dispara efectos
  fuera de su turno. Los hooks propios deben comprobar `participants.Contains(Owner)` (o
  `Owner.Creature` para reliquias). Se conservaron los guards por lado cuando el efecto pertenece
  deliberadamente a la fase contraria, por ejemplo la cobertura de Lahmu al comenzar el turno
  enemigo y la expiración de Espinas/Espalda Expuesta al terminarlo.
- Referencias aisladas: `.compat/sts2-main-0.107.1` y `.compat/sts2-beta-0.110.1`; no apuntar la
  compilación de compatibilidad a la rama que esté montada en Steam.
- **`CardPlay` debe conservarse hasta el modificador concreto**: en BETA, preview entrega `null` y
  una resolución real entrega la jugada. Un adaptador que sólo invoque el override MAIN mantiene la
  compatibilidad binaria pero pierde esa señal y obliga a heurísticas de estado. `IFgoDamageHooks`
  es el contrato estable de seis argumentos; MAIN le pasa `null`, BETA nativa pasa el valor real y
  el artefacto universal MAIN lo recupera con un bridge Harmony por firma exacta.
- **Los helpers de recursos deben preservar `PlayerChoiceContext`**: manifestar una NP, aplicar su
  marker o generar NP/estrellas desde un hook forma parte de la misma resolución sincronizada. Los
  overloads viejos se conservan para consumidores binarios, mientras el código del repositorio usa
  las variantes con contexto. Los eventos de medidor iteran y esperan cada suscriptor; invocar un
  multicast async directamente sólo espera la última `Task`.
- **La matriz no modifica el paquete distribuible**: MAIN y BETA se escriben en
  `.compat/build-main` y `.compat/build-beta`. `dist` conserva el último build/publish normal. El
  artefacto que se distribuye sigue compilándose contra MAIN, cuyo bridge se verifica cargando sobre
  el runtime BETA. Procedimiento y contrato completo en `docs/COMPATIBILITY-0.111.md`.

## v0.107.1 — cambios de API (verificados con ilspycmd sobre sts2.dll)
- Hooks de inicio de turno: `AfterSideTurnStart(CombatSide, IReadOnlyList<Creature> participants, ICombatState)`; `BeforeSideTurnStart` igual +participants.
- `AfterPowerAmountChanged` gana `PlayerChoiceContext choiceContext` **primero**.
- `AfterTurnEnd`/`BeforeTurnEnd` **eliminados** → `AfterSideTurnEnd`/`BeforeSideTurnEnd(PlayerChoiceContext, CombatSide, IEnumerable<Creature>)`.
- `PowerCmd.Apply<T>` / `ModifyAmount` toman `PlayerChoiceContext` primero.
- `CardPileCmd.AddGeneratedCardToCombat(card, PileType, Player? creator, pos)` (antes `addedByPlayer`; `CardModel.Owner` ES el Player).
- `AttackCommand.Results` → `IEnumerable<List<DamageResult>>`; `CombatState : ICombatState`.
- **Regla de contexto**: si el hook da `choiceContext`, pasalo; si no, `new BlockingPlayerChoiceContext()`; nullable → `choiceContext ?? new BlockingPlayerChoiceContext()`.

## Auditoría integral 2026-07-16 — reglas nuevas
- **No crear un contexto nuevo durante una resolución existente**: robos, daño, selección y
  manifestación disparados por un hook deben reutilizar su `PlayerChoiceContext`. Para helpers
  compartidos, conservar la firma pública y agregar un overload con contexto evita romper DLL
  dependientes. Los robos mid-play además deben limitarse al mazo actual: reshufflear puede recuperar
  la carta que todavía está resolviéndose y corromper su pertenencia a `CombatState`.
- **`ICommandTyped` es un contrato mecánico, no decorativo**: toda carta que llama
  `ConsumeAllForNpCard` debe declarar Buster/Arts/Quick, y las cartas básicas de comando también.
  Un personaje cuya reliquia inicial no hereda de `BondRelic` debe llamar
  `CommandBonusPower.EnsureInstalled`; de lo contrario las cartas tienen tipo pero nunca reciben el
  bonus compartido.
- **Toda reliquia `RelicRarity.Starter` debe aparecer en `Character.StartingRelics`**. Declarar la
  rareza no la vuelve alcanzable. Cada personaje también necesita exactamente un store inicial que
  implemente `INpLevelStore`, o el sistema de dupes y nivel NP queda desconectado.
- **SimpleLoc interpreta sintaxis dentro del texto**: `(...)` puede tratarse como pluralización y
  `+`/`-` como marcadores de upgrade. Los paréntesis explicativos y signos literales se escriben
  `/(`, `/+` y `/-`. `tools/audit_simpleloc.ps1` debe ejecutarse junto al parseo JSON y la paridad de
  claves eng/esp/zhs.
- **Subclases locales de modelos vanilla también necesitan `ICustomModel`**. Sin esa interfaz,
  BaseLib no prefija su ID y dos mods pueden registrar el mismo power temporal.
- **Glows y previews se evalúan fuera de combate**: cualquier helper consultado por
  `ShouldGlowGoldInternal` debe aceptar ausencia de `CombatState` y devolver un valor neutro.
  Los hooks de turno/cambio de forma deben validar además `PlayerCombatState`; `OnPlay`, en cambio,
  puede declarar con `!` la precondición de combate que garantiza el motor.
## Gotchas de build (Tiamat, v0.107.1)
- `PileType` válido: `None, Draw, Hand, Discard, Exhaust, Play, Deck` (NO existe `DrawPile`/`DiscardPile`).
- Los overloads internos de `Curses.MostCursed` que recorren enemigos toman `CombatState` concreto,
  pero existe un overload seguro por `Creature` para previews/glows; devuelve `null` fuera de combate.
  En hooks que requieren el estado concreto, usar pattern matching y salir si no está disponible.
- Cada `PowerModel` necesita loc `title/description/smartDescription` o el build tira `STS001`.

## Deploy / entorno (CRÍTICO)
- Install en uso: `C:\Program Files (x86)\Steam\steamapps\common\Slay the Spire 2` (BETA
  v0.110.1). Steam movió la instalación activa de G: nuevamente a C: el 2026-07-31; la carpeta G:
  conserva `mods/`, pero ya no contiene `data_sts2_windows_x86_64/sts2.dll`. Los
  `Directory.Build.props` locales y `tools/install-mod.ps1` apuntan a C:. Workshop está en
  `C:\Program Files (x86)\Steam\steamapps\workshop\content\2868840\`.
- El tool **Bash corre SANDBOXEADO** con overlay de FS → para tocar el FS real usar `dangerouslyDisableSandbox:true` (Bash) o la tool PowerShell.
- dotnet **10.0.301** (`/c/Program Files/dotnet/`); MegaDot 4.5.1 en el repo; `ilspycmd` en `/c/Users/YX14n/.dotnet/tools/`.
- **godot.log**: `C:\Users\YX14n\AppData\Roaming\SlayTheSpire2\logs\godot.log` — PRIMER lugar a diagnosticar un mod que no carga.

## VRAM / preload (base del mod de optimización)
- BaseLib carga assets vía `PreloadManager.Cache` (`GetTexture2D`/`GetScene`/`GetAsset`); los modelos declaran qué necesitan con **`GetAssetPaths(IRunState runState)`** (virtual del juego que BaseLib overridea).
- El parámetro `IRunState` ⇒ la carga está pensada para ser **por-run** → palanca para "cargar solo el personaje elegido" (la idea del mod de optimización). *(A confirmar: si hoy precarga TODOS en el menú (eager) o ya por-run.)*
- Síntoma medido: **~120 mods → VRAM 4.7GB en el menú, 320s de arranque**.
- **CONFIRMADO (2026-06-26, reportes de players + código)**: `FormVisuals.Apply` (FGOCore) llamaba `PreloadAll()` que cargaba en VRAM **TODAS las formas de TODOS los mods FGO instalados** (`Registered` es un flat-list de todos los `RegisterFrames` de cada char) a un `Cache` **estático nunca liberado** — aunque jugaras un solo char. Con N chars FGO instalados ⇒ N×(cientos de frames) pinneados. Síntomas de players: en GPU débil las texturas de cartas/intención/NP **no se alocan → "solo barras de vida"** (injugable); con 3 chars instalados → **crash** (掉帧→闪退); multi = "massive performance issues". El usuario (RTX 4080/16GB) NO lo reproduce. **Fix**: `FormVisuals` agrupa por-char (`RegisterFrames` = 1 grupo) y `Apply` solo precarga el grupo del char que pelea (`PreloadGroup`), no todos.
- **CARGA FINAL ACOTADA (2026-08-03, reporte + código)**: incluso un solo personaje podía tener cientos de frames alternativos; precargar el grupo completo en HD reservaba varios GiB al entrar al combate y el caché sobrevivía en las salas siguientes. `FormVisuals` ahora solicita sólo la forma visible en solo/co-op, carga cualquier transformación bajo demanda sin ocultar el sprite actual y libera sus referencias al salir de `NCombatRoom`. El reporte externo no incluyó un log reproducible, por lo que esto es hardening de una causa verificable de presión de memoria, no una atribución definitiva del crash.
- **Textura de frames**: `compress/mode=1` es *lossy de DISCO* pero **descomprime a RGBA8 en VRAM** (`"vram_texture": false`) → VRAM = nº_frames × (lado² × 4 × 1.33 mipmaps). A 1024 ≈ 5.6MB/frame; **Mash tenía `size_limit=0` (sin cap, ~1900px ≈ 19MB/frame ≈ 6GB solo Mash)**. **Fix**: capear los frames de los 4 animados a `process/size_limit=768` (~44% menos VRAM vs 1024; ~6× para Mash). Cambiar el `.import` re-importa solo (no hay que borrar `.godot/imported`); el `.pck` baja como verificación.
- **Cap global de personajes (2026-07-22)**: los 3.354 WebP de combate de los nueve personajes usan ahora `process/size_limit=768`. Los ocho que seguían en 1024 reducen aproximadamente 44% su peor caso de VRAM; Gilgamesh reduce ~22% porque su fuente máxima era 867 px. Las escalas de escena y de cada forma se compensaron con el factor real para que cabeza y pies no cambien de lugar.
- **NO usar `compress/mode=2` (VRAM Compressed)**: guarda BC7 en DISCO → infla el `.pck`/descarga de Workshop ~10×. `size_limit` baja VRAM **y** disco. (`mode=4` Basis = chico en ambos pero con pérdida; no probado.)
- ⚠️ Un **re-render** regenera los `.import` con el default (sin cap) → hay que **re-capear los frames a 768** (cf. Mash, que quedó sin cap).

## Multiplayer / determinismo (CRÍTICO — verificado vs decompiled, 2026-06-26)

- **Perfil local y arranque (2026-09-11, MAIN 0.107.1/BETA 0.111.0)**: `FinalizeStartingRelics`
  precede `Launch`, que asigna `LocalContext.NetId` y libera el buffer de mensajes. Aunque
  `PlayerChoiceSynchronizer` ya exista, esperar allí `PlayerChoiceMessage` (`ShouldBuffer=true`)
  bloquea el arranque. U-Olga sincroniza máscara/puntos en salas no combativas después de Launch;
  las opciones de eventos leen esa foto de run y sólo el dueño toca su perfil. Transmitir también
  fallos del callback local, o los demás peers quedan esperando.
- **Inicialización y replay (2026-09-11)**: la foto inicial se captura antes de `BeforeRoomEntered`
  al entrar a combate; el writer aún no registra elecciones, y el reproductor no las inyecta mientras
  el executor siga pausado en `BeforeCombatStartLate`. No usar esos hooks para una primera lectura
  de perfil sincronizada. Un save viejo sin datos espera la próxima sala no combativa; los replays
  sólo leen la foto guardada. Ver `OlgaAppendSync` y DESIGN-UOLGA §17. Verificado con contratos y
  transporte de prueba; pendiente una partida entre clientes reales.
El combate de StS2 es **lockstep determinista**: cada cliente simula a TODOS los players (`CombatState.IterateHookListeners` enumera powers de criaturas locales **y remotas**). Las recompensas/fuera-de-combate son **per-player, sincronizadas por RESULTADO** (`RewardSynchronizer`): solo el dueño ejecuta la lógica y manda el resultado.
- **RNG — regla**: `RunState.Rng.*` (incl. `CombatCardGeneration`) es un stream **COMPARTIDO a nivel-run**, consumido dentro del combate sincronizado; el host lo re-sincroniza antes de cada combate (`CombatStateSynchronizer`). **NUNCA consumirlo en un flujo local-only** (card-reward, dupe roll, eventos per-player) → desfasa su `Counter` solo en un cliente → **divergent states** (desync intermitente hasta el próximo combate). Para decisiones per-player usar **`player.PlayerRng.Rewards`** (semilla `seed ^ NetId`, no participa de la simulación). **CONFIRMADO**: `NpLevels.TryRollDupe`/`TryRollDupeWithConsolation` usaban `CombatCardGeneration` en el card-reward de los 8 relics-store → reportado como "multiplayer divergent states". Fix = `PlayerRng.Rewards`.
- Las pantallas de elección (`CardSelectCmd.FromChooseACardScreen`/`FromDeckForUpgrade`/`FromDeckForEnchantment`) **SÍ son MP-safe** (usan `PlayerChoiceSynchronizer`: reserva choiceId + `ShouldSelectLocalCard`/`WaitForRemoteChoice`, igual que relics vanilla). No eran el desync.
- Leer `player.PlayerCombatState.AllPiles...DrawPile.Cards.Count` **es determinista cross-client** (todos los `PlayerCombatState` se pueblan para locales Y remotos en `CombatManager.SetUpCombat`, barajados con el `RunState.Rng.Shuffle` sincronizado). El cap de robo en cambio de forma es seguro.
- `ShouldScaleInMultiplayer` solo afecta el escalado de powers cuyo target es un enemigo (`MultiplayerScalingModel`); para self-buffs (Fuerza/★/NP propio) `false` es correcto y nunca crashea.
- **Carga síncrona = desconexión en MP**: `ResourceLoader.Load<T>()` de un `.tres` pesado **congela el hilo de simulación** → rompe el heartbeat de red → timeout/desconexión (se reporta como "crash"). **CONFIRMADO**: `FormVisuals.GetFrames` tenía un `Load()` síncrono de fallback → la **forma Ortinax de Mash crasheaba en multi** (Ortinax es la forma que se entra MID-combat materializando otro `.tres`; Shielder no, porque entra al inicio con los frames ya cargados). Fix = `GetFrames` nunca bloquea (solo devuelve si `LoadThreadedGetStatus==Loaded`, si no `null`); `Apply` aplica el sprite diferido vía el signal `process_frame` cuando el background-load termina. Sólo la forma visible se solicita al inicio; un cambio conserva el sprite anterior mientras carga el nuevo recurso.

## Hooks de daño / preview (CRÍTICO — verificado, 2026-06-27)
- **`ModifyDamageAdditive`/`ModifyDamage*` NO deben MUTAR estado.** El hook corre TAMBIÉN en modo PREVIEW (cálculo del número que se muestra), y el hook por-power **NO recibe el `previewMode`**: `Hook.ModifyDamage(...)` sí tiene un param `CardPreviewMode previewMode` (`decompiled/.../Hook.cs:1486`) pero al iterar los listeners llama `item.ModifyDamageAdditive(target, num, props, dealer, cardSource)` **sin** reenviarlo (`Hook.cs:2519`). ⇒ un power no puede distinguir preview de real dentro de ese hook. Si mutás ahí (p.ej. `_pending = 0` para "una vez por golpe"), una preview que ocurra **después** de cachear el bono se lo come y la pegada real recibe 0. **Patrón vanilla correcto = PURO**: `PhantomBladesPower.ModifyDamageAdditive` decide leyendo el historial (`CombatManager.Instance.History.CardPlaysFinished`), nunca muta.
- **Para "bono una vez por carta/golpe"**: cachear en `BeforeCardPlayed` (real, las previews no lo
  invocan), devolver el bono PURO en `ModifyDamageAdditive`, y **limpiar el caché en
  `AfterDamageGiven`** tras la primera pegada real. Ese hook no corre en preview y, a diferencia de
  `AfterDamageReceived`, también corre si el objetivo muere. **CONFIRMADO**: la *Sentencia* de Morgan
  (`FairyQueen`/`WinterQueenFormPower`) y el *Bunker Bolt* de Mash (`MashFormPower`) mutaban en el
  hook de cálculo; luego, al mover la limpieza sólo a `AfterDamageReceived`, los golpes letales aún
  dejaban el bono vivo para el siguiente impacto. Fix: 3 powers con lectura pura y limpieza en
  `AfterDamageGiven`.

## BaseLib 3.4.x: UI útil y hotfix necesario para formas (verificado, 2026-08-01)

- NuGet termina en 3.4.0, mientras la release oficial y el Workshop ya avanzaron a 3.4.1. Los dos
  assemblies mantienen la misma superficie pública; compilar contra 3.4.0 y exigir 3.4.1 en runtime
  evita introducir una referencia local no reproducible.
- 3.4.0 agrega placas de tipo extensibles, múltiples reliquias iniciales en selección y personajes
  custom en estadísticas. `ICommandTyped` aprovecha `ICustomTypeTextCard` para envolver el tipo
  vanilla con Buster/Arts/Quick usando localización propia en los cinco idiomas.
- El diff binario 3.4.0→3.4.1 sólo agrega `OptionalFormNodePatch`, `%FormVfx` a los nodos requeridos de
  `NCreatureVisualsFactory` y la versión de assembly. Es relevante para todos nuestros personajes:
  sus `CreateCustomVisuals()` pasan por esa factory y las escenas no declaran un holder manual.
- El Workshop avanzó después a 3.4.3 con un binario compilado contra BETA. Su postfix de Embark
  referencia `StartRunLobby.get_LocalPlayer()` con retorno `StartRunLobbyPlayer`; MAIN 0.107.1 sólo
  expone la misma propiedad con retorno `LobbyPlayer`. Como el retorno forma parte de la firma CLR,
  el resultado es `MissingMethodException`. FGOCore la filtra únicamente cuando el método objetivo
  y el stack pertenecen a `CharacterSelectStartingRelicsPatch.OnEmbarkPressedPostfix`. La sonda
  cargó la DLL real 3.4.3 contra MAIN, provocó la excepción antes de entrar al cuerpo y comprobó el
  filtro; una `MissingMethodException` ajena no se suprime.

## RitsuLib: integración transversal y recursos FGO (verificado, 2026-08-04)

- RitsuLib 0.5.10 coexiste con BaseLib y mantiene paquetes compatibles por rama: MAIN usa
  `STS2.RitsuLib.Compat.0.107.1`; BETA usa `STS2.RitsuLib`. El id runtime es siempre
  `STS2-RitsuLib`, por lo que los manifiestos son universales.
- La superficie más útil para el ecosistema FGO es `ModCardTagRegistry` + capacidades de modelo:
  FGOCore registra `FGO_CORE_CARDTAG_COMMAND_BUSTER`, `..._ARTS` y `..._QUICK`, y una capacidad sin
  estado los aporta automáticamente a cualquier `CardModel` que implemente `ICommandTyped`.
  RitsuLib conserva esa capacidad en clones y transformaciones, sin duplicar lógica en las cartas.
- Hallazgo de carga: `NormalizePublicStem("FGOCore")` produce `FGO_CORE`, no `FGOCORE`. El probe
  anterior sólo comparaba constantes hardcodeadas consigo mismas y por eso daba verde mientras el
  inicializador rechazaba el ID real. Ahora invoca `GetQualifiedCardTagId` y
  `GetQualifiedModelCapabilityId`/`GetResourceId` de la versión cargada y exige además los seis
  valores estables.
- Los 12 personajes tienen referencia directa a RitsuLib, crean su logger mediante el framework y
  se registran en `FgoRitsuIntegration`. Al completarse `ModelDb`, el audit exige exactamente un tag
  correcto por carta de comando y deja en log los módulos activos.
- FGOCore registra `FGO_CORE_SECONDARY_RESOURCE_NP_CHARGE` y
  `FGO_CORE_SECONDARY_RESOURCE_CRIT_STARS`. RitsuLib aporta UI, hooks y API interoperable; los powers
  publicados conservan sus IDs como respaldo de saves y se sincronizan en ambos sentidos, incluso
  al reanudar un combate. Desde el 2026-09-25 los powers son la presentación visible bajo la Vida;
  los dos recursos quedan excluidos de la UI compartida de RitsuLib para evitar duplicados.
- Los doce inicializadores registran en RitsuLib sus pares de Touch of Orobas y Archaic Tooth. Se
  conserva un adaptador pequeño para reparar saves que ya habían guardado Circlet y otro para copiar
  `NpLevel`/`DupePity`; los fallbacks Sea Glass, historial SFX y BaseLib 3.4.3 siguen siendo necesarios.
- `FGOTelemetry` fue descartado: no se compila, instala ni publica. La integración no solicita
  consentimiento, no captura historial y no escribe lotes JSON.
- El riesgo de versiones sigue siendo real (el caso Archetto 0.4.x de abajo); por eso las versiones
  están fijadas en `Sts2Compatibility.props`, los 13 manifiestos exigen `>=0.5.10` y la matriz obliga
  a que cada DLL enlace la variante correcta de RitsuLib en MAIN, MAIN→BETA y BETA.

## Energía: paths opcionales no garantizan un prefijo válido (corregido, 2026-10-08)

- `CustomCardPoolModel`, `CustomRelicPoolModel` y `CustomPotionPoolModel` devuelven `null` por defecto
  en `BigEnergyIconPath`/`TextEnergyIconPath`; `CustomEnergyIconPatches` deja entonces que el juego
  resuelva el icono por `EnergyColorName`. La conclusión anterior de que esto bastaba para usar
  energía vanilla era incorrecta: BaseLib conserva un prefijo sintético `CARD_POOL∴…`, sin texturas
  asociadas. El log de Shuten confirmó dos cargas fallidas y un aviso de atlas.
- Los tres pools de Shuten fijan `EnergyColorName => "ironclad"` y reutilizan las texturas vanilla.
  Pruebas MAIN/BETA contra los helpers nativos y el índice del PCK instalado verifican los seis
  paths. No cambia el ID del pool. Astolfo/Kagetora no se modifican ni se certifican con esta prueba.
- Kagetora anulaba los seis valores hacia `charui/big_energy.png` y `charui/text_energy.png`, pero
  ninguno existía en fuentes ni PCK. La carga fallaba al construir hover tips de Neow. Se eliminaron
  los overrides y el auditor de assets ahora resuelve cualquier literal `"...".ImagePath()` usado
  por esas propiedades, para que un path explícito ausente corte la validación antes del publish.
  Ese auditor estático no detecta por sí solo el prefijo sintético del caso Shuten.
- En BETA 0.113.1, `PreloadManager.GetRunAssetPaths` incluye el icono de cada pool de cartas.
  Si fallan la carga en segundo plano y su reintento síncrono, `AssetLoadingSession` marca la ruta.
  Neow construye las ayudas de todas las ofertas antes del sorteo. La de `BoomingConch` pide el
  icono del jugador local y `AssetCache` lanza `AssetLoadException` si la ruta está marcada.
  Astolfo y Kagetora 0.1.18 resuelven el icono grande y el de texto de cartas, reliquias y
  pociones con las texturas de Ironclad. Sus prefijos siguen identificando al personaje en
  las opciones de Filósofos de Colores.

## Mods de OTROS autores rotos (desuscribir) — 2026-06-25
- **Crash al iniciar run**: NRE en `HsrSimulatedUniverseCurios` (`CarnivalsTailPatch.OnRelicObtained`) disparado por `ReAstralPartyMod` (reliquia inicial). Workshop `3747553484` / `3747579249`.
- **Downfall/Automaton** (`3747508091`): `HarmonyException` al cargar — no puede patchear `OnPlay` en v0.107.1.
- **LittleWizard** (`3747560296`): arte de carta roto (`element_burst.png`).
- **Crash al arrancar, Archetto + RitsuLib** (`3747563715` + `3747602295`, verificado
  2026-07-16): `MissingMethodException` al construir `Archetto.Cards.Uncommon.CoPerformance`.
  Archetto público fue compilado contra `ModCardTemplate(..., bool, bool)` / RitsuLib 0.4.31,
  mientras MAIN carga RitsuLib 0.4.57. Steam confirma que el manifest público de Archetto sigue en
  la build antigua; la build nueva está asociada a otra rama. Fix seguro: desactivar Archetto en
  MAIN hasta que el autor republique una build pública compatible. No bajar RitsuLib: muchos otros
  mods dependen de la versión actual. `YukiMod` también registra `res://MainFile.cs` dos veces, pero
  su excepción queda atrapada y no es la que aborta `NGame.GameStartup`.
- **Pantalla negra al continuar una run, `AncientWaifus_Beta` 0.2.5** (Workshop `3759748828`,
  verificado por log 2026-07-23): el propio mod registra que adjunta `LayoutEnforcer` y, desde el
  fotograma siguiente, `LayoutEnforcer._Process` intenta convertir su padre `Godot.SubViewport` a
  `Godot.Control`. El `InvalidCastException` se repite cada fotograma y además rompe el logger de
  Godot. En el caso observado, Mordred completa la precarga de sus 111 assets antes de entrar a una
  sala de Evento; no aparece ninguna excepción de Mordred/FGOCore. Mitigación: actualizar o
  desactivar `AncientWaifus_Beta`; cambiar entre Vulkan/OpenGL no corrige un cast de tipos de C#.

## Conflicto node-factory / visuals de BaseLib (CRÍTICO — verificado vs decompiled, 2026-06-27)
- **Síntoma (reporte de player, combo pesado de mods: figure_Saya + Kafka + chars FGO)**: al continuar/entrar a combate con un char FGO → `InvalidCastException: 'Godot.Control' → 'NCreatureVisuals'` en `CharacterModel.CreateVisuals` (stack: `NCombatRoom.CreateAllyNodes`). Se reporta como "crash al arrancar" pero **el juego llega al menú**; revienta al crear la sala de combate.
- **Causa**: `CharacterModel.CreateVisuals()` (juego, `decompiled/.../CharacterModel.cs:210`) hace `GetScene(VisualsPath).Instantiate<NCreatureVisuals>()` — **asume** que el patch global de BaseLib (`SceneConversionPatch`→`NodeFactory.TryAutoConvert`, registro estático `_registeredScenes`/`_factories`) ya convirtió la raíz de la escena-mod a `NCreatureVisuals`. Cuando OTRO mod **empaqueta su propia BaseLib forkeada** (p. ej. `figure_Saya.ModSupport`: loguea "Created node factory for NCreatureVisuals", carga DESPUÉS) compite por ese patch → la conversión no corre para nuestra escena → raíz `Control` → cast revienta. **NO es nuestro bug ni lo causó un update** (es el combo del player).
- **Fix (nuestro, robusto — 2026-06-27, los 9 chars)**: override `CreateCustomVisuals()` → `NodeFactory<NCreatureVisuals>.CreateFromScene(CustomVisualPath)`. El prefix `UseCustomVisuals` (BaseLib) setea `__result` y **saltea el `CreateVisuals` original frágil**. `CreateFromScene` usa el `_instance` estático de NUESTRA `NCreatureVisualsFactory` (la BaseLib real contra la que compilamos) → inmune al clobber del fork. Resultado idéntico en setups normales (mismo `CreateFromNode`). Defensivo: `string.IsNullOrEmpty(CustomVisualPath) ? null` → comportamiento original.
- **Rest-site / merchant (2026-06-27, reporte player "进商店黑屏"):** el MISMO mecanismo frágil lo usan `NRestSiteCharacter`/`NMerchantCharacter`, pero **no hay hook** `CreateCustom*` para ellos. Síntoma: **pantalla negra al entrar a la hoguera/tienda** con personajes de escena propia (Mash/Morgan/Artoria; Tiamat usa placeholder ironclad vanilla → no debería). **Fix shipped** (`FGOCore/FGOCoreCode/SceneFactoryHardening.cs`): transpilers de Harmony sobre `NRestSiteCharacter.Create` y `NMerchantRoom.AfterRoomIsLoaded` que cambian SOLO la llamada `GetScene(path).Instantiate<T>()` por `NodeFactory<T>.CreateFromScene` (factory de NUESTRA BaseLib, inmune al clobber). Guarda: no-op si no matchea el patrón IL; idéntico en setups sin conflicto; API pública de FGOCore intacta (no requiere rebuild de personajes). **Sin test runtime** (no se pudo reproducir local sin figure_Saya). **Energy-counter** sigue sin cubrir (menor).

## Pipeline de arte CE
- `.claude/workflows/match-ce-art.js`: batches `[file, themeEn]` → CE `collectionNo` (catálogo `assets/reference/ce/ce_names.tsv`, 2611 CEs, formato `collectionNo<TAB>assetId<TAB>name`).
- Aplicar: mapear `collectionNo`→`assetId` (col 2) → `tools/make_card_art.ps1 -MappingCsv <csv> -OutDir <mod>/images/card_portraits` baja de Atlas Academy y recorta a 500×380 + `big/` 1000×760.

## Contenido vanilla que ASUME propiedades del card-pool del personaje (CRÍTICO — verificado, 2026-06-30)
Clase de crash cross-character: reliquias/eventos del juego base filtran `character.CardPool` por **tag** o **rareza** y hacen un sink que **tira en vacío** (`.First(pred)` → InvalidOperationException; `Rng.NextItem(empty)` → devuelve `default`/null y el `.Id`/`.X` posterior → NullReferenceException). Nuestros Servants FGO no cumplen ciertas asunciones que tienen los 5 personajes vanilla → softlock/crash. **Regla**: todo personaje debe tener un Basic con tag `Strike`, un Basic con tag `Defend`, y al menos una carta por rareza estándar (Common/Uncommon/Rare). Las cartas de rareza `Ancient` NO las tenemos (salvo Siegfried) y NO es viable agregarlas → se blinda el consumidor.
- **`LargeCapsule` (巨大扭蛋, Ancient)** `AfterObtained`: `CardPool.AllCards.First(Basic && Tags.Contains(Strike))` y `.First(... Defend)` → crash al obtenerla si falta el tag. Afectaba 9/10 (solo Mash tenía ambos). **Fix**: taggear el Basic Strike/Defend de cada personaje (`CanonicalTags => { CardTag.Strike }` / `{ CardTag.Defend }`). Cubre además **toda** la familia Strike/Defend: `Fasten`, `GhostSeed` (幽灵种子 — antes no-opeaba sin tag, reportado en Artoria como "no da 虚无"), `SoldiersStew`, `NutritiousSoup`, `NeowsTalisman`, `LeafyPoultice`, `Amalgamator`, `Tezcatara`.
- **`DustyTome` (la ofrece el Ancient `Darv`/达弗, Acto 2)** `SetupForPlayer`: `player.PlayerRng.Rewards.NextItem(pool.Where(Rarity==Ancient)).Id` → NRE para todo char sin cartas Ancient (9/10). Darv lo ofrece ~50% (`Rng.NextBool()`) y llama `SetupForPlayer` AL GENERAR LAS OPCIONES → el evento se cuelga antes de mostrar reliquias ("solo diálogo, no sale reliquia, no avanza"). **Fix**: Harmony prefix en `DustyTome.SetupForPlayer` (`FGOCore/FGOCoreCode/DustyTomeHardening.cs`) → si no hay cartas Ancient, cae a Raras (luego cualquiera) del propio pool. **Compatibilidad confirmada 2026-07-22**: Acheron (`DustyTomeExcludeFinalStrikePatch`) instala otro prefix que repite `NextItem(empty)` y podía ejecutarse antes del hardening, reabriendo el bloqueo reportado con Tiamat + AncientAffection + AncientWaifus. El hardening ahora usa `Priority.First` + `HarmonyBefore("Acheron")`; cuando aplica devuelve `false`, por lo que Harmony omite el prefix inseguro posterior. API pública de FGOCore intacta (ship solo FGOCore).
- **`CardFactory.CreateForReward` (TODA recompensa de cartas — verificado 2026-07-06)**: elige las N opciones (típico 3) UNA por una con `GetPossibleCards(player).Except(blacklist)` (las ya elegidas van a la blacklist → opciones DISTINTAS); si el pool filtrado menos la blacklist queda vacío, `Rng.NextItem` → null → `InvalidOperationException("couldn't generate a valid card")` (`CardFactory.cs:239`). Lo pisa cualquier filtro rareza×tipo sobre un pool chico: el evento **`TheFutureOfPotions` (药水的未来) pide 3 DISTINTAS de (rareza de la poción × tipo rolleado)** y Tiamat tenía combos con 1-2 cartas (U/Poder=1; R/Ataque=R/Habilidad=R/Poder=2; C/Ataque=2) → "无法选牌" (reportado 2×; ídem el evento 天命芝士 de OTRO mod — mismo sistema). **Fix doble**: (a) `FGOCore/FGOCoreCode/CardRewardHardening.cs` — Harmony **finalizer** que ante esa excepción reintenta el MISMO método con blacklist vacía (permite duplicados en vez de reventar; guard `_retrying` contra la recursión del detour; si el reintento también falla, propaga como vanilla; MP-determinista: consume el mismo stream de RNG en todos los clientes); (b) pool de Tiamat +6 cartas para que todo combo alcanzable por el evento tenga ≥3. **Regla ampliada**: todo personaje quiere **≥3 cartas por (rareza estándar × tipo)**; la única excepción tolerable es Común/Poder (el evento excluye Poder para pociones Common/Token, y el hardening cubre el resto de consumidores).
- **Audit (2026-06-30)**: el resto de picks del pool quedó **safe** — `ScrollBoxes` (Common×2 + Uncommon×1; todos los chars tienen ≥2 Common y ≥1 Uncommon, mínimo Tiamat 6/16), `VexingPuzzlebox` (pool completo, no vacío), `FishingRod` (null-checked), `Bookmark` (`?.`). Las asunciones de OTROS tags (`Shiv`/`Minion`) son chequeos condicionales (`if (!Tags.Contains(...))`) → no-op, no crashean. **No quedaron crashes de esta clase sin cerrar.**

## Daño en hooks de turno DEBE usar el choiceContext del hook, no uno nuevo (CRÍTICO — verificado, 2026-06-30)
Reporte de player (entorno multi-mod): "termino el turno pero no se resuelve (无法结算)" — el turno se CUELGA cuando un efecto hace **daño de borde-de-turno que MATA a un enemigo**. Reproductor claro: el **enjambre de Tiamat** matando a un bicho. Le pasa con varios personajes (patrón general de mods, no solo el nuestro).
- **Causa**: los hooks de fin/inicio de turno reciben un `PlayerChoiceContext choiceContext` que es el contexto **sincronizado del flujo de resolución del turno**. Si un efecto de daño usa `new ThrowingPlayerChoiceContext()` (u otro contexto FRESCO) en vez del pasado, y ese daño MATA, la muerte queda FUERA del flujo → el turno no puede resolverse (cuelga, sobre todo en MP donde el settle requiere sincronización). Los powers vanilla de fin-de-turno (`MagicBombPower`/`HailstormPower`/`TheBombPower`) SIEMPRE dañan con el `choiceContext` del hook.
- **Hooks y contexto**: `BeforeSideTurnEnd`/`AfterSideTurnEnd`/`BeforeSideTurnStart` traen `choiceContext` (usarlo). `AfterSideTurnStart(CombatSide, IReadOnlyList, ICombatState)` NO trae → para dañar enemigos al inicio del turno mover el hook a `BeforeSideTurnStart(choiceContext, ...)`.
- **CONFIRMADO/fix (2026-06-30)**: `TidalSwarmPower.AfterSideTurnEnd` (Tiamat) y `LahmuSwarmPower` (FGOCore; movido de `AfterSideTurnStart`→`BeforeSideTurnStart`) dañaban con `new ThrowingPlayerChoiceContext()` → cuelgue al matar. Fix = usar el `choiceContext` del hook. Audit del resto: `DebtPower`/`VortigernPower` (Oberon), `AbsoluteWallPower`/`CoverPower` (Mash) YA usaban el pasado (OK). `CursePower` self-daña al enemigo en su propio turno (espejo de PoisonPower vanilla, que funciona) → se deja.

## `AttackCommand.FromCard` cambió también en BETA 0.108.0 (CRÍTICO — verificado por log, 2026-07-22)
- **Síntoma**: una carta de ataque queda ampliada en pantalla y no se resuelve. El log registra
  `PlayCardAction ... completed with exception`.
- **Causa confirmada**: un DLL compilado contra MAIN invoca directamente
  `AttackCommand.FromCard(CardModel)`, pero el host 0.108.0 sólo expone la variante que recibe
  también `CardPlay`. El caso observado fue `MASHSHIELDER-ARTS_MASH`.
- **Regla**: ninguna carta FGO debe invocar `FromCard` directamente ni depender del helper de una
  revisión concreta de BaseLib. Usar `FromCardFgoCompatibility`, cuyo delegado se resuelve una vez
  en FGOCore y cubre las firmas `(CardModel)` y `(CardModel, CardPlay)`.
- **Audit**: 223 sitios migrados en FGOCore y los nueve personajes; los artefactos MAIN/BETA no
  contienen referencia binaria a `BaseLib.Utils.BetaMainCompatibility.FromCardCompatibility`.

## La barra de vida vive en y=0 del nodo del creature — los PIES del sprite deben pisar y=0 (verificado, 2026-07-06)
Reporte post-normalización de escala ("人物下降到血条在胯部" — el personaje se hunde y la barra queda a la altura de la entrepierna). **Cómo posiciona el juego la barra**: `NCreatureStateDisplay.SetCreatureBounds` → `NHealthBar.UpdateLayoutForCreatureBounds(bounds)` usa los Bounds SOLO para **X y ancho** (`HpBarContainer.GlobalPosition.X` / `Size.X`); la **Y es fija** respecto al origen del nodo del creature (la línea de piso, y=0). Conclusión: si el sprite queda con los pies POR DEBAJO de y=0, la barra "sube" visualmente por el cuerpo. La normalización a 700px (2026-07-04) corrigió `scale` pero dejó `position.y` con los pies hundidos en TODOS los personajes (medido con el bbox alfa del frame idle: Okita +608px, Siegfried +595, Oberon +426, Mash +330, Mordred +312, Artoria +266, Morgan +219, Tiamat +131; solo Gilgamesh casi bien +19). **Fix** (`scratchpad/fix_feet.py`, 2026-07-06): `position.y = (H/2 − bbox.bottom) × scale` (sprite centrado → pies en y=0) en los 9 `*_visuals.tscn`, + `Bounds.offset_top = −(altoFigura+10)`, `IntentPosition.y = −(altoFigura+40)`, `CenterPos.y = −altoFigura/2`. **Regla**: al escalar/mover un sprite de combate, verificar SIEMPRE pies→y=0 con el bbox alfa; los Bounds NO mueven la barra en Y (solo ancho/X, targeting y layout de powers/intents).

### Corrección global: 700 px coloca modelos y burbujas de diálogo en el techo (2026-07-16)
El ajuste global posterior dejó ocho personajes entre ~687 y ~795 px; solo Mash se había reducido a
~484 px. Aunque los pies quedaran cerca de `y=0`, la figura alcanzaba el borde superior del combate.
Además, `NSpeechBubbleVfx.GetCreatureSpeechPosition` deriva la burbuja desde `CenterPos` y el alto de
`Bounds`; valores extremos como Siegfried (`Bounds=-992`, `CenterPos=-491`) colocaban el diálogo en
`y≈-863` relativo al suelo, fuera de pantalla. Fix: normalizar la forma inicial de los nueve a ~484 px
(Tiamat Bestia conserva ~558 px), mantener pies→`y=0` y recalibrar Bounds/Intent/Center; las burbujas
quedan en `y≈-438…-473`. No tomar el bbox alfa bruto: algunos renders contienen píxeles aislados que
falsifican los bordes; ignorar filas/columnas con menos de una masa mínima de píxeles.

### Black Grail con Replay y waiver de Pioneer (verificado, 2026-07-16)
El reporte del 2026-07-04 ya estaba cubierto por `72233028`. Replay ejecuta `CardModel.OnPlay` por cada
repetición (`CardModel.Play`, bucle `i < playCount`) y Black Grail ahora es `PowerStackType.Counter`, por
lo que la segunda aplicación suma Amount mediante `PowerCmd.ModifyAmount`; daño y pérdida de HP escalan
por acumulación. Pioneer tampoco gasta Carga para la primera NP manual del mazo: `ConsumeAllForNpCard`
marca el waiver usado y omite `Spend`. Las ults auto-manifestadas son `CardRarity.Event` y se excluyen
deliberadamente en `GetWaiver`; la localización eng/esp/zhs ya lo declara.

## Workshop: "Limit exceeded" = previewfile > 1MB, NO es rate-limit (verificado, 2026-07-05)
SteamCMD `workshop_build_item` falla con `ERROR! Failed to update workshop item (Limit exceeded).` cuando el `previewfile` supera ~1MB — el mensaje despista a rate-limit (perdimos ~2 días reintentando "cuando resetee el cap"). Diagnóstico que lo delató: los mismos 3 ítems fallaban SIEMPRE mientras otros 7 subían bien en la misma sesión; los 3 eran exactamente los de preview >1MB (2.9/2.8/1.4MB) y los que subían pesaban <600KB. Fix: preview a JPG ≤1024px q88 (~200KB). Regla para `tools/`: todo previewfile se genera ≤1MB.
