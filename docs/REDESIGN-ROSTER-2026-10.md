# Rediseño del roster — octubre de 2026

Pedido: extender a los otros doce personajes la revisión de fluidez, legibilidad y mejoras
aplicada a U-Olga. Se revisa el pool completo y se integra un personaje por vez. No se reemplazan
identidades, IDs, formas ni los contratos de FGOCore. Las cuatro versiones terminadas se publicaron
en Workshop por pedido explícito posterior del usuario. Confirmación: `docs/STATUS.md`, bloque (6).
El 08/10 el usuario reanudó expresamente Shuten junto al diagnóstico de selección. Su versión
v0.1.12 se publicó por pedido posterior; los otros siete personajes siguen en pausa.

Los precedentes de cartas originales proceden de las decompilaciones MAIN 0.107.1 y BETA 0.111.0.
Cada lote recibe lectura independiente de economía y claridad. Los escenarios de balance son
cuentas en papel, no resultados de partidas. Las pruebas nativas comprueban contratos y efectos;
no sustituyen la evaluación de diversión ni una partida cooperativa.

## Mash — v0.1.23

Revisados 88 modelos, con 73 recompensas (22 comunes, 30 infrecuentes, 21 raras).
La identidad sigue siendo levantar un muro, conservarlo temporalmente y decidir cuándo gastarlo.
Baluarte no vuelve a ser permanente y Descargar sigue consumiendo Bloqueo real.

| Carta | Base | Mejora | Motivo |
|---|---|---|---|
| Mantenimiento del Ortinax | 0E; requiere Bloqueo; consume todo; gana 1E y NP igual al gasto, máximo 30; Agotar | 2E recuperadas | Antes costaba 1E y el muro para cargar menos NP que Respiración de Combate. Ahora convierte defensa en un turno más largo. |
| Paso de Guardia | 1E, 4 Bloqueo y robo 1; si tiene 30 estrellas, las paga para robar otra | 6 Bloqueo, coste 20 estrellas | Funciona sin motor de estrellas; la mejora habilita el bono con un Quick básico. |
| Reagruparse | 0E, 5 Bloqueo; 20 NP sólo si empezó sin Bloqueo | 7 Bloqueo y 30 NP | Permite reconstruir la defensa después de Descargar. |
| Lanza de Asedio | 2E, 24 daño y 20 NP | 30 daño y 30 NP | Deja una Energía disponible para defender en un turno normal. |
| Gafas de Mash | 0E, roba 2, gana 10 NP; Agotar | Roba 3 | Acceso inmediato más fuerte, finito por copia. Cierra el ciclo gratuito de dos Gafas. |
| Ejercicio de Formas | 0E; alterna Shielder/Ortinax; en Paladín gana 10 NP | Retener | Preparación del cambio de forma. Quita el robo gratuito que permitía otro ciclo de NP. |

Precedentes: Deflect ofrece defensa gratuita; Backflip combina Bloqueo y robo por 1E;
Bloodletting intercambia Vida por Energía; Adrenaline limita su extensión de turno con Agotar.
No se copian esos motores: Mash paga con el mismo muro que necesita para sobrevivir.

Escenarios de aceptación: Paso de Guardia funciona a 0/29 estrellas y paga una sola vez a 30
(20 mejorada). Mantenimiento con 0 Bloqueo no genera Energía, tampoco al repetirse después de
consumir el muro. Con 40 Bloqueo da 30 NP, no 40. Reagruparse comprueba su condición antes de
ganar Bloqueo. Dos Gafas se agotan; dos Ejercicios mejorados no pueden robarse mutuamente.

Se aclaran además el límite 40/60 de Fortaleza, el orden Bloqueo→Ortinax y el alcance real del
multiplicador de Descargar. No se extiende ese multiplicador a Bunker Bolt ni Mantenimiento.
Las tres NP manifestadas deben expresar que consumen toda la barra, con mínimo 100.

Riesgo de balance: Mantenimiento mejorado permite cinco Energías disponibles si se sacrifica un
muro antes de gastar las tres iniciales. Es una explosión limitada por Agotar y no roba ni defiende.
Se preservan las decisiones previas de no abaratar Embestida de Camelot a 0 y no aumentar los topes
defensivos.

Verificación cerrada: builds MAIN/BETA; 3.571 comprobaciones por cruce MAIN→MAIN, MAIN→BETA y
BETA→BETA (88 modelos, efectos dirigidos, clones/guardado, InfiniteUpgrades real hasta +5).
120 formatos nativos de textos correctos; paridad de cinco idiomas y SimpleLoc sin ambigüedades.
PCK verificado: 2.614 entradas, sólo C#, textos y manifiesto cambian; recursos visuales intactos.
Pendiente playtest real de balance/UI/cooperativo. Evidencia: `Reports/sts2-roster-redesign-2026-10-06/`
fuera del repositorio.

## Morgan — v0.1.22

Revisados 85 modelos, 75 recompensas. Se conserva el acta de agosto: Maldición hasta 25,
Invierno consume la mitad al Detonar, Cernunnos da 10/20 NP y el mazo inicial no cambia.
Morgan ya recupera Energía al cambiar de forma y al abrir su ventana NP; no necesita copiar
la batería de Bloqueo de Mash.

| Carta | Base | Mejora | Motivo |
|---|---|---|---|
| Precio de la Corona | 0E, paga 3 Vida y gana 1E; Agotar | Gana 2E; sigue pagando 3 Vida | La mejora permite jugar otra carta en vez de ahorrar sólo 1 Vida. |
| Escarcha Protectora | 1E, 6 Bloqueo y 10 NP | 9 Bloqueo y Retener | Defensa reservable para el turno de cambio/NP, diferenciada del Mandato inicial. |
| Abrazo del Lago | 1E, 8 Bloqueo; en Bruja/Invierno, 14 | 10/18 Bloqueo | Piso útil sin tener aún un interruptor de forma. |
| Mamá Boba | 0E, roba 1, gana 20 NP; Agotar | 30 NP | Carga puntual más fuerte, sin el ciclo de dos cantrips gratuitos. |
| Venganza de la Salvadora | 1E, 8 daño + Vida faltante/3, máximo 30 | 11 daño, máximo 40 | La mejora anterior sólo cambiaba el resultado estando a 3 Vida o menos con 72 de máxima. |
| Pacto de Sangre Feérica | 1E; cada turno paga 2 Vida y gana 10 NP | 20 NP por turno | Instalación menos costosa; se conservan sus exclusiones de los procs de sangre. |
| Forma: Bruja de la Lluvia | 0E; entra en Bruja; gana 20 NP si cambió de forma, 10 si no | 30 NP por cambio; repetición sigue dando 10 | Repetir la misma forma ya no financia dos Memorias del Fresno gratis. En Invierno sigue siendo utilizable. |

Escarcha+ a 0E fue rechazada: con dos Memorias+ y Bruja+ produciría Bloqueo y NP sin gastar
Energía. Retener conserva la decisión de cuándo defender. Dos Brujas+ y dos Memorias+ ya tenían
un ciclo anterior: cada Memoria recupera las otras tres cartas, que daban 60 NP por un pago de 30.
Tras el ajuste, repetir dos Brujas da 20 frente a ese pago de 30. La válvula Memoria conserva su
coste de 30 NP, su reutilización y su robo 2/3; Truco del Espejo continúa costando 1E.
La primera entrada a 100 NP de cada turno da 1E y robo 1 (si quedan cartas en el mazo).
Las entradas adicionales siguen manifestando la NP y Metamorfosis, pero no repiten esa devolución.
Es una revisión explícita del acta V2: antes gastar 30 y recuperarlos con cambios gratuitos
podía cobrar de nuevo el bono, aun siendo una conversión neutra de NP. El nuevo límite queda
sincronizado en el bit de turno 12, reservado a Morgan, y se marca antes de entregar recursos.

Ejemplos en papel: con 3E y una mano sin cambio de forma, Abrazo permite bloquear 8 y jugar dos
ataques, en lugar de quedar inutilizable. Con 36/72 Vida, Venganza pasa de 20 a 23 daño al mejorar
(antes seguía haciendo 20). Pacto a 1E deja jugar defensa y un ataque en el turno de instalación,
pero el siguiente turno sigue costando Vida. Son hipótesis de fluidez; falta partida real.

Además se corrige el contador de Soberana de Dos Caras: dos copias permiten cuatro activaciones,
pero el estado antiguo sólo almacenaba hasta tres. La cuarta arrojaba una excepción. El nuevo
contador conserva usos al cargar, se reinicia sólo en el turno de su dueño y no invade los bits
que usan las reliquias. Reproducción nativa del fallo anterior conservada fuera del repositorio.

Los textos distinguirán la manifestación de la NP de su ejecución, el alcance actual de Detonar,
las cartas que reservan la Maldición para otro efecto y la Sobrecarga de Londinium. No se amplía
la detonación automática a ataques AOE en esta ronda: el motor vigente sólo maneja objetivo
individual; la promesa anterior del tooltip era incorrecta. La carta NP conserva su propio AOE.

Verificación cerrada: builds MAIN/BETA; 3.449 comprobaciones por cruce MAIN→MAIN, MAIN→BETA y
BETA→BETA (85 modelos, efectos dirigidos, clones/guardado, InfiniteUpgrades real hasta +5).
140 formatos nativos de textos; paridad de cinco idiomas y SimpleLoc correctos. Los fallos del
contador y de la ventana se reprodujeron con las DLL anteriores y no ocurren con el candidato.
PCK: 3.098 entradas; recursos visuales y UIDs anteriores intactos. Se añade el código del contador
oculto y su UID. Falta partida real de balance/UI/cooperativo. Versión publicada en Workshop tras autorización.

## Artoria Caster — v0.1.23, verificado y publicado

Revisados 80 modelos, 72 recompensas. Se conserva la alternancia Caster/Berserker y Avalon
permanente, el crítico compartido y la manifestación NP. No se añaden efectos a Lluvia de Familiares:
sus tres golpes ya multiplican la bonificación ofensiva de la forma.

| Carta | Cambio | Decisión que mejora |
|---|---|---|
| Hidromancia de Verano | 0E; conserva 5/8 Bloqueo y 10 estrellas en Caster/Avalon | Deja de ser una versión inferior de Escudo de Luz. Defensa gratuita sin robo ni NP. |
| Truco de la Liebre Blanca | 0E, cambio de forma, robo 2/3 y Agotar | Entrada fuerte y finita; dos copias ya no se reciclan sin coste. |
| Mirada Feérica | Base intacta; mejora da Débil2, estrellas20 y Retener; sin robo | Se puede reservar y reaplicar Débil, evitando el ciclo de dos cantrips gratuitos. |
| Dos Caras del Verano | Premia los dos primeros cambios de cada turno | Una ida y una vuelta útiles; dos Escapadas no producen robo ilimitado. Se mantienen los recursos y el robo 1/2. |
| Embate de Verano | Base2E15D; mejora1E15D, reemplazando19D | La mejora libera Energía; el remate crítico especializado conserva su ventaja. |
| Guía del Bastón de Selección | 1E en ambas; robo3/4 y20 estrellas | Deja Energía para jugar las cartas robadas. |
| Proyección de Caliburn | Retener en ambas; 1E9/12D | Reserva un ataque sencillo para la ventana crítica, sin duplicar el rider de Tajo Sagrado. |
| Escapada de Verano | En Avalon gana10/20 estrellas inmediatamente | Sigue sirviendo al entrar en la forma permanente. Fuera de Avalon, cambio/retorno y premio anterior intactos. |

Tajo de la Espada Sagrada, Juicio de la Estrella y Golpe del Anhelo Heredado consultan ahora si
el ataque que se está resolviendo **es crítico**, no si queda un marcador sin consumir. El código
anterior perdía el bonus con la última carga de Crítico Listo y con el pago de 50 estrellas;
a la inversa, lo concedía en Caster cerrado sólo por conservar aquel marcador. Los números,
el multiplicador global y las restricciones de forma no cambian.

Recarga de Hechizos recibe un contador oculto de usos por turno, con migración de los antiguos
bits 9–10. Dos copias mejoradas permitían cuatro descuentos, pero la cuarta habilidad desbordaba
el almacenamiento de dos bits. El contador nuevo conserva el límite apilado y no modifica el
estado durante las vistas previas. Dos Caras utiliza bits 11–12, con un límite fijo de 2.

Se mantienen los buffs de agosto. Se rechazan nuevos riders para Lluvia de Familiares y nuevos
ataques gratuitos que desplazarían Estrella Fugaz. Embate mejorado a 1E conserva 15 de daño: conservar 19
habría eclipsado innecesariamente otros ataques. Hidromancia queda por encima de Deflect en
Bloqueo; vigilar su densidad junto a la protección propia de Caster en partidas reales.

Límite de evidencia: los snapshots del contador no demuestran una reanudación de partida con
las propiedades previas de Dos Caras/Retorno de Escapada. Se verifican sus rutas y el presupuesto
nuevo con fixtures; la reanudación y el balance de Caster defensiva necesitan partida real.

Builds MAIN/BETA correctos. Pruebas nativas: 3.838 comprobaciones por cada uno de los tres
cruces de DLL/runtime; 240 comprobaciones de formato, paridad y SimpleLoc en cinco idiomas.
PCK de 2.388 entradas verificado; único recurso nuevo: el contador de Recarga y su UID.
Arte, IDs y modelos intactos. Publicado en su ítem existente de Workshop.

## Mordred — v0.1.21, verificado y publicado

Revisados 78 modelos, 68 recompensas. Se conserva la identidad de defender/cargar con el casco,
exponerse en Rebelión y gastar estrellas en críticos para preparar Clarent Blood Arthur.
El cambio de forma mantiene su límite de dos activaciones por turno y el bonus crítico de los
poderes sigue limitado al primer impacto. Starter, NPs, Clímax permanente e IDs intactos.

| Carta | Cambio | Decisión que mejora |
|---|---|---|
| Instinto de Batalla | 0E; gasta 30 estrellas, roba 3/4; Agotar | Cambia parte del próximo crítico por una mano jugable. Coste de estrellas fijo también con mejoras repetidas. |
| Rugido de Rebelión | Cambia de forma, roba 2, Agotar; mejora conserva 10 estrellas | Conector fuerte que no permite reciclar dos copias indefinidamente. |
| Saqueo del Tesoro Real | 0E; gasta 30 NP, gana 1/2 Energía; Agotar | Ofrece Energía a cambio de retrasar la ulti; reemplaza la carga redundante de NP/estrellas. |
| Guardia Insolente | Añade robo 1 a 5/8 Bloqueo y 10/20 NP; conserva 1E | Defensa pequeña que sostiene la mano sin desplazar la defensa gratuita. |
| Guardia del Torneo | Retener desde la base; conserva 9/12 Bloqueo y 10/20 estrellas | Reserva defensa y munición para la ventana crítica. |
| Carga Temeraria | La mejora reduce 3E a 2E; mantiene 26 de daño | Deja Energía para preparar el golpe; reemplaza el aumento a 33 de daño. |
| Visita Relámpago | En Clímax da 4/6 Bloqueo en lugar de cambiar de forma | Evita una carta vacía al alcanzar la forma permanente. Fuera de Clímax conserva ida y retorno. |

Se descarta Instinto 0E con coste decreciente de estrellas: a +3 llegaba a cero. También se
rechaza el robo 3 reutilizable, que podía cerrar un ciclo con las conversiones del personaje.
Agotar mantiene finita la nueva ventana de robo. El rescate de Visita da Bloqueo, sin estrellas,
para no devolver el coste de Instinto durante una vuelta gratuita.

Cien Espadas Astilladas ya paga **50 estrellas en total**, incluso si el resolutor crítico
las descontó antes del efecto. Un observador oculto registra el pago del mismo `CardPlay`;
Crítico Listo no cuenta como pago de estrellas. Se instala al entrar la carta en combate y
funciona también cuando otro personaje la obtiene, sin darle las pasivas de Mordred.
El recibo se limpia al terminar la jugada y no se reutiliza en una repetición.

Caballero del Relámpago Rojo y La Espada Más Radiante limpian su estado al terminar cada carta:
la siguiente vista previa vuelve a mostrar el bonus correcto. Odio Acumulado conserva su límite
mejorado con un contador oculto sin la antigua restricción de dos bits, migrando usos anteriores
sin alterar los bits vecinos. La versión publicada fallaba en la cuarta pérdida de Vida.

Textos revisados en cinco idiomas: 15 archivos, 275 claves modificadas, incluidas las 30 claves
nuevas de los dos poderes ocultos. Se aclaran primer impacto crítico, robo sin barajar, gastos,
Clímax y límites de Saberface; se eliminan keywords repetidas en el cuerpo de las cartas.

Verificado: builds MAIN/BETA sin warnings ni errores; **3.444 comprobaciones por cada cruce**
MAIN→MAIN, MAIN→BETA y BETA→BETA. Incluyen modelos, clonación/serialización de cartas, mejoras
con Infinite Upgrades hasta +5, pagos, ramas de forma, eventos críticos, migración y reset del
contador. **380 comprobaciones de formato**, paridad de cinco idiomas y SimpleLoc correctos.
Auditor de contexto: cero hallazgos. PCK de **1.519 entradas**, sin diferencias inesperadas;
únicos recursos nuevos: ambos poderes ocultos y sus UIDs. DLL de entrega MAIN, JSON y PCK
preparados en `dist/MordredSaber/` y publicados en el ítem existente de Workshop.

Límite de evidencia: las pruebas automatizadas no sustituyen una partida real ni comprueban
recortes visuales o una sesión cooperativa conectada. El paquete de estado del contador valida
su `Amount`; no demuestra la persistencia de otros campos ordinarios de poderes antiguos.
Los ocho personajes restantes, FGOCore y U-Olga conservan sus fuentes y DLL/JSON/PCK por SHA-256.

## Shuten — v0.1.12

Revisados los 80 modelos y las 68 recompensas. Se conservan Veneno, Sake, Estilos Assassin/Caster,
Cruce y los dos NP. La carencia principal era de preparación gratuita y Energía inmediata;
las recompensas de coste 0 pasan de 5 a 8. No se añade otro recurso ni un motor nuevo de robo.

| Carta | Cambio base → mejora | Límite y motivo |
|---|---|---|
| Aliento Embriagador | 0E, 6/8 Veneno, 10 Sake, Agotar | Preparación individual fuerte y finita; antes era inferior a la firma inicial de 1E. |
| Agarre de Vísceras | 0E, 1/2 Débil; 20 Sake si el objetivo ya tenía un debuff | Permite preparar Caster sin gastar Energía; no roba ni cuenta su propio Débil para el bono. |
| Trago Protector | 2→1E; conserva 14 Bloqueo y +6 al pagar 20 Sake | La mejora permite continuar el turno; sustituye el incremento anterior a 18/+8. |
| Colección de Antigüedades | 0E, roba 2/3, devuelve una arriba del mazo, 10 Sake; Agotar | Filtrado puntual sin consumir la Energía defensiva; dos copias no se reciclan gratis. |
| Última Gota | 0E, próximo Veneno +5; paga 20 Sake si puede para ganar 1/2 Energía; Agotar | Reemplaza la ganancia de Sake; sin banco sólo prepara Veneno. No roba ni acumula amplificadores. |
| Magia de la Especie Oni A | 2→1E; +1 Fuerza al equipo, +1 OC y 30 Sake propios; Agotar | Descuento en lugar de aumentar además la Fuerza propia. |
| El Banquete Nunca Termina | 2→1E; Cruce y pago de 20 Sake al terminar el turno dan 1E al siguiente | Inversión inicial menor; conserva pago, demora y poder no acumulable. |

Precedentes locales MAIN/BETA: Deadly Poison como aplicación repetible de Veneno, Prepared y
Acrobatics como filtrado, Adrenaline como extensión finita del turno. Última Gota exige banco
y no roba; comparte ese banco con los remates Caster. No se abarata Paso sin Presencia a robo
2 gratis reutilizable: dos copias podían sostener el reciclaje sin reducir la mano.

Se corrige además el reconocimiento de Fuerza negativa como debuff en Agarre/Copa de Medianoche.
Los recursos quedan excluidos de ese predicado. El log recibido reveló otros dos fallos corregidos:
375 descripciones usaban sufijos `[Assassin]`/`[Caster]` como etiquetas BBCode sin cerrar, y los tres
pools solicitaban iconos de Energía con un prefijo sintético sin texturas. Ahora muestran Estilos
entre paréntesis y usan el prefijo de Energía vanilla `ironclad`. Los cinco tooltips de Sake aclaran
que ambos Estilos pueden gastarlo; KOR/RUS de cartas conservan su fallback inglés previo.

Verificación: builds MAIN 0.107.1/BETA 0.111.0 sin warnings ni errores; **5.777 comprobaciones por
cruce** MAIN→MAIN, MAIN→BETA y BETA→BETA. Incluyen los 80 modelos, clonación/guardado, efectos
instrumentados, pagos con 0/19/20 Sake, mejoras reales Infinite Upgrades hasta +5, formato y BBCode
de cartas en cinco idiomas, y rutas de Energía. El baseline reproduce 759 fallos de comprobación
(750 variantes de texto, seis rutas de imagen, tres condiciones de debuff); el candidato los pasa.
Las pruebas usan BaseLib 3.4.5/RitsuLib 0.5.10; las versiones 3.4.7/0.6.7 del reporte se inspeccionaron
por decompilación, sin ejecutar una sesión Windows con ellas.

PCK de **1.373 entradas** verificado, con textos/manifiesto exactos, hashes de entradas y sin DLL
embebidas. A petición del usuario se incluye el fondo `酒吞童子.jpeg` de 524×381 sin editar sus
bytes; la escena final carga y se renderiza desde el PCK a 1920×1080. El render aislado no reproduce
el menú completo. FGOCore conserva fuentes y DLL/JSON/PCK respecto al inicio de esta tarea.

Pendiente: playtest del primer turno de Veneno, competencia de Última Gota con el gasto Caster,
UI y cooperativo real. El log contiene dos partidas individuales iniciadas; no reproduce la causa
del botón ausente en la captura. No se declara corregido ni se fuerza el botón. Evidencia fuera del
repositorio: `/home/Fujimaru/Reports/sts2-shuten-start-design-2026-10-08/`.

Publicada el 08/10 a las 23:09:22 UTC en el ítem público 3774222164, sin recompilar el candidato.
SteamCMD y API confirmados, hashes del paquete intactos y título/portada conservados. Evidencia
de entrega: `/home/Fujimaru/Reports/sts2-workshop-shuten-2026-10-08/`.

## Alcance pausado y reanudación de Shuten

El usuario pidió terminar Mordred y parar; después se publicaron los cuatro terminados. El pedido
del 08/10 reanudó únicamente Shuten, aplicada y publicada por pedido posterior. Gilgamesh, Okita,
Oberon, Siegfried, Tiamat, Kagetora y Astolfo siguen sin iniciar esta ronda.
