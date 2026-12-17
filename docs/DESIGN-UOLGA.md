# DESIGN-UOLGA — U-Olga Marie (UnBeast, FGO) para StS2

**Arte vigente desde v0.1.16** · Las 82 ilustraciones aprobadas y las tres básicas originales de
FGO están en el [inventario de arte](ART-AUDIT.md#u-olga-marie-v0116--16-de-diciembre-de-2026).
Las referencias artísticas de los lotes de diseño anteriores documentan su evolución.

**Estado: acta de identidad CERRADA (§0-§8), pool DEFINITIVO (§9-§21), implementación EN CURSO por lotes (§9, §20.1).**
Las decisiones de §1-§8 salieron de un interrogatorio de diseño con Fable 5 (2026-08-23, 22
preguntas de frontera; el usuario contestó todas) y son ley. El pool, las reliquias, el mazo inicial
y los números salieron del panel §4.6.7 de [`WORKFLOW-FGO.md`](WORKFLOW-FGO.md) (propuestas
[A](PANEL-UOLGA-A-RAFAGA.md) · [B](PANEL-UOLGA-B-CAZA.md) · [C](PANEL-UOLGA-C-PRESUPUESTO.md) +
tres jueces adversariales, **los parches del juez mandan**) y están sintetizados en §9-§21 con los
47 parches y el arbitraje del usuario aplicados. La implementación arrancó el 2026-09-04 (§9): el
código del árbol se realinea a este documento, no al revés.

Mod: `UOlgaMarieBeast` · `res://UOlgaMarieBeast/` · depende de BaseLib, RitsuLib y FGOCore.

## 0. Canon verificado (Atlas Academy `4000100` / collectionNo 444 + fgo.wiki)

| | JP | EN | 简体中文 |
|---|---|---|---|
| Personaje | Ｕ－オルガマリー | U-Olga Marie | U－奥尔加玛丽 |
| Clase | ビースト（unBeastOlgaMarie） | UnBeast | 兽 |
| NP | すでに過ぎし人理の終／プラネット・オルガマリー | Planet Olga Marie | 既已过去的人理之终 |
| H1 (F1-2) | 空前絶後 EX | Unparalleled EX | 空前绝后 EX |
| H2 (F1-2) | 驚天動地 B | Earth-Shattering B | 惊天动地 B |
| H3 (F1-2) | 天衣無縫 EX | Flawlessness EX | 天衣无缝 EX |
| H1 (F3) | ウルトラマニフェスト EX | Ultra Manifest EX | 究极宣言 EX |
| H2 (F3) | アトミックプラント B | Atomic Plant B | 核能设施 B |
| H3 (F3) | アルテミット・Ｕ EX | Ultimate U EX | 终极U EX |

- **Mazo canónico: QAABB** (`cards: [Quick, Arts, Arts, Buster, Buster]`) — coincide exacto con el
  estándar §4.6.1 del proyecto. NP = **Buster**, 5 hits, 対界宝具 (anti-World), AoE.
- `starGen 98`, peso de crítico 99, resistencia a muerte instantánea 18,3%; recibir daño → 3% NP.
- Pasivas: 陣地作成 A · 道具作成 B · 神性 EX · **単独顕現 −** (declarada PERDIDA en el accidente de
  invocación) · **人理の防人 EX** · **逆光 EX**.
- ⚠️ **Corrección de canon sobre el resumen del wiki chino**: el Guts de 人理の防人 se dispara
  «〔人類の脅威〕特性の敵に**やられた時**» — cuando una Amenaza te MATA, no cuando vos la matás.
  Además su Extra Attack pasa a AoE **con el daño por objetivo a la mitad** (salvo enemigo único).
- Assets oficiales: 4 charaGraph de ascensión + 1 costume, 5 spriteModels, command cards
  `card_servant_1/2/3.png` (una por ascensión). Producción viable para las tres formas.

## 1. Identidad en una frase

**La Directora que decreta.** Su medidor NP no es un botón de daño: es **presupuesto**. Cada vez que
llega a 100 elige entre **gastarlo** (Planet Olga Marie, el AoE) o **convertirlo en Autoridad** —
una ráfaga de ataques extra que ejecuta ella misma en los turnos siguientes. Y como la Bestia que
desprecia a la humanidad pero muere por defenderla, su única transformación no se compra: llega
cuando una Amenaza la mata y ella se levanta como 人理の防人.

**Eje propio (distinción del roster):** ÚNICO personaje cuyo medidor NP compite consigo mismo.
Mash=muralla, Morgan=Buster/maldición, Artoria=soporte crit, Tiamat=enjambre, Oberon=deuda,
Gilgamesh=arsenal comprado con Oro, Kagetora=ascensión perseguida. U-Olga = **presupuesto y decreto**.

## 2. Motor central — Autoridad (mecánica grande 1)

Fusiona dos piezas canónicas que en FGO ya son la misma (H3 consume el NP entero y entre lo que
otorga está Extra Attack +50-100%).

- **Conversión**: carta `CardRarity.Event` que pasa por `ConsumeAllForNpCard` (el único embudo de
  todas las cartas-NP) y **no hace daño**. Consume el medidor entero.
- **Tasa**: **1 carga de Autoridad por cada 50 de tier consumido** (a 100 = 2, a 300 = 6), **cap 5**.
- **Entrega**: los tokens llegan YA a la mano; **máximo 1 token por turno**; reloj de **5 turnos**,
  después se agotan solos. Pico total auditable por construcción: 5 extras en 5 turnos.
- **Token único** (el decreto), no drafteable, 0⚡, **escala con el tier consumido**, arte oficial de
  command card por ascensión. **En Forma 3 es AoE** (canon; con el daño por objetivo reducido).
- **Candados anti-loop, no negociables**: el token **no genera NP**, **no dispara riders de "jugaste
  un Ataque"** (`IsFirstInSeries`, patrón EchoForm) y no re-dispara `CommandBonusPower`.
- **Diferenciación de Gilgamesh** (verificada contra su implementación): Gil manifiesta **8 armas
  distintas al azar** desde cartas generadoras pagas, con riders de tribu por conteo. U-Olga tiene
  **UN token que sólo nace de convertir el medidor** y cuya única variable es la **magnitud** del
  tier pagado. Arsenal coleccionado vs decreto repetido.

## 3. Guts y Forma 3 (mecánica grande 2)

- **F1-F2 = ascensiones cosméticas** (`FormVisuals` sin `FormPower`, precedente Gilgamesh §3.5).
  **Una sola transformación mecánica**: la Forma 3.
- **Puerta única: el Guts de 人理の防人.** En los combates con **Amenaza para la Humanidad** el Guts
  está armado; si una Amenaza la mata, se levanta como Protectora → **Forma 3, irreversible**.
- **逆光 al levantarse**: Buster arriba, invulnerabilidad 1 vez (power **Invencible (FGOCore,
  nuevo)** [corregido en la síntesis: el acta decía «reutilizar el Anti-Purga registrado de Artoria»;
  el Anti-Purga es 対粛正防御, otro buff, vive local en ArtoriaCaster y no se reutiliza — ver §15 y
  §20]), algo de NP.
- **Precio de la transformación**: **−MaxHP permanente (~10)** + **pierde los buffs de Mal
  acumulados**. ⚠️ El motor NO tiene pérdida de MaxHP temporal (`LoseMaxHp` es permanente,
  precedente `PaperCutsPower`); emular la expiración tiene bordes filosos y se descartó.
- La decisión del jugador es **si se expone** para armar el Guts o si juega seguro en el kit
  egoísta de Mal, que debe seguir siendo competitivo.

## 4. Amenaza para la Humanidad (mecánica chica) — un concepto, tres consumidores

Marcador **visible** (power con icono y tooltip) aplicado a los enemigos que califican en
`BeforeCombatStartLate`. Alimenta el Guts (§3), el special del NP (§5) y la lectura en pantalla.

- **Jefes: siempre.** **Estrella** (ver abajo): siempre. **Élites: sólo fallback** cuando la run no
  tiene ningún enemigo Estrella — un Guts barato abarata la transformación entera.
- **Estrella = enemigos de otros mods.** Verificado: BaseLib prefija los modelos custom
  (`ICustomModel` / `PrefixIdPatch`), y `FgoAttributes.RegisterOverride` es público → se registra
  desde el mod, sin tocar FGOCore. Caveats aceptados por escrito: la definición es «todo lo
  no-Mega Crit» (incluye mods hermanos), el diccionario de overrides es estático de proceso (hay que
  limpiar), y el balance de esos enemigos no lo controlamos — por eso el bonus es **chico (+20%) y
  se trata como huevo de pascua de compatibilidad, nunca como línea de balance** [corregido en la
  síntesis: el parche 12 lo fija en +1 por impacto del NP — ver §14.1].

## 5. NP, reliquia de jefe y H1

- **Planet Olga Marie** (Buster, AoE): el peso real del special va contra **Humano** (= salas
  Monster por la convención de `FgoAttributes`) — inédito en el roster: nadie premia limpiar el
  pasto. Anti-Estrella +20% como guiño [corregido en la síntesis: el parche 12 lo fija en +1 por
  impacto del NP — ver §14.1]. El rider canónico «−20% resistencia Q/A/B» se pospone: sería
  un power enemigo nuevo en FGOCore y obliga a republicar los 13.
- **驚天動地 → reliquia de JEFE drafteable**, 1 vez por combate: llena el medidor pagando **Vida
  imparable proporcional a lo que falta** (arranque de playtest: 1 Vida por cada 10 de carga
  faltante; el excedente hacia 300 sale más caro). La Vida pagada **no alimenta nada** — es precio
  de tempo, no conversión (candado explícito contra la línea de sangre de Morgan). Comprás *llegar
  antes* a la decisión de §2, nunca *más total*. Se descartó como carta: una carta que regala el
  recurso central vuelve relleno a las otras 40.
- **空前絶後 → invertida a demérito propio**: «redibujá tu mano AHORA (+estrellas); tu próximo robo
  de turno baja en X». Nada del kit puede existir sólo en co-op: el sabotaje literal a los aliados
  (no roban / pierden Vida) queda como texto de sabor. Riders reutilizados: `SkillSeal` AoE 1T para
  el sello de NP enemigo y **Bloqueo de Curación (FGOCore, nuevo)** [corregido en la síntesis: el
  acta decía «ya en el pool de Tiamat»; en Tiamat sólo hay un TODO y aplica Débil — ver §15 y §20].

## 6. 追加技能 — metaprogresión entre runs (primera del proyecto)

Cinco appends, dos niveles cada uno (bajo al desbloquear, alto al subir) = 10 completions para
maxear.

| Append | Nivel bajo → alto |
|---|---|
| 魔力装填 | Empezás cada combate con **+10 → +20** de Carga NP |
| 追撃技巧向上 | El token de Autoridad pega **+3 → +6** |
| 特攻技巧向上 | Daño crítico **+10% → +20%** |
| 技能再装填 | La reliquia de §5 **se re-arma 1 vez por combate → además cuesta 25% menos Vida** |
| 対Pretender適性 | Re-tematizado: **+10% → +20%** de daño contra **Amenazas** |

- **Ritmo (qué es "completar")**: victoria = elegís libre (desbloquear o subir a nivel alto);
  derrota habiendo llegado al Acto 3 = sólo desbloqueo (nivel bajo). Evita el muro para el jugador
  flojo y el farmeo de muertes rápidas. ⚠️ `ProgressState` cuenta victorias/derrotas por personaje
  (incluidos los modeados) pero **no** el "llegué al Acto 3": eso lo anota el mod.
- **Hook**: postfix Harmony sobre `RunManager.OnEnded(bool isVictory)` — público, cubre victoria,
  derrota y abandono. No existe hook de fin de run para mods; Harmony es idiomático acá [corregido en
  la síntesis: RitsuLib 0.5.10 expone `RunEndedEvent`; Harmony queda de fallback — ver §17 y §20.11].
- **Elección**: **evento estilo Grial al inicio de la run siguiente** («el informe de la
  Dirección»), con la maquinaria `CustomEventModel` de BaseLib que ya usa `HolyGrailRitual`. Los
  puntos pendientes se acumulan si no se gastan. Se descartó la pantalla custom de game-over (sin
  punto de extensión vanilla, sin precedente).
- **Almacenamiento**: JSON del mod (precedente `FgoVisualConfig : SimpleModConfig`) [corregido en la
  síntesis: `SimpleModConfig` es ciego a perfiles; va `ModDataStore` con `SaveScope.Profile` — ver §17 y
  §20.11]. Dos reglas
  firmadas: **(i)** el archivo es editable a mano y se acepta — cero anti-cheat; **(ii)** los
  appends **no se leen durante el combate**: al iniciar la run se materializan como estado de run
  (vía la starter, que ya viaja sincronizada), para que el co-op vea un estado determinista y sólo
  apliquen a quien juega U-Olga.
- **El personaje base se balancea SIN appends.** Son añadido de recompensa por encima de la vara,
  no parte de ella.
- **Grial (`ILimitBreaker`) temático: reparar 単独顕現**, la única habilidad de clase que el canon
  declara perdida.

## 7. Presupuesto (regla ≤2 grandes + 1 chica)

1. **Grande**: Autoridad (conversión del medidor → ataques extra). 2. **Grande**: Guts → Forma 3.
3. **Chica**: el marcador de Amenaza. **No hay tercer medidor**: el estado de Autoridad ES el
contador visible y las Amenazas son metadata marcada, no una economía. Todo lo demás reutiliza
FGOCore (`NpCharge`, `CritStars`, `FgoAttributes`, `FormSwitch`, `GutsPower`, `SkillSeal`,
`Cleanse`, `BondRelic`).

## 8. Riesgos conocidos (van al playtest, no se ocultan)

- **Metaprogresión sin precedente** en los 13 mods: save propio, sincronización en co-op y el hook
  de fin de run son territorio nuevo del proyecto.
- **Balance ciego del bonus anti-Estrella**: depende de contenido de terceros; por eso es chico.
- **`技能再装填` depende de un drop** (la reliquia de jefe): un append que puede no hacer nada es mal
  diseño — el panel debe confirmarlo o cambiarlo por «podés convertir con el medidor a 40+».
- **El token 0⚡ vive al lado del arsenal de Gilgamesh**: la diferenciación es de diseño, no técnica.
- **Techo 180-220 de daño por turno**: la ráfaga de Autoridad + crítico + Buster de 逆光 se suma en
  la misma ventana; el panel debe presentar la cuenta del pico, no prometerla.
- **HP base**: banda 70-72 del roster (precedente Tiamat 70, Gilgamesh 72) para un kit explosivo.

## 9. Estado

**Pool DEFINITIVO, síntesis del panel cerrada el 2026-09-04. Los tres veredictos y sus parches
están aplicados abajo; ante conflicto, manda este documento.**

**Estado del árbol (2026-09-05, verificado con `git log --oneline -25`):**

- **Lote 0 — HECHO.** FGOCore v0.1.28: `InvinciblePower` + `HealBlockPower` + loc + iconos
  (3b017b4b); bump y alta de `UOlgaMarieBeast` en `InfiniteUpgradeCompatibility` y
  `FgoAnimationSmoothing` (7eb16841); alta de `"UOLGAMARIEBEAST-"` en
  `SeaGlassCompatibility.FgoCharacterPrefixes` (34c2bb64), que cierra el único pendiente que §20.6
  daba abierto. Commiteado y **SIN publicar**: Workshop sigue en v0.1.27 (item 3747876334).
- **Lote 1 — PARCIAL.** La espina del personaje está (b0d1eff4: personaje, mazo inicial, starter +
  Ancient, `ExposedPower`, `ThreatToHumanityPower`, Bond, NP store, Grial). **El pool de recompensas
  (§12) se está escribiendo** — es lo único del cuerpo del personaje que falta.
- **Lote 2 — HECHO.** b08f9301: NP, conversión, `Decree`/`AreaDecree`, `AuthorityPower`,
  `PendingAnnexPower`, la pareja manifestada, Autoridad Delegada y Garantía de Cumplimiento.
  b4b497b6 cerró dos bordes: la hermana **se agota al jugar una**, no en `GaugeDropped`, y Expuesta
  se limpia **al empezar el turno enemigo**.
- **Lote 3 — HECHO.** 6aa3409c: `ThreatMarking`, `GuardianGutsPower`, `GuardianFormPower`,
  `BacklightPower`, `IMalPower`, la reinstalación de la forma en `IdentityRelics` y el parche del
  reemplazo Ancient de Orobas.
- **Lote 4 — HECHO.** d599519f: `EarthShattering` (reliquia) + `EarthShatteringCommand` (carta
  Event) y el bit `PayingUnstoppable` del candado de la Vida imparable.
- **Lote 5 y metaprogresión — HECHOS.** Reliquias, Bond, Grial, NP store y Ancient en b0d1eff4;
  e1a53f63 trajo `OlgaProgress`, `OlgaAppends`, `AppendPower` y el evento `DirectorateReport`.
- **Arte de la espina — HECHO** (b834424e: poses estáticas de ascensión 1 y 3, charui, retratos de
  las básicas y de las especiales, iconos). **Ficha de Workshop — HECHA** (9ffa2cb9).
- **Falta:** el pool (en curso), la loc final, las auditorías integrales y el publish.

**Los IDs acuñados por el código NO están congelados hasta el primer publish con saves**: donde el
código diverge de este documento (Quick sin Estrellas propias —hoy sólo los 10★ del bonus de comando,
el doc pide **+20★ propios** (§11.1)—, presencia/contador de Expuesta, tooltips de Amenaza y de la
forma, `Defender`, 中文 de Autoridad Delegada) se realinea el código (§20.1).

**Nombres del árbol adoptados por el doc** (no se renombra nada en C#): `IMalPower` (§15 #4),
`BacklightPower` (§15 #13, §16.3) y `EarthShattering` + `EarthShatteringCommand` (§13 #3, §13.1) —
el código se realinea con estos nombres; el doc los adopta.

Fuentes de la síntesis: propuesta base [B — La Caza y el Martirio](PANEL-UOLGA-B-CAZA.md); parches
1-17 del [juez de balance](PANEL-UOLGA-VEREDICTO-BALANCE.md); parches I1-I11 del [juez de
implementabilidad](PANEL-UOLGA-VEREDICTO-IMPLEMENTACION.md); parches 29-47, tabla de nombres
definitivos y anexo de arbitraje del [juez de fidelidad](PANEL-UOLGA-VEREDICTO-FIDELIDAD.md);
decisiones del usuario del 2026-09-04 (A39/A42/A43, Invencible y Bloqueo de Curación a FGOCore,
metaprogresión en v0.1.0, ascensiones 1 y 3, manifiesto). El registro completo, con el destino de
cada parche, está en §21. Todo lo marcado *(a confirmar)* no está verificado y no se escribe como hecho.

**Manifiesto de salida:** `UOlgaMarieBeast` v0.1.0 · dependencias `BaseLib >= v3.4.5`,
`STS2-RitsuLib >= v0.5.10`, `FGOCore >= v0.1.28` (la versión de FGOCore que sale con los dos powers
nuevos, §20).

**Paquete de diversión aplicado el 2026-09-05 (P1-P5 de
[PANEL-UOLGA-VEREDICTO-DIVERSION](PANEL-UOLGA-VEREDICTO-DIVERSION.md); P7 y P12 rechazados).** Cinco
cambios cerrados por decisión del usuario, todos con build y auditorías en verde: **P1** el Decreto
es dual («daño o Bloqueo por el mismo total», §14.3) y la Garantía de Cumplimiento pasa a +10★ por
carga (§13 #11); **P2** el Alzarse deja 10 de Vida y trae un `AreaDecree` de emergencia horneado a
Carga 100 (§16.2); **P3** la exposición se lee por CONTADOR y no por presencia en Desdén Absoluto,
Redistribución Total y Parte de Batalla —el predicado «sin Bloqueo» de A42 queda reemplazado, la
banda de magnitud se conserva— (§12.2 #1, #11, #16); **P4** la UI del presupuesto: la conversión
imprime cuántos Decretos y de cuánto compra AHORA, el Decreto imprime el total previsto, la Autoridad
imprime el reloj y la magnitud, la pareja no se manifiesta sobre el cadáver del último enemigo y la
hermana agotada se ve irse (§14.3, §14.5, §15); **P5** Cálculo Correcto contiene su tesis como
elección de dos mitades (§11.1). **P7** (regla «U-Olga sólo critica con Buster») fue **RECHAZADO**:
el crítico sigue como el del resto del roster. **P12** (Amenaza = la criatura principal) **no se
aplica**: `ThreatMarking` sigue marcando a todas las criaturas que califican. Los números que P1-P5
no tocan quedan como estaban.

**Ajustes de cartas aprobados por el usuario el 2026-09-13.** Las tablas siguientes incorporan
Mi Estrella (+20★ si estás Expuesta), Oficina (Retener), Marine Satellite (30/40★ propias al criticar),
Anexo (+10 fijo; mejora +10★), Grand Order (20/40 NP; mejora 30/50) y Forcejeo (1 energía, mismo tope).
Tres, Dos, Uno tiene relojes independientes y cobra al inicio del tercer/segundo turno siguiente.
Parte de Batalla conserva P3 y queda limitada por copia y turno personal: reciclar/repetir esa copia
no renueva el efecto. El límite se reclama antes de efectos y viaja en las propiedades guardadas de
la carta; un clon nuevo tiene su propio uso. Con ello se cierra el ciclo de Parte + dos Confiscaciones
con Expuesta 3 sin quitar el pago en turnos posteriores.

Los selectores de Cálculo y Decreto muestran cifras calculadas con la carta y ejecución originales;
el daño de Protectora se desglosa por enemigo. Los tooltips activos muestran los pagos de las
versiones mejoradas y el uso de Fuerza pendiente de Forcejeo. `eng`/`esp`/`zhs` mantienen traducción;
`kor`/`rus` conservan el fallback inglés existente en estos textos. El arte, P1–P5, la transformación
irreversible y los appends conservan sus contratos. Cierre, Asimilación, Sin Precedentes y Licencia
no cambian en este lote. **La mejora de diversión y el ritmo conjunto requieren playtest**; build,
sondas de componentes y paquete se registran por separado en STATUS.

**Ajustes aprobados el 2026-10-04, v0.1.5 local.** Aplicadas las siete candidatas de
[`DESIGN-UOLGA-VANILLA-REVIEW.md`](DESIGN-UOLGA-VANILLA-REVIEW.md): Gazer Arts fiable,
¡No Te Muevas! mitiga con Débil, Cañón retiene, Segunda Línea defiende dos turnos,
Auditoría premia cualquier descarte, Cierre cuesta 1 y Sin Precedentes cuesta 0/Agotar
con deuda fija de un robo. Las tablas de §12 incorporan esos valores; los números de escenarios
históricos siguen siendo cálculos de su versión, no resultados de este lote.

La conversión aclara que entrega cartas de coste 0, con elección daño/bloqueo, una por turno;
indica si la primera llega ahora o al próximo turno y las cargas pendientes reemplazadas.
El token muestra su vencimiento. NP muestra daño por impacto/rango, con cálculo y objetivo
consultables; la forma Protectora añade su apoyo. Los tooltips de NP/estrellas leen el banco
actual y la prioridad de Crítico Listo. NP1 sigue limitado a 100 de carga, por lo que compra
normalmente dos Decretos de base 20; niveles posteriores y preparaciones de sobrecarga amplían
el presupuesto. La corrección de P2 repone el piso de 10 al resolver Guts, incluso desde 1–9
HP; respeta la Vida máxima posterior al coste y no se considera una curación. El pago no puede
repetirse por daño anidado ni reducir la máxima debajo de 1. FGOCore/Guts compartido no cambian.

**Refuerzo aprobado el 2026-10-04, v0.1.6 publicada.** La conversión ahora permite invertir cada
Decreto en **2 de Fuerza y 2 de Destreza durante el combate**, como tercera opción junto a daño y
Bloqueo. El valor es fijo: NP, mejoras, Fuerza, Autoridad Delegada, Anexo y appends no lo aumentan.
A 100 NP sin sobrecarga, invertir las dos entregas compra +4/+4 en dos turnos y renuncia a 40 de
daño/Bloqueo base; cinco entregas compran +10/+10 durante cinco turnos. Son cuentas de una ventana,
no un límite del combate: se conservan tokens retenidos de ventanas anteriores. La entrega sigue
limitada a una por turno. Eco y duplicaciones nativas repiten la firma, como los otros modos.
Anexo se conserva al elegir Refuerzo; Autoridad Delegada+ sigue dando sus 10 estrellas.
Hay 85 modelos, incluidas cinco opciones Event, y las mismas 68 recompensas. La nueva opción
reutiliza, sin editar, el arte oficial ya aprobado de Manipulación Estelar. Véase §14.2–14.3.

En chino, la forma usa **人理的守护者** y abreviatura **守护者**, siguiendo la habilidad de
[Mooncell](https://fgo.wiki/w/U-%E5%A5%A5%E5%B0%94%E5%8A%A0%E7%8E%9B%E4%B8%BD).
La energía usa el sello oficial de la protagonista femenina (`CommandSpell/cs_0002.png`), en
contador, coste y texto; la barra se mantiene numérica y no limita la Energía a tres sellos.

**Energía y mejoras aprobadas el 2026-10-06, v0.1.7 local.** Aplicada la ronda de cuatro cartas de
[`DESIGN-UOLGA-ENERGY-REVIEW.md`](DESIGN-UOLGA-ENERGY-REVIEW.md). Requisitoria cuesta 0, entrega
1/2 Energía y 20 NP y conserva Agotar. Evacuación mejora a coste 0 manteniendo 10 Bloqueo;
Apuntar mantiene 10 estrellas y su mejora quita Agotar; Discurso mejora a coste 0, conserva
robo 2 al equipo, 20 NP propios y Agotar. Hay 10 recompensas gratuitas base y 13 mejoradas,
sin cambiar las 68 recompensas/85 modelos ni el mazo inicial. Se conservan apuestas guardadas
y orden de atributos; la Energía de Requisitoria no se ofrece como nueva apuesta.

Las tres cartas de segunda ronda y el prototipo «elegir modo del Decreto antes del objetivo»
continúan como propuestas. No se afirma mejora de diversión sin partidas comparativas.
Compatibilidad de apuestas y evidencia en `CARD-UPGRADER-COMPATIBILITY.md` y `STATUS.md`.

## 10. Identidad y recursos

**Frase:** la Directora que decreta. Su medidor NP es presupuesto: cada vez que llega a 100 elige
entre **gastarlo** (Planet Olga Marie: Desatado, el AoE) o **convertirlo en Autoridad** (una ráfaga
de Decretos que ella misma ejecuta en los turnos siguientes). Cobra el presupuesto **con el cuerpo**
—cada golpe enemigo que le toca la Vida financia el decreto— y la única transformación no se compra:
llega cuando una Amenaza la mata y se levanta como Protectora del Orden Humano.

**Verbos:** **EXPONERSE** (elegir cuánto daño dejar pasar: el Bloqueo fino es una decisión, no un
fracaso) → **COBRAR** (convertir la exposición en Carga NP y la Carga NP en NP o Decretos) →
**DECRETAR** (firmar el gasto: contra la Amenaza, en la sala con Amenaza, y decidir si el combate
termina con ella muerta o con vos levantándote).

### 10.1 Recursos

| Recurso | Fuentes | Sumideros | Cap / regla |
|---|---|---|---|
| **Carga NP** (FGOCore `NpCharge`) | Starter (+10 por Ataque enemigo que quita Vida, máx. 3/turno); Arts básicas (+30); ~30 cartas del pool; reliquias; Planta Atómica en F3 (+10/turno); 逆光 (+30) | Planet Olga Marie: Desatado (consume todo, mín. 100); Perfección Absoluta EX (consume todo, mín. 100 → Autoridad); Informe de Daños (50→50★); Orden de Confiscación (30→robo) | 0-300. A 100 se manifiesta la pareja NP/conversión (una sola vez por cruce). Las preparaciones de Overcharge suman Carga y por lo tanto suman Decretos (caveat aceptado) |
| **Estrellas de Crítico** (FGOCore `CritStars`) | Quick básica (+20 propios +10 del bonus de comando = 30); ~14 cartas; Informe de Daños (50 NP→50★); Salida Original (3.er proc → +10★) | Crítico: **50★ por Ataque (auto-gasto)** o 1 carga de Crítico Listo (máx. 3, motor); Mandato Menor (50★→50 NP); Reasignación de Fondos (20/10★→robo; +1⚡ una vez por turno entre copias); Balanza del Presupuesto (lee el gasto) | Crítico = **×1,5 a todos los impactos de la carta** (`Criticals.DamageMultiplier`, hecho §20.1). **El banco TOPA en 100★** (`CritStarsPower.Max = 100`, `CritStars.Gain` clampea): el excedente se pierde y NO existe auto-conversión 100★ → Crítico Listo; la única fuente de Crítico Listo del pool es Apuntar y Derribar (máx. 3, `CritReadyPower.MaxStacks`). Los NP no critican. El Decreto no critica (es Habilidad) |
| **Autoridad** (power contador propio) | Sólo Perfección Absoluta EX: 1 carga por cada 50 de Carga NP consumida | 1 Decreto por turno a la mano durante 5 turnos; re-convertir reemplaza la ventana (las cargas pendientes se agotan) | **Cap 5.** La magnitud (daño del Decreto) se hornea en el token al convertir; no es estado visible aparte |
| **Expuesta** (power propio visible, parche 34) | **Presencia**: toda pérdida real de Vida en tu contra (Ataque enemigo, veneno, quemadura…), salvo la Vida imparable pagada a Conmoción de Cielo y Tierra B. **Contador 0-3**: sólo los golpes que cobró el Reactor de Maná (Ataques enemigos powered, máx. 3/turno) | Reset **al terminar tu turno** (`AfterSideTurnEnd` con `participants.Contains(Owner)`, precedente `CommandBusterStrengthPower` de FGOCore; equivalente: `BeforeSideTurnStart` con `side == CombatSide.Enemy`), NO al empezarlo: los golpes caen en el turno enemigo y las lectoras leen en el tuyo (§15 #1, §20.14) | Su presencia = «perdiste Vida este turno» (9 lectoras: 7 leen el marcador, Protocolo y Custodia leen el evento). La Vida pagada a 驚天動地 NO la aplica. Cómo se representa «presente con contador 0» (pérdida no-Ataque sin proc del Reactor): *(a confirmar al implementar; si `PowerStackType.Counter` no admite 0, el contador pasa a contar todas las pérdidas con tope 3 —lo que hoy hace el scaffold— y el tooltip cambia, sin tocar ningún número)* |
| **Amenaza para la Humanidad** (power enemigo visible) | Marcado en `BeforeCombatStartLate`: jefes siempre; Estrella (enemigos de otros mods) siempre; élites sólo si la run no tiene Estrella (§20.8) | Lo leen 7 cartas (Grand Order, Bunker Horn, Llamarada Solar, Nacionalización, Nuevo Accesorio, Presupuesto Total, Ultra Bestia), 2 reliquias (Datos del Enemigo, Insignia de Chaldea), el Guts y el append 対Pretender適性 (el special del NP lee *atributo Humano/Estrella, no Amenaza) | Metadata, no economía (acta §7) |

**La debilidad real:** 70 de Vida y un motor que exige recibir golpes. Contra salas que no atacan
(debuffean, cargan, invocan) el starter y las 9 lectoras de Expuesta producen cero; la válvula son
las Arts, los espejos 0⚡ y Zona de Exclusión. Y los Decretos llegan de a uno: en peleas de 2 turnos
la conversión se pudre (anti-sinergia declarada entre matar rápido y decretar largo).

**HP base: 70** (extremo frágil de la banda 70-72 del roster, acta §8; precedente Tiamat).

**Papel de cada pieza en el mismo motor:** el starter fabrica Carga NP con la exposición; el pool
convierte NP↔★↔robo; la pareja manifestada a 100 es la decisión; el Decreto es el pago diferido; las
Amenazas son el mapa; el Guts es el clímax; los appends (§17) son recompensa por encima de la vara.

## 11. Mazo inicial de 10 y starter

### 11.1 Mazo inicial (QAABB sesgado a Arts/presupuesto)

| Cant. | ES | EN | 中文 | Clase C# | Tipo | ⚡ | Efecto | Mejora |
|---:|---|---|---|---|---|---:|---|---|
| 2 | Buster | Buster | Buster | `Buster` (básica §4.6.1) | Ataque Buster | 1 | 10 daño | 13 |
| 2 | Arts | Arts | 蓝卡 | `Arts` (básica) | Ataque Arts | 1 | 6 daño, +30 Carga NP | 9, +30 |
| 1 | Quick | Quick | 绿卡 | `Quick` (básica) | Ataque Quick | 1 | 6 daño, +20★ propios (+10 del bonus de comando = 30★ totales; patrón Kagetora `DynamicVar("Stars", 20)` + `CritStars.Gain`) | 9, +30 propios |
| 3 | Defensa | Defend | 防御 | `Defender` (básica; lo acuñó el scaffold, precedente Kagetora/Shuten/Astolfo; Gil/Mordred/Oberon/Okita/Siegfried usan `Defend`) *(a confirmar: elección del usuario antes del primer publish)* | Habilidad | 1 | 5 Bloqueo | 8 |
| 1 | **Grand Order** (firma, `ITranscendenceCard`) | Grand Order | 冠位指定 *(a confirmar)* | `GrandOrder` | Ataque Arts | 1 | 6 daño, +20 Carga NP; contra *Amenaza: +40 en su lugar (glow) | 9, +30 / +50 |
| 1 | **Cálculo Correcto** | The Calculation Checks Out | 计算无误 | `TheCalculationChecksOut` | Habilidad | 1 | **Elegí**: 5 Bloqueo, **o** 2 Bloqueo y +20 Carga NP (P5) | 8, o 4 y +30 |

- La firma enseña a leer Amenazas desde el turno 1 y cumple el contrato Ancient de DECISIONS
  (Archaic Tooth). **Cálculo Correcto es la tesis en una común de mazo inicial:** bloquea poco a
  propósito («この計算でいいはず»); el resto del golpe que pasa lo cobra el starter.
- Cuenta del turno 1: mano típica Arts+Arts+Buster = 60 NP + 10 daño; dos golpes enemigos que tocan
  Vida = +20 del starter → **~80 NP al cerrar T1; la primera decisión (NP vs. conversión) llega en
  T2-T3.** El personaje arranca decidiendo, no ahorrando.
- Riesgo de playtest (juez 3 §7): que «Cálculo Correcto» se lea como carta mala y no como decisión
  depende del tooltip de Expuesta y del glow de las lectoras. **Resuelto por P5 (2026-09-05):** la
  carta ya no *insinúa* el dial, lo pone en la mano — el selector de dos opciones
  (`CalculationBlockChoice` / `CalculationChargeChoice`, mismo patrón `FromChooseACardScreen` que el
  Decreto dual) obliga a elegir entre tapar el primer golpe entero y dejarlo pasar para que cobre el
  Reactor. La cuenta de T1 de arriba no la incluye.

### 11.2 Starter — Reactor de Maná (Mana Reactor Core / 魔力炉心 *(a confirmar)*)

Clase `ManaReactorCore`. Icono: clase **Beast en oro** (5★ → oro, WORKFLOW §6). Índice 0 de
`StartingRelics` + `GetUpgradeReplacement()` (contrato Orobas de DECISIONS).

> **Cada Ataque enemigo que te quita al menos 1 de Vida: +10 Carga NP. Máximo 3 por turno.**

Reglas exactas (parches 1, 17, I11, 34; hechos §20.5 y §20.7):

1. **Evento**: `AfterDamageReceived` con `IsPoweredAttack` de **origen enemigo** y
   `result.UnblockedDamage >= 1` (injerto de C: sólo golpes de origen enemigo; un golpe totalmente
   bloqueado no paga). Es el 3% canónico del acta §0 escrito como regla.
2. **Cap 3/turno con `FgoCombatState.IncrementTurn`** (patrón `LindenLeaf` de Siegfried, no un campo
   privado); reset del CAP en `BeforeSideTurnStart` sólo si `participants.Contains(Owner)`. Techo del
   motor: 30 NP/turno. Cada proc suma 1 al contador de **Expuesta** (§15), que es el marcador visible
   de los procs y de «perdiste Vida este turno». **Expuesta se enciende también con pérdidas
   no-Ataque** (veneno, quemadura); el Reactor sólo cobra Ataques enemigos. Y el marcador NO se limpia
   al empezar tu turno sino al terminarlo (§10.1, §15 #1): los golpes caen en el turno enemigo y las
   lectoras leen en el tuyo. Deslinde: el Guts NO dispara con veneno (§16.2) — son dos predicados
   distintos.
3. **Candado de la Vida imparable**: la Vida pagada a Conmoción de Cielo y Tierra (§13) **no factura
   en ningún lector DEL MOD** — ni el starter, ni Expuesta, ni Protocolo de Emergencia, ni Custodia de
   la Directora, ni Seguro Laboral, ni Forcejeo Inútil, ni Desdén Absoluto. Implementación: flag «pago
   en curso» en `FgoCombatState` que consultan todos los lectores propios (I11). Los lectores vanilla
   de pérdida de Vida (reliquias/poderes que reaccionan a perder Vida) quedan FUERA del candado y sí
   ven la pérdida *(a confirmar cuáles existen en 0.107/0.111)*.
4. **Deslinde de Siegfried** (mismo gatillo): él cobra +5 detrás de 80 HP y escamas; ella cobra +10
   con 70 HP y la cara descubierta. La diferencia se **ve** en el marcador Expuesta. **Deslinde de
   Morgan**: cero autodaño en todo el pool; sólo el enemigo te saca Vida.

**Techo pasivo de Carga NP por turno.** Caso de referencia estilo Siegfried P3 (starter + 1 Poder + 2
reliquias): starter 30 + Manipulación Estelar 10 + Té de la Directora 10 + Balanza del Presupuesto 10
≈ **60 NP/turno** (Fragmento de Cáldeas fue eliminado por el parche 13: la referencia de B era 70).
Techo teórico con TODOS los pasivos de NP en juego (los 60 + Cabeza de la Casa Animusphere 10 +
Reunión Matutina+ 10 + Desdén Absoluto 20 + ¡Nuevo Récord! 20 + Forcejeo Inútil+ 10) ≈ **130 NP/turno**
como Bestia (≈120 como Protectora: los Mal rinden a la mitad y Planta Atómica suma 10), inalcanzable
en la práctica y bancado a 300.

### 11.3 Ancient de Orobas — Salida Original (Original Output / 原本的输出 *(a confirmar)*)

Clase `OriginalOutput`. Reemplaza físicamente al starter: **lo mismo, y al tercer proc del turno:
+10★.** Reinstala forma (Protectora si ya se levantó), Guts armado, contadores y flag de
«pago en curso»; si ambas almacenan `INpLevelStore`, FGOCore transfiere nivel NP y piedad (DECISIONS).

## 12. Pool de 68 recompensas — 20 C / 28 PC / 20 R

Convenciones de las tablas:

- **Nombres** = tabla §4 del veredicto de fidelidad (definitivos). Los 中文 derivados de líneas de voz
  van *(a confirmar contra Mooncell 语音)* y se cierran ANTES de crear IDs (parche 32); los de skills,
  NP, trait y Bond CE son de Mooncell. **Clase C#** = PascalCase derivado del EN; acrónimos y
  números romanos van en Pascal porque el splitter parte CADA mayúscula (`ThroneOfBeastVii`,
  `UltraManifestEx`, `Ufo`, `Np`; `decompiled/.../StringHelper.cs:29`
  `([A-Za-z0-9]|\G(?!^))([A-Z])`); una mayúscula que abre palabra (`IUse`, `AStargazer`) se parte BIEN
  (precedente publicado `ATeamDiary` → `MASHSHIELDER-A_TEAM_DIARY`).
- **Texto de carta**: ≤3 líneas; nunca «tier» ni «convertir» sueltos («Carga NP consumida» y la
  keyword *Autoridad, parche 38); «*Amenaza», «*Expuesta», «*Protectora», «*Decreto», «*atributo
  *Humano» / «*atributo *Estrella» (las DOS palabras doradas, parche 37) siempre con glow y tooltip
  (parches 36-37). «*Expuesta» reemplaza a «si perdiste Vida este turno» en las 9 lectoras (parche 34
  + A42; lista en §15 #1). El «★» de las tablas se imprime en loc como «*Estrellas *de *Crítico»
  (nombre del recurso en FGOCore; forma dominante del roster).
- **Registro de la loc**: los textos de Efecto/tooltip de estas tablas son shorthand de diseño en
  voseo. La loc `esp` se escribe en **tuteo neutro** como el resto del roster y FGOCore (conteo sobre
  `*/localization/esp/*.json`: Artoria 0/87, Astolfo 0/79, Kagetora 0/82, Siegfried 0/56, FGOCore 2/22
  voseo/tuteo; el scaffold ya está en tuteo): «Obtén», «Gasta», «Roba», «tienes», «estás». El
  encabezado de la pareja es «Firma el gasto». Si el usuario prefiere voseo para U-Olga, se deja
  escrito acá como decisión explícita y se aplica también al scaffold *(a confirmar)*.
- **Mal** (keyword, parche 35): las cartas imprimen UN número dinámico por forma; en la columna
  Efecto se escribe «Mal: X (Protectora Y)». Sólo Forcejeo Inútil, Trono de la Bestia VII y Regente
  del Planeta (su bono al Crítico desaparece como Protectora: no hay número que imprimir) cambian de
  EFECTO y imprimen «Como Protectora: …». Al levantarte, los poderes Mal en juego se quitan.
- **Glow** = «sí» en toda condicional que el jugador puede reconocer en mano (regla §4.6.5). Los
  Poderes no brillan (la condición se evalúa después; precedente Zona de Exclusión, juez 3 §c). Las
  gates de recurso (0⚡ «Gastá N») brillan cuando son jugables.
- **Denominaciones** 10/20/30/50/100; los +70 sólo en mejoras (precedente Kagetora §7.1).
- **Recurso** = lo que lee (→) o escribe (←). «Amz» = Amenaza; «Exp» = Expuesta.

### 12.1 Comunes (20)

| # | ES | EN | 中文 | Clase C# | Tipo | ⚡ | Efecto | Mejora | Recurso | Glow |
|---:|---|---|---|---|---|---:|---|---|---|---|
| 1 | Olga Gazer | Olga Gazer | 奥尔加凝视 *(a confirmar)* | `OlgaGazer` | Ataque Arts | 1 | 9 daño, +30 NP | 12 daño | ← NP | no |
| 2 | Mi Estrella Se Usa Así | This Is How I Use My Star | 我的星就该这么用 *(a confirmar)* | `ThisIsHowIUseMyStar` | Ataque Quick | 1 | 6 daño, +10★; si estás *Expuesta: +20★ más | 9, +20★ base, +20★ si estás Expuesta | ← ★; → Exp | sí |
| 3 | Mandato Menor | Minor Mandate | 小额批示 | `MinorMandate` | Habilidad | 0 | Gastá 50★: +50 NP | Gastá 40★ (salida fija 50) | ★ → NP (espejo) | sí |
| 4 | Informe de Daños | Damage Report | 损害报告 | `DamageReport` | Habilidad | 0 | Gastá 50 NP: +50★ | Gastá 40 NP (salida fija 50) | NP → ★ (espejo) | sí |
| 5 | Presupuesto Auxiliar | Auxiliary Budget | 追加预算 | `AuxiliaryBudget` | Habilidad | 1 | +20 NP, robá 1 | +30 NP | ← NP; robo | no |
| 6 | Partida de Defensa | Defense Appropriation | 防卫预算 | `DefenseAppropriation` | Habilidad | 1 | 5 Bloqueo, +10 NP | 8, +10 | ← NP | no |
| 7 | Guardia a Desgano | Grudging Guard | 不情愿的防御 *(a confirmar)* | `GrudgingGuard` | Habilidad | 1 | 6 Bloqueo; si estás *Expuesta: +20 NP | 9 | ← NP; → Exp | sí |
| 8 | Nada Mal, Nada Mal | Not Bad, Not Bad | 不错嘛，不错 *(a confirmar)* | `NotBadNotBad` | Ataque Buster | 1 | 12 daño; si estás *Expuesta: +10★ | 16 | ← ★; → Exp | sí |
| 9 | Olga Cutter | Olga Cutter | 奥尔加切割 *(a confirmar)* | `OlgaCutter` | Ataque Quick | 1 | 4×2 daño, +10★ | 6×2 | ← ★; anti-Buffer | no |
| 10 | Lluvia de Plasma | Plasma Shower | 等离子雨 *(a confirmar)* | `PlasmaShower` | Ataque Buster, área | 1 | 6 a TODOS, +10 NP | 9 | ← NP; AoE | no |
| 11 | Auditoría Relámpago | Flash Audit | 突击审计 | `FlashAudit` | Habilidad | 1 | Robá 2, descartá 1; si descartaste una carta: +10★ | Robá 3 | ← ★; consistencia | no |
| 12 | Trámite Urgente | Urgent Paperwork | 紧急公文 | `UrgentPaperwork` | Habilidad, Agotar | 0 | +20 NP | +30 | ← NP (frontload) | no |
| 13 | Salen Estrellas | Stars Are Coming Out | 有星星出来了 *(a confirmar)* | `StarsAreComingOut` | Habilidad, Agotar | 0 | +20★ | +30★ | ← ★ (frontload) | no |
| 14 | La Medalla Es Mía | Got the Medal | 奖牌到手 *(a confirmar)* | `GotTheMedal` | Ataque Buster | 1 | 9 daño; si es Crítico: +20 NP | 12, +30 | Crítico → NP (**la única crit→NP del pool**, A43) | sí (va a criticar) |
| 15 | Marine Satellite | Marine Satellite | 玛琳卫星 *(a confirmar)* | `MarineSatellite` | Ataque Quick | 1 | 5 daño; si es Crítico: +30★ | 8, +40★ | Crítico → ★ | sí (va a criticar) |
| 16 | ¡No Te Muevas! | Don't Move! | 不许动！ *(a confirmar)* | `DontMove` | Ataque Arts | 1 | 8 daño, +10 NP; si el objetivo tiene intención de Ataque, aplica 1 Débil | 11 daño | ← NP; → intención | sí |
| 17 | Línea de Contención | Containment Line | 封锁线 | `ContainmentLine` | Habilidad | 1 | 6 Bloqueo, +10★ | 9, +20★ | ← ★ | no |
| 18 | Reasignación de Fondos | Fund Reallocation | 资金调配 | `FundReallocation` | Habilidad | 0 | Gastá 20★: robá 1. +1⚡ una vez por turno entre todas sus copias | Gastá 10★; mismo límite de Energía | ★ → robo/Energía | sí |
| 19 | Bunker Horn | Bunker Horn | 掩体之角 *(a confirmar)* | `BunkerHorn` | Ataque Buster | 1 | 10 daño; contra *Amenaza: +4 | 14, +6 | → Amz | sí |
| 20 | Torre de Radio | Radio Tower | 无线电塔 *(a confirmar)* | `RadioTower` | Ataque Arts, área | 1 | 4 a TODOS, +10★ | 6, +20★ | ← ★; AoE | no |

**Conectividad de comunes (criterio duro: los riders de forma no cuentan):** 20/20 = **100%** (vara
≥90%). Demostración por carta — escriben Carga NP: #1, #3, #5, #6, #7, #10, #12, #14, #16 (9);
escriben Estrellas: #2, #4, #8, #9, #11, #13, #15, #17, #20 (9); leen Amenaza: #1, #19; leen Expuesta:
#2, #7, #8; leen/gastan Estrellas: #3, #18; leen Carga NP: #4; leen Crítico: #14, #15; leen intención
(mapa de la caza): #16. Ninguna común es «vanilla con números». Cinco 0⚡ (#3, #4, #12, #13, #18),
todos con gate de recurso o Agotar: sin cadenas gratis. Los espejos (#3 ↔ #4) garantizan que ningún
medidor se estanque (§4.6.2); con el parche 6 la mejora baja el insumo a 40 y la salida queda fija en
50 → cada espejo mejorado rinde +10 por jugada (40 → 50); el ciclo completo Mandato+ → Informe+ deja +10
NP y +10★ por dos cartas y dos jugadas, acotado por la mano y por el tope de 100★ (a 60★ o más, el
excedente de Informe+ se pierde: `CritStarsPower.Max = 100`).

### 12.2 Poco comunes (28)

| # | ES | EN | 中文 | Clase C# | Tipo | ⚡ | Efecto | Mejora | Recurso | Glow |
|---:|---|---|---|---|---|---:|---|---|---|---|
| 1 | Desdén Absoluto | Utter Disdain | 彻底的蔑视 | `UtterDisdain` | Poder **Mal** | 1 | Al final de tu turno: **+10 NP por cada punto de *Expuesta** (contador 0-3), tope !N!. Mal: tope 30 (Protectora 20) | **+20 por punto**, tope 40 (Protectora 30) | ← NP; → contador de Exp (P3 reemplaza el predicado de A42; sigue sin ser el Trono del Observador, que es «sin Bloqueo → ★ y NP fijos») | no (Poder) |
| 2 | ¡Nuevo Récord! | New Record! | 新纪录！ *(a confirmar)* | `NewRecord` | Poder **Mal** | 1 | Al inicio de tu turno, si tenés 50+ *Estrellas *de *Crítico: +!N! NP. Mal: 20 (Protectora 10) | Mal: 30 (Protectora 20) | → banco ★ (sin gastarlas); ← NP (A43: gatillo no-Mordred; ex «Apetito de Autoridad» / Appetite for Authority de B, renombrada por el parche 32) | no (Poder) |
| 3 | Manipulación Estelar | Stellar Manipulation | 星辰操作 *(a confirmar)* | `StellarManipulation` | Poder | 1 | Al inicio de tu turno: +10 NP | Además +10★ | ← NP/★ pasivo | no (Poder) |
| 4 | Protocolo de Emergencia | Emergency Protocol | 紧急预案 | `EmergencyProtocol` | Poder | 1 | La primera vez que perdés Vida cada turno: 3 Bloqueo | 5 | defensa; → Exp (respeta el candado de Vida imparable) | no (Poder) |
| 5 | Zona de Exclusión | Exclusion Zone | 禁区 | `ExclusionZone` | Poder | 1 | Cuando un Ataque enemigo no te quita Vida (anulado del todo): +10★, máx. 2/turno | +20★ | ← ★; **válvula anti-lente** (salida cuando el motor no llega) | no (Poder) |
| 6 | Cañón Presidencial | President Cannon | 总统炮 *(a confirmar)* | `PresidentCannon` | Ataque Buster, área | 2 | Retener. 12 a TODOS | 16 daño | AoE reservable | no |
| 7 | Doble Sanción | Double Sanction | 双重制裁 | `DoubleSanction` | Ataque Arts | 1 | 5×2 daño, +20 NP | 7×2, +30 | ← NP; anti-Buffer | no |
| 8 | Llamarada Solar | Flare Burst | 耀斑爆发 *(a confirmar)* | `FlareBurst` | Ataque Buster | 2 | 18 daño; contra *Amenaza: +6 | 24, +10 | → Amz | sí |
| 9 | Marine Judgment | Marine Judgment | 玛琳审判 *(a confirmar)* | `MarineJudgment` | Ataque Arts | 1 | 8 daño; si tenés 100+ de Carga NP (no la gasta): +20★ | 11, +30★ | → banco NP; ← ★ (tensión bancar vs. firmar) | sí (100+ NP) |
| 10 | Nacionalización | Nationalization | 收归国有 *(a confirmar)* | `Nationalization` | Ataque Buster | 1 | 8 daño; contra *Amenaza: +10 NP y +10★ | 11 | → Amz; ← NP/★ | sí |
| 11 | Redistribución Total | Total Redistribution | 全额重分配 | `TotalRedistribution` | Habilidad | 1 | +30 NP, **+10 por cada punto de *Expuesta** (máx. +30) (P3) | +50, +10 por punto | ← NP; → contador de Exp | sí |
| 12 | Segunda Línea | Second Line | 第二防线 | `SecondLine` | Habilidad | 1 | 5 Bloqueo ahora y 5 al inicio de tu próximo turno | 7 / 7 | defensa anticipada, ambas formas | no |
| 13 | Evacuación de Personal | Personnel Evacuation | 人员疏散 | `PersonnelEvacuation` | Habilidad | 1 | 10 Bloqueo | 0⚡; mismo Bloqueo | defensa pura | no |
| 14 | Directiva a Chaldea | Chaldea Directive | 迦勒底指令 | `ChaldeaDirective` | Habilidad, aliado | 1 | Un jugador roba 2; vos +10 NP | Roba 3 | co-op; ← NP | no |
| 15 | Orden de Confiscación | Confiscation Order | 没收令 | `ConfiscationOrder` | Habilidad | 0 | Gastá 30 NP: robá 2 | Robá 3 | NP → robo | sí |
| 16 | Parte de Batalla | Battle Report | 战斗报告 | `BattleReport` | Habilidad | 0 | Si estás *Expuesta: **+10 NP por cada punto** y +10★ (P3); **cada copia sólo puede jugarse una vez por turno** | +10 por punto / +20★; mismo límite | → contador de Exp; ← NP/★ (payoff puro) | sí |
| 17 | Veda de Regeneración | Regeneration Ban | 禁止回复 | `RegenerationBan` | Habilidad (pega, patrón `CaptureSpirit`) | 1 | 6 daño; *Bloqueo *de *Curación 2 turnos | 9; 3 turnos | anti-jefe (power FGOCore nuevo, §15) | no |
| 18 | Oficina de la Directora | Director's Office | 所长室 | `DirectorsOffice` | Habilidad, **Retener** | 1 | 6 Bloqueo, +10★ | 9, +20★; Retener | ← ★ | no |
| 19 | Una Billonésima Parte | One Trillionth | 一兆分之一 *(a confirmar)* | `OneTrillionth` | Ataque Buster | 3 | 24 daño; si mata al objetivo: +50 NP | 30 | ← NP; finisher | sí (Vida del objetivo ≤ daño previsto) |
| 20 | Requisitoria | Requisition | 请款书 | `Requisition` | Habilidad, Agotar | 0 | +1⚡ y +20 NP | +2⚡; mismo NP | ← Energía/NP | no |
| 21 | Salen Más Estrellas | Even More Stars | 星星更多了 *(a confirmar)* | `EvenMoreStars` | Habilidad, Agotar | 1 | +50★ | 0⚡ | ← ★ (frontload) | no |
| 22 | Guardaespaldas Involuntaria | Reluctant Bodyguard | 不情愿的护卫 *(a confirmar)* | `ReluctantBodyguard` | Habilidad, aliado | 1 | Vos y otro jugador: 5 Bloqueo; vos +10 NP | 8 / 8 | co-op; ← NP | no |
| 23 | Puesto de la Protectora | Sentinel's Post | 防人哨所 | `SentinelsPost` | Poder | 1 | Al final de tu turno: +2 Bloqueo; como *Protectora: +5 | +4 / +8 | defensa escalada F3 | no (Poder) |
| 24 | Inspección Sorpresa | Surprise Inspection | 突击视察 *(a confirmar)* | `SurpriseInspection` | Ataque Quick | 1 | 6 daño, robá 1 | 9 | robo | no |
| 25 | Cierre de Ejercicio | Fiscal Close | 年度决算 | `FiscalClose` | Habilidad | 1 | +30 NP y +30★ | +50 NP y +30★ | ← NP/★ | no |
| 26 | Anexo al Decreto | Decree Annex | 决裁附件 | `DecreeAnnex` | Habilidad, Agotar | 0 | Agotar. Tu próximo *Decreto suma hasta +10 de daño o Bloqueo, dentro del cap compartido +15 | +10 al Decreto y +10★ inmediatas ² | escribe Autoridad | no |
| 27 | Conocé Tu Lugar | Know Your Place | 认清你的身份 *(a confirmar)* | `KnowYourPlace` | Habilidad | 1 | 2 Vulnerable, +10 NP | 3 | debuff (**el ÚNICO del pool**, regla anti-strip); ← NP | no |
| 28 | Apuntar y Derribar | Aim and Take Down | 瞄准、击倒 *(a confirmar)* | `AimAndTakeDown` | Habilidad, Agotar | 1 | 1 Crítico Listo, +10★ | Quita Agotar; mismas cifras | ← Crítico/★ | no |

² Ajuste aprobado el 2026-09-13: Anexo mantiene +10 en ambas versiones y la mejora añade +10★.
El cap conjunto de Anexo + Autoridad Delegada + Fuerza sigue en +15. Con Autoridad Delegada 10,
Anexo sólo aporta 5 efectivos, pero las estrellas de la mejora se cobran completas hasta el cap del banco.

### 12.3 Raras (20)

| # | ES | EN | 中文 | Clase C# | Tipo | ⚡ | Efecto | Mejora | Recurso | Glow |
|---:|---|---|---|---|---|---:|---|---|---|---|
| 1 | Sin Precedentes EX | Unparalleled EX | 空前绝后 EX | `UnparalleledEx` | Habilidad | 0 | Agotar. Descartá tu mano; robá esa misma cantidad y +20★. Tu próximo turno robás 1 menos | +30★; mismo demérito | H1 F1-2 空前絶後; ← ★; consistencia con demérito (acta §5; `max(0, input−1)`) | no |
| 2 | Ultra Manifiesto EX | Ultra Manifest EX | 究极宣言 EX | `UltraManifestEx` | Habilidad, Agotar | 1 | *Sello *de *Habilidad 1 turno a TODOS los enemigos; +10 NP | +20 NP | anti-jefe (`SkillSeal` AoE de FGOCore); ← NP | no |
| 3 | Regente del Planeta | Ruler of This Planet | 统治此星者 *(a confirmar)* | `RulerOfThisPlanet` | Poder **Mal** | 1 | Al inicio de tu turno: +10★. Tu primer Crítico de cada turno pega +!N! al daño base (antes del ×1,5). Mal: 6. Como *Protectora: sin el bono al Crítico | +20★ | ← ★/Crítico (el bono se suma ANTES del ×1,5, como lo cuenta §18.3; como Protectora el rider desaparece, así que imprime ambos modos en vez de un «+0», parche 35) | no (Poder) |
| 4 | Autoridad Delegada | Delegated Authority | 权能委任 | `DelegatedAuthority` | Poder | 1 | Tus *Decretos pegan +10 | Y al jugar un Decreto: +10★ | engorda Autoridad (dentro del cap +15) | no (Poder) |
| 5 | Maná Tan Bien Guardado | All That Saved-Up Mana | 好不容易攒下的魔力 *(a confirmar)* | `AllThatSavedUpMana` | Poder | 1 | Al consumir tu medidor entero (NP o *Autoridad): +20★ y robá 2 | +30★ | suaviza el turno post-vaciado | no (Poder) |
| 6 | Forcejeo Inútil | Futile Struggle | 徒劳的挣扎 *(a confirmar)* | `FutileStruggle` | Poder **Mal** | 1 | Al final de tu turno, si estás *Expuesta: +1 Fuerza (máx. 1). Como *Protectora: 3 Bloqueo en su lugar | Al final de tu turno, si estás *Expuesta: +1 Fuerza (máx. 1) y +10 NP. Como *Protectora: 3 Bloqueo y +10 NP en su lugar | Fuerza; → Exp (parche 9: tope +2→+1) | no (Poder) |
| 7 | Defensa del Storm Border | Storm Border Defense | 风暴边界防御 *(a confirmar)* | `StormBorderDefense` | Habilidad | 2 | 18 Bloqueo. **Retener.** Como *Protectora: 24 | 24 / 30 | defensa gorda (rider F3; A39: Retener la carta, keyword vanilla, NO Baluarte) | sí (como Protectora) |
| 8 | Asegurar Posición | Securing My Position | 确保容身之处 *(a confirmar)* | `SecuringMyPosition` | Habilidad, Agotar | 2 | 1 Buffer, +10 NP | 2 Buffer | anti-pico enemigo; ← NP | no |
| 9 | Nuevo Accesorio | New Accessory | 新饰品 *(a confirmar)* | `NewAccessory` | Ataque Buster | 2 | 20 daño; contra *Amenaza: +10 y +20 NP | 26 | → Amz; ← NP; finisher | sí |
| 10 | Asimilación Planetaria | Planetary Assimilation | 行星同化 *(a confirmar)* | `PlanetaryAssimilation` | Ataque Buster, área | 2 | 12 a TODOS; contra *atributo *Humano: +4 | 16, +6 | AoE; eco del special del NP | sí (hay un enemigo Humano) |
| 11 | Presupuesto Total | Full Budget | 全额预算 | `FullBudget` | Habilidad, Agotar | 1 | +50 NP; en combate contra *Amenaza: +100 en su lugar | +70; contra Amenaza +100 (parche 8) | ← NP; → Amz | sí (combate con Amenaza) |
| 12 | Reunión Matutina | Morning Briefing | 晨会 *(a confirmar)* | `MorningBriefing` | Poder | 1 | Robá 1 carta adicional cada turno | Y +10 NP al inicio de tu turno | consistencia | no (Poder) |
| 13 | Custodia de la Directora | Director's Custody | 所长的保护 *(a confirmar)* | `DirectorsCustody` | Poder | 1 | La primera vez que perdés Vida cada turno: +10★ y 3 Bloqueo | +20★ y 5 | ← ★; → Exp (paga en ★, no en NP: no se apila con el starter) | no (Poder) |
| 14 | Tres, Dos, Uno | Three, Two, One! | 三、二、一！ *(a confirmar)* | `ThreeTwoOne` | Poder | 1 | Al inicio del tercer turno siguiente: +100 NP; reloj independiente por copia | Al inicio del segundo turno siguiente | ← NP diferido (plazo fijo) | no (Poder) |
| 15 | Trono de la Bestia VII | Throne of Beast VII | 兽Ⅶ之王座 *(a confirmar)* | `ThroneOfBeastVii` | Poder **Mal** | 2 ³ | Al inicio de tu turno: +1⚡. Como *Protectora: 3 Bloqueo en su lugar | Cuesta 1⚡ ³ | economía de ⚡ (parche 14: perder los Mal al levantarte DUELE) | no (Poder) |
| 16 | Hora del Discurso | Speech Time | 演讲时间 *(a confirmar)* | `SpeechTime` | Habilidad, aliado, Agotar | 1 | Todos los jugadores roban 2; vos +20 NP | 0⚡; mismos efectos | co-op; ← NP | no |
| 17 | Ultra Bestia | Ultra Beast | 超兽 *(a confirmar)* | `UltraBeast` | Poder **Mal** | 1 | El primer impacto de cada Ataque tuyo contra una *Amenaza pega +!N!. Mal: 3 (Protectora 1) | Mal: 5 (Protectora 2) | → Amz (patrón `DivinityPower`; **no toca al Decreto**: no es Ataque, §14.4) | no (Poder) |
| 18 | Cabeza de la Casa Animusphere | Head of House Animusphere | 阿尼姆斯菲亚家当主 *(a confirmar)* | `HeadOfHouseAnimusphere` | Poder (dual, NO Mal: cambia de función, no se quita) | 2 | Al inicio de tu turno: +10 NP. Como *Protectora: tus cartas Buster pegan +1 por impacto en su lugar | +20 / +2 | capstone dual | no (Poder) |
| 19 | Licencia Paga | Paid Leave | 带薪休假 *(a confirmar)* | `PaidLeave` | Habilidad, Agotar | 1 | Curá 6, +10 NP | 9, +20 | **la única curación** (la exposición necesita UNA salida); ← NP | no |
| 20 | U.F.O. | U.F.O. | U·F·O *(a confirmar)* | `Ufo` | Ataque Quick | 1 | 3×3 daño, +20★ | 4×3, +30★ | ← ★; anti-Buffer | no |

³ El parche 14 dicta el efecto dual de Trono de la Bestia VII pero no fija coste ni mejora (reemplaza
a «Peso del Mundo», que era un Ataque de 3⚡). La síntesis propone 2⚡ (misma banda que Forcejeo
Inútil y Cabeza de la Casa Animusphere) y mejora «cuesta 1⚡» *(a confirmar en playtest; precedente
vanilla: los Poderes de +1⚡ por turno se pagan caro)*.

**Poderes Mal (se quitan al levantarte, modo disminuido después):** Desdén Absoluto, ¡Nuevo Récord!,
Regente del Planeta, Forcejeo Inútil, Trono de la Bestia VII, Ultra Bestia (**6**). Cabeza de la Casa
Animusphere NO es Mal: sobrevive y cambia de función.

### 12.4 Matriz de cobertura (§4.6 / rúbrica)

| Necesidad | Cobertura |
|---|---|
| **Frontload** | Trámite Urgente, Salen Estrellas (0⚡ Agotar); Requisitoria (0⚡, +1/2⚡ y +20 NP, Agotar); Salen Más Estrellas (+50★, 0⚡ al mejorar); Presupuesto Total (+50/+100 NP); Tres, Dos, Uno (+100 a plazo); Datos del Enemigo e Insignia de Chaldea (reliquias); Conmoción de Cielo y Tierra (jefe) |
| **Defensa inmediata** | 9 cartas de Bloqueo (Cálculo Correcto, Partida de Defensa, Guardia a Desgano, Línea de Contención, Segunda Línea, Evacuación de Personal, Oficina de la Directora, Guardaespaldas Involuntaria, Defensa del Storm Border con Retener) + Buffer (Asegurar Posición) + 3 Poderes reactivos (Protocolo de Emergencia, Puesto de la Protectora, Custodia de la Directora) + Garantía de Cumplimiento (Bloqueo al firmar) |
| **Consistencia / robo** | 7 fuentes: Presupuesto Auxiliar, Auditoría Relámpago, Reasignación de Fondos, Orden de Confiscación, Inspección Sorpresa, Reunión Matutina, Maná Tan Bien Guardado (+ Directiva a Chaldea y Hora del Discurso en co-op); Sin Precedentes EX como reset con demérito |
| **Economía de energía** | Requisitoria (0⚡, +1/2⚡ inmediata y 20 NP, Agotar); Reasignación de Fondos (+1⚡/turno entre copias, pagando 20/10★); Evacuación, Discurso y Salen Más Estrellas a 0⚡ al mejorar; Trono de la Bestia VII (+1⚡/turno, Mal); NP en Protectora (+1⚡ al equipo en su próximo turno). Mandato Menor, Informe de Daños, Confiscación, Anexo y Parte de Batalla conservan sus pagos o límites; el Decreto es 0⚡ |
| **Escalado** | 6 Poderes Mal + Autoridad Delegada + Cabeza de la Casa Animusphere + la magnitud del Decreto (crece con la Carga NP consumida) + nivel de NP (`INpLevelStore`) |
| **AoE / multiobjetivo** | Lluvia de Plasma, Torre de Radio, Cañón Presidencial, Asimilación Planetaria + Planet Olga Marie (AoE, 5 impactos) + los Decretos como Protectora |
| **Jefes que limpian buffs** | **La Autoridad es un tanque de cartas en mano, no un buff: el strip no la toca.** Un solo debuff en todo el pool (Conocé Tu Lugar). Respuestas: Ultra Manifiesto EX (Sello), Veda de Regeneración (Bloqueo de Curación), Buffer, multi-hit anti-Buffer (Olga Cutter, Doble Sanción, U.F.O., el NP) |
| **Salida cuando el recurso central no llega** | Zona de Exclusión (golpes anulados → ★), las dos Arts básicas, los espejos 0⚡, Manipulación Estelar (+10 NP/turno sin condición), Reunión Matutina |

## 13. Reliquias (12)

| # | ES | EN | 中文 | Clase C# | Rareza | Efecto |
|---:|---|---|---|---|---|---|
| 1 | **Reactor de Maná** | Mana Reactor Core | 魔力炉心 *(a confirmar)* | `ManaReactorCore` | **Starter** | §11.2. Índice 0 + `GetUpgradeReplacement()` |
| 2 | Salida Original | Original Output | 原本的输出 *(a confirmar)* | `OriginalOutput` | Ancient (Orobas) | §11.3: lo mismo, y al tercer proc del turno: +10★. Reinstala forma, Guts y contadores |
| 3 | **Conmoción de Cielo y Tierra B** | Earth-Shattering B | 惊天动地 B | `EarthShattering` (reliquia) + `EarthShatteringCommand` (carta Event) | **Ancient (jefe, drafteable)** | H2 F1-2 驚天動地. Al empezar tu turno, mientras no se haya usado en el combate, manifiesta a la mano una carta Event 0⚡ con Retener + Agotar (§13.1). La Vida pagada **no factura en ningún lector** (§11.2.3) |
| 4 | Prueba de la Astrónoma de Antaño | Proof of a Stargazer Now Past *(EN NA a confirmar; fandom: «The Now Passed Stargazer's Keepsake»)* | 如今已成往昔的观星之证 | `ProofOfAStargazerNowPast` | Bond | `BondRelic` estándar (§13.2). Capstone Nv10 «Pase Libre» *(nombre propuesto)*: al levantarte como Protectora, curá 10 |
| 5 | Registro de Trismegistus | Trismegistus Log | 特里斯墨吉斯忒斯记录 | `TrismegistusLog` | NP store | `INpLevelStore`: los dupes suben el nivel del NP (piedad estándar de `NpLevels`) |
| 6 | Grial Bajo Custodia | Grail Under Custody | 严加保管的圣杯 | `GrailUnderCustody` | Grial (evento exclusivo de Acto 2, 200 oro) | `ILimitBreaker` estándar del roster (patrón `TheOriginalChalice`/`HolyGrail`): +15 Vida máx. al obtenerlo, Vínculo hasta 12, NP hasta Lv6. Tema: **repara 単独顕現**, la única habilidad de clase que el canon declara perdida (acta §6; el «reparar» es flavor: ningún juez fijó un efecto mecánico propio y la síntesis no inventa uno) |
| 7 | Té de la Directora | Director's Tea | 所长的茶 *(a confirmar)* | `DirectorsTea` | Común | La primera carta Arts de cada turno: +10 NP |
| 8 | Datos del Enemigo | Enemy Data | 敌方数据 *(a confirmar)* | `EnemyData` | Común | Al inicio del combate: +10 NP; contra *Amenaza: +20 en su lugar |
| 9 | Insignia de Chaldea | Chaldea Badge | 迦勒底徽章 | `ChaldeaBadge` | Poco común | Al entrar a un combate contra *Amenaza: +20 NP y +10★ |
| 10 | Balanza del Presupuesto | Budget Scale | 预算天平 | `BudgetScale` | Poco común | La primera vez que gastás 50★ en un turno (Mandato Menor sin mejorar o un crítico a 50★): +10 NP ⁴ |
| 11 | Garantía de Cumplimiento | Performance Bond | 履约保证 | `PerformanceBond` | Rara | Al convertir en *Autoridad: **+10★ por carga (máx. 50)** (P1, 2026-09-05; antes 5 Bloqueo por carga: el Bloqueo apagaba el Reactor y Desdén justo en el turno de la jugada más fuerte). Parche 13 intacto en su razón —premia convertir, no bancar—, sólo cambia el pago |
| 12 | Seguro Laboral de Chaldea | Chaldea Staff Insurance | 迦勒底职员保险 *(a confirmar)* | `ChaldeaStaffInsurance` | Tienda | La primera vez por combate que un golpe te quita 10+ Vida: +20 NP y 5 Bloqueo (respeta el candado de Vida imparable) |

⁴ Con el parche 6, Mandato Menor+ gasta 40★ y ya no dispara la Balanza; el crítico a 50★ sí. Es
consecuencia del parche, no un cambio de la síntesis; va a la watch-list §19.

### 13.1 La carta manifestada de Conmoción de Cielo y Tierra B

Activación (hecho §20.9, precedente `QueensScepter` de Morgan): la reliquia `EarthShattering`
manifiesta a la mano UNA carta Event 0⚡ `EarthShatteringCommand` → «1 vez por combate» sale por
construcción. No es drafteable, así que no cae bajo el descarte «como carta» del acta §5.

> **Conmoción de Cielo y Tierra B** — Habilidad, Retener, Agotar, 0⚡.
> Agotar. Llena tu *Carga *NP hasta 100, o hasta 300 si ya tienes 100. Pagas 1 Vida imparable por cada
> 10 que falten (por cada 5 al pasar de 100). No jugable si el costo iguala o supera tu Vida actual.

(Glow siempre: Event, jugable siempre que el costo deje Vida. Si el texto sigue en 4 líneas en el
marco, se documenta como segunda excepción tolerada al tope de 3, como la NP — §12.)

⚠️ **El árbol (d599519f) implementa el segundo tramo como +100 fijo** (`StepAbove`, tope 300), **no
como llenado a 300**; la carta lleva **Retener + Agotar**; se manifiesta en **`AfterPlayerTurnStart`**
mientras no se haya usado en el combate (y no haya ya una copia en mano/mazo/descarte), no en
`BeforeCombatStartLate`; y **no es jugable si el pago te mataría**. Son tres lecturas posibles del
mismo texto del panel («a 300», «+100», «llenar siempre a 300»): **la decisión final es del usuario en
playtest (§19 #22) y el código se ajusta**, no al revés.

- **Suelo de Vida (detectado en la síntesis, ningún juez lo fijó):** el pago puede matar (100 → 300
  cuesta 40 de 70; 150 → 300 cuesta 30) y el Alzarse NO salva: el dealer es ella misma, no una
  Amenaza, así que el gate `dealer?.HasPower<ThreatToHumanityPower>()` no dispara (§16.2,
  `GutsPower.cs:44-52`). Regla: **no jugable si el costo ≥ tu Vida actual** (`IsPlayable` + glow
  apagado), sin llenado parcial *(a confirmar con el usuario junto con la lectura en dos tramos,
  §19 #22; alternativa: «pagás como máximo tu Vida actual −1 y el medidor sube sólo lo pagado»)*.

- Precio = parche 17 ratificado: 1 Vida por cada 10 faltante hasta 100, 1 por cada 5 por encima de
  100 (el excedente hacia 300 sale más caro, acta §5). Ejemplos: 60 → 100 cuesta 4; 150 → 300 cuesta
  30 (la cifra que usa la cuenta del pico §18); 100 → 300 cuesta 40.
- *(La lectura en dos tramos —«a 100 si estás debajo, a 300 si ya cruzaste»— es interpretación de la
  síntesis del texto de B/balance («llená tu medidor… hasta 100 / por encima de 100») más el
  principio del acta §5 «comprás llegar antes, nunca más total»: si llenara siempre a 300, desde 0
  costaría 50 de Vida y nadie la jugaría debajo de 100. A confirmar con el usuario antes de
  implementar.)*
- La Vida pagada **no alimenta nada**: ni el starter, ni Expuesta, ni Protocolo de Emergencia, ni
  Custodia de la Directora, ni Seguro Laboral (I11: flag «pago en curso» en `FgoCombatState`, que
  atraviesa el `CreatureCmd` async — riesgo del lote 4).
- Cierra el riesgo del acta §8: el append `技能再装填` ya no depende de este drop (§17).

### 13.2 Bond — Prueba de la Astrónoma de Antaño (Bond CE No. 2401 いまは過ぎし星見の証)

- `BondRelic` estándar de FGOCore: Lv1/3/6/9 → +3/+3/+4/+5 Vida máx.; Lv2/5/8 → empezás con 5/10/15
  NP; Lv4/7 → empezás con 3/6 Bloqueo; **sin multiplicador global de daño** (parche 11; cerrado por
  I9: `BondRelic.cs` documenta «NP stays flat» y sólo escala Vida/Bloqueo en co-op).
- Capstone Nv10 «Pase Libre» (フリーパス del flavor de la CE) *(nombre propuesto, parche 45)*: al
  levantarte como Protectora, curá 10.
- Flavor ES original (no transcripción, DECISIONS): la ID de empleado especial olvidada sobre el
  escritorio de la Directora del archivo cerrado — «con esto entrás a todo menos a mi oficina».
  Ilustra tatsuyo. EN definitivo cuando NA publique la CE.

## 14. NP, conversión y Decreto

La pareja manifestada a 100 es la decisión del acta §1 hecha UI: dos cartas `CardRarity.Event`
entran juntas a la mano; jugás una y la otra se agota (§14.5).

### 14.1 Planet Olga Marie: Desatado (Planet Olga Marie: Unleashed / 既已过去的人理之终·解放)

Clase `PlanetOlgaMarieUnleashed`. Ataque Buster, área, 0⚡, `CardRarity.Event`, manifestada a 100+,
consume todo por `NpCharge.ConsumeAllForNpCard`. Mejora «Desatado+». Los NP no critican (motor).
Arte: `card_servant_np` si existe en Atlas 4000100 *(a confirmar)*; si no, la command card de la
forma.

> Consume TODA tu *Carga *NP (mín. 100). Inflige !D! de daño 5 veces a TODOS los enemigos.
> Contra *atributo *Humano: +!H! por impacto. Contra *atributo *Estrella: +1 por impacto.

(4 líneas: tolerado sólo acá, precedente Enuma — juez 3 §d.)

**Fórmula dictada (parche 12):** por impacto = **5 + 2·Lv** (mejora **7 + 2·Lv**) **+1 por cada 100
de Carga NP consumida por encima del mínimo** (100 → +0, 200 → +1, 300 → +2). Contra **Humano +3 por
impacto ADITIVO** (mejora +5) — prohibido el +50% multiplicativo de C. Contra **Estrella +1 por
impacto** (huevo de pascua, nunca línea de balance). Fuerza y los flats por impacto multiplican por
5; por eso Ultra Bestia es «primer impacto por Ataque» y Forcejeo Inútil topea en +1.

| Carga consumida / Lv | Base (por imp. × 5) | vs Humano | Desatado+ | Desatado+ vs Humano |
|---|---:|---:|---:|---:|
| 100 / Lv1 | 7 × 5 = **35** | 50 | 9 × 5 = **45** | 70 |
| 200 / Lv1 | 8 × 5 = 40 | 55 | 50 | 75 |
| 300 / Lv1 | 9 × 5 = 45 | 60 | 55 | 80 |
| 100 / Lv3 | 11 × 5 = 55 | 70 | 65 | 90 |
| 300 / Lv3 | 13 × 5 = **65** | 80 | 15 × 5 = **75** | 100 |
| 300 / Lv5 | 17 × 5 = 85 | 100 | 95 | 120 |

Comparable a Balmung (44-64) con la identidad desplazada al pasto: contra 3 Humanos a Lv1/100 son
150 de sala. El special real es Humano (salas Monster por la convención de `FgoAttributes`): nadie
más en el roster premia limpiar el pasto (acta §5).

**Apoyo de la Protectora (2026-10-04, comentarios de Workshop):** la misma carta
`PlanetOlgaMarieUnleashed` lee la forma al jugarse, incluso si quedó retenida desde Bestia.
Conserva exactamente los cinco impactos, el daño, la mejora y la sobrecarga de la tabla. Después
del ataque, cada jugador vivo, incluida U-Olga, gana **2 de Fuerza temporal este turno** y
**1 Energía al inicio de su próximo turno**. El daño temporal usa el mismo power compartido que
Buster, expira al terminar el turno de su dueño y no altera la Fuerza permanente. La Energía usa
`EnergyNextTurnPower`, que se consume después del reset de Energía del destinatario. No beneficia
a invocaciones ni enemigos y no se multiplica por cantidad de compañeros.

Es una adaptación del apoyo ofensivo y de carga a aliados del NP original (datos japoneses de
Atlas en `assets/reference/uolga_nice_servant.json`, corroborados en Mooncell), no un nuevo NP
canónico exclusivo de tercera ascensión. Se conserva el ID, la pareja con conversión, Retener,
Agotar y el gasto total de al menos 100 NP. La comprobación de pago también se hace al resolver:
Eco/autoplay sin otro presupuesto no repiten daño ni apoyo. El apoyo va después de los impactos,
por lo que no aumenta el mismo NP; la Energía diferida no permite financiar su propia recarga.
La Protectora sigue pagando su transformación y perdiendo sus poderes Mal.

**Evaluación acotada de los dos ajustes:**

| Carta | Piso y conexión | Rendimiento / techo | Análogo y riesgo |
|---|---|---|---|
| Reasignación (común, Habilidad, 0, propia) | Con menos de 20★ (10 mejorada) no se juega; con recursos cambia estrellas por consistencia y tempo | Roba 1 y da 1⚡ en la primera resolución pagada de cada turno personal. Las siguientes siguen pagando y robando; no dan Energía, aun si son clones o repeticiones | Bloodletting (MAIN 0.107.1) da 2⚡ por 3 Vida sin robo; Adrenaline es rara, roba 2 y agota. Reasignación exige estrellas y limita su retorno compartido; no se potencia ese retorno mediante Card Upgrader |
| NP en Protectora (Evento, Ataque Buster, 0, área) | Misma preparación y daño; no da apoyo en Bestia | A Lv1/100 conserva 35 de daño por enemigo (50 vs Humano). Tras resolver quedan 2 de Fuerza temporal y 1⚡ para el turno siguiente de cada jugador | EnergyNextTurnPower vanilla resuelve el reloj individual. El apoyo no añade defensa ni robo y mantiene la alternativa de Autoridad |

Escenarios en papel, sin appends: desde 3⚡ y 30★, Quick seguida de Reasignación permite recuperar
la Energía de esa jugada, a cambio de gastar estrellas que podían reservarse para críticos. Dos
Reasignaciones con 40★ roban 2 y dan **1⚡ total**, no 2. Con 100 NP en Protectora, el NP ofrece
frontload y apoyo; convertir todavía compra dos Decretos capaces de elegir Bloqueo. En co-op,
cada receptor cobra su Energía en su próximo turno, aunque haya terminado de actuar antes del NP.
Fuerza temporal sólo dura hasta que ese receptor termine su turno; no añade daño permanente.

Pendiente de playtest: frecuencia de elegir Reasignación frente a otras comunes y si el apoyo del
NP desplaza demasiado a la conversión en grupos de 3–4 jugadores. Los appends no se alteran.

### 14.2 Perfección Absoluta EX (天衣無縫 / Flawlessness EX / 天衣无缝 EX) — la conversión

`FlawlessnessEx` y `UltimateUEx` (forma Guardiana) son habilidades Event de coste 0, Retener y
Agotar. Se manifiestan junto al NP al alcanzar 100 de carga. Gastan toda la carga y las
preparaciones de sobrecarga mediante `ConsumeAllForNpCard`; también verifican el pago al
resolver una repetición. Abren Autoridad, sin daño ni buffs automáticos al convertir.

El texto muestra el presupuesto actual y las tres opciones de cada Decreto: daño, Bloqueo o
2 de Fuerza y 2 de Destreza. Explica si la primera entrega ocurre ahora o al próximo turno,
y cuántas entregas pendientes reemplazará. El tooltip detalla vencimiento y reconversión.

- Una carga por cada 50 NP consumidos, máximo cinco. El banco de NP1 sigue limitado a 100;
  las preparaciones de sobrecarga pueden ampliar el presupuesto consumido.
- Una entrega por turno personal. La primera es inmediata si todavía no hubo una ese turno;
  las siguientes ocurren en `BeforeHandDraw` después del reset personal.
- La ventana conserva los próximos cinco turnos propios. Cada Decreto entregado lleva su
  propio reloj, lo muestra y se agota si vence sin usarse.
- Reconversión reemplaza cargas pendientes, magnitud y reloj de Autoridad. No borra ni renueva
  los Decretos ya entregados. El de emergencia de Alzarse queda fuera de este vencimiento.
- La magnitud se hornea al entregar el token: base `min(30, 10 + NP consumido / 10)`.
- Garantía de Cumplimiento concede 10 estrellas por carga al abrir Autoridad. Maná Tan Bien
  Guardado se activa con ambas salidas. Refuerzo se cobra al jugar un Decreto, de modo que
  repetir conversiones pagadas en un turno no entrega buffs sin nuevas firmas.

### 14.3 Decreto (Decree / 决裁) — el token

`Decree` y `AreaDecree` son habilidades Event de coste 0, Retener y Agotar, ajenas a las
recompensas. Al jugar cualquiera, el selector ofrece tres cartas Event:

| Firma | Efecto | Interacciones |
|---|---|---|
| Gasto (`DecreeDamageChoice`) | Daño al objetivo; como Guardiana, a todos, mitad por enemigo si hay varios | Consume Anexo; conserva fórmula, tope y appends existentes |
| Reserva (`DecreeBlockChoice`) | Bloqueo por el total de base y bonos, más modificadores normales de Bloqueo | Entero en ambas formas; consume Anexo |
| Refuerzo (`DecreeBuffChoice`) | 2 Fuerza y 2 Destreza hasta el final del combate | Valor fijo, sin escala por NP/bonos/appends; conserva Anexo |

Todas las firmas activan las 10 estrellas de Autoridad Delegada mejorada. Ninguna genera NP por
sí sola, consume crítico ni se convierte en Ataque. Los duplicadores vanilla pueden repetir
las tres opciones; no hay un límite artificial por copia. Inagotable de Card Upgrader selecciona
cartas del mazo de la run, no estos tokens de combate; además el puente excluye sus perfiles.
Confiscación no recupera tokens del montón de agotadas. La comparación de números no sustituye
la prueba de ritmo y balance en una partida, especialmente con motores ajenos y multijugador.

**Fórmula dictada (parche 2): daño = 10 + (Carga NP consumida ÷ 10), tope 30.**

| Carga consumida | Cargas | Daño/Decreto | Total ventana | Eficiencia /100 NP | vs. Desatado+ Lv1 (vs Humano) | Desatado+ × 3 enemigos |
|---:|---:|---:|---:|---:|---|---:|
| 100 | 2 | 20 | **40** | 40 | 45 (70) | 135 |
| 150 | 3 | 25 | **75** | 50 | 45 (70) | 135 |
| 200 | 4 | 30 | **120** | 60 | 50 (75) | 150 |
| 250 | 5 | 30 | **150** | 60 | 50 (75) | 150 |
| 300 | 5 | 30 | **150** | 50 | 55 (80) | 165 |

La tabla compara únicamente la firma de daño y el NP mejorado, sin appends. Refuerzo cambia el
valor de Autoridad en combates largos: su rendimiento depende de ataques y habilidades de
Bloqueo posteriores. El reloj y una entrega por turno siguen penalizando la inversión lenta.

**Cap +15 (parche 3, computado ADENTRO — I2):** daño = base + `min(15, Autoridad Delegada + Anexo
Pendiente + Fuerza + cualquier otro bono que nombre al Decreto)`. El `DamageVar` lleva
`ValueProp.Unpowered | ValueProp.Move` (**sin `Unblockable`**, §20.3) para que el motor **no vuelva a
sumar la Fuerza** (`StrengthPower.cs:22`); nunca por hook global, y de paso el gotcha «`ModifyDamage*`
corre en preview» deja de aplicar. Consecuencia verificada: `Unpowered` también apaga **Vulnerable**
(`VulnerablePower.cs:27-35` devuelve ×1 si `!props.IsPoweredAttack()`;
`IsPoweredAttack = Move && !Unpowered`) y cualquier `ModifyDamageMultiplicative` del motor que gatee
por `IsPoweredAttack()`: el único debuff del pool (Conocé Tu Lugar) NO engorda al Decreto, y el append
対Pretender適性 (×1,1/×1,2) se computa ADENTRO del Decreto y de Veda de Regeneración, igual que el cap
(§17), nunca por hook global. El append
`追撃技巧向上` (+3/+6) va **por encima** del cap (acta §6). Ultra Bestia no aplica al Decreto (lee
«Ataque» y el Decreto no lo es); el cap lo absorbía igual en la cuenta del pico.

**Como Protectora (Ultimate U EX):** `TargetType.AllEnemies`, daño ÷ 2 por objetivo (redondeo hacia
abajo), entero si el enemigo es único (canon del Extra Attack de 人理の防人). Preview de daño
obligatorio (juez 3 §7).

**El número impreso es el TOTAL (P4, 2026-09-05).** `!D!` pasó a ser un `CalculatedDamageVar`
(patrón vanilla `PerfectedStrike`/`BodySlam`): `CalculationBase` = la base horneada al manifestarse,
`ExtraDamage` = 1 y el multiplicador = `min(15, Autoridad Delegada + Anexo + Fuerza)` + el append
`追撃技巧向上`. El jugador deja de sumar 20 + 10 + 10 + 3 de cabeza y el append se ve (D13). El
`ValueProp.Unpowered | ValueProp.Move` no se toca: `DamageVar` **ya** corría `Hook.ModifyDamage` en
preview (verificado en `sts2.dll`), así que el cambio no abre ninguna puerta nueva. En la loc la
variable es `!CD!` (el alias de `CalculatedDamage` en SimpleLoc).

### 14.4 Los tres candados (acta §2) — resueltos por TIPO, no por parches

1. **No genera Carga NP**: no llama `NpCharge.Gain`; ningún rider de «Ataque» lo ve.
2. **No dispara riders de «jugaste un Ataque»** ni el auto-gasto de crítico: `Criticals.IsEligible`
   exige `CardType.Attack` → **el Decreto no critica ni consume Crítico Listo** (parche 4, gratis).
3. **No re-dispara `CommandBonusPower`** ni Contraluz EX: no implementa `ICommandTyped`
   (`CommandBonusPower.cs:56` no lo ve). `IsFirstInSeries` NO hace falta (filtra replays; el Decreto
   es un play normal).

4. **No recibe Vulnerable ni ningún multiplicador del motor** (`Unpowered`, §14.3): el único debuff
   del pool no lo engorda; el Bloqueo enemigo sí lo frena (no es `Unblockable`).

Sí recibe Fuerza y los bonos que lo nombran (dentro del cap). El keyword «Decreto» (§15) imprime
los candados en el tooltip para que la Habilidad que pega no se lea como bug (parche 36).

### 14.5 La escena de la pareja manifestada (parche 40 + I3 + hecho §20.4)

- Al cruzar 100 (`NpCharge.GaugeFilledWithContext`, que **sólo dispara en el cruce real** del umbral
  — el fix del brickeo histórico de Tiamat, ya factorizado), un **marcador por pico** (patrón Mash
  `MashShielder/MashShielderCode/MainFile.cs:52-86`) manifiesta las dos cartas con **dos
  `ManifestCards.ManifestToHand<T>`** (`NpWindow` no manifiesta cartas). Sin doble manifestación.
- Encabezado en pantalla al entrar las dos: **«Firma el gasto»** (loc en tuteo, §12; precedente Shuten §UI). Las dos
  brillan siempre (jugables ≥100).
- `GaugeDroppedWithContext` dispara en TODO cruce real ≥100 → <100 (`NpCharge.cs:261-264`), sin
  distinguir causa: jugaste el NP, jugaste la conversión, **o gastaste Carga con un espejo / Orden de
  Confiscación sin jugar ninguna**. En el handler: **agotar TODA carta de la pareja que siga viva (0,
  1 o 2 cartas)** y re-armar el marcador (I3 ampliado); si sólo se agotara «la hermana», el tercer caso
  deja dos doradas no jugables y el próximo cruce manifiesta un segundo par → mano sucia con 4. El
  scaffold (`MainFile.DisarmAndExhaustSister`) ya barre mano, mazo y descarte.
- La conversión se ve como documento (marco de Habilidad, arte de sello); la NP como command card.
  Es lo que mantiene la escena distinguible de Shuten («elige entre dos NP»): acá una de las dos no
  es un NP sino un contrato diferido.
- Fin de combate / save / co-op: el combate no se serializa → powers y cartas generadas mueren con el
  `CombatState`; en co-op todo viaja por comandos sincronizados (mismo canal que Gilgamesh y Morgan).
- **P4 (2026-09-05), dos arreglos de UX en la escena:** (a) la pareja **no se manifiesta si no queda
  ningún enemigo vivo** (`state.HittableEnemies` sin vivos) — se acabó la escena sobre el cadáver del
  último enemigo; el marcador tampoco se arma, así que la entrega llega por el cruce normal del
  combate siguiente. (b) **la hermana agotada se ve irse**: `ExhaustSister` dejó de pasar
  `skipVisuals: true`. Es seguro porque las dos llamadas viven en el ÚLTIMO `await` del `OnPlay` de
  la carta jugada (la conversión y el NP): todos los efectos ya resolvieron, y `skipVisuals` sólo
  salta el tween a la pila y el humito (`CardPileCmd.RemoveFromCombat`), nunca estado. El agotado
  silencioso de los Decretos vencidos (`Authority.Close`) se deja como está: lo cubre el tooltip de
  Autoridad, que ahora imprime el reloj.
- **La conversión imprime lo que compra (P4):** «Convertí TODA tu Carga NP, mín. 100: ahora,
  !Charges! Decretos de !Magnitude!». Las dos variables son `MeterPreviewVar`, un `DynamicVar` local
  que sobreescribe `UpdateCardPreview` para leer el medidor vivo (`NpCharge.Current`) y escribir
  `PreviewValue` —el valor que imprime el formateador `diff` del motor—; además se hornean al
  manifestarse, así que el número ya sale bien en el primer frame y sigue subiendo mientras bancás.

## 15. Powers visibles y keywords

Tooltips de referencia (loc `eng`/`esp`/`zhs`/`kor`/`rus`; los powers necesitan `description` Y
`smartDescription`). Los 中文 marcados *(a confirmar)* se cierran contra Mooncell antes de crear IDs.

| # | ES | EN | 中文 | Clase C# / tipo | Tooltip (texto de referencia) |
|---:|---|---|---|---|---|
| 1 | **Expuesta** | Exposed | 暴露 | `ExposedPower`, propio, contador 0-3; **reset al terminar tu turno** (`AfterSideTurnEnd` con `participants.Contains(Owner)`, precedente `CommandBusterStrengthPower`), no al empezarlo — **ya corregido en el árbol** (b4b497b6: usa la forma equivalente `BeforeSideTurnStart` con `side == CombatSide.Enemy`; antes lo quitaba con `participants.Contains(Owner)` y eso dejaba a todas las lectoras leyendo 0, §20.14); `OlgaExposure.LostHpThisTurn` pasa a leer la presencia del power, no el bit de `FgoTurnStatePower` (que sí se limpia al empezar tu turno y sirve para el cap 3 del Reactor) | «Perdiste Vida este turno. El contador son los golpes que ya cobró tu Reactor de Maná (máx. 3). Se quita cuando termina tu turno.» (parche 34; el pago de Conmoción no lo aplica). **9 lectoras** (parche 34 + A42): Mi Estrella Se Usa Así, Guardia a Desgano, Nada Mal, Nada Mal, Forcejeo Inútil (leen la PRESENCIA del marcador) + **Desdén Absoluto, Redistribución Total y Parte de Batalla, que desde P3 (2026-09-05) leen el CONTADOR** + Protocolo de Emergencia, Custodia de la Directora (leen el evento «primera vez que perdés Vida»). Las lectoras de ★ conservan la presencia a propósito: leer el contador con +5★ rompe las denominaciones |
| 2 | **Autoridad** | Authority | 权能 | `AuthorityPower`, propio, `StackType.Counter`, contador = cargas; `!Turns!` y `!Magnitude!` por `IAddDumbVariablesToPowerDescription` de BaseLib (cubre la rama smart Y la plana; sobre el modelo canónico se cae a 5 turnos y la magnitud mínima) | «Contador = Decretos pendientes. Al inicio de tu turno llega un Decreto a tu mano, máx. 1 por turno; quedan !Turns! turnos y tus Decretos pegan !Magnitude!. Los Decretos no jugados se agotan al cerrarse la ventana. Convertir de nuevo la reemplaza.» (parche 41: un solo icono; **P4** cerró el reloj invisible de D7) |
| 3 | **Amenaza para la Humanidad** | Threat to Humanity | 人类的威胁 | `ThreatToHumanityPower`, enemigo, aplicado en `BeforeCombatStartLate` | «Este enemigo es una Amenaza para la Humanidad: jefes, enemigos de atributo Estrella (de otros mods) y —sólo si esta run no tiene ninguno de atributo Estrella— los élites. Si una Amenaza te mata con Alzarse armado, te levantás como Protectora del Orden Humano: permanente, −10 Vida máx., perdés los poderes Mal.» (parche 37; el tooltip dice POR QUÉ un élite está marcado). ⚠️ El scaffold imprime otro texto («Jefes y enemigos de otros mods; élites solo cuando…») sin «*atributo *Estrella» ni el precio de la F3: se reescribe al de esta tabla |
| 4 | **Mal** | Evil | 恶 | keyword de Poder (interfaz marcadora `IMalPower`, el nombre del árbol) | «Poder de la Bestia. Al levantarte como Protectora, tus poderes Mal en juego se quitan y desde entonces rinden en modo disminuido; el número impreso ya es el de tu forma actual.» (parche 35; `DynamicVars` evaluadas con la forma, precedente `!D!` con Fuerza y «Descargar» de Mash) |
| 5 | **Protectora** | Guardian | 防人 | keyword | «Tu forma tras levantarte (人理の防人). Los efectos "como Protectora" se encienden, los poderes Mal rinden disminuidos y los Decretos golpean a todos los enemigos.» |
| 6 | **Decreto** | Decree | 决裁 | keyword de la carta `Decree` | «Habilidad que inflige daño. No critica ni consume Crítico Listo, no genera Carga NP y no activa efectos de "jugar un Ataque" ni bonos de tipo de comando. Sí recibe Fuerza y los bonos que lo nombran, máx. +15. No lo afecta Vulnerable.» (parche 36; §14.4 candado 4) |
| 7 | **Invencible** | Invincible | 无敌 | **FGOCore v0.1.28 (commiteado 2026-09-04, 3b017b4b; sin publicar)**: `InvinciblePower`, `PowerStackType.Counter`, `MaxStacks = 3`; `Covers = target == Owner && dealer?.Monster != null && props.IsPoweredAttack() && Amount > 0`; `ModifyDamageCapFgo → 0` (anula ANTES de gastar Bloqueo); consume 1 por impacto en `AfterDamageReceived`; **sólo Ataques enemigos powered** (daño propio, ambiental, no-Ataque y la Vida imparable de Conmoción pasan de largo); helper `Invincible.Grant(context, creature, amount)` respeta el tope | «Anula por completo el próximo impacto de Ataque enemigo, antes de gastar Bloqueo. Cada impacto consume 1. Máx. 3.» (loc `esp` shippeada, ID `FGOCORE-INVINCIBLE_POWER`; zhs «完全无效化下一次敌方攻击的伤害，格挡不受消耗。每次伤害消耗1层，最多3层。»). Es el 無敵 de 逆光, NO 対粛正防御 (Anti-Purga de Artoria/Mash). Semántica fijada en código para todo el roster (parche 33 + decisión del usuario) |
| 8 | **Bloqueo de Curación** | Heal Block | 治疗无效 | **FGOCore v0.1.28 (3b017b4b; sin publicar)**: `HealBlockPower : FGOCorePower, IHealAmountModifier` (BaseLib), `ModifyHealMultiplicative → 0` mientras dure, stacks = turnos, baja 1 en `AfterSideTurnEnd` con `side == CombatSide.Enemy`; helper `HealBlock.Apply(context, target, turns)` — lo llama Veda de Regeneración (§12.2 #17) | «No puede recuperar Vida durante los turnos indicados.» (loc `esp` shippeada, ID `FGOCORE-HEAL_BLOCK_POWER`; zhs 治疗无效). Es el buff **HP回復不能**, NO 回復量ダウン (ese otro estado de FGO baja la cantidad curada, no la anula; el veredicto de fidelidad §4.7 #11 lo llamaba así y queda corregido por el código). Hoy NO existe en Tiamat (`EyeOfTheBlueStar.cs` lleva un TODO y aplica Débil); Tiamat delega después a este resolver sin renombrar su ID (regla DECISIONS) |
| 9 | atributo **Humano** | Man attribute | 人属性 | `FgoAttribute.Man` (tooltip lo define el mod: FGOCore no tiene loc de atributos) | «Humano: enemigos de sala común.» (parche 37) |
| 10 | atributo **Estrella** | Star attribute | 星属性 | `FgoAttribute.Star` vía `FgoAttributes.RegisterOverride` | «Estrella: enemigos de otros mods.» En cartas SIEMPRE «atributo *Estrella», nunca «Estrella» suelto (choca con Estrellas de Crítico) |
| 11 | **Alzarse: Protectora del Orden Humano** | Guts: Guardian of the Human Order | 毅力·人理的防人 *(a confirmar; resumen M: 人理的防护者)* | `GuardianGutsPower : GutsPower` (subclase local), sólo en combates con Amenaza (I5) | «Si una Amenaza para la Humanidad te mata, **sobrevivís con !Floor! de Vida** y te levantás como Protectora del Orden Humano (permanente): −10 Vida máx., perdés los poderes Mal, Contraluz EX te cubre y llega un Decreto de emergencia a tu mano.» (**P2**: `!Floor!` sale de `GutsPower.Floor`, que el Reactor sube a 10; el tooltip lo imprime vía `IAddDumbVariablesToPowerDescription`) |
| 12 | **Protectora del Orden Humano** | Guardian of the Human Order | 人理的防人 | `GuardianFormPower : FormPower` (ID `UOLGAMARIEBEAST-GUARDIAN_FORM_POWER`, ya acuñado por el scaffold), irreversible (`FormSwitch.Enter` + `IsPermanent = true`) | «Planta Atómica B: +10 Carga NP al inicio de tu turno. Ultimate U EX: tus Decretos golpean a TODOS los enemigos, la mitad a cada uno (entero si es único). Tus poderes Mal rinden disminuidos.» ⚠️ El scaffold imprime «Planta Atómica» / «Ultimate U» sin rango: se reescribe con B/EX (parche 44) |
| 13 | **Contraluz EX** | Backlight EX | 逆光 EX | `BacklightPower` (ID `UOLGAMARIEBEAST-BACKLIGHT_POWER`; el «EX» va en el título, no en la clase), propio, contador de turnos (3) | «Tus cartas Buster pegan +2 por impacto. Quedan !N! turnos.» + lista al Invencible en el mismo tooltip (dos iconos, un tooltip — juez 3 §c) |
| 14 | Planta Atómica B | Atomic Plant B | 核能设施 B | pasiva de la forma (`AfterPlayerTurnStart`, `player == Owner`) | Impresa en el tooltip de #12 (parche 44: rango) |
| 15 | Anexo Pendiente | Pending Annex | 待办附件 | `PendingAnnexPower`, contador | «Tu próximo Decreto suma !N! al daño o Bloqueo, hasta un máximo de +15 entre Anexo, Autoridad Delegada y Fuerza.» |
| 16 | Tres, Dos, Uno | Three, Two, One! | 三、二、一！ *(a confirmar)* | `ThreeTwoOnePower`, contador independiente por copia; `BeforeHandDraw`, sin contar el inicio en que se aplica por autoplay | «En !N! turnos, al inicio de tu turno: +100 Carga NP. Cada copia cuenta por separado.» |
| 17 | Sello de Habilidad / Crítico Listo / Estrellas de Crítico / Carga NP / Vulnerable / Buffer / Retener | (FGOCore / vanilla) | 技能封印 / 暴击 / 暴击星 / 宝具值 / … | existentes | Sin cambios |

**Estados que el jugador rastrea (juez 3 §c, tras las fusiones):** 8 núcleo en Bestia (Carga NP, ★,
Autoridad, Amenaza, Alzarse, Expuesta, Mal/forma, Buffer), 10 en la ventana de Contraluz. Comparable
a Kagetora V2. Aceptable.

## 16. Formas

**Decisión del usuario (2026-09-04): dos modelos, no tres.** Ascensión 1 = **Bestia** (cubre F1-F2
con un solo modelo); ascensión 3 = **Protectora** (F3). El parche 46 hablaba de «tres formas con los
charaGraph oficiales»: queda superado — la ascensión 2 («Presidenta», 公務衣装) no se produce como
modelo aparte.

Identidad del rig verificada el 2026-09-13: **Bestia = 4000100**, **Protectora = 4000120**.
Los índices visuales de esta sección son los de CharaGraph (1..4). No usarlos directamente
como claves de `spriteModel.ascension`: ese objeto indexa `limitCount` 0..4; su clave 1
apunta a 4000110, la segunda apariencia, fuera del par aprobado.

| Forma | ES | EN | 中文 | Origen | Mecánica | Assets |
|---|---|---|---|---|---|---|
| Bestia (asc. 1; cubre F1-F2) | **Diosa Foránea** | Alien God | 异星之神 *(a confirmar)* | 「異星の神──オルガ・カルデアスである！」; traits 悪・巨大・宇宙 | `FormVisuals` sin `FormPower` (precedente Gilgamesh §3.5): cosmética | charaGraph asc. 1, rig `4000100` (`spriteModel.ascension[0]`), `card_servant_1.png` |
| Protectora (asc. 3) | **Protectora** (Olga Marie Animusphere) | Guardian | 防人 | 人理の防人 EX; traits 善・人類・今を生きる人類 | `GuardianFormPower` irreversible = power «Protectora del Orden Humano» / Guardian of the Human Order / 人理的防人 (§15 #12; nombre de la forma ≠ nombre del power, tabla §4.8 #3 vs §4.7 #4 del juez 3) | charaGraph asc. 3, rig `4000120` (`spriteModel.ascension[3]`), `card_servant_3.png` |

Animaciones oficiales integradas el 2026-09-13. Ventanas inclusivas de los clips originales,
seleccionadas para el combate de cartas; conteos/velocidades en `tools/animation_manifest.json`:

| Acción | Bestia | Protectora | Reproducción |
|---|---|---|---|
| Reposo | `wait` 0..154, 155 frames | `wait` 0..154, 155 frames | 30 fps, loop |
| Ataque | `attack_q` 0..33, 34 frames | `attack_b` 0..33, 34 frames | 30 fps, vuelve a reposo |
| Habilidad | `spell` 0..60 paso 2, 31 frames | `spell03` 0..33, 34 frames | 24 / 30 fps, vuelve a reposo |
| Daño | `damage_01` 0..16, 17 frames | `damage_01` 0..16, 17 frames | 30 fps, vuelve a reposo |
| Caída | reutiliza daño 0..6 | reutiliza daño 0..6 | 20 fps, mantiene el impacto; no existe clip de muerte en estos rigs |

477 WebP fuente con copias HD idénticas; imports Balanced 768 / HD 1024. Se conserva completo
el cuerpo y las armas flotantes dentro del crop común 2521×1500. El tamaño se calibra por el
cuerpo (362 px), excluyendo los aros del cálculo; el intent queda por encima del aro de Protectora.
Las tres escenas arrancan con un solo fotograma. En combate `FormVisuals` carga la forma visible
y resuelve la Protectora persistida desde su reliquia; tienda/fogata cargan sólo su reposo por dueño.
`olga_sprite.gd` devuelve ataque/habilidad/daño a reposo aun con el suavizado desactivado.

`characters.json`: `titleObject` = «la Directora de Chaldea» / "the Director of Chaldea" / 迦勒底所长.

### 16.1 Bestia (F1-F2)

Sin `FormPower`. El «kit de Mal» son los **6 poderes Mal** (Desdén Absoluto, ¡Nuevo Récord!, Regente
del Planeta, Forcejeo Inútil, Trono de la Bestia VII, Ultra Bestia) más los 10 de Vida máx. que
todavía no pagaste. El Guts está armado en cada combate con Amenaza aunque nunca lo gatilles.

### 16.2 Protectora (F3) — irreversible, sólo si una Amenaza te mata

- **Puerta única: el Guts de 人理の防人** (acta §3). Subclase local de `GutsPower` (I5) aplicada en
  `BeforeCombatStartLate` **sólo en combates con Amenaza**; gatea en `ModifyHpLostAfterOstyLate` por
  `dealer?.HasPower<ThreatToHumanityPower>()` y delega en `base`. Segura contra el falso disparo:
  `Hook.ModifyHpLost` sólo anota como modifier a quien CAMBIÓ el monto
  (`decompiled/MegaCrit.Sts2.Core.Hooks/Hook.cs:1727`). Morir por veneno o quemadura (dealer null) **no
  dispara** = canon exacto («やられた時» por una Amenaza). Morir sin Amenaza en la sala = morir de verdad.
- **Transición** en `OnTriggered` (`GutsPower.cs:76`) → `FormSwitch.Enter<GuardianFormPower>` con
  `IsPermanent` (`Forms/FormSwitch.cs:18`) + `CreatureCmd.LoseMaxHp(10)` (precedente
  `PaperCutsPower.cs:20`) + remoción de los poderes Mal por interfaz marcadora + Contraluz EX +
  **el Decreto de emergencia** + capstone del Bond si está (curá 10).
- **Piso 10 al levantarte (P2, 2026-09-05).** `ManaReactorCore` (y por herencia `OriginalOutput`)
  implementa `IGutsFloorBooster.ImproveFloor` de FGOCore: te levantás con **10 de Vida**, no con 1.
  `GutsPower.Floor` toma el máximo entre los boosters, así que ningún otro (Hilo de Habetrot) se
  pisa. **Gateado por `HasPower<GuardianGutsPower>()`**: sólo sube el piso mientras el Alzarse armado
  sea el suyo — si alguna vez entra un Guts prestado (FGOCore, un CE, otro mod) ése se levanta con su
  propio piso. Con el capstone del Bond encima terminás en 20. Denominación 10; §15 #11 daba la Vida
  al levantarte como abierta. Los knobs si el playtest dice que la pesca del Guts se vuelve gratis
  siguen armados: Planta Atómica apagada el primer turno, Contraluz 3 → 2.
- **Decreto de emergencia (P2).** Al levantarte llega a la mano **un `AreaDecree` horneado a Carga
  100** (20 de daño en área —mitad por objetivo, entero si es único— o 20 de Bloqueo con la elección
  de P1), tengas o no Autoridad. Es el Extra Attack en área de 人理の防人, canon literal, y le da al
  clímax algo que firmar en el acto. **No pasa por `Authority`**: no abre ventana, no consume cargas
  y no marca `DecreeDelivered`, así que el candado «1 token por turno» del acta §2 queda intacto y el
  Decreto de la ventana, si la hay, igual llega. No se entrega si no queda ningún enemigo vivo.
  Lleva el flag `FromEmergency`, así que `Authority.Close` y la re-conversión **no lo barren**: no
  nació de la ventana y no muere con ella. Impacto de balance: +20 de daño (o Bloqueo) una vez por
  run, irrelevante para §18.
- **Precio**: −10 Vida máx. permanente (el motor no tiene pérdida temporal de MaxHP, acta §3); los
  poderes Mal **en juego se quitan en el acto** (te levantás desnuda de tu ramp, en el combate más
  difícil, con Contraluz de red) y de ahí en más las 6 cartas Mal sólo rinden su modo disminuido.
- **Persistencia entre combates (I6)**: los powers de forma NO sobreviven al `CombatState` → la
  starter (y su Ancient) **reinstalan la Forma 3 al inicio de cada combate** con un flag run-scoped
  (patrón `KagetoraLancer/KagetoraLancerCode/Relics/IdentityRelics.cs`: reinstalación con
  `FormSwitch.Enter<…>` en `BeforeCombatStartLate` (:86) + flag `[SavedProperty]` (:162, :169); el
  scaffold ya tiene `ManaReactorCore.Transformed` con `[SavedProperty]`).
  Sin esto la transformación «irreversible» dura un solo combate.

### 16.3 逆光 EX al levantarte (una vez) — texto exacto

Clase `BacklightPower`, ID `UOLGAMARIEBEAST-BACKLIGHT_POWER` (el «EX» va en el título, no en la
clase; nombre del árbol, 6aa3409c).

**Contraluz EX:** **Invencible ×1** (FGOCore v0.1.28: anula el próximo impacto de Ataque enemigo antes del Bloqueo; veneno, quemadura y pérdidas propias pasan) **+ 30 Carga
NP + tus cartas Buster pegan +2 por impacto durante 3 turnos** (power con contador). El Decreto no es
Buster ni `ICommandTyped`: no lo ve. El NP sí es Buster: +10 sobre sus 5 impactos dentro de la ventana.

### 16.4 Pasivas de la Protectora

- **Planta Atómica B (アトミックプラント):** +10 Carga NP al inicio de tu turno, en
  `AfterPlayerTurnStart` con `player == Owner` (no existe `BeforeTurnStart`, hecho §20.5). El motor
  de segunda mitad: el ciclo medidor → decisión se acelera solo.
- **Ultimate U EX (アルテミット・U):** la carta de conversión pasa a llamarse así (misma clase, nombre
  dinámico) y los Decretos pasan a área con la mitad por objetivo, entero si es único (§14.3).
- **Riders «como Protectora»** (9 lugares del pool): Puesto de la
  Protectora (+5/+8), Defensa del Storm Border (24/30), Cabeza de la Casa Animusphere (Buster +1/+2 por
  impacto), Forcejeo Inútil (3 Bloqueo en vez de Fuerza), Trono de la Bestia VII (3 Bloqueo en vez de
  +1⚡), Regente del Planeta (pierde el bono al Crítico, conserva +10★), y los 3 Mal con número disminuido
  (Desdén Absoluto 10/20, ¡Nuevo Récord! 10/20, Ultra Bestia 1/2). La firma Grand Order no cambia: la caza es de las dos formas.

### 16.5 Por qué quedarse en Mal es una línea, no un peaje (B §7, ratificado por balance)

1. Los 6 poderes Mal plenos son el mejor escalado sostenido del pool: la Fuerza de Forcejeo, el +20
   NP por turno de ¡Nuevo Récord!, el +6 al primer crítico de Regente, el +1⚡ de Trono.
2. Conservás 10 de Vida máx. en un personaje de 70 que ya paga Vida por diseño.
3. El Guts **sigue siendo un seguro gratuito** en cada combate con Amenaza aunque nunca lo gatilles:
   jugar Mal no es renunciar a la red, es no necesitarla.
4. El pico de la línea Mal es ligeramente MÁS alto a objetivo único (§18: 215 vs 207); la F3 compra
   área, consistencia pasiva y defensa, no un botón de «ganar».

**El draft decide**: mazo cargado de Mal → jugá fino y no te dejes matar; mazo cargado de riders
Protectora → salí a buscar el martirio. Ninguna es la default. Riesgo vigilado (watch-list §19):
la pesca del Guts en el fallback de élites.

## 17. 追加技能 — metaprogresión entre runs (en v0.1.0, decisión del usuario)

Cinco appends, dos niveles cada uno (bajo al desbloquear, alto al subir) = 10 completions para
maxear. Primera metaprogresión del proyecto (acta §6, riesgos §8). **Sale en v0.1.0** como lote 6
(§20), aislable: si el hook de fin de run da problemas, el personaje funciona sin appends.

| Append (JP) | ES / 中文 *(nombres a confirmar: no están en la tabla del juez 3)* | Nivel bajo → alto | Dónde pega |
|---|---|---|---|
| 魔力装填 | Carga de Maná / 魔力装填 | Empezás cada combate con **+10 → +20** de Carga NP | starter, al iniciar combate |
| 追撃技巧向上 | Técnica de Persecución / 追击技巧向上 | El Decreto pega **+3 → +6**, **POR ENCIMA del cap +15** (parche 3, acta §6) | `Decree` |
| 特攻技巧向上 | Técnica de Ataque Especial / 特攻技巧向上 | Daño crítico **+10% → +20%** (multiplicador TOTAL de crítico ×1,5 → ×1,6 → ×1,7). Enganche: `Criticals.DamageMultiplier` es `const` y `CriticalResolverPower` devuelve ×1,5; el append es un `ModifyDamageMultiplicative` propio activo sólo cuando `Criticals.IsCritical(cardPlay)` que devuelve **1,6/1,5 ≈ 1,067** y **1,7/1,5 ≈ 1,133** (se multiplica ENCIMA del 1,5), para que el total sea el definido y §18.4 quede como está *(a confirmar en implementación)* | cartas que critican |
| 技能再装填 — **versión B** (parche 16) | Recarga de Habilidad / 技能再装填 | Tu **primera conversión en Autoridad de cada combate deja +20 → +50** de Carga NP de arranque en el medidor | `FlawlessnessEx`, `OnPlay`, una vez por combate (`FgoCombatState`) |
| 対Pretender適性 | Aptitud anti-Amenaza / 对威胁特攻 *(re-tematizado)* | **+10% → +20%** de daño contra *Amenazas (multiplicativo, todo el daño de ella: Ataques, NP y Decretos) | Ataques y NP: `ModifyDamageMultiplicative` con `target.HasPower<ThreatToHumanityPower>()`. **Decreto y Veda de Regeneración: se computa ADENTRO de la carta** (son `Unpowered` y los hooks del motor que gatean por `IsPoweredAttack()` no los ven — §14.3), igual que el cap +15 |

- **Ritmo (qué es «completar»)**: victoria = elegís libre (desbloquear o subir a nivel alto); derrota
  habiendo llegado al Acto 3 = sólo desbloqueo (nivel bajo). Evita el muro para el jugador flojo y el
  farmeo de muertes rápidas. `ProgressState` no cuenta el «llegué al Acto 3»: se lee del `RunState`
  en el hook de fin de run.
- **Elección**: evento estilo Grial al inicio de la run siguiente — **«el informe de la Dirección»**
  (`DirectorateReport : CustomEventModel` de BaseLib, la maquinaria que ya usa `HolyGrailRitual`),
  sembrado en el pool del **Acto 1** (`Acts => [ModelDb.Act<Overgrowth>()]`). Los puntos pendientes
  se acumulan si no se gastan. Sin pantalla custom de game-over (sin punto de extensión vanilla).
- **Hook de fin de run — IMPLEMENTADO** (e1a53f63, `Meta/OlgaProgress.cs`): se escucha
  `RunEndedEvent(SerializableRun Run, bool IsVictory, bool IsAbandoned, DateTimeOffset OccurredAtUtc)`
  de RitsuLib 0.5.10 vía **`RitsuLibFramework.SubscribeLifecycle<RunEndedEvent>`**; el postfix Harmony
  sobre `RunManager.OnEnded(bool isVictory)` queda de fallback y no hizo falta. Los tres candados de
  I7, tal como están en el árbol: **idempotencia** por `SerializableRun.StartTime`, guardado en el
  campo `LastAwardedRunStart` del store (con `StartTime == 0` el guard no bloquea, para no perder la
  acreditación si el save no lo trae); **gate de modo** por `run.GameMode == GameMode.Standard` —
  **no se usa `RunManager.ShouldSave`**, así que el acceso a `RunManager.Instance` que quedaba
  *(a confirmar)* ya no hace falta; **check de personaje** por
  `run.Players[*].CharacterId == ModelDb.GetId<Olga>()`, que resuelve el co-op del lado del dato en
  vez del lado del cliente. El abandono no acredita nada.
- **Store — IMPLEMENTADO**: RitsuLib
  **`ModDataStore.For(ModId).Register<OlgaAppendsData>("appends", "uolga_appends", SaveScope.Profile, …)`**
  (por perfil) en vez de `SimpleModConfig`. Dos reglas firmadas del acta §6: **(i)** el archivo es
  editable a mano y se acepta — cero anti-cheat; **(ii)** los appends **no se leen durante el
  combate**: se materializan en **`ManaReactorCore.AppendMask`**, junto a `AppendFreePoints` y
  `AppendUnlockPoints` (tres `[SavedProperty]`). En solitario se leen en `AfterObtained`; en co-op,
  `BeforeRoomEntered` de una sala no combativa o `AfterActEntered` sincroniza el perfil del dueño
  mediante `PlayerChoiceSynchronizer`, después de `Launch`. El pool y las opciones del Informe leen
  esa foto compartida; sólo el dueño modifica su perfil y transmite éxito/fallo y los nuevos valores.
  No se espera red en `AfterObtained`: los mensajes siguen en buffer hasta `Launch` y bloquearía el
  embarque. Tampoco se inicializa entrando directamente a combate: el replay ya tomó su foto y aún
  no graba elecciones. Saves viejos/debug sin foto esperan la próxima sala no combativa; una máscara
  ya guardada se conserva. El combate y los replays sólo leen el estado de run, nunca el perfil.
- **Lo único que queda *(a confirmar en playtest)***: que `SerializableRun.StartTime` sea estable
  entre guardados de la misma run, y el comportamiento en co-op cuando el host no es U-Olga.
- **El personaje base se balancea SIN appends.** Son añadido de recompensa por encima de la vara
  (§18.4 lo documenta, no lo recorta).

## 18. La cuenta del pico — RECOMPUTADA con crítico ×1,5

**Semántica del motor (hecho §20.1, `FGOCore/FGOCoreCode/Stars/Criticals.cs:52`
`DamageMultiplier = 1.5m`):** el crítico es **×1,5 y aplica a TODOS los impactos de la carta**; se
paga con **50★ por Ataque (auto-gasto de `CriticalResolverPower`)** o con 1 carga de **Crítico
Listo** (máx. 3, `CritReadyPower.MaxStacks`; **sólo la otorga Apuntar y Derribar** vía
`Criticals.GrantReady`). **El banco de Estrellas TOPA en 100** (`CritStarsPower.Max = 100`;
`CritStars.Gain` clampea al sobrante) y el excedente se pierde: NO existe auto-conversión 100★ →
Crítico Listo. Los NP no critican; el Decreto no critica (Habilidad). Sin redondeo entre pasos (misma
convención del juez de balance). Fuerza y flats por impacto multiplican por los 5 hits del NP.
**Bonus de comando (instalado por la starter, `CommandBonusPower`)**: cada Buster normal deja **+1
Fuerza temporal este turno** al resolverse (`CommandBusterStrengthPower`, `Counter`, se apila; pega
sólo a Ataques powered: el Decreto no lo ve) y el NP Buster deja **+2 Fuerza permanente** al
resolverse. La cuenta se hace con el orden óptimo **Buster → Buster → NP → Decreto** (9.ª condición).

**Los 212 / ~240 / ~268 del veredicto de balance asumían «100★ → Crítico Listo → ×2» (su parche 10)
y quedan REEMPLAZADOS por esta sección.** El parche 10 se corrige: la semántica que manda es la del
código, no la del juez.

### 18.1 Línea Mal (nunca se transformó) — jefe-Amenaza único, sin appends

Las mismas 8 condiciones simultáneas del juez de balance: NP Lv3; una conversión previa a 250+
(Decreto de 30 en reloj); re-banqueo a 300 (ingresos + Conmoción pagando ~30 de Vida imparable);
Forcejeo Inútil al tope (+1 Fuerza); Ultra Bestia (+3 al primer impacto contra Amenaza); Autoridad
Delegada (+10 al Decreto); Anexo jugado (+10); 100★ en banco (= **dos** críticos a 50★ con el
motor real, y el máximo que el banco admite); orden Buster → Buster → NP → Decreto (9.ª: el +1 temporal
de cada Buster se apila y el NP de 5 impactos cobra los dos).

| Jugada | ⚡ | Cálculo | Daño |
|---|---:|---|---:|
| Nuevo Accesorio, crítico (50★) | 2 | (20 + 10 Amenaza + 3 Ultra Bestia + 1 Fuerza) = 34 × 1,5; deja +1 Fuerza temporal | **51** |
| Nada Mal, Nada Mal, crítico (50★) | 1 | (12 + 3 Ultra Bestia + 1 Fuerza + 1 temporal) = 17 × 1,5; deja otro +1 temporal | **25,5** |
| Planet Olga Marie: Desatado+ @300, Lv3 | 0 | por impacto 7 + 2·3 + 2 (sobrecarga 300) + 1 Fuerza + 2 temporal = 18; × 5 = 90; + 3 Ultra Bestia (1.er impacto); deja +2 Fuerza permanente | **93** |
| Decreto (Carga consumida 250) | 0 | 30 + min(15, 10 Delegada + 10 Anexo + 3 Fuerza = 23); la Fuerza temporal no lo toca (`Unpowered`) | **45** |
| **Total** | **3** | | **≈215** |

**≈215, dentro del techo 180-220, banda alta** (el juez tenía 212 con ×2 y un solo crítico; sin el
bonus de comando eran 203). Con Bunker Horn en lugar de Nada Mal, Nada Mal (10 + 4 Amenaza + 3 + 1 + 1 =
19 × 1,5 = 28,5) son ≈218. **El mazo sin Guts no queda cojo**: ésta es la línea que nunca se transformó.

### 18.2 Línea Protectora (post-F3) — misma estructura

Poderes Mal en modo disminuido (Ultra Bestia +1; Forcejeo da Bloqueo → Fuerza 0), Contraluz ya
expirado, Cabeza de la Casa Animusphere en modo Protectora (Buster +1 por impacto; en la línea Mal
sólo daba NP), Delegada + Anexo, 100★.

| Jugada | ⚡ | Cálculo | Daño |
|---|---:|---|---:|
| Nuevo Accesorio, crítico | 2 | (20 + 10 + 1 Ultra Bestia + 1 Cabeza) = 32 × 1,5; deja +1 temporal | **48** |
| Nada Mal, Nada Mal, crítico | 1 | (12 + 1 + 1 + 1 temporal) = 15 × 1,5; deja otro +1 temporal | **22,5** |
| Desatado+ @300, Lv3 | 0 | 7 + 6 + 2 + 1 Cabeza (Buster) + 2 temporal = 18 × 5 = 90; + 1 Ultra Bestia | **91** |
| Decreto (250; enemigo único → entero) | 0 | 30 + min(15, 10 + 10 + 2 Fuerza permanente del NP) | **45** |
| **Total** | **3** | | **≈207** |

Contra 3 enemigos el Decreto reparte 22 × 3 = 66 y el NP ya era AoE: **la F3 gana en total de sala,
no en objetivo único.** Las dos líneas siguen competitivas por construcción (215 vs 207).

### 18.3 La esquina del doble crítico (watch-list #1 del juez, recomputada)

Esquina del juez, corregida al motor: Nuevo Accesorio **mejorado** y Bunker Horn+ críticos **con 100★**
(el banco no admite más: «200★ bancadas» y «150★» eran imposibles, `CritStarsPower.Max = 100`); con 3⚡
sólo entran dos Ataques.

| Jugada | Cálculo | Daño |
|---|---|---:|
| Nuevo Accesorio+, crítico | (26 + 10 + 3 + 1) = 40 × 1,5; deja +1 temporal | 60 |
| Bunker Horn+, crítico (el mejor 1⚡ contra Amenaza) | (14 + 6 + 3 + 1 + 1) = 25 × 1,5; deja otro +1 temporal | 37,5 |
| Desatado+ + Decreto (como 18.1, con +2 temporal en el NP) | 93 + 45 | 138 |
| **Total esquina del juez** | | **≈236** |
| + Regente del Planeta (10.ª condición: +6 al daño base del primer crítico del turno) | Nuevo Accesorio+ = (40 + 6) × 1,5 = 69 | **≈245** |

**236-245: por encima del techo** (el juez tenía ~240 con ×2; sin el bonus de comando eran 224-233).
Sigue como watch-list #1 sin parche preventivo, con los mismos knobs en orden: rider de Nuevo
Accesorio +10 → +6; después Ultra Bestia +3 → +2. El tercer crítico con Trono de la Bestia VII (4⚡)
exige además **1 Crítico Listo de Apuntar y Derribar** (Agotar sólo sin mejorar desde v0.1.7,
jugada un turno antes: con 100★ sólo
hay dos críticos): ~+30 y +5 al NP por el tercer Buster → **≈270**, 12 condiciones simultáneas y
cuatro raras; se documenta, no se recorta.

### 18.4 Con appends maxeados (línea Mal 18.1 como base) — por encima de la vara POR DISEÑO

追撃技巧向上 +6 al Decreto por encima del cap; 特攻技巧向上 multiplicador total ×1,5 → ×1,7; 対Pretender適性
×1,2 contra la Amenaza (todo el daño; en el Decreto computado adentro, §14.3). 魔力装填 y 技能再装填 no
suman daño en el turno pico.

| Jugada | Cálculo | Daño |
|---|---|---:|
| Nuevo Accesorio, crítico | 34 × 1,7 × 1,2 | 69,4 |
| Nada Mal, Nada Mal, crítico | 17 × 1,7 × 1,2 | 34,7 |
| Desatado+ @300 Lv3 | 93 × 1,2 | 111,6 |
| Decreto | (30 + 15 + 6) × 1,2 | 61,2 |
| **Total** | | **≈277** |

Por encima de la vara **por diseño del acta §6** (el juez tenía ~268 con ×2; sin el bonus de comando
eran ≈263): se documenta, no se recorta el personaje base por eso.

### 18.5 Contingencias en orden si el playtest pasa de 220 en la base (nunca el daño base del NP — lección P10)

1. Rider de Nuevo Accesorio +10 → +6. 2. Ultra Bestia +3 → +2. 3. Autoridad Delegada +10 → +5.
4. Anexo +10 → sin mejora. (Forcejeo ya está en +1 por el parche 9.)

## 19. Watch-list de playtest

Números y sensaciones que requieren playtest, separados de los errores lógicos (que no quedan). Por
riesgo, con el knob asignado.

**Del juez de balance (recomputadas):**

1. **Esquina de doble crítico (236-245, §18.3)**: knobs en orden — Nuevo Accesorio +10 → +6, después
   Ultra Bestia +3 → +2.
2. **Uptime de Autoridad convirtiendo a 100 en cadena**: si el sostenido pasa de ~90-110/turno, el
   Decreto a Carga 100 baja de 20 a 15.
3. **Motor apagado en salas sin ataques enemigos**: medir el % de turnos con el starter en 0; si supera
   el 25%, crece Zona de Exclusión o su efecto migra a Salida Original.
4. **Pesca del Guts en el fallback de élites** (dejarse matar barato para la F3): si transformarse
   temprano domina, apagar Planta Atómica el primer turno o Contraluz de 3 → 2 turnos. Nunca agrandar
   el castigo.
5. ~~El lift del Bond~~ — cerrado por I9 (no existe ×daño en `BondRelic`).

**Del juez de fidelidad (§7, sensaciones):**

6. **¿Se lee «Cálculo Correcto» como tesis?** Medir cuántos jugadores la sacan en la primera tienda;
   depende del tooltip de Expuesta y del glow de las lectoras.
7. **Dos cartas doradas a 100**: ¿elección o mano sucia? Si la hermana agotada molesta, la conversión
   pasa a botón de reliquia (cambio de UI, no de regla).
8. **Decreto AoE a la mitad en F3** contra 2 enemigos: preview de daño obligatorio.
9. **Élites marcados en una run y no en otra**: el tooltip de Amenaza dice por qué («no hay ningún
   enemigo de atributo Estrella en esta run»).
10. **Sorpresa de la F3** (−10 Vida máx. y perder los Mal al morir «bien»): considerar un banter de
    `eventDeathPrevention` que lo anuncie.
11. **Nombres-frase** (~12 en el pool: «Nada Mal, Nada Mal», «¡No Te Muevas!»…): si en mano parecen
    memes, la reserva es volver a los nombres de rol de la columna «viejo» del juez 3 sólo en ésas.
12. **中文 derivados de voz**: gana Mooncell 语音 si traduce distinto (regla de lore).
13. **Refritos reconciliados (A42/A43)**: medir si el jugador de Gil/Mordred siente «ya jugué esto».

**Inéditas de implementación (juez impl + hechos §20):**

14. **Las preparaciones de Overcharge suman Decretos** (caveat aceptado): vigilar que no abra una
    conversión a 300 barata con Requisitoria+/Presupuesto Total.
15. **Flag «pago en curso» de Conmoción** atraviesa `CreatureCmd` async: verificar que ningún lector
    facture (starter, Expuesta, Protocolo, Custodia, Seguro Laboral).
16. **Reinstalación de la F3 entre combates** y **no-disparo del Guts con dealer no-Amenaza** (veneno,
    quemadura, aliado en co-op).
17. **Re-conversión con ventana activa**: pico → gasto → re-pico → re-conversión; el Decreto en mano
    sobrevive, las cargas pendientes no.
18. **Entrega del primer Decreto** (turno siguiente vs. inmediata): knob de UI si la ventana se
    siente lenta (§14.2).
19. **Metaprogresión**: idempotencia del hook (una run = una completion), co-op (sólo el cliente que
    juega U-Olga), abandono de run.

**Detectadas en la síntesis (no las fijó ningún juez):**

20. **Anexo al Decreto+ bajo el cap +15 — resuelto el 2026-09-13:** mejora aprobada
    «+10 al Decreto y +10★», sin tocar el cap (§12.2 nota ²). Medir su atractivo en partida.
21. **Balanza del Presupuesto vs. espejo mejorado a 40★** (§13 nota ⁴): decidir si el umbral baja a
    40 o si la reliquia cambia a «la primera carta que gasta Estrellas».
22. **Conmoción en dos tramos (a 100 / a 300)** (§13.1): ⚠️ el árbol (d599519f) ya implementa el
    segundo tramo como **+100 fijo** (`StepAbove`, tope 300), no como llenado a 300; la carta lleva
    Retener + Agotar, se manifiesta en `AfterPlayerTurnStart` mientras no se haya usado en el combate,
    y no es jugable si el pago te mataría. Son tres lecturas posibles del mismo texto del panel («a
    300», «+100», «llenar siempre a 300»): **la decisión final es del usuario en playtest y el código
    se ajusta**.
23. **Coste y mejora de Trono de la Bestia VII** (§12.3 nota ³): 2⚡ → 1⚡ es propuesta.
24. **Enganche de 特攻技巧向上** (§17): `DamageMultiplier` es `const`.
25. ~~Bordes de Invencible~~ — cerrado: la semántica quedó fijada en código (FGOCore v0.1.28,
    3b017b4b: sólo impactos de Ataque enemigo, antes del Bloqueo, máx. 3; §15 #7). Queda para playtest
    sólo la sensación: que el Contraluz se sienta con un Invencible que NO cubre veneno ni quemadura.
26. **Pérdida por tope de 100★** (§10.1, §18): Salen Más Estrellas (+50★), Informe de Daños (+50★) y
    Cierre de Ejercicio (+30★) tiran el excedente a partir de 50/50/70★ en banco. Medir con qué
    frecuencia el jugador «desperdicia» Estrellas; el knob es la UI (aviso de banco lleno), no los números.
27. **Pago de Conmoción a Vida baja** (§13.1): el suelo «no jugable si el costo ≥ Vida actual» es
    decisión de la síntesis; confirmar con el usuario junto con #22 y ver si se siente como carta muerta
    al final del combate.

## 20. Decisiones de implementación

### 20.0 Decisiones del usuario (2026-09-04) — mandan sobre los tres veredictos

1. **A42** — Desdén Absoluto = «al final de tu turno, si perdiste Vida este turno Y no tenés Bloqueo:
   +20 NP (Protectora +10)». → §12.2 #1, §21 fila A42. **Superado por P3 (2026-09-05, decisión del
   usuario):** se conserva la banda de magnitud y se cambia el predicado — la cláusula «sin Bloqueo»
   dejaba la carta en 0 disparos en 10 turnos de playtest y peleaba con Guardia a Desgano y con la
   Garantía. Hoy: «+10 NP por cada punto de Expuesta, tope 30 (Protectora 20)». → §9, §12.2 #1.
2. **A43** — el Poder Mal «Apetito de Autoridad» (renombrado ¡Nuevo Récord! por el parche 32) = «al
   inicio de tu turno, si tenés 50+ Estrellas: +20 NP (Protectora +10)»; queda UNA sola carta crit→NP
   (la común La Medalla Es Mía). → §12.2 #2, §12.1 #14, §21 fila A43.
3. **A39** — «Muralla de la Humanidad» (Defensa del Storm Border) = **Retener** la carta (keyword
   vanilla), no Baluarte. → §12.3 #7, §21 fila A39.
4. **Invencible y Bloqueo de Curación = powers compartidos de FGOCore v0.1.28** (supera I4). → §15
   #7-#8, §20.6, §20.10.
5. **追加技能 sale en v0.1.0** (lote 6, aislable). → §17, §20.1.
6. **Dos modelos, no tres**: ascensión 1 = Bestia (F1-F2), ascensión 3 = Protectora. → §16, §20.12.
7. **Manifiesto**: `BaseLib >= v3.4.5`, `STS2-RitsuLib >= v0.5.10`, `FGOCore >= v0.1.28`. → §9,
   DECISIONS.

### Hechos verificados

Hechos verificados el 2026-09-04 contra el código; donde corrigen a un juez, se dice. Lo no
verificado va *(a confirmar)*.

1. **El crítico del motor es ×1,5, NO ×2** (`FGOCore/FGOCoreCode/Stars/Criticals.cs:52`,
   `DamageMultiplier = 1.5m`; `CriticalResolverPower` lo aplica a todos los golpes de la carta). El
   parche 10 del juez de balance está mal en eso. Toda cuenta de pico se recomputó con ×1,5 por carta
   (§18). **El banco topa en 100★** (`CritStarsPower.Max = 100`; `CritStars.Gain` clampea) y **no
   existe auto-conversión 100★ → Crítico Listo**: `Criticals.GrantReady` (máx. 3,
   `CritReadyPower.MaxStacks`) sólo lo llaman cartas (en U-Olga, Apuntar y Derribar); el gasto de 50★
   por Ataque es el auto-gasto de `CriticalResolverPower` (`CritStarsPower.CritCost = 50`). (El
   encabezado de `CritStarsPower.cs` todavía habla de un «auto-proc ×2» y está desactualizado respecto
   del código.)
2. **«Re-convertir reemplaza la ventana» NO sale gratis con `StackType.Single`**: la carta de
   conversión reescribe explícitamente cargas, magnitud y turnos y descarta las cargas pendientes
   (§14.2). Corrige al juez de implementabilidad (que lo daba por gratis con el precedente
   `GutsPower.cs:24`).
3. **Precedente vanilla de Habilidad que pega a un enemigo:**
   `decompiled/MegaCrit.Sts2.Core.Models.Cards/CaptureSpirit.cs` (`CardType.Skill` +
   `TargetType.AnyEnemy` + `DamageVar`). ⚠️ El precedente lleva `ValueProp.Unblockable | Unpowered |
   Move` (`CaptureSpirit.cs:18`): el Decreto y Veda copian **sólo `ValueProp.Unpowered | ValueProp.Move`,
   SIN `Unblockable`** — se bloquean normalmente (los «120-150 garantizados» de §14.3 son contra el
   strip, no contra el Bloqueo; `Unblockable` es diseño propio de CaptureSpirit y no se hereda). El
   scaffold (`Cards/Special/Decree.cs:33`) ya lo hace así.
4. **`NpWindow` no manifiesta cartas**: la pareja se manifiesta con un marcador por pico + dos
   `ManifestCards.ManifestToHand<T>` (`FGOCore/FGOCoreCode/Combat/ManifestCards.cs:30`), usando
   siempre los overloads `*WithContext` de `NpCharge` (§14.5).
5. **No existe el hook `BeforeTurnStart`** como hook de modelo: la entrega del Decreto y Planta
   Atómica van en `BeforeSideTurnStart` (con `participants.Contains(Owner)`) o en
   `AfterPlayerTurnStart` (`player == Owner`) (§14.2, §16.4).
6. **FGOCore SÍ se toca → FGOCore v0.1.28**, cambio aditivo: los dos powers nuevos compartidos
   (**Invencible** `InvinciblePower`, **Bloqueo de Curación** `HealBlockPower`, regla DECISIONS «powers
   FGO reutilizables nuevos van a FGOCore»). **YA está en el árbol** (3b017b4b powers + loc en cinco
   idiomas + iconos; 7eb16841 bump `FGOCore.json` a v0.1.28), **sin publicar**: Workshop sigue en
   v0.1.27 (item 3747876334, STATUS.md). Listas de personajes en FGOCore: **tres, no dos** —
   `Compatibility/InfiniteUpgradeCompatibility.cs:30` (`"UOlgaMarieBeast"`) y
   `Animation/FgoAnimationSmoothing.cs:49` (`"res://UOlgaMarieBeast/"`) ya incluyen a U-Olga (7eb16841),
   y `Compatibility/SeaGlassCompatibility.cs` **también**: `"UOLGAMARIEBEAST-"` entró en
   `FgoCharacterPrefixes` (34c2bb64), como exige DECISIONS para que Sea Glass use su título genérico
   con todo personaje FGO (evita un LocException en Orobas). **Las tres listas quedaron cerradas y el
   lote 0 no tiene pendientes de código.** Corrige al juez de
   implementabilidad («nada obliga a tocar FGOCore»). Al ser aditivo, los 12 DLL existentes no pierden
   firmas *(a confirmar con `tools/compatibility_probe` antes de publicar; la regla «nunca shippear
   FGOCore solo» se cumple porque sale con U-Olga v0.1.0)*. Tiamat delega su TODO de heal-block al
   resolver nuevo sin renombrar IDs, cuando le toque republicar.
7. **`StarlitCharge` es de Kagetora, no de Mordred** (`KagetoraLancer/KagetoraLancerCode/Cards/Common/CommonCards.cs`);
   el cap 3/turno del starter usa `FgoCombatState.IncrementTurn` (patrón `LindenLeaf` de Siegfried,
   `SiegfriedSaber/SiegfriedSaberCode/Relics/LindenLeaf.cs:177`), no un campo privado (§11.2).
8. **Fallback de élites con alcance de RUN (acta §4)**: los élites son Amenaza sólo si la run no tiene
   enemigos Estrella. Implementación: al iniciar cada combate, si no hay ningún modelo de monstruo
   registrado por otro mod *(el método de enumeración —`ICustomModel`/`PrefixIdPatch` de BaseLib—
   a confirmar)*. `FgoAttributes.RegisterOverride`/`RemoveOverride` son públicos
   (`FGOCore/FGOCoreCode/Attributes/FgoAttributes.cs:40-44`); el diccionario es estático de proceso →
   **desregistrar al cerrar combate** con un set propio de ModelIds (I8), o los otros personajes FGO ven
   Estrellas fantasma.
9. **驚天動地 se activa manifestando una carta Event 0⚡ con Retener + Agotar**; **precedente
   `QueensScepter`** (`MorganBerserker/MorganBerserkerCode/Relics/QueensScepter.cs`); no es drafteable,
   así que no cae bajo el descarte «como carta» del acta §5 (§13.1). **Implementado en
   `AfterPlayerTurnStart`, no en `BeforeCombatStartLate`** (d599519f): la reliquia la manifiesta al
   empezar tu turno mientras no se haya usado en el combate. ⚠️ El mismo commit implementa **el segundo
   tramo como +100 fijo** (`StepAbove`, tope 300), **no como llenado a 300**, y la carta no es jugable
   si el pago te mataría. Son tres lecturas posibles del mismo texto del panel («a 300», «+100»,
   «llenar siempre a 300»): la decisión final es del usuario en playtest (§19 #22) y el código se ajusta.
10. **El Anti-Purga de Artoria son 134 líneas y NO se reutiliza**: 逆光 usa el Invencible nuevo de
    FGOCore (§15 #7, §16.3). Supera I4 (que mandaba reimplementación local): la decisión del usuario
    lo lleva a FGOCore.
11. **Metaprogresión — IMPLEMENTADA** (e1a53f63, `Meta/OlgaProgress.cs`): store por perfil con
    **`ModDataStore.For(ModId).Register<OlgaAppendsData>("appends", "uolga_appends", SaveScope.Profile, …)`**
    en vez de `SimpleModConfig`; fin de run por
    **`RitsuLibFramework.SubscribeLifecycle<RunEndedEvent>`**
    (`RunEndedEvent(SerializableRun, IsVictory, IsAbandoned, OccurredAtUtc)` de RitsuLib 0.5.10), con
    el postfix `RunManager.OnEnded` de fallback sin usar. Los dos puntos que estaban abiertos se
    cerraron **en código**: la idempotencia es `SerializableRun.StartTime` guardado en
    `LastAwardedRunStart` (`StartTime == 0` no bloquea), y el gate de modo es
    `run.GameMode == GameMode.Standard` — **`RunManager.ShouldSave` no se usa**, así que el acceso a
    `RunManager.Instance` quedó sin resolver y sin hacer falta. El personaje se identifica por
    `run.Players[*].CharacterId == ModelDb.GetId<Olga>()`. La elección se sirve con
    `DirectorateReport : CustomEventModel` en el pool del Acto 1 (`Acts => [ModelDb.Act<Overgrowth>()]`),
    y la máscara/puntos se materializan como tres `[SavedProperty]` de `ManaReactorCore` fuera del
    combate, con sincronización del perfil dueño (§17, implementación 2026-09-11). Actualiza I7. Queda
    *(a confirmar en playtest)*: que `StartTime` sea estable entre guardados de la misma run, y el
    comportamiento en co-op cuando el host no es U-Olga.

**Producción y loc (parches 46-47, con la decisión de dos modelos):**

12. **Arte**: dos formas con los charaGraph oficiales (asc. 1 y asc. 3; Atlas `4000100`); Decreto con
    `card_servant_1.png`/`card_servant_3.png`; NP con `card_servant_np` si existe *(a confirmar)*. Las
    68 cartas por `match-ce-art` con dedup contra Mash/Morgan (las CEs de Chaldea ya están usadas):
    priorizar CEs de Olga Marie/U-Olga, Animusphere, Ordeal Call/Paper Moon y dominio público
    «astronomía/observatorios» (regla aprobada en Morgan). Iconos de estados desde
    `static.atlasacademy.io/JP/BuffIcons/`; los de Invencible y Bloqueo de Curación **ya están en
    FGOCore** (`FGOCore/FGOCore/images/powers/{invincible,heal_block}_power.png`, 3b017b4b). El de
    Bloqueo de Curación es el de **HP回復不能**, no el de 回復量ダウン (otro estado) *(cuál bufficon se
    usó: a confirmar contra el png)*.
13. **Loc**: cinco idiomas con `tools/audit_localization_parity.ps1`; en zhs cerrar todo glow con
    `*词*`; los `+` literales se escriben `/+`; `tools/audit_simpleloc.ps1` antes de cada publish. Los
    nombres que citan líneas de voz son títulos, no la voz del personaje: `characters.json`/banter se
    escriben ORIGINALES (DECISIONS). Los *(a confirmar)* de 中文 se cierran contra Mooncell 语音 ANTES de
    crear IDs (los IDs no se renombran con saves activos). ⚠️ El scaffold ya acuñó IDs con 中文 que
    esta tabla aún marca *(a confirmar)*: 冠位指定 (Grand Order), 魔力炉心 (Reactor de Maná), 原本的输出
    (Salida Original); y un 中文 distinto del de la tabla: 委任权能 en `DELEGATED_AUTHORITY` (la tabla dice
    权能委任). Como no hay publish con saves, los IDs no están congelados: se cierran los tres contra
    Mooncell y se alinea el cuarto a la tabla antes del primer publish.
14. **Excepción documentada a la regla DECISIONS de limpieza por turno** («el estado por turno se
    limpia en `BeforeSideTurnStart` y sólo cuando `participants.Contains(Owner)`»): esa regla aplica a
    contadores que se CONSUMEN en el turno enemigo (cap 3 del Reactor, `FgoTurnStatePower`). Expuesta es
    un marcador que se ESCRIBE en el turno enemigo y se LEE en el propio: si se limpiara al empezar tu
    turno, `BeforeSideTurnStart(participants.Contains(Owner))` lo borra justo antes de que juegues una
    carta y las 9 lectoras leen 0 siempre (cero autodaño en el pool: nunca perdés Vida en tu propio
    turno). Por eso se limpia **al terminar tu turno** (`AfterSideTurnEnd` con
    `participants.Contains(Owner)`, precedente `CommandBusterStrengthPower` de FGOCore; equivalente
    `BeforeSideTurnStart` con `side == CombatSide.Enemy`). El scaffold (`Powers/ExposedPower.cs`) tenía
    la limpieza equivocada y **quedó corregido en b4b497b6**, con la forma equivalente. Siegfried no tiene este problema: su contador
    sólo se consume en el turno enemigo.

### 20.1 Orden de lotes (actualizado)

| # | Lote | Riesgo |
|---|---|---|
| 0 | **FGOCore v0.1.28** — ✔ **HECHO** (3b017b4b: `InvinciblePower` + `HealBlockPower` + loc + iconos; 7eb16841: bump + `InfiniteUpgradeCompatibility` + `FgoAnimationSmoothing`; 34c2bb64: alta de `"UOLGAMARIEBEAST-"` en `SeaGlassCompatibility.FgoCharacterPrefixes`, las tres listas cerradas, §20.6). **Sin pendientes de código**; falta build local temporal (DECISIONS: FGOCore local y Workshop no conviven), probe de compatibilidad contra los 12 DLL y publish conjunto (lote 7) | **MEDIO** — aditivo; la semántica de Invencible ya quedó fijada para todo el roster |
| 1 | Scaffold `UOlgaMarieBeast` + starter (cap 3 con `IncrementTurn`, Expuesta) + básicas + pool — **PARCIAL** (b0d1eff4: scaffold, personaje, mazo inicial, starter + Ancient, `ExposedPower`, `ThreatToHumanityPower`, Bond, NP store, Grial). **Falta el pool de recompensas (§12): se está escribiendo.** **Realinear al doc**: Quick +20★ propios (§11.1), presencia/contador de Expuesta (§10.1), tooltips de Amenaza y de la forma (§15 #3, #12), `Defender` vs `Defend` (§11.1), 中文 acuñados (§20.13) | **BAJO** — todo precedente directo |
| 2 | NP + conversión + Decreto + `AuthorityPower` (tres `PowerVar` con nombre) + escena de la pareja — ✔ **HECHO** (b08f9301: `PlanetOlgaMarieUnleashed`, `FlawlessnessEx`/`UltimateUEx`, `Decree`/`AreaDecree` con `Unpowered \| Move`, `AuthorityPower`, `PendingAnnexPower`, marcador de pareja, Autoridad Delegada, Garantía de Cumplimiento; b4b497b6: la hermana se agota **al jugar una**, no en `GaugeDropped`, y Expuesta se limpia al empezar el turno enemigo) | **MEDIO** — la pareja manifestada es lo inédito; testear pico → gasto → re-pico, la re-conversión con ventana activa y el cruce por espejo sin jugar ninguna (§14.5) |
| 3 | Amenaza (+ fallback de élites + limpieza de overrides) + Guts + Forma 3 + Contraluz + reinstalación entre combates — ✔ **HECHO** (6aa3409c: `ThreatMarking`, `GuardianGutsPower`, `GuardianFormPower`, `BacklightPower`, `IMalPower`, reinstalación en `IdentityRelics`, parche del reemplazo Ancient de Orobas) | **MEDIO-ALTO** — verificar en juego el no-disparo con dealer no-Amenaza y la reinstalación |
| 4 | Conmoción de Cielo y Tierra (carta manifestada) + flag «pago en curso» + Garantía de Cumplimiento — ✔ **HECHO** (d599519f: `EarthShattering` + `EarthShatteringCommand`, bit `PayingUnstoppable`; el segundo tramo quedó como +100 fijo — §13.1, §19 #22) | **MEDIO** — el flag atraviesa `CreatureCmd` async |
| 5 | Reliquias restantes, Bond, Grial, NP store, Ancient de Orobas — ✔ **HECHO** (b0d1eff4: `ProofOfAStargazerNowPast`, `TrismegistusLog`, `GrailUnderCustody`, `OriginalOutput`) | **BAJO** |
| 6 | **Metaprogresión** (`ModDataStore`, `RunEndedEvent`, evento «el informe de la Dirección», los 5 appends) — ✔ **HECHO** en v0.1.0 (e1a53f63: `OlgaProgress`, `OlgaAppends`, `AppendPower`, `DirectorateReport`; §17, §20.11) | **ALTO y aislable** — si el hook da problemas, el personaje funciona sin appends |
| 7 | Arte — **PARCIAL** (b834424e: poses estáticas de asc. 1 y 3, charui, retratos de las básicas y de las especiales, iconos; falta el `match-ce-art` del pool) + ficha de Workshop ✔ **HECHA** (9ffa2cb9) + loc final en cinco idiomas, auditorías integrales y publish conjunto FGOCore v0.1.28 + U-Olga v0.1.0 | **BAJO** — pipeline conocido; publish frío regenera `.import` (restaurar trackeados tras `patch_webp_imports`) |

## 21. Registro de parches

Los 17 de balance (1-17), los 11 de implementabilidad (I1-I11), los 19 de fidelidad (29-47) y los 3
del anexo de arbitraje (A39/A42/A43). Todos tienen destino; los superados por un hecho verificado o
por decisión del usuario lo dicen.

| Parche | Contenido | Dónde quedó aplicado (§) |
|---|---|---|
| 1 | Base = Propuesta B íntegra | §11-§16 (todo el pool, starter, reliquias, F3) |
| 2 | Decreto = 10 + Carga÷10, tope 30 | §14.3 |
| 3 | Cap global +15 a los bonos del Decreto; append por encima | §14.3, §12.2 nota ², §17 (el parche suma «Instinto» = Ultra Bestia dentro del cap; en la síntesis Ultra Bestia queda FUERA del Decreto por I1 —lee «Ataque» y el Decreto no lo es—, no por el cap; el pico no cambia: min(15, 21) = 15 igual) |
| 4 | El Decreto no critica ni consume Crítico Listo | §14.4 (gratis por tipo), §15 #6 |
| 5 | Re-convertir reemplaza la ventana | §14.2 (explícito), §20.2 |
| 6 | Espejos: mejora baja insumo 50 → 40, salida fija 50 | §12.1 #3-#4 |
| 7 | Reasignación de Fondos mejorada cuesta 10★ | §12.1 #18 |
| 8 | Presupuesto Total: +70; contra Amenaza +100 | §12.3 #11 |
| 9 | Gravedad (Forcejeo Inútil) tope +2 → +1 | §12.3 #6 |
| 10 | Semántica de crítico = ×2 con Crítico Listo | **Corregido**: el motor es ×1,5, el banco topa en 100★ y no hay auto-conversión a Crítico Listo (hecho §20.1); toda cuenta recomputada en §18 con el bonus de comando Buster |
| 11 | Bond sin multiplicador global de daño | §13.2 (cerrado por I9) |
| 12 | Desatada dictada (5+2·Lv / 7+2·Lv, sobrecarga, Humano +3/+5 aditivo, Estrella +1) | §14.1 |
| 13 | Fuera Fragmento de Cáldeas, entra Garantía de Cumplimiento | §13 #11, §11.2 (techo pasivo) |
| 14 | Peso del Mundo → Trono de la Bestia VII, dual | §12.3 #15 (coste/mejora propuestos, nota ³) |
| 15 | Renombres canon: Autoridad Delegada; アルテミット・U en F3 | §12.3 #4, §14.2, §16.4 |
| 16 | 技能再装填 versión B | §17 |
| 17 | 驚天動地 ratificada (1/10 hasta 100, 1/5 arriba; no factura en ningún lector) | §13 #3, §13.1, §11.2.3 — precio y candado tal cual; **la forma de la carta (dos tramos: a 100 / a 300) y el suelo de Vida son lectura de la síntesis**, pendientes del usuario (§19 #22, #27); «ningún lector» se acota a los lectores del mod (I11) |
| I1 | El Decreto es `CardType.Skill` con daño en `OnPlay` | §14.3, §14.4, §20.3 |
| I2 | Cap +15 computado adentro, props no-`IsPoweredAttack` | §14.3 (`Unpowered`) |
| I3 | `GaugeDropped` agota a la hermana no jugada | §14.5 |
| I4 | Anti-Purga y Bloqueo de Curación reimplementados LOCALES | **Superado** por decisión del usuario: van a FGOCore v0.1.28, ya commiteados (3b017b4b) y sin publicar (§15 #7-#8, §20.6, §20.10) |
| I5 | Guts condicional = subclase local de `GutsPower` con gate por dealer | §16.2, §15 #11 |
| I6 | La reliquia reinstala la Forma 3 cada combate (flag run-scoped) | §16.2, §11.3 |
| I7 | Postfix `OnEnded` con guard por run-id + `ShouldSave` + personaje local | **Implementado** en `Meta/OlgaProgress.cs` (e1a53f63): `RitsuLibFramework.SubscribeLifecycle<RunEndedEvent>` en vez del postfix; idempotencia por `SerializableRun.StartTime` (campo `LastAwardedRunStart`; `StartTime == 0` no bloquea); gate `run.GameMode == GameMode.Standard` en vez de `RunManager.ShouldSave`; personaje por `run.Players[*].CharacterId == ModelDb.GetId<Olga>()`. Ver §17 y §20.11. *(A confirmar en playtest)*: estabilidad de `StartTime` entre guardados de la misma run y co-op con host no-U-Olga |
| I8 | Limpieza de los overrides de `FgoAttributes` al cerrar combate | §20.8 |
| I9 | Parche 11 verificado y cerrado (`BondRelic` sin ×daño) | §13.2, §19 #5 |
| I10 | 空前絶後: `ModifyHandDraw` absoluto → `max(0, input−2)` | §12.3 #1 |
| I11 | 驚天動地 «no factura»: flag «pago en curso» consultado por todos los lectores | §11.2.3, §13.1, §19 #15 |
| 29 | La conversión se llama 天衣無縫 (Perfección Absoluta EX / Ultimate U EX) | §14.2 |
| 30 | El poder Mal ex-天衣無縫 pasa a Regente del Planeta | §12.3 #3 |
| 31 | Decreto de Silencio → Ultra Manifiesto EX | §12.3 #2 |
| 32 | Nombres definitivos = tabla §4 del juez 3; 中文 *(a confirmar)* antes de crear IDs | §11, §12, §13, §15, §16 (todas las tablas), §20.13 |
| 33 | La invulnerabilidad de 逆光 se llama Invencible, no Anti-Purga | §15 #7, §16.3, §3 [corregido]; semántica fijada en FGOCore v0.1.28 (sólo Ataques enemigos, antes del Bloqueo, máx. 3) |
| 34 | Un solo marcador visible de exposición: Expuesta | §10.1, §11.2, §15 #1, §12 (9 lectoras con A42). **Corregida** la cláusula de reset del parche («`BeforeSideTurnStart` sólo si `participants.Contains(Owner)`»): con ella las lectoras leerían 0 siempre; el marcador se limpia al terminar tu turno (§20.14). Presencia = cualquier pérdida real; contador = procs del Reactor (§10.1) |
| 35 | Keyword Mal con tooltip único y número dinámico | §12 (convenciones y tablas), §15 #4 |
| 36 | Texto del Decreto + keyword con los candados + flavor | §14.3, §14.4, §15 #6 |
| 37 | Tooltips de Amenaza, Humano y Estrella; nunca «Estrella» suelto | §15 #3, #9, #10; §12 (convenciones) |
| 38 | Prohibidos «tier» y «convertir» sueltos; keyword Autoridad carga las reglas | §12 (convenciones), §14.2 |
| 39 | «Retain» = Retener (carta), no Baluarte | §12.3 #7 (cerrado por A39) |
| 40 | Escena de la pareja: encabezado «Firmá el gasto», conversión con marco de Habilidad y arte de documento | §14.5 |
| 41 | Autoridad: un icono; magnitud horneada en el token | §14.2, §15 #2 |
| 42 | Desdén Absoluto ≠ Trono del Observador | §12.2 #1 (cerrado por A42) |
| 43 | Una sola carta crit→NP; ¡Nuevo Récord! con gatillo no-Mordred | §12.1 #14, §12.2 #2 (cerrado por A43) |
| 44 | Las skills llevan rango | §12.3 #1-#2, §13 #3, §14.2, §15 #13-#14 |
| 45 | Bond = CE No. 2401, flavor original, capstone «Pase Libre» | §13 #4, §13.2 |
| 46 | Producción de arte (charaGraphs, command cards, `match-ce-art`) | §20.12 (con dos modelos, no tres: decisión del usuario), §16 |
| 47 | Loc en cinco idiomas, `*词*`, `/+`, auditorías, banter original | §20.13 |
| A39 | Muralla de la Humanidad (Defensa del Storm Border) = Retener la carta | §12.3 #7 |
| A42 | Desdén Absoluto = «fin de turno, si Expuesta Y sin Bloqueo: +20 NP (Protectora +10)» | §12.2 #1 |
| A43 | ¡Nuevo Récord! (ex «Apetito de Autoridad» / Appetite for Authority, el nombre de B sobre el que arbitró el usuario; renombrada por el parche 32) = «inicio de turno, si 50+ Estrellas: +20 NP (Protectora +10)»; una sola crit→NP | §12.2 #2, §12.1 #14, §20.0 |
