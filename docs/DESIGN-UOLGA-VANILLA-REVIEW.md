# U-Olga frente al diseño de cartas de Slay the Spire 2

> Implementación posterior (2026-10-04): el usuario aprobó aplicar la primera ronda y aclarar la
> conversión. Las siete candidatas, Guts/P2 y la presentación de NP/Autoridad se incorporaron a
> v0.1.5 local; valores vigentes en `DESIGN-UOLGA.md` y verificación en `STATUS.md`.
> Este estudio y su CSV conservan el estado anterior como referencia de la comparación.
> La segunda ronda y el prototipo de selección del Decreto no forman parte de esa implementación.

> Revisión posterior (2026-10-06): el feedback de energía/coste 0 se contrasta con v0.1.6 en
> [Energía y mejoras](DESIGN-UOLGA-ENERGY-REVIEW.md). La recomendación histórica de esperar antes
> de añadir energía ya no es la propuesta más reciente; la nueva ronda sigue sin implementar.


Fecha: 2026-10-04. **Evaluación y propuesta; no implementada ni aprobada como sustitución del diseño vigente.**

## Conclusión

U-Olga tiene una buena decisión central: **gastar NP para resolver el presente o convertirlo en Decretos para asegurar los próximos turnos**. Exponerse acelera ese presupuesto; las estrellas compiten entre crítico y utilidad; Alzarse cambia el plan de manera irreversible. Conviene conservar ese núcleo y P1–P5.

El problema principal es cuánto trabajo exige leer sus resultados y cuánto se parecen algunas recompensas. Varias condiciones de Amenaza, intención o forma sólo cambian una pequeña cantidad de recursos. Otras, como elegir daño o bloqueo para un Decreto, sí cambian la jugada. Simplificar ambas por igual quitaría profundidad útil.

Recomendación: **conservar las 68 recompensas, mejorar la presentación del motor y probar siete cambios de cartas**. No hace falta aumentar el catálogo, añadir otra divisa ni bajar globalmente su potencia a vanilla. La fantasía potente aprobada sigue siendo el objetivo; los appends se evalúan por separado.

## Alcance y evidencia

Se revisaron costes, efectos, mejoras, rarezas y pertenencia a pools de todos los modelos de carta de las dos versiones soportadas que están disponibles localmente. También se siguieron los poderes, recursos y selectores necesarios para interpretar los ejemplos. La revisión de U-Olga incluye las 84 clases concretas, el núcleo compartido pertinente y el diseño aprobado.

| Catálogo | MAIN 0.107.1 | BETA 0.111.0 |
|---|---:|---:|
| Ironclad | 87 | 90 |
| Silent | 88 | 91 |
| Defect | 88 | 91 |
| Necrobinder | 88 | 91 |
| Regent | 88 | 91 |
| Incoloras | 64 | 65 |
| Eventos | 27 | 28 |
| Maldiciones | 18 | 18 |
| Estados | 12 | 12 |
| Tokens | 14 | 14 |
| Quest | 3 | 4 |
| Sustituto `DeprecatedCard` | 1 | 1 |
| **Total de modelos** | **578** | **596** |

`DeprecatedCard` no es una recompensa jugable. Ancient es una rareza distribuida entre pools; no existe un pool Ancient independiente. Token contiene también cuatro modelos de rareza Status. Los recuentos incluyen contenido cooperativo y desbloqueos: no describen las cartas elegibles en cada recompensa de una partida individual.

Cada personaje base tiene **82 recompensas Common/Uncommon/Rare en MAIN y 85 en BETA**. U-Olga tiene **68: 20 comunes, 28 poco comunes y 20 raras**, más seis modelos básicos y diez modelos generados/de elección. Su mazo inicial contiene diez cartas físicas. Por tanto, comparar «84 contra 82» mezcla categorías.

Se contrastaron las diferencias de versión, incluidas las 19 altas y la retirada de Scare. Las migraciones puras de API se distinguieron de cambios de reglas. Los textos originales ENG/ESP se extrajeron del PCK **BETA** y se comprobaron con sus hashes; las reglas MAIN se leyeron de su código, sin presentar textos BETA como localización MAIN. Son versiones instaladas/soportadas, no una afirmación sobre la última versión pública de Steam.

Los catálogos y las lecturas completas están en la [carpeta de evidencia](/home/Fujimaru/Reports/sts2-card-design-2026-10-04/): [Ironclad/Silent/Defect](/home/Fujimaru/Reports/sts2-card-design-2026-10-04/vanilla-classic-review.md), [Necrobinder/Regent/compartidas](/home/Fujimaru/Reports/sts2-card-design-2026-10-04/vanilla-new-review.md), [U-Olga y escenarios detallados](/home/Fujimaru/Reports/sts2-card-design-2026-10-04/uolga-independent-review.md). El [anexo de 84 cartas](DESIGN-UOLGA-CARD-REVIEW.csv) recoge la recomendación integrada, incluidos los desacuerdos resueltos aquí.

**Límite de la evidencia:** lectura estática y escenarios calculados. No se midieron diversión, frecuencia de picks, victorias, duración de turnos ni claridad en una partida real. Los números de la propuesta son puntos de partida para probar, no balance validado.

## Qué hace que las cartas originales sean manejables

Estas son inferencias a partir de sus reglas, no declaraciones de intención atribuidas a Mega Crit.

### 1. El primer combate enseña menos cosas que el catálogo completo

Necrobinder empieza con Strike, Defend, Bodyguard y Unleash: aprende a invocar y usar a Osty. Doom, Souls y Ethereal pueden llegar después. Regent empieza con Strike, Defend, Falling Star y Venerate: aprende Stars; Forge, Sovereign Blade y minions no son requisitos de su primera mano. Defect sí empieza con un sistema de orbes exigente, pero muchas cartas comparten sus mismas reglas de canalizar, pasivo y evocación.

La lección para U-Olga es ordenar el aprendizaje. Su primera partida puede exigir NP, estrellas, comandos, crítico automático, Amenaza, Expuesta y la pareja NP/conversión. El remedio inicial es que la pantalla explique el resultado presente y permita descubrir las capas restantes cuando importan. No se propone retirar Cálculo Correcto ni añadir pantallas obligatorias de tutorial.

### 2. Muchas cartas hacen un trabajo reconocible sin condiciones adicionales

Leap da bloqueo; Reanimate invoca mucho Osty; Defragment mejora los orbes. Una rara puede ser breve. Shrug It Off defiende y roba: su utilidad sostiene manos imperfectas aunque no inaugure otra mecánica.

U-Olga necesita conservar Arts, Defensa, Evacuación de Personal, Presupuesto Auxiliar y sus generadores sencillos. Poner una cláusula de Expuesta o Protectora en cada una haría más difícil encontrar una jugada segura. La conectividad mínima de comunes es un criterio del proyecto, no una ley deducida de vanilla.

### 3. La profundidad suele aparecer entre cartas

| Ejemplo observado | Decisión que produce | Aplicación a U-Olga |
|---|---|---|
| True Grit mejorada permite elegir qué agotar. | La mejora aumenta control, además de bloqueo. | Valorar mejoras por la decisión que habilitan; no añadir una condición nueva por obligación. |
| Drum of Battle roba al jugarse y da energía al agotarse. | Dos destinos compiten por la misma carta. | NP y conversión ya tienen esa competencia; preservar el pago compartido. |
| Battle Trance roba y cierra el robo posterior del turno. | Importa cuándo usarla. | El gasto automático de estrellas puede producir una buena decisión de orden si se anticipa visualmente. |
| Flechettes aprovecha Skills en mano; Precise Cut mejora al vaciarla. | La misma mano ofrece prioridades opuestas. | Buscar cambios de secuencia, no sólo otra bonificación de +10 NP. |
| Dualcast cobra un orbe y lo consume. | Beneficio inmediato frente a producción futura. | Buen paralelo funcional para NP ahora frente a Decretos. No implica igualdad numérica. |
| Sovereign Blade conserva inversión de Forge después de jugarla. | Construir una herramienta persistente. | Contrasta con Autoridad, que entrega cargas consumibles con vencimiento; cada una necesita su horizonte visible. |

### 4. Repetir una función sirve si cambia el momento o el coste

Las fuentes de Shivs incluyen ataques, Skills y Powers. El bloqueo puede ser inmediato, llegar al próximo turno o conservarse. Estas alternativas dan consistencia y a la vez cambian qué mazos las quieren.

Por eso Oficina de la Directora merece conservarse aunque sus cifras se parezcan a Línea de Contención: **Retener** cambia cuándo está disponible. Evacuación de Personal también tiene lugar como bloqueo grande y sencillo. En cambio, pagar el doble por Cañón para recibir casi el mismo paquete que Plasma distingue poco las recompensas.

### 5. El juego puede llevar las cuentas sin decidir por el jugador

Body Slam, Unleash y muchas cartas de daño o coste variable muestran el resultado calculado. El jugador sigue eligiendo qué construir y cuándo cobrarlo. Una fórmula oculta detrás de un valor calculado no pierde profundidad.

Los selectores también tienen valor cuando sus opciones son diferentes. El motor evita algunas selecciones triviales cuando sólo hay una opción válida. Reducir todas las elecciones manuales sería tan indiscriminado como añadirlas a cada carta.

U-Olga ya calcula los Decretos y sus opciones. El trabajo pendiente es llevar esa claridad al NP, a los saldos y a las ramas de forma; no reconstruir desde cero lo que P4 ya resolvió.

### 6. Hay complejidad opcional y costes reales

Grand Finale, Meteor Strike y varias cartas de mano/estado pueden exigir preparación o resultar inútiles en una mala mano. Vanilla no es uniformemente sencillo ni está demostrado libre de infinitos. La diferencia relevante es cuánto de ese esfuerzo se elige al construir el mazo y cuánto se exige desde el inicio.

La evolución MAIN→BETA también impide usar recuerdos de StS1 como fuente: Outbreak pasa de contar aplicaciones de Poison a una detonación; Well-Laid Plans cambia la selección de retenciones por conservar toda la mano; Hyperbeam cambia la pérdida permanente de Focus por temporal. Son cambios concretos de estas versiones, no una regla de que toda condición deba desaparecer.

Mega Crit describe públicamente su trabajo en StS2 como iteración para que cartas y objetos sean interesantes y viables. La charla histórica de Anthony Giovannetti sobre **StS1** defiende que las cartas tengan un lugar y que los datos se contrasten con otras evidencias. Es contexto del método, no una especificación de StS2 ni prueba de que este rediseño vaya a ser más divertido. Fuentes: [Neowsletter de abril de 2026](https://www.megacrit.com/news/2026-4-17-neowsletter-issue-21/), [presentación GDC 2019](https://media.gdcvault.com/gdc2019/presentations/Giovannetti_Anthony_SlayTheSpire.pdf).

## Evaluación del motor actual de U-Olga

**Identidad:** la Directora convierte presión y presupuesto en órdenes; decide qué resolver ahora y qué asegurar después.

| Sistema | Entradas principales | Decisiones/salidas | Límite o coste que importa |
|---|---|---|---|
| NP | Arts, recursos directos, Reactor, pasivos. | NP, Autoridad, robo de Confiscación, estrellas de Informe. | Banco 100/200/300 según nivel de NP; NP y conversión consumen el banco. |
| Estrellas | Quick, cartas de exposición, generadores y pasivos. | Crítico, Mandato, Reasignación, conservar 50 para Nuevo Récord. | Banco 100; un Ataque elegible gasta 50 automáticamente si no usa Crítico Listo. |
| Autoridad | Convertir todo el NP con al menos 100. | Decreto para dañar o bloquear. | Hasta cinco cargas, una entrega por turno, ventana de cinco; reconvertir reemplaza pendientes. |
| Expuesta | Pérdida real de vida, salvo el pago de Conmoción. | Cobrar recursos o protección mediante cartas/poderes. | Contador 0–3; ventanas diferentes del cap del Reactor. |
| Amenaza | Tipo de encuentro/enemigo marcado. | Prioridad ofensiva, recursos, posible Guts. | Información visible del objetivo; no es otra moneda. |
| Protectora/Mal | Alzarse por golpe letal de Amenaza. | Cambiar a emergencia, defensa, área y apoyo. | Irreversible, −10 vida máxima y retirada de seis poderes Mal activos. |

El sistema ya ofrece elecciones valiosas. No conviene eliminar Expuesta, permitir crítico sólo a Buster, automatizar el modo del Decreto ni revertir la transformación por combate. Tampoco se propone alterar appends o abrir a U-Olga un banco de 300 desde NP1 sin una decisión específica sobre esa excepción al núcleo.

### Cuatro problemas prioritarios

1. **Asimetría de lectura entre NP y Decreto.** El NP reúne base, nivel, sobrecarga, atributos y apoyo de Protectora. El jugador debería comparar un daño previsto con una cantidad visible de órdenes, no reconstruir primero la fórmula. Las cartas Mal deberían mostrar el efecto de la forma actual; la otra forma seguiría consultable.
2. **Recompensas sin una función suficientemente distinta.** Gazer frente a Arts; Cañón frente a Plasma; Segunda Línea frente a Evacuación. Se puede resolver diferenciando sus papeles antes de retirarlas del pool.
3. **Condiciones que apenas cambian una decisión.** La intención enemiga de ¡No Te Muevas! aporta sólo 10 NP extra. Esa lectura tendría más sentido si ayudara a mitigar precisamente ese ataque. No toda condición debe quitarse: debe justificar la atención que pide.
4. **Algunas cartas pagan demasiado por aliviar una mala mano.** Sin Precedentes cobra energía, carta jugada y deuda de robo futura por sustituir la mano restante. Cierre de Ejercicio es sencillo, pero gastar dos energías para preparar recursos puede dejar poco margen de supervivencia.

### Hechos que deben corregir nuestras expectativas

- **NP1 significa banco de 100.** Trismegistus empieza en nivel 1 en una nueva run. Sin preparación de sobrecarga, la primera conversión compra dos Decretos de base 20; no existe aún la decisión de ahorrar 150/250. Es un contrato del núcleo, no un bug descubierto. La documentación de U-Olga debe distinguir esa primera partida de niveles posteriores y del Grial.
- **Autoridad puede entregar el primer Decreto inmediatamente.** No obliga siempre a esperar hasta el próximo turno. Si ya entregó uno ese turno, se respeta el límite. Reconvertir pierde cargas pendientes, no borra el token ya entregado.
- **Expuesta y Reactor no cuentan lo mismo.** Expuesta incluye pérdidas reales por Poison/Burn; el Reactor exige daño enemigo que cumpla su filtro. La localización ESP actual ya lo explica mejor que algunas tablas históricas del diseño.
- **Guts tiene una discrepancia con P2.** El código usa `min(10, HP actual)` para el suelo del golpe: con 4 HP conserva 4. El tooltip y P2 prometen 10. La entrada a Protectora no añade esa cura salvo un capstone distinto. Corresponde reproducir y corregir el contrato aprobado, antes de equilibrar la remontada suponiendo una recuperación que hoy no ocurre. No se ha aplicado esa corrección en esta revisión.

Fuentes del mod: [banco NP](../FGOCore/FGOCoreCode/Np/NpCharge.cs), [identidad y exposición](../UOlgaMarieBeast/UOlgaMarieBeastCode/Relics/IdentityRelics.cs), [Autoridad](../UOlgaMarieBeast/UOlgaMarieBeastCode/Powers/AuthorityPower.cs), [NP](../UOlgaMarieBeast/UOlgaMarieBeastCode/Cards/Special/NoblePhantasm.cs), [Decretos](../UOlgaMarieBeast/UOlgaMarieBeastCode/Cards/Special/Decree.cs), [Guts compartido](../FGOCore/FGOCoreCode/GutsPower.cs), [Alzarse](../UOlgaMarieBeast/UOlgaMarieBeastCode/Threats/Guardian.cs).

## Propuesta concreta

### Primero: resultados visibles, reglas actuales

- NP: mostrar daño previsto por impacto y, cuando cambie por atributo/modificador, por objetivo. Mantener fórmula avanzada en tooltip. Con NP1, 100 de carga, sin bonos ni debuffs, son cinco impactos de 7 contra un objetivo no Humano/no Estrella; no presentar «35 a todos» como constante universal. Mantener visible el coste y el beneficio Buster posterior.
- Conversión: mostrar cargos comprados, próximo momento de entrega, magnitud y cargos pendientes que reemplazará. Extender el preview existente; distinguir magnitud base de bonos del token. Mostrar vencimiento del Decreto retenido.
- NP y estrellas: enseñar banco máximo actual, ganancia efectiva al acercarse al tope y próximo gasto crítico. El brillo y el saldo deben ayudar a reconocer que jugar un Ataque puede dejar Mandato/Reasignación sin presupuesto.
- Formas: en combate, priorizar el efecto actual sin exigir restar «10 menos como Protectora». En biblioteca, mantener ambos modos consultables. Mostrar una previsión de Alzarse que incluya la pérdida de Mal, vida máxima y recursos de emergencia.
- Decreto: estudiar elegir el modo antes del objetivo para no apuntar a un enemigo cuando se quiere bloquear. Es un prototipo de interacción separado: conservar la decisión P1 y verificar selección/cancelación/co-op antes de comprometer una implementación.

No ocultar condiciones o costes para acortar texto. Los valores derivados de presentación no deben mutar DynamicVars canónicas, mejoras ni modelos compartidos.

### Después: siete cartas para la primera comparación

`x/y` significa base/mejorada. Los bonos compartidos de Buster/Quick continúan; las cifras de daño de la tabla son previas a Fuerza, críticos y modificadores. **Cifras candidatas, sujetas a prueba.** No cambian rarezas ni IDs.

| Carta | Actual | Candidata | Qué mejora / riesgo a observar |
|---|---|---|---|
| **Olga Gazer** | 1E, 7/10 daño, 10/20 NP y +10 contra Amenaza. | **1E, 9/12 daño y 30 NP**, sin condición. | Recompensa Arts fiable, superior a la básica en daño. Grand Order conserva ventaja de NP contra Amenaza; Doble Sanción conserva multigolpe. Vigilar frecuencia del NP. |
| **¡No Te Muevas!** | 1E, 8/11 daño, 10 NP y +10 si el enemigo ataca. | **1E, 8/11 daño, 10 NP; si el objetivo ataca, aplica 1 Débil.** | Convierte leer la intención en defensa. Conserva una condición útil, inspirada funcionalmente en Go for the Eyes. Capturar intención antes del daño; no aplicar Débil a un enemigo ya muerto. |
| **Cañón Presidencial** | 2E, 9/12 daño en área y 10/20 NP. | **2E, 12/16 daño en área, Retener; sin NP propio.** | Área que se puede guardar para la siguiente oleada. Plasma sigue siendo área barata que carga NP; Asimilación Planetaria conserva mayor daño contra Humanos. Vigilar umbrales, espacio de mano y Buster posterior. |
| **Segunda Línea** | 1E, 8/11 bloqueo; 12/16 como Protectora. | **1E, 5/7 bloqueo ahora y 5/7 al próximo turno.** | Defensa anticipada, independiente de forma. Evacuación entrega 10/14 inmediatamente; Storm Border conserva la reserva con Retener. Usar timing personal en co-op y revisar atributos de Card Upgrader. |
| **Auditoría Relámpago** | 1E, roba 2/3, descarta 1; +10 estrellas sólo si descarta Ataque. | Misma selección; **+10 estrellas por descartar cualquier carta**. | La decisión es qué conservar en la mano. Retira una bonificación de tipo que puede pelear contra esa decisión. Mantener el pago ligado a un descarte real. |
| **Cierre de Ejercicio** | 2E, 30/50 NP y 30 estrellas. | **1E**, mismos recursos. | Preparación accesible, sin añadir efectos. Vigilar combinación con Reasignación y sobrecarga del banco; no confundir sencillez con falta de identidad. |
| **Sin Precedentes EX** | 1E, rehace la mano restante, 20/30 estrellas; próximo turno roba 2/1 menos. | **0E, Agotar**, misma mano y estrellas; **−1 robo siguiente** en ambas versiones. | Salida de emergencia con deuda canónica, sin convertirse por sí misma en ciclador gratuito recurrente. La mejora mantiene +10 estrellas; evaluar si compensa frente a otras mejoras. |

La nueva Gazer y ¡No Te Muevas! deben probarse juntas. Dar 30 NP a Gazer y simplificar la otra a 20 NP fijos dejaría a ¡No Te Muevas! peor en daño y NP al mismo coste. Esa combinación de recomendaciones queda descartada. También se descarta Cañón con 16/22 de daño incondicional: igualaría incluso el daño bonificado contra Humanos de Asimilación Planetaria y la superaría contra otros atributos. La variante con Retener diferencia disponibilidad, sin subir otra rara sólo para compensar ese cambio.

El cambio de Cañón no convierte todas las cartas en daño puro; el de ¡No Te Muevas! tampoco obliga a cada carta a añadir un debuff. La intención es distribuir trabajos diferentes dentro del mismo mazo.

En una comparación sin Fuerza inicial ni críticos, dos Plasma hacen 13/19 de daño en área por 2E contando el bono Buster entre ambas, y dan 20 NP. Cañón candidato usa una sola carta y se puede reservar, pero no gana esa comparación por daño/energía. La prueba debe valorar esa disponibilidad; no subir daño automáticamente hasta eclipsar Asimilación.

### Tres casos para una segunda ronda

| Carta | Diagnóstico | Dirección, sin fijar aún nueva regla |
|---|---|---|
| Nacionalización | Otro ataque contra Amenaza que entrega dos pequeñas cantidades de recursos. | Probar una función de preparación del objetivo, por ejemplo Vulnerable contra Amenaza en lugar de NP/estrellas. Comparar antes con Conoce Tu Lugar, Grand Order y Bunker Horn; no convertirla en sustituto universal de las tres. |
| Forcejeo Inútil | En Bestia base exige exposición y fin de turno para +1 Fuerza una vez por combate; mejorada/Protectora cambian mucho su lectura. | Mejorar primero la presentación del uso restante y evaluar el lugar de esa rara. Bajar rareza sólo cambia expectativas; no resuelve su exceso de seguimiento. Conservar el tope aprobado, sin Fuerza recurrente ilimitada. |
| Cabeza de la Casa Animusphere | La transición de motor de NP a Buster es pertinente; el setup de 2E compite mal con Manipulación Estelar en Bestia. | Comparar coste 1 con las mismas cifras antes de añadir otra cláusula. Separar su valor antes y después de Alzarse; no convertirla en Mal. |

Las otras 74 cartas conservan sus reglas en esta propuesta: 48 se mantienen y 26 requieren aclaraciones de presentación. Las tres de esta segunda ronda también conservan su efecto durante la primera prueba. El [CSV](DESIGN-UOLGA-CARD-REVIEW.csv) especifica las 84, con coste, rareza, base/mejora, función, referencia vanilla, riesgo y contrato.

## Manos y situaciones usadas para comprobar el diagnóstico

Son ejemplos del **diseño actual**, sin appends ni reliquias extra; no pruebas ejecutadas ni recorridos óptimos exhaustivos. Los cálculos completos y condiciones están en el [informe de escenarios](/home/Fujimaru/Reports/sts2-card-design-2026-10-04/uolga-independent-review.md).

| Estado | Líneas comparadas | Qué demuestra y qué no |
|---|---|---|
| 3E, 70 HP, 0 NP/estrellas; Defensa×3, Cálculo, Quick; enemigo 6×3. | Dos Defensas + Cálculo completo: termina en 67 HP/10 NP. Cálculo mixto: 64 HP/30 NP. Quick + Defensa + mixto: 59 HP/40 NP/30 estrellas. | P5 compra recursos a cambio de vida y cambia la mano siguiente. No conviene eliminar su elección para reducir clics. |
| 3E, 70 NP, 50 estrellas; Bunker, Arts, Defensa, Reasignación, Trámite; próximo robo Quick; Amenaza con HP suficiente, no Humano/Estrella. | Bunker crítico primero cierra Reasignación: línea de 68 daño. Reasignación primero permite Quick y termina con 73 daño y 10 estrellas. Ambas pueden sustituir NP por Decreto de 20 bloqueo ahora y otro pendiente. | El orden de estrellas y la alternativa NP/Autoridad ya tienen valor. No prueba que las líneas agoten todas las jugadas ni que el daño sea suficiente para todo encuentro. |
| 12 HP/70 máximo, 20 NP, Guts y Trono activos; Amenaza golpea 15. | Queda en 10 HP, máximo 60, 60 NP; pierde Trono, recibe emergencia. Con Arts y NP en el turno siguiente puede remontar. Si comienza el golpe en 4 HP, conserva 4 y no cobra Reactor por ese golpe prevenido. | El estado de entrada a Guts altera HP y presupuesto, hasta impedir el NP de una secuencia que sí funcionaba con 12 HP. Requiere reproducción real del orden de hooks. |

Para evaluar las siete candidatas, repetir estados equivalentes con el mismo mazo/encuentro: Gazer frente a Grand Order en enemigo normal/Amenaza; Plasma frente a Cañón con uno y varios objetivos; Evacuación frente a Segunda Línea con daño ahora/mañana; Auditoría descartando Ataque/Skill/Status; Cierre con bancos bajos/casi llenos; Sin Precedentes con mano mala y deuda de robo al próximo turno. Registrar qué carta se quiere elegir y por qué, no sólo daño máximo.

## Cobertura, riesgos y orden de validación

| Necesidad | Respuestas actuales que se conservan |
|---|---|
| Daño inmediato | Buster, Bunker, Nada Mal, Doble Sanción, NP. |
| Defensa sin motor completo | Defensa, Cálculo, Partida, Evacuación; Storm Border con Retener y Asegurar Posición como opciones posteriores. |
| Robo/consistencia | Presupuesto Auxiliar, Auditoría, Confiscación, Inspección, Reunión; Directiva/Hora del Discurso también en co-op. |
| Energía | Reasignación una vez por turno entre copias; Trono en Bestia; apoyo diferido del NP de Protectora. |
| Escalado | Autoridad Delegada, pasivos de NP/estrellas, Fuerza posterior del NP, motores de forma. |
| Área | Plasma, Torre, Cañón, Asimilación y NP. |
| Jefes y cambios de fase | Bonos de Amenaza, multigolpe, recursos propios, Decretos, daño plano y defensa; no dependen todos de conservar un debuff enemigo. |

No se propone añadir más energía antes de observar el ajuste del 04-10: Reasignación **ya** da +1 por turno entre todas sus copias; el NP de Protectora **ya** apoya al equipo. Marine Satellite, Oficina, Anexo, Grand Order y Tres, Dos, Uno también incorporan sus revisiones anteriores; no son mejoras nuevas de este informe.

Los espejos Mandato/Informe mejorados dejan una ganancia de recursos al intercambiarse, pero no roban por sí mismos. Eso no demuestra un infinito ni autoriza a quitar sus costes. Parte conserva su límite por copia/turno y Reasignación el límite compartido. Maná Tan Bien Guardado conecta gasto total con robo sin cap por turno: cualquier abaratamiento o reembolso nuevo del NP exigiría revisar la cadena completa. El NP aporta además Fuerza permanente posterior, por lo que su frecuencia importa tanto como el daño impreso.

Orden recomendado para una implementación posterior:

1. Reproducir el borde Guts por debajo de 10 y hacer cumplir P2; el núcleo compartido obliga a revisar el impacto en otros personajes. Corregir las expectativas documentales de NP/Expuesta sin alterar sus contratos por accidente.
2. Presentación de resultados, bancos y formas con reglas actuales. Verificar en cinco idiomas, cartas base/mejoradas, biblioteca, recompensa y combate; no afirmar que cabe sin render.
3. Comparar las siete candidatas con el estado actual. No mezclar en esa primera comparación un cambio del banco NP1, una nueva economía de energía o las tres cartas de segunda ronda.
4. Probar solo/co-op, NP1 y niveles posteriores, exposición por daño directo/estado, reconversión con token retenido, formas, guardado/carga y múltiples copias. Card Upgrader debe conservar IDs y atributos válidos: retirar una variable vieja del texto no resuelve por sí mismo su dato persistido.
5. Revisar el techo de potencia aprobado sin appends y después los escenarios de appends. Mantener MAIN/BETA como contratos separados; una build no sustituye una partida.

Para la comparación manual bastan notas de mano inútil, carta elegida, dudas sobre saldo/forma, selecciones repetidas y turnos en que la elección cambia con el encuentro. No se propone introducir telemetría ni deducir diversión de una sola tasa de victoria.

## Alternativas consideradas

| Alternativa | Ventaja | Motivo de la decisión |
|---|---|---|
| Sólo acortar textos | Poco cambio mecánico. | Necesario empezar por presentación, pero no da un papel nuevo a Gazer/Cañón. |
| **Presentación + siete cambios, 68 recompensas** | Conserva identidad y amplitud; cada cambio tiene una hipótesis comprobable. | **Recomendada.** |
| Retirar Gazer, Cañón, Nacionalización y Segunda Línea del pool | Menos recompensas repetidas; podrían conservarse IDs para partidas existentes. | Opinión independiente considerada. Se prefiere intentar diferenciarlas; no hay evidencia de que 68 sea un tamaño excesivo. |
| Rehacer monedas, crítico o transformación | Permitiría otro personaje más simple. | Fuera del objetivo: reabre contratos aprobados y arriesga perder la fantasía que ya funciona. |

## Rúbrica del diseño actual

Notas cualitativas 0–3, no mediciones ni aprobación de lanzamiento. La producción se deja fuera de esta evaluación mecánica; tiene su auditoría artística separada.

| Dimensión | Nota | Fundamentación |
|---|---:|---|
| Identidad | 3 | NP, órdenes, exposición y transformación refuerzan la Directora. |
| Conectividad | 3 | Las 20 comunes conectan y hay varios usos de cada recurso. Eso no garantiza picks diferentes. |
| Decisiones | 2 | Hay costes de oportunidad reales; algunas condiciones sólo añaden seguimiento. |
| Potencia | 2 provisional | Motor fuerte y límites definidos; frecuencia de NP, Guts y cifras candidatas requieren juego. |
| Consistencia | 2 | Rutas básicas disponibles sin rara obligatoria; varias recompensas aportan poco sobre ese piso. |
| Jefes | 2 | Respuestas distribuidas; no se validaron encuentros completos. |
| Cooperativo | 2 provisional | Soporte y límites por dueño están definidos en código; no se acredita determinismo con una partida nueva aquí. |
| Claridad | 1 | Exceso de fórmulas, ramas de forma y ventanas que conviene consultar. |
| Producción | No evaluada | No hubo render, exportación ni nueva prueba de assets/localización visual. |

La revisión identifica un contrato incorrecto en Guts y riesgos de economía que conservar bajo control. **No certifica ausencia de infinitos** ni sustituye las verificaciones de una futura implementación.
