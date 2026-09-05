# PANEL U-OLGA — revisión de DIVERSIÓN (2026-09-05)

**Revisión de diversión — Fable 5.1, 2026-09-05. Lente 4 del panel: experiencia de juego. NO manda
sobre balance, implementabilidad ni fidelidad; propone.** Sintetiza dos informes de playtest en papel
(un veterano de StS1/2 que la prueba por primera vez y un jugador de FGO JP) contra el pool definitivo.

Material juzgado: [`DESIGN-UOLGA.md`](DESIGN-UOLGA.md) §0-§21 (ley + pool definitivo),
[B](PANEL-UOLGA-B-CAZA.md) con su §9, los tres veredictos
([balance](PANEL-UOLGA-VEREDICTO-BALANCE.md) · [implementación](PANEL-UOLGA-VEREDICTO-IMPLEMENTACION.md)
· [fidelidad](PANEL-UOLGA-VEREDICTO-FIDELIDAD.md)), [`DECISIONS.md`](DECISIONS.md), la skill
`sts2-deckbuilder-design` + `review-rubric.md`; para calibrar «qué se siente bien» en este roster,
Kagetora ([diseño](DESIGN-KAGETORA.md) + [V2](REDESIGN-KAGETORA-V2.md)), [Gilgamesh](DESIGN-GILGAMESH.md)
y [Astolfo](DESIGN-ASTOLFO.md); 14 cartas vanilla decompiladas (Bash, Pommel Strike, Anger, Bludgeon,
Impervious, Clash, Rampage, Body Slam, Inflame, Headbutt, True Grit, Capture Spirit, Perfected Strike,
Whirlwind) para el tempo base; y **el código real del árbol** (`UOlgaMarieBeast/UOlgaMarieBeastCode/`:
`Decree.cs`, `Conversion.cs`, `NoblePhantasm.cs`, `AuthorityPower.cs`, `MainFile.cs`, `Guardian.cs`,
`GuardianGutsPower.cs`, `ExposedPower.cs`, `ThreatMarking.cs`, los tres lotes de cartas, `IdentityRelics.cs`,
`PoolRelics.cs`, `EarthShatteringCommand.cs`, la loc `esp`) más `FGOCore/FGOCoreCode/GutsPower.cs`,
`Stars/Criticals.cs` y `Stars/CritStarsPower.cs`. Todo lo cerrado (balance, nombres, implementabilidad)
se respeta; donde una propuesta lo roza, se dice con el número de parche o la decisión del usuario.

Cuatro hechos del código que los dos informes confirmaron y que cambian la sensación respecto del doc:

1. **El primer Decreto llega en el mismo turno de la conversión** (`Authority.Open` → `DeliverDecree` si
   el bit `DecreeDelivered` está en 0). El doc §14.2 dice «turno siguiente». Ratificar el código.
2. **Te levantás con 1 de Vida** (`GutsPower.Floor` = 1; ningún `IGutsFloorBooster` en el pool; el Bond
   Nv10 cura 10 encima). §15 #11 lo deja explícitamente abierto.
3. **El crítico a 50★ es auto-gasto en el PRIMER Ataque elegible** (`CriticalResolverPower.BeforeCardPlayed`,
   sin gate por turno): no hay opción, sólo orden de cartas.
4. **El Decreto imprime sólo la base horneada** (`Bake` escribe `Damage.BaseValue`; Delegada, Anexo,
   Fuerza y el append se suman en `TotalDamage()` y el `DamageVar` es `Unpowered`, así que el preview no
   los ve); **la conversión imprime constantes** (`ChargeCost`/`PerCharge`/`MaxCharges`) y **el tooltip de
   Autoridad no imprime `TurnsLeft` ni `Tier`** (texto estático «durante 5 turnos»).

## 1. Veredicto

**¿Es divertido jugar el pool actual? Sí en un hilo, no en los otros dos.** El hilo NP/presupuesto ya es
propio y bueno: la NP que premia limpiar pasto (150 de sala en el Acto 1), el Decreto gratis que sobrevive a
cualquier strip, y la banca 200-250 → conversión en jefes largos producen las únicas decisiones reales que
los dos playtests encontraron (tres en siete turnos contra Lagavulin, todas del hilo NP). El hilo de
**exposición** —el que la frase de identidad vende («cobra con el cuerpo»)— no produce decisiones: en el
Acto 1 el Reactor es el 18 % del ingreso y contra un jefe con turnos de sueño el 6 %; Expuesta es «el
enemigo atacó», y con Defensas de 5 contra golpes de 12-19 no bloquear es trivialmente correcto. Peor:
tres piezas propias se anulan entre sí (Guardia da Bloqueo, Desdén exige no tenerlo, Garantía apaga el
Reactor en tu mejor turno; Desdén disparó 0 veces en 10 turnos entre dos escenarios). Y el **clímax**
—la Protectora— es, tal como está, un ataúd con animación: 1 de Vida, 1 Invencible, −10 Vida máx.,
poderes perdidos, ningún Decreto que firmar; nadie draftea los 10 riders «como Protectora» porque nadie
planea llegar ahí. Encima, la pareja a 100 es una elección falsa (a 100 la conversión nunca gana) y el
Decreto es un click sin agencia. **Hoy se siente como un Arts-battery con dos botones muy buenos y un
tercer acto que es texto.** Con cinco cambios (Decreto con elección, Alzarse jugable, exposición por
contador, Cálculo Correcto con dial, UI del presupuesto) el mismo pool sube un punto en agencia, densidad
y frustración inversa sin mover un número del pico §18.

| Dimensión | Nota | Por qué (evidencia) |
|---|:-:|---|
| Agencia | **3** | Controlás orden, disparar/bancar/convertir y el orden 0⚡ vs auto-crítico. No controlás la exposición (la decide la intención enemiga), el Guts (lo decide morir) ni el Decreto (siempre se juega) |
| Tempo | **3** | NP a 100 en T2-T3 del Acto 1, conversión que paga en T+1: bien. Contra dormidos/cargadores esperás turnos enteros a que «pase algo» |
| Densidad de decisiones | **2** | Acto 1: ~0,5 reales por turno. Jefe: ~1,5 en turnos de banca, 0 en turnos de Decreto. Todas del hilo NP |
| Claridad en mano | **2** | Expuesta y los glows funcionan; en contra: auto-crítico sin aviso, la conversión imprime constantes, el Decreto imprime la base sin los bonos, reloj de Autoridad invisible, 16 conceptos rastreables (cadena Mal → Protectora → Alzarse = tres hovers) |
| Picos de emoción | **3** | NP contra tres Humanos = 150 en el Acto 1 (4); el primer Decreto de 40 con Bloqueo encima (4); el Alzarse (2: tres segundos de espectáculo y después terror) |
| Variedad de builds | **2** | Dos líneas reales (bombardera de pasto / bancar y decretar) que son el mismo mazo Arts. Estrellas es un espejo, no una build. Protectora y co-op: 14 cartas con medio texto muerto en solitario |
| Fantasía en mano | **3** | La pareja y el Decreto SON la Directora; el cuerpo del mazo con nombres de voz es un motor competente que sin la pareja juega como «Siegfried de 70 HP» |
| Ganas de volver | **3** | Appends, F3 irreversible y dos líneas; resta que el Decreto es siempre el mismo objeto y la conversión a 100 nunca vale |
| Onboarding | **2** | 16 conceptos; la Habilidad que pega; dos doradas donde una es trampa; el «dial» se aprende solo en la sala 2 |

## 2. Lo que YA funciona (no tocar)

- **Planet Olga Marie contra pasto.** Escenario (a) Mawler T2: 5 × (7 + 3 Humano + 1) = 55 → kill en T2
  con 2⚡; sala de tres Humanos = 150. Es el primer «wow» del personaje y nadie más del roster lo tiene.
- **El Decreto inmediato con Retener** (código, no doc): el primer token llega en el acto y no se pudre.
  El «wow» de (d) T5 es un Decreto de 40 gratis con 20 de Bloqueo de Garantía encima.
- **La banca 200-250 → conversión en jefes largos.** (d) T2/T3/T5: las tres decisiones buenas de los siete
  turnos (bancar/disparar/convertir; Confiscación robo vs cruzar; convertir a 230 vs esperar 250 vs NP).
- **El Guts gateado por atacante y «morir sin Amenaza es morir».** Fidelidad y tensión en la misma regla.
- **Expuesta con contador + el Reactor parpadeando.** Como LECTURA funciona: «me pegan y cobro» se ve.
- **La escena de la pareja** (documento vs command card, encabezado «Firma el gasto») y la hermana que se
  agota al jugar una (`ExhaustSister` en `OnPlay`).
- **Los nombres de línea de voz** («Nada Mal, Nada Mal» al pegar, «Maná Tan Bien Guardado» al vaciar):
  fan service correcto, no meme. Voto de la lente: dejarlos (watch-list §19 #11).
- **Las cartas con reloj, riesgo o elección**: Tres, Dos, Uno; Marine Judgment (bancar vs firmar); Una
  Billonésima Parte; Sin Precedentes EX; Conmoción de Cielo y Tierra (precio en Vida que no factura);
  Orden de Confiscación (el mejor 0⚡ del pool: a 90 NP es una decisión de verdad).

## 3. Problemas de diversión, deduplicados y rankeados

| # | Problema | Evidencia | A quién le pega | Severidad |
|---|---|---|---|:-:|
| D1 | **La pareja a 100 es una elección falsa.** A 100 la conversión (2 × 20 a un objetivo en dos turnos) nunca gana a la NP (35-50 AoE ya); las dos doradas entran con «Firma el gasto» como si hubiera elección. La decisión real (disparar a 100 o bancar a 200-250 y convertir) no está impresa en ninguna carta, y bancar para la NP es un chiste (+1 por impacto cada 100). El doc dice «el 300 le pertenece al NP»; en la mesa, **la NP es un botón de 100 y todo lo que hay arriba le pertenece a la conversión** | (a) Mawler T2, (b) T2, (d) T2; §14.3 | los dos | **ALTA** |
| D2 | **El Decreto es un click sin agencia ni ceremonia.** 0⚡, Retener, un objeto único; retener no rinde nada; siempre se juega en el acto. «No se firma, se descarga»: una Shiv de 20 con arte de command card | (d) T5-T7; `Decree.cs` | los dos | **ALTA** |
| D3 | **Levantarse como Protectora es una sentencia.** 1 de Vida, 1 Invencible (sólo Ataques), −10 Vida máx., poderes Mal perdidos, ningún Decreto si no convertiste antes; Contraluz +2 en dos Busters. Entrás al Acto 2 con 60 de máximo y 1 de Vida. Consecuencia: 10 riders «como Protectora» que nadie draftea; la línea Mal se vive como aversión a la pérdida («tengo cuatro Poderes que se evaporan si me dejo matar») | (e) T4-T5; (c) del fan; `Guardian.Rise`, `GutsPower.Floor` | los dos | **ALTA** |
| D4 | **La exposición no es una decisión del jugador y sus propias cartas se anulan.** Defensas de 5 contra 12-19: no bloquear es trivial; a 21 de Vida bloquear es trivial; la banda de dial es de 1-2 puntos. Expuesta ≈ «el enemigo atacó» → 9 lectoras binarias con varianza puesta por el enemigo. Guardia a Desgano da Bloqueo y Desdén exige no tenerlo; Garantía (Bloqueo al convertir) apagó Reactor y Desdén en el turno de la jugada más fuerte. **Desdén: 0 disparos en 10 turnos** ((b)+(d)). Cálculo Correcto se lee como un Defend malo: la tesis está en el nombre, no en la carta (watch-list #6 confirmado en papel) | (a) todas las salas, (b) T1-T2, (d) T5; §11.1 | los dos | **ALTA** |
| D5 | **El auto-crítico a 50★ vuelve trampa a los espejos y pelea con ¡Nuevo Récord!.** Con 50★ y un Ataque jugado primero, el motor se come las estrellas (valen ~5-12 de daño) y perdés el Mandato Menor (50 NP ≈ 17-25). ¡Nuevo Récord! («50+★ al inicio») exige terminar el turno anterior sin atacar o con una Quick. Las estrellas desbordan (40★ tirados en (b) T3; 30★ nunca usados en (d)) | (b) T3, (d) T6; `Criticals.cs`; A43 | los dos | MEDIA |
| D6 | **Los Mal y el Reactor se apagan contra enemigos que no atacan cada turno.** Lagavulin 3 turnos dormida, Mawler Roar, Vantom Prepare, Slime Sticky: la válvula son dos poco comunes (Zona, Manipulación) | (d) T1-T3; watch-list #3 | veterano | MEDIA |
| D7 | **La conversión, el Decreto y la Autoridad no muestran lo que compran.** Cada evaluación es «230/50 = 4, 10 + 23 = 30, +10 Delegada» de cabeza; el Decreto imprime 20 y pega 45; el append +3/+6 es invisible; el reloj de 5 turnos no se ve y el Decreto retenido se evapora en silencio (`Close` con `skipVisuals`) | (d) T2/T5; `Conversion.cs`, `Decree.Bake`, loc `AUTHORITY_POWER` | los dos | MEDIA (UI) |
| D8 | **«Cazar» no es cazar: Amenaza = tipo de sala.** `MarkAsync` marca a TODOS los enemigos del jefe/élite; «contra Amenaza» = Kawanakajima (+8 vs Élite/Jefe). En pasillos Grand Order tiene el glow apagado desde T1. Presupuesto Total (+100 en jefe) es el único rider que se siente | `ThreatMarking.cs`; (b) T1 | los dos (el veterano lo declara no grave) | MEDIA-BAJA |
| D9 | **Ultimate U es neutro en daño total** (÷2 por objetivo): contra 2 enemigos, 20 → 10+10. La firma de la F3 no se siente | `AreaDecree`; §14.3 | fan | MEDIA |
| D10 | **La línea Mal no tiene fantasía positiva.** Seis Poderes que son ramp buenísimo pero nada «hace algo de Bestia»: no hay lector de «poderes Mal en juego»; los modos disminuidos son «10 menos» (etiqueta de advertencia, no cambio de naturaleza) | (d) del fan; §12.2-§12.3 | fan | MEDIA |
| D11 | **Cartas gemelas y relleno sin decisión.** Oficina de la Directora = Línea de Contención (6 Bloqueo +10★ → 9/+20★, dos IDs una carta); Marine Satellite < Quick básica (criticar = −30★ por 7,5 de daño); Evacuación de Personal sin lectura ni escritura; Puesto de la Protectora y Segunda Línea muertas hasta una F3 que puede no llegar; Trámite/Salen Estrellas son clicks | §12.1-§12.2; (b), (d) | los dos | BAJA-MEDIA |
| D12 | **Ruido de UX en el pico.** La pareja se manifiesta sobre el cadáver del último enemigo ((a) sala 2 T3). Al bajar de 100 por un espejo sin jugar ninguna, `DisarmAndExhaustSister` sólo desarma el marcador: dos doradas grises con Retener ocupan la mano hasta re-cruzar (el doc §14.5 manda agotarlas y re-armar; el código no lo hace) | `MainFile.cs` | los dos | BAJA |
| D13 | **Appends invisibles y evento que puede no aparecer.** Tres de cinco no se ven en combate; `DirectorateReport` vive sólo en el pool del Acto 1: podés ganar un punto y no poder gastarlo en toda la run siguiente *(depende de cómo elija BaseLib entre eventos custom, a confirmar)* | `DirectorateReport.cs`, `Decree.Bake` | fan | BAJA |

## 4. Propuestas concretas, rankeadas por impacto÷esfuerzo

Niveles: **(A)** cambio de carta que no toca balance ni estructura (texto de decisión, timing, rider);
**(B)** necesita re-correr al juez de balance; **(C)** estructural (pareja, Decreto, Alzarse) — decide el
usuario. Riesgo de balance medido contra el pico §18 (215 línea Mal / 207 Protectora / esquina 236-245)
y las denominaciones 10/20/30/50/100. Los textos van en el shorthand de diseño del doc (voseo); la loc
`esp` sigue en tuteo (§12). Esfuerzo contra el código ya escrito.

### P1 (C) — Decreto con elección: «daño o Bloqueo» — resuelve D1, D2, D4

**Cartas:** `Decree`, `AreaDecree`; reliquia `PerformanceBond` (Garantía de Cumplimiento).

- ACTUAL — Decreto: «Agotar. Inflige !D! de daño, más tus bonos al Decreto, máx. 15. No es un Ataque.»
  Protectora: «… a TODOS los enemigos, la mitad cada uno, entero si está solo.»
- PROPUESTO — **Decreto**: «Agotar. Elegí: inflige !D! de daño a un enemigo, **o** ganás !D! de Bloqueo.
  No es un Ataque.» (`!D!` = base + bonos, ver P4). **Como Protectora**: «… daño a TODOS (la mitad cada
  uno, entero si está solo), o !D! de Bloqueo entero.» Flavor intacto: «La Directora no ataca. Firma.»
- ACTUAL — Garantía de Cumplimiento: «Al convertir: 5 Bloqueo por carga (máx. 25).»
- PROPUESTO — Garantía de Cumplimiento: «Al convertir en Autoridad: **+10★ por carga (máx. 50)**.» La
  reliquia que premia convertir deja de apagar el Reactor y arma el crítico del turno.

**Qué resuelve:** la conversión a 100 pasa a ser la respuesta *bajo presión* (dos partidas de 20 que
podés firmar como defensa) y la NP la respuesta contra sala Humana: dos contextos, dos firmas, la pareja
deja de mentir. Cada Decreto es una decisión por turno («la Directora firma un presupuesto de ataque o de
defensa») y esa decisión **muerde al Reactor**: firmar Bloqueo = no cobrar. Es el dial de exposición
puesto en la mano del jugador, no en la intención del enemigo.

**Riesgo de balance:** el pico §18 no cambia (el Decreto en modo daño sigue siendo 45). Techo defensivo:
conversión a 250 = 5 Decretos de 30 de Bloqueo en 5 turnos, 0⚡ — con Storm Border (18) + Defensa (5) son
53 de Bloqueo en un turno con 3⚡, en la banda de la comprobación de saturación de Kagetora V2 (51 con 4⚡).
Se autolimita: bloquear con Decretos apaga el ingreso del Reactor y por lo tanto la próxima conversión.
**Knob** si el modo Bloqueo domina: «!D!/2 de Bloqueo» (propuesta del veterano). Garantía a +10★/carga:
a 250 son 50★ = un crítico; el pico §18 ya asume 100★ en banco, no lo mueve.

**Roza:** **acta §2, letra** («una ráfaga de ataques extra que ejecuta ella misma»: el modo Bloqueo no es
un ataque; la mecánica sigue siendo un token único que nace del medidor, con la misma magnitud) — **lo
decide el usuario**; parche 36 (texto del Decreto); parche 13 (Garantía reemplazó a Fragmento de Cáldeas
*como Bloqueo*: cambia el pago, no la razón del parche). Reconciliación con la letra del acta: el Bloqueo
de la Directora es «ataque preventivo»: firma un presupuesto de defensa. Si el usuario quiere conservar
la letra, la alternativa es **P1-alt** abajo.

**Esfuerzo:** medio. Patrón existente: `CardSelectCmd.FromChooseACardScreen` con dos cartas-opción
`CardRarity.Event` (`KagetoraLancer/.../RareCards.cs:285`, `ChooseHeaven/Chest/Feet`); dos IDs nuevos
(no congelados, §9); `AreaDecree` con el mismo selector; loc ×5. Garantía: cambiar `GainBlock` por
`CritStars.Gain` en `AfterAuthorityOpened`, una línea.

**P1-alt (B/C, si la letra del acta §2 manda):** «Desatado: por cada 100 de Carga consumida por encima
del mínimo, **1 carga de Autoridad**» (a 200: la ráfaga AoE y un Decreto de 30 mañana; a 300: dos). Hace
que bancar tenga sentido para las dos cartas. Pico §18: el Decreto del turno pico viene de la conversión
previa y la entrega es 1/turno (`DecreeDelivered`), así que el turno no cambia; el sostenido sube y hay
que re-correr balance. Roza el **parche 12** (fórmula dictada de Desatado: +1 por impacto cada 100). No
arregla D2 (el Decreto sigue siendo un click).

### P2 (C) — Un Alzarse que sea línea y no consuelo — resuelve D3

**Piezas:** `ManaReactorCore` / `OriginalOutput` (implementan `IGutsFloorBooster`), `Guardian.Rise`,
`characters.json` (`eventDeathPrevention`), tooltip `GUARDIAN_GUTS_POWER`.

- ACTUAL: te levantás con 1 de Vida (piso de `GutsPower`), 1 Invencible, +30 NP, Contraluz 3 turnos,
  −10 Vida máx., sin Mal; ningún Decreto si no había Autoridad. Banter: «¿Muerta? Por favor. Todavía no
  firmé el informe.» (voz de Bestia).
- PROPUESTO (tres piezas, aplicables por separado):
  1. **Piso 10**: el Reactor y su Ancient implementan `IGutsFloorBooster.ImproveFloor(base) => max(base, 10)`.
     Con el Bond Nv10 encima, 20. Denominación 10. §15 #11 dice explícitamente que ningún juez fijó la
     Vida al levantarte.
  2. **Decreto de emergencia**: al levantarte llega a la mano UN `AreaDecree` horneado a Carga 100
     (20 de daño: entero si el enemigo es único, la mitad por objetivo si no; con P1, o 20 de Bloqueo).
     Es el Extra Attack en área de 人理の防人, canon literal. Se entrega fuera del 1/turno de Autoridad
     porque no es Autoridad (no abre ventana, no consume carga); si ya había un Decreto en mano, igual.
  3. **Banter del rise en registro F3**, no F1: «…Está bien. Me hago responsable. De ustedes, de esto,
     de todo.» (watch-list §19 #10, frase original, no transcripción). Tooltip del Alzarse: «sobrevives
     con 10 de Vida».

**Qué resuelve:** convierte el martirio en línea jugable (dos-tres turnos de margen, no uno) y le da al
clímax algo que firmar en el acto. Es lo que hace que los 10 riders «como Protectora» se drafteen.

**Riesgo de balance:** +20 de daño (o Bloqueo) una vez por run; irrelevante para §18. **Sube la pesca del
Guts** (watch-list §19 #4): los knobs ya escritos (Planta Atómica apagada el primer turno, Contraluz
3 → 2) quedan armados; el piso 10 es el número conservador — 20 (⅓ de 60, propuesta del veterano) sólo
si el playtest sigue diciendo «ataúd».

**Roza:** acta §3 (agrega un ítem a la lista de 逆光: «algo de NP» + un Decreto); §15 #11 (abierto);
no toca el candado «1 token por turno» del acta §2 porque no pasa por `Authority`.

**Esfuerzo:** chico (1: cuatro líneas; 3: loc) + medio (2: `state.CreateCard<AreaDecree>` + `Bake(100)` +
`ManifestToHand` en `Guardian.Rise`; sólo si `HittableEnemies.Any(!IsDead)`).

### P3 (C + A) — La exposición se lee por CONTADOR, no por presencia — resuelve D4

**Cartas:** Desdén Absoluto (`UtterDisdainPower`) [C, roza A42]; Redistribución Total, Parte de Batalla
[A]. Las lectoras de ★ (Nada Mal, Mi Estrella, Guardia a Desgano) **conservan la presencia**: leer el
contador con +5★ rompe las denominaciones y +10★ por Expuesta en una común Buster sería Quick+.

- ACTUAL — Desdén Absoluto: «Al final de tu turno, si estás Expuesta **y no tenés Bloqueo**: +!N! NP.
  Mal 20 (Protectora 10); mejora 30 (20).»
- PROPUESTO — Desdén Absoluto: «Al final de tu turno: **+10 de Carga NP por cada Expuesta**, máx. !N!.
  Mal: máx. 30 (Protectora 20). Mejora: +20 por Expuesta, máx. 40 (Protectora 30).» Un número dinámico
  por forma (parche 35 respetado: `Amount` = el tope; el por-proc es constante).
- ACTUAL — Redistribución Total: «+30 NP; si estás Expuesta: +50 en su lugar (mejora +50 / +70).»
- PROPUESTO: «+30 NP, **+10 por cada Expuesta** (máx. +30). Mejora: +50, +10 por Expuesta.»
- ACTUAL — Parte de Batalla (0⚡): «Si estás Expuesta: +20 NP y +10★ (mejora +30 / +20).»
- PROPUESTO: «Si estás Expuesta: **+10 NP por cada Expuesta** y +10★. Mejora: +10 por Expuesta y +20★.»

**Qué resuelve:** bloquear un golpe de tres deja 2: el Bloqueo pasa a tener gradiente y el multi-hit
(Byrdonis Peck 3×3, Chomper, Disembowel 9×2) se vuelve la sala donde QUERÉS exponerte —la caza tiene
un mapa que no es «élite/jefe». Desdén deja de depender del Bloqueo (la cláusula que la mató en la mesa:
0/10 turnos), escala con el multi-hit, y sigue sin ser el Trono del Observador de Gil (que es «sin
Bloqueo → ★ y NP fijos»).

**Riesgo de balance:** Desdén a 1 proc rinde 10 (hoy 20) y a 3 procs 30 (hoy 20): techo pasivo §11.2
+10 sobre los 130 teóricos, nada. Redistribución a 3 procs = 60 (hoy 50). Parte de Batalla a 3 procs =
30 NP + 10★ por 0⚡ (hoy 20 + 10): es un 0⚡ con Agotar implícito por condición (una vez por turno enemigo
de 3 golpes); en banda con Trámite Urgente+. Ninguno toca §18.

**Roza:** **A42 (decisión del usuario del 2026-09-04)** fijó «Expuesta Y sin Bloqueo». Lo digo claro: la
cláusula «sin Bloqueo» es la que la deja en 0 disparos y la que la enfrenta con Guardia a Desgano y con
Garantía. Propongo conservar la banda de magnitud 20-30 de A42 y cambiar el predicado. **Reconciliación si
A42 se sostiene tal cual:** al menos reemplazar «no tenés Bloqueo» por «Expuesta 2 o más» (dos golpes
pasaron: te expusiste de verdad) — quita la anti-sinergia con el Bloqueo sin abrir el contador.
Redistribución y Parte de Batalla no rozan nada (parche 34 fija «presencia = perdiste Vida» para
Protocolo/Custodia, no para éstas).

**Esfuerzo:** chico. `ExposedPower.Amount` ya es el contador (tope 3); las tres cartas cambian una
multiplicación en `OnPlay`/`AfterSideTurnEnd`; loc ×5.

### P4 (A) — La UI del presupuesto: que la carta diga lo que compra — resuelve D7, D12

Cinco arreglos independientes, todos UI/UX, ninguno toca un número:

1. **La conversión imprime en vivo**: «Convertí TODA tu Carga NP en **!Charges! Decretos de !Damage!**»
   con `DynamicVar` calculadas del medidor actual (patrón `CalculatedDamageVar`/`CalculationBaseVar` de
   `PerfectedStrike`/`BodySlam`; `ChargesFor(tier)` y `BaseDamage(tier)` ya existen). Compatible con los
   parches 38/41 (la keyword sigue cargando las reglas; sólo cambia lo que el número muestra).
2. **El Decreto imprime el TOTAL**: `!D!` = base horneada + `min(15, bonos)` + append, vía
   `CalculationBaseVar(base) + ExtraDamageVar(1) × (BonusDamage() + AppendBonus())`. Así el append
   +3/+6 se ve (D13) y el jugador deja de sumar 20 + 10 + 10 + 3 de cabeza.
3. **El tooltip de Autoridad imprime el reloj**: «Cargas: !Amount!. Quedan **!Turns!** turnos. Tus
   Decretos pegan **!Magnitude!**.» vía `IAddDumbVariablesToPowerDescription` de BaseLib (precedente
   Kagetora V2 §4.2). Y en la keyword Decreto: «Se agota cuando cierra tu Autoridad.»
4. **Sin manifestación sobre el cadáver**: `ManifestPair` retorna si `HittableEnemies` no tiene vivos
   (la pareja llega al combate siguiente por el cruce normal: `OlgaNpManifestedPower` es `IResourcePower`
   y muere con el `CombatState`; verificar que el marcador no quede armado).
5. **Mano sucia gris**: realinear `DisarmAndExhaustSister` al doc §14.5 (agotar TODA carta de la pareja
   viva y re-armar el marcador). Vender la pareja por 50★ con Informe de Daños pasa a ser una decisión
   consciente, no dos cartas muertas con Retener.

**Roza:** nada (parches 38/41 se cumplen mejor). **Esfuerzo:** chico (3, 4, 5) a medio (1, 2).

### P5 (A) — Cálculo Correcto contiene su tesis — resuelve D4 (mazo inicial)

**Carta:** `TheCalculationChecksOut` (+ dos cartas-opción Event, IDs nuevos no congelados).

- ACTUAL: «4 Bloqueo, +10 Carga NP (mejora 6, +20).»
- PROPUESTO: «**Elegí**: 5 de Bloqueo, **o** 2 de Bloqueo y +20 de Carga NP. (Mejora: 8 de Bloqueo, o
  4 de Bloqueo y +30.)» Glow en las dos opciones.

**Qué resuelve:** el dial «dejar pasar 1» que el jugador hoy descubre solo en la sala 2 está en una
carta desde T1, con las dos mitades visibles. Contra multi-hit es una decisión de verdad (5 tapa el
primer golpe entero y no cobra; 2 deja pasar y cobra). Resuelve la watch-list §19 #6 en vez de medirla.

**Riesgo de balance:** opción A = un Defend; opción B = 2 Bloqueo + 20 NP (hoy 4 + 10: misma banda,
desplazada a NP). La cuenta de T1 de §11.1 (Arts+Arts+Buster = 60 → ~80) no la incluye. Sin efecto en §18.

**Roza:** parche 1 (B íntegra: B la tenía en 4/+10, ningún juez fijó ese número). **Esfuerzo:** medio
(mismo patrón `FromChooseACardScreen` que P1; si P1 entra, el selector se comparte).

**Descartada la variante «Bloqueo = próxima intención −1»** (veteran P8): la carta hace el cálculo POR
el jugador (menos decisión, no más) y multi-hit o intenciones ocultas la vuelven ilegible.

### P6 (A) — Válvula común para el turno muerto — resuelve D6

**Cartas:** Trámite Urgente (`UrgentPaperwork`), Salen Estrellas (`StarsAreComingOut`).

- ACTUAL: «0⚡, Agotar. +20 NP» / «+20★» (mejora +30).
- PROPUESTO: «0⚡, Agotar. +20 NP; **si ningún enemigo tiene intención de Ataque: +20 más**.» (mejora +30
  / +30 más). Espejo exacto en Salen Estrellas con ★. Glow = `!CommonGlow.AnyAttackIntent`.

**Qué resuelve:** dos clicks gratis pasan a ser la válvula común del motor apagado (Lagavulin dormida,
Vantom Prepare, Mawler Roar): el turno en que el Reactor produce 0 se cobra en presupuesto. El pool ya lee
intención (¡No Te Muevas!), así que no es un concepto nuevo. Watch-list §19 #3 gana una válvula común
antes de tener que agrandar Zona de Exclusión.

**Riesgo de balance:** +40 NP por 0⚡ con Agotar, una sola vez, sólo en turnos sin Ataque enemigo
(Requisitoria da +50 por 1⚡ Agotar). Se conserva **Agotar** a propósito: un 0⚡ repetible con valor neto
es la bandera roja de la rúbrica y la regla E5 de Kagetora V2 (la versión sin Agotar del veterano se
descarta). Sin efecto en §18.

**Roza:** nada (Trámite y Salen Estrellas son de B sin parche). **Esfuerzo:** chico.

### P7 (B) — Regla de personaje: «U-Olga sólo critica con Buster» + Marine Satellite — resuelve D5, D11

**Piezas:** un `ICriticalAccessRule` (patrón E6 de Kagetora V2, `DoctrinePower`) en un power oculto de
personaje o en la starter *(a confirmar que `Listeners.Of<ICriticalAccessRule>` vea reliquias: el
comentario de `Listeners.cs` lista `IGutsFloorBooster` en relics)*; `CanSpendCritical(card) => card is
ICommandTyped { CommandType: Buster } || Crítico Listo > 0`. `MarineSatellite`.

- ACTUAL: el auto-gasto de 50★ lo cobra el primer Ataque elegible (Arts y Quick incluidas).
- PROPUESTO: **sólo los Ataques Buster gastan 50★** (Crítico Listo de Apuntar y Derribar sigue valiendo
  para cualquier Ataque, como en Kagetora). §10.1: «50★ por Ataque **Buster**».
- ACTUAL — Marine Satellite: «5 daño; si es Crítico: +20★ (mejora 8, +30★).»
- PROPUESTO — Marine Satellite: «5 daño, +10★; **si ya criticaste este turno: +20★ más**.» (mejora 8,
  +20/+30). «El satélite sigue al cañón»: un Buster crítico gasta 50, la Quick devuelve 30 (reembolso
  parcial, patrón «La Victoria Está en los Pies» de Kagetora, que devuelve 20).

**Qué resuelve:** las Arts y Quick jugadas primero ya no roban el banco (Mandato Menor y Reasignación se
juegan sin trampa de orden); los blancos naturales del crítico (Nada Mal, Bunker Horn, Nuevo Accesorio,
Llamarada, La Medalla) SON Buster; el crítico se vuelve la firma de los golpes pesados, coherente con la NP
Buster, Contraluz (Buster +2) y Cabeza de la Casa (Buster +1). **Y ¡Nuevo Récord! deja de pelear con el
motor sin tocar A43**: un turno de Arts/Quick conserva los 50★ al inicio del siguiente.

**Riesgo de balance:** el pico §18 no cambia (sus dos críticos son Nuevo Accesorio y Nada Mal, Busters).
Olga Cutter y U.F.O. (Quick multi-hit) pierden el crítico: los anti-Buffer son menos punzantes (U.F.O.
crítico era 13,5; queda 9) — aceptable, y la esquina §18.3 se aleja. El banco desborda MÁS (Quick/Arts
no gastan) → los sumideros (Mandato, Reasignación, Informe, Marine Satellite nueva) pesan más; medir la
pérdida por tope 100★ (watch-list #26). Necesita al juez de balance para la economía de ★, no para el pico.

**Roza:** §10.1 (texto de la regla del crítico); Marine Satellite es de B sin parche. **Esfuerzo:** chico
(una regla pura + un bit de turno `CriticalUsedThisTurn` marcado desde `ICriticalConsumedListener`, offset
libre 12 de `OlgaTurnBits`).

**Si el usuario rechaza la regla**, ¡Nuevo Récord! necesita otro gatillo y eso roza A43: la reserva es
la del fan («al inicio de tu turno, si tenés más ★ que al inicio de tu turno anterior: +20 NP» — es
literalmente «nuevo récord»); la del veterano (cobrar y gastar 20★) se descarta porque convierte el
premio a bancar en un impuesto.

### P8 (A) — Riders de Protectora con una mitad viva — resuelve D3 (draft), D11

**Cartas:** Segunda Línea, Puesto de la Protectora (`SentinelsPost`), Evacuación de Personal.

- ACTUAL — Segunda Línea: «8 Bloqueo; como Protectora: 12 (mejora 11 / 16).»
- PROPUESTO: «8 Bloqueo; **en un combate con una Amenaza o como Protectora**: 12.» (11 / 16)
- ACTUAL — Puesto: «Al final de tu turno: +2 Bloqueo; como Protectora: +5 (mejora +4 / +8).»
- PROPUESTO: «Al final de tu turno: +2 Bloqueo; **en un combate con una Amenaza o como Protectora**: +5.»
- ACTUAL — Evacuación de Personal: «10 Bloqueo (mejora 14).»
- PROPUESTO: «10 Bloqueo; **en un combate con una Amenaza**: 14.» (14 / 18) — «evacuás al personal cuando
  hay amenaza»; conecta la única carta sin recurso con el mapa.

**Qué resuelve:** se draftean por la mitad viva (el élite/jefe, que es donde el Guts está armado y donde
la exposición pesa) y la F3 las vuelve permanentes. Dos números, una condición con «o»: nada de tres
niveles impresos (descartado por legibilidad, parche 35).

**Riesgo de balance:** defensa +4/+3 en salas de Amenaza; no toca §18 ni la saturación defensiva (53 con
3⚡ en P1). **Roza:** nada (números de B sin parche). **Esfuerzo:** chico (`ThreatPresent` ya existe en
`OlgaCard`).

### P9 (A) — Las gemelas — resuelve D11

- Oficina de la Directora (`DirectorsOffice`): ACTUAL «6 Bloqueo, +10★ (9 / +20★)» = Línea de Contención.
  PROPUESTO: «6 Bloqueo, **Retener**, +10★» (9 / +20★). «La única sala que no se abre: se queda en tu
  mano» (Bond CE: 「所長室以外はフリーパス」). Un Bloqueo que se guarda para el turno del pico, y con P1/P3
  un Bloqueo que ELEGÍS cuándo poner: es el dial en una común.
- Marine Satellite: ver P7.

**Riesgo:** Retener en una defensa de 6 (Coraza de Seis Placas de Kagetora es 6 Retain común). Nada en
§18. **Roza:** parche 1 (B íntegra). **Esfuerzo:** chico.

### P10 (B) — Un payoff Mal que sea Bestia — resuelve D10

**Carta:** Asimilación Planetaria (`PlanetaryAssimilation`, rara Buster área 2⚡; NO es Mal).

- ACTUAL: «12 a TODOS; contra atributo Humano: +4 (mejora 16, +6).»
- PROPUESTO: «12 a TODOS; **+2 a TODOS por cada poder Mal que tengas en juego (máx. +6)**; contra
  atributo Humano: +4. Como Protectora: sin el bono Mal.» (mejora 16, máx. +6, +6)

**Qué resuelve:** cuanto más Bestia sos, más planeta asimilás; levantarte lo tira todo. La línea Mal
gana un lector positivo (hoy no hay ninguno) sin agregar una carta al conteo 68.

**Riesgo de balance:** sólo la línea AoE: con 3 Mal contra Humanos, 22 AoE por 2⚡ (28 mejorada; ×1,5
crítica = 42 AoE) — exige tres Poderes montados y sala común; el pico a objetivo único de §18 no la
usa. Que balance mire la esquina «3 Mal + Humano + crítico» contra Cañón Presidencial (9 AoE 2⚡).

**Roza:** parche 1 (B íntegra). **Esfuerzo:** chico (`GetPowerInstances<PowerModel>().OfType<IMalPower>().Count()`).

### P11 (B) — Ultimate U: la Amenaza recibe el Decreto entero — resuelve D9

**Carta:** `AreaDecree`.

- ACTUAL: «a TODOS los enemigos, la mitad cada uno, entero si está solo.»
- PROPUESTO: «a TODOS los enemigos: **entero a la Amenaza**, la mitad a los demás (entero si está solo).»

**Qué resuelve:** contra jefe + adds la Protectora decreta contra la Amenaza (20 al jefe, 10 a cada add)
y el Decreto AoE deja de ser neutro. **Riesgo:** §18.2 a objetivo único no cambia (45); la línea AoE
«22 × 3 = 66» pasa a 45 + 22 + 22 = 89 en una carta 0⚡ que ya estaba en el reloj de 5 turnos: re-correr
balance sólo ahí. **Roza:** acta §0/§14.3 (canon «mitad por objetivo salvo único»: la excepción se amplía
de «único» a «la Amenaza»). **Esfuerzo:** chico. Con P1, el modo Bloqueo sigue siendo entero.

### P12 (B/C) — Amenaza = la criatura principal, no la sala — resuelve D8

**Pieza:** `ThreatMarking.MarkAsync`.

- ACTUAL: en sala de jefe (y en el fallback de élite) TODOS los enemigos son Amenaza.
- PROPUESTO: en jefe y élite-fallback se marca **sólo el enemigo de mayor Vida máx.** (y toda criatura
  que comparta su `ModelId`, para los jefes que se parten); los adds quedan con su atributo (Humano por
  la convención de `FgoAttributes`). Estrella: siempre, sin cambio.

**Qué resuelve:** en la misma sala hay presa y hay pasto: la NP quiere los adds (Humano +3/impacto),
Olga Gazer/Bunker Horn/Nuevo Accesorio quieren la Amenaza. Eso sí es una cacería.

**Riesgo:** de sensación, no de números: **morir por un add no te levanta** (人類の脅威 es el jefe,
canon-consistente, pero se siente horrible si el tooltip no lo dice: «sólo si te mata LA Amenaza»).
Presupuesto Total / Insignia / Datos del Enemigo leen «combate con Amenaza» y no cambian. **Roza:** acta
§4 («Jefes: siempre» es una lectura de la sala, no de cada criatura; es interpretación, no ruptura),
§20.8. **Esfuerzo:** chico. Lo pongo abajo del ranking porque el costo de sensación del Guts puede
superar la ganancia; decisión del usuario.

### P13 (A) — Appends que se vean — resuelve D13

- `DirectorateReport.Acts => [Overgrowth, <Acto 2>]` (o garantizado como primer evento si BaseLib lo
  permite *(a confirmar)*). Roza acta §6 sólo en la letra «al inicio de la run siguiente».
- El Informe relata la expedición anterior desde `OlgaProgress` («Expedición N: Acto 3, caída ante X.
  Autorización pendiente: 1») — un diario, no un menú.
- Un icono por append activo en vez del genérico que lista los cinco; el +3/+6 al Decreto ya se ve con P4.2.

**Esfuerzo:** chico. **Riesgo:** ninguno.

## 5. Tabla resumen

| # | Propuesta | Cartas / piezas | Nivel | Impacto | Esfuerzo | Roza |
|---|---|---|:-:|:-:|:-:|---|
| P1 | Decreto con elección «daño o Bloqueo»; Garantía → +10★/carga | `Decree`, `AreaDecree`, `PerformanceBond` | **C** | alto | medio | acta §2 letra; parches 36, 13 |
| P1-alt | Desatado compra Autoridad (+1 carga por cada 100 sobre el mínimo) | `PlanetOlgaMarieUnleashed` | B/C | medio | chico | parche 12 |
| P2 | Alzarse: piso 10 + Decreto de emergencia + banter F3 | `ManaReactorCore`/`OriginalOutput`, `Guardian.Rise`, loc | **C** | alto | chico-medio | acta §3 lista; §15 #11 (abierto); watch-list #4 |
| P3 | Desdén Absoluto por contador (+ Redistribución, Parte de Batalla) | `UtterDisdainPower`, `TotalRedistribution`, `BattleReport` | **C** (Desdén) + A | alto | chico | **A42**; parche 35 respetado |
| P4 | UI del presupuesto: conversión viva, Decreto total, reloj, cadáver, mano gris | `Conversion`, `Decree`, `AuthorityPower`, `MainFile` | A | medio | chico-medio | ninguno |
| P5 | Cálculo Correcto «elegí: 5 Bloqueo, o 2 y +20 NP» | `TheCalculationChecksOut` + 2 opciones Event | A | medio-alto | medio | parche 1 (texto) |
| P6 | Trámite Urgente / Salen Estrellas: +20 más sin intención de Ataque | `UrgentPaperwork`, `StarsAreComingOut` | A | medio | chico | ninguno |
| P7 | Crítico sólo con Buster; Marine Satellite «si ya criticaste» | regla `ICriticalAccessRule`, `MarineSatellite` | B | medio | chico | §10.1 texto; (si se rechaza → A43) |
| P8 | Riders Protectora con «o en combate con Amenaza»; Evacuación | `SecondLine`, `SentinelsPost`, `PersonnelEvacuation` | A | medio | chico | ninguno |
| P9 | Oficina de la Directora con Retener | `DirectorsOffice` | A | bajo-medio | chico | parche 1 (texto) |
| P10 | Asimilación Planetaria +2 AoE por poder Mal (máx +6) | `PlanetaryAssimilation` | B | medio | chico | parche 1 |
| P11 | Ultimate U: entero a la Amenaza, mitad al resto | `AreaDecree` | B | medio | chico | acta §0/§14.3 canon; §18.2 AoE |
| P12 | Amenaza = criatura principal | `ThreatMarking` | B/C | medio | chico | acta §4 lectura; §20.8; Guts |
| P13 | Appends: evento en Acto 2, diario, icono por append | `DirectorateReport`, `AppendPower` | A | bajo | chico | acta §6 letra |

**Paquete mínimo que cambia la sensación** (sin tocar §18): P1 + P2 + P3 + P4 + P5. Los cinco juntos
ponen una palanca de exposición en la mano del jugador (P3, P5, P1-Bloqueo), una segunda dorada que es
elección y no trampa (P1, P4) y un Alzarse que es línea y no consuelo (P2).

## 6. Lo que se probó y se descartó

- **Manifestar la conversión a 150+ y la NP sola a 100** (veterano P1-A). Contradice la letra del acta
  §1 («cada vez que llega a 100 elige entre gastarlo o convertirlo») y exige un segundo cruce que
  `GaugeFilledWithContext` no emite (habría que escuchar `AfterPowerAmountChanged` del medidor). P1
  resuelve el mismo problema sin mover el umbral ni la escena del parche 40.
- **Decreto con intereses** («si sigue en tu mano al inicio de tu turno: +5, dentro del cap +15», fan
  P2-1). El cap del parche 3 lo anula con Autoridad Delegada + Anexo (que ya llenan los +15): la rara que
  «engorda» el Decreto mataría el interés. Sin cap, un Decreto retenido 3 turnos rompe §18 (60 → 230).
- **«Al levantarte, todos tus Decretos pendientes llegan ahora»** (fan P3-alt). Rompe el candado «1 token
  por turno» del acta §2; el fan mismo no lo recomienda.
- **Levantarse con ⅓ de la Vida máx. nueva (20)** (veterano P6-A). Vuelve demasiado golosa la pesca del
  Guts en el fallback de élites (watch-list #4). 10 es el número conservador; 20 queda como knob.
- **Modos Protectora que cambian de naturaleza** en Desdén/¡Nuevo Récord! («+10 NP y 3 Bloqueo»,
  «+10 NP y robá 1», fan P4-2). Reabre las dos reglas impresas por carta que el parche 35 cerró; el fan
  lo reconoce. Se mantiene un número dinámico; la naturaleza cambia sólo donde ya cambia (Forcejeo, Trono,
  Cabeza de la Casa).
- **Informe de Daños «gastá 50 NP por encima de 100»** (veterano P10). Mata el espejo por debajo de 100,
  que es su función (§4.6.2: ningún medidor se estanca). El caso «vendo la pareja por 50★» se resuelve
  con P4.5 (agotar y re-armar, como manda el doc).
- **¡Nuevo Récord! «+20 NP y perdés 20★»** (veterano P10). Convierte el premio a bancar en impuesto; y
  con P7 el gatillo de A43 funciona solo. La del fan queda como reserva si P7 se rechaza.
- **Cálculo Correcto = «Bloqueo igual a la próxima intención −1»** (veterano P8). Hace el cálculo por
  el jugador; contra multi-hit e intenciones ocultas no se lee. P5 pone las dos mitades a la vista.
- **Lectoras de ★ por contador** («Nada Mal: +5★ por Expuesta», veterano P3-A). +5 rompe las
  denominaciones 10/20/30/50/100; +10 por Expuesta en una común Buster de 12 sería Quick+ con 30★. El
  contador se queda en las tres de NP (P3).
- **Garantía de Cumplimiento → Invencible por cada 2 cargas** (veterano P4-B). También apaga el Reactor
  (Invencible anula el golpe entero); el veterano lo admite. Va a +10★ por carga (P1).
- **Trámite Urgente 0⚡ SIN Agotar con rider de intención** (veterano P7, versión original). 0⚡ repetible
  con valor neto positivo = bandera roja de la rúbrica y regla E5 de Kagetora V2. Se conserva Agotar (P6).
- **Riders de tres niveles «base / contra Amenaza / Protectora»** (veterano P6-B tal cual). Tres números
  en una carta; P8 los colapsa a dos con «o».
- **Salida Original con el espejo de Zona de Exclusión** (veterano P3-B). El juez de fidelidad marcó Zona
  = starter de Mash; en el Ancient pagado sería tolerable, pero P3/P5/P1 ya le dan dos lados al dial sin
  copiar a Mash. Queda como contingencia #3 de la watch-list, que es donde ya estaba.
- **Marine Satellite «5 daño, +10★; si es Crítico +20★ más»** (fan P12). Con P7 una Quick no critica; la
  versión «si ya criticaste este turno» (P7) es la que tiene ritmo. Sin P7 la del fan sirve tal cual.
- **Cambiar la ficha de Workshop para no vender «la caza»** (veterano P12). No es diseño; nota para la
  ficha si P12 no entra.

## 7. Preguntas para el usuario (sólo las que cambian el trabajo)

1. **¿Decreto con elección «daño o Bloqueo» (P1)?** Roza la letra del acta §2 («ataques extra»). Si no,
   ¿entra la alternativa «Desatado compra Autoridad» (P1-alt, roza el parche 12) o la pareja queda como
   está y se mide en playtest (watch-list #7)?
2. **¿Piso 10 al levantarte + Decreto de emergencia (P2)?** §15 #11 lo deja abierto; sube la pesca del
   Guts (#4). ¿10 o 20?
3. **¿Desdén Absoluto por contador (P3)?** Roza tu A42. Si A42 se sostiene, ¿aceptás al menos «Expuesta
   2 o más» en lugar de «sin Bloqueo»?
4. **¿Regla de personaje «sólo critica con Buster» (P7)?** Cambia la sensación del hilo ★ para siempre.
   Si no, ¡Nuevo Récord! necesita otro gatillo y eso roza A43.
5. **¿Amenaza = sólo la criatura principal (P12)?** Cambia la lectura del acta §4 y hace que morir por un
   add sea morir de verdad. ¿Vale la cacería ese costo?

## Escenarios simulados (en papel, por los dos informes)

- **(a)** Mazo inicial, tres primeras salas del Acto 1: Nibbit (44 HP), SlimesWeak (13/33/9), Mawler
  (72 HP). 7 turnos, 0 Defensas jugadas, Reactor = 18 % del ingreso, 1 decisión real.
- **(b)** Primer élite, Byrdonis (83 HP, Territorial, Peck 3×3 → Swoop 17), mazo 14 con Guardia a
  Desgano, Nada Mal, Mandato Menor, Desdén Absoluto. 3 turnos, 17 de Vida, Desdén 0 disparos, 40★ tirados.
- **(c)** El cruce de 100 a 100/150/200/250/300: NP vs conversión, tabla de «cuándo paga».
- **(d)** Jefe del Acto 2, Lagavulin Matriarch (222 HP, 3 turnos dormida, Slash 19 → Disembowel 9×2 →
  Slash2 + 12 Bloqueo → Soul Siphon), mazo 20 con Guardia, Nada Mal+, Mandato, Desdén, Doble Sanción,
  Manipulación, Confiscación, Requisitoria, Redistribución, Delegada, Forcejeo; reliquias Reactor, Bond,
  Trismegistus (NP Lv2), Té, Garantía. 7 turnos, 62 → 31 de Vida, Desdén 0/7, Reactor 6 % del ingreso,
  3 decisiones reales (todas del hilo NP).
- **(e)** Muerte y Alzarse contra Vantom (173 HP, Dismember 26): F3 a 1 de Vida y 60 de máximo; victoria
  por 78 ≥ 60 en el turno siguiente; a 10 de daño de faltar, muerte real.
- **(fan a-d)** T1-T3 con el mazo inicial contra Jaw Worm/Cultist; la pareja a 100; élite de Acto 1 con
  el Nob pegando 16 (morir, levantarse a 1); run entera en Mal (seis Poderes) contra el auto-gasto de 50★.
- **Los 7 pares 0⚡** (Trámite, Salen Estrellas, Mandato, Informe, Reasignación, Confiscación, Parte de
  Batalla, Anexo) y las 10 cartas con menos ganas de jugar (Marine Satellite, Oficina, Evacuación, Puesto,
  Segunda Línea, Partida de Defensa, Trámite/Salen Estrellas, Cañón Presidencial, Manipulación, Inspección).
