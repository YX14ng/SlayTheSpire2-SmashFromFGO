# U-Olga: energía, cartas gratuitas y mejoras

Fecha: 2026-10-06. **Ronda aprobada e implementada en v0.1.7 local.** El usuario confirmó que
los comentarios de Workshop se refieren a U-Olga y pidió aplicar los cambios recomendados.
El diagnóstico conserva la referencia v0.1.6; las cuatro reglas aprobadas ya están en código,
textos y paquete. Publicación pendiente; la evidencia de implementación figura al final.

## Diagnóstico previo: v0.1.6

La Directora sigue convirtiendo NP en un efecto inmediato o en órdenes para los próximos turnos.
Las estrellas sirven para críticos y para comprar recursos. El ajuste debe facilitar jugar ese
motor conservando sus decisiones de gasto y la transformación irreversible.

El comentario sobre falta de energía tiene respaldo en el pool actual: **Reasignación de Fondos
es la única recompensa que devuelve energía inmediatamente**. Exige estrellas y su devolución
se limita a una resolución por turno entre todas las copias. Trono de la Bestia VII es una rara
con efecto desde el próximo turno; el apoyo energético del NP exige estar en forma Guardiana y
también llega al turno siguiente. Ninguno sustituye una segunda herramienta de energía accesible.

La cantidad de cartas gratuitas requiere más contexto:

| Coste base | Recompensas de U-Olga |
|---|---:|
| 0 | 9 |
| 1 | 50 |
| 2 | 8 |
| 3 | 1 |
| Total | 68 |

De las nueve gratuitas, cuatro tienen Agotar: Trámite Urgente, Salen Estrellas, Anexo al Decreto
y Sin Precedentes EX. Mandato, Informe, Reasignación y Confiscación exigen pagar otro recurso.
Parte de Batalla depende de Expuesta y tiene un uso por copia/turno. **Ninguna da daño o Bloqueo
inmediato**. Anexo prepara un Decreto; no entrega por sí mismo esa defensa.

Sólo **3 de 68 mejoras** reducen energía: Requisitoria, Salen Más Estrellas y Trono. Ninguna quita
Agotar. Esto no significa que las otras 65 sean simples aumentos: también hay cambios de umbral,
plazo y efectos nuevos. Sí deja poco margen para mejorar el coste de jugar una mano.

Los Decretos, NP y elecciones generadas no se cuentan como recompensas que puedan encontrarse
para arrancar el mazo. Hay 85 modelos, pero siguen siendo 68 recompensas. El mazo inicial tiene
diez cartas de coste 1 y no contiene recuperación directa de energía.

### Comparación con las versiones vanilla soportadas

Inventario de recompensas Common/Uncommon/Rare; excluye cartas de energía X del numerador de
coste 0. La cifra se refiere sólo a energía: puede haber pagos de estrellas, vida o Agotar. Incluye contenido
desbloqueable y cooperativo, por lo que no representa probabilidades individuales de recompensa.

| Personaje | Coste 0 MAIN / recompensas | Coste 0 BETA / recompensas | Mejoras que bajan energía MAIN / BETA |
|---|---:|---:|---:|
| Ironclad | 11/82 | 12/85 | 10/9 |
| Silent | 14/82 | 16/85 | 10/11 |
| Defect | 15/82 | 15/85 | 6/7 |
| Necrobinder | 9/82 | 9/85 | 7/7 |
| Regent | 18/82 | 19/85 | 6/7 |
| U-Olga | 9/68 | 9/68 | 3/3 |

U-Olga tiene 13,2% de recompensas de coste 0, cerca del 13,4% de Ironclad MAIN. Regent además
usa su propia moneda. No hay una cuota universal que deba alcanzarse: importa poder defenderse,
preparar el motor y aprovechar lo robado. Las mejoras vanilla también pueden quitar Agotar;
por ejemplo, Hologram y Fusion. **Calculated Gamble en estas versiones mejora con Retener y
conserva Agotar**; no debe usarse su mejora de StS1 como precedente de StS2.

## Ronda aplicada: cuatro cartas

Se conservan rarezas, nombres e IDs. `x/y` significa base/mejorada. No hay nueva moneda, selector,
power ni contador por turno. El arte oficial vigente sigue correspondiendo a las funciones.

| Carta | v0.1.6 | v0.1.7 | Función y coste de oportunidad |
|---|---|---|---|
| **Requisitoria** — poco común, Habilidad propia | 1/0 energía, 50 NP, Agotar. | **0 energía; gana 1/2 energía y 20 NP. Agotar.** | Segunda fuente inmediata de energía, incluso con ambos bancos vacíos. Entrega menos NP por copia a cambio de permitir jugar más de la mano. Conserva la NP como vínculo con el personaje. |
| **Evacuación de Personal** — poco común, Habilidad propia | 1 energía, 10/14 Bloqueo. | **1/0 energía, 10 Bloqueo en ambas versiones.** | La mejora permite defenderse después de gastar la energía. Se renuncia a los cuatro puntos adicionales a cambio de liberar una energía; no añade generación de NP ni robo. |
| **Apuntar y Derribar** — poco común, Habilidad propia | 1 energía, 1 Crítico Listo y 10/20 estrellas. Agotar. | **1 energía, 1 Crítico Listo y 10 estrellas. La mejora quita Agotar.** | Pasa de preparación de un único ataque a soporte reutilizable del mazo crítico. Sigue compitiendo por energía y por espacio en la mano. |
| **Hora del Discurso** — rara, Habilidad de equipo | 1 energía; todos los jugadores roban 2; U-Olga gana 20/30 NP. Agotar. | **1/0 energía; todos roban 2; U-Olga gana 20 NP. Agotar.** | La mejora deja energía para jugar las cartas robadas; en solitario sigue teniendo un uso claro. Preserva el soporte cooperativo. |

Con estas cuatro cartas hay **10 recompensas de coste 0 base y 13 mejoradas**, frente a
9 y 11. Las mejoras que reducen coste pasan de tres a cuatro: Requisitoria mejora la
energía ganada; se añaden Evacuación y Discurso. Una mejora quita Agotar. El propósito
es ampliar funciones, no inflar el porcentaje.

Requisitoria se compara funcionalmente con **Adrenaline**: ésta es rara, cuesta 0, entrega 1/2
energía, roba dos y se agota. La candidata entrega NP en lugar de robo. **Bloodletting** (común
en MAIN, poco común en BETA) y **Turbo** (común) cuestan 0 y dan 2/3 energía, con pago de vida o Void; sirven para
comparar fricciones, no para trasladarles literalmente sus cifras a U-Olga.

Evacuación+ sería más Bloqueo por carta que **Deflect+** (común, 0 energía, 7 Bloqueo), a cambio
de ser poco común y necesitar mejora para ser gratuita. Es deliberadamente fuerte y requiere
comparar picks con Segunda Línea y Oficina. Apuntar+ conserva coste 1 como Hologram+, aunque sus
efectos son diferentes. Discurso+ intercambia la energía de Adrenaline por NP y alcance cooperativo;
su valor relativo en equipos necesita prueba, no se multiplica su NP por número de jugadores.

## Interacciones y límites

- **Reasignación conserva su límite compartido.** La nueva Requisitoria es otro acceso a energía,
  no una razón para hacer que múltiples Reasignaciones la produzcan indefinidamente. Requisitoria
  y Discurso conservan Agotar; duplicaciones nativas pueden repetir sus efectos con usos finitos.
- **Evacuación no paga su propio reciclaje.** No produce NP, estrellas, energía ni robo. Se
  prefiere a convertir Partida de Defensa en una fuente recurrente y gratuita de Bloqueo + NP.
- **Apuntar+ mantiene coste 1, no roba y no produce NP.** Crítico Listo sigue teniendo su límite
  compartido de tres cargas. La mejora aporta duración a la estrategia, no un motor gratuito.
- **No abaratar Presupuesto Auxiliar a 0 sin cambiar su contrato.** Dos copias gratuitas pueden
  robarse entre sí en un mazo residual y generar NP sin gastar energía. Con el resto del motor
  eso habilita repetir payoffs. No es equivalente a una defensa gratuita sin robo.
- **No quitar Agotar de Trámite/Requisitoria/Discurso por regla general.** Son combustible y robo
  del motor. Tampoco se propone quitarlo a Licencia Paga: permitir curación recurrente cambia la
  economía de vida de la run. Agotar también puede ser ventajoso al adelgazar el mazo.
- **Riesgo anterior que sigue abierto:** Maná Tan Bien Guardado roba dos por cada vaciado total,
  sin límite por turno. Sus estrellas acumuladas, Mandatos mejorados y Garantía pueden sostener
  ciclos de conversión en un mazo residual. El límite de entrega de Decretos no demuestra por
  sí solo que el resto del motor sea acíclico. Esta revisión no certifica ausencia global de
  infinitos ni modifica ese poder incidentalmente.

Con Card Upgrader ya pueden comprarse coste 0, NP y robo adicionales. Por ejemplo, hacer gratuita
Partida de Defensa abarataría el montaje de dos copias con 20 NP cada una y dos Confiscaciones+
de robo 3: un mazo residual de cuatro cartas puede reciclarse, ganar NP y bloquear indefinidamente.
Ese caso favorece elegir Evacuación para esta ronda. No demuestra que el paquete esté libre de
otros infinitos con la ruleta; la [compatibilidad vigente](CARD-UPGRADER-COMPATIBILITY.md) permite
coste 0 y no promete ese resultado. La propiedad externa Inagotable también elimina la fricción
de Agotar: debe evaluarse aparte del diseño sin mods externos.

## Escenarios de comparación

Son estados de papel contra el código leído, **no partidas ni pruebas nativas ejecutadas**:

| Estado | Efecto que se busca observar |
|---|---|
| 0 energía, 0 NP/estrellas; Requisitoria base en mano. | La candidata da 1 energía y 20 NP y se agota; permite pagar una carta de coste 1. La actual sin mejorar no se puede jugar. |
| 3 energía; Presupuesto Auxiliar y tres cartas útiles de coste 1, más Requisitoria. | Requisitoria candidata permite jugar Auxiliar y las tres cartas. La actual cobra energía para NP; incluso mejorada no aumenta el presupuesto de tres jugadas pagadas. El escenario supone capacidad de mano y objetivos válidos. |
| 0 energía, amenaza de daño, Evacuación+ en mano y sin modificadores de Bloqueo. | La candidata entrega 10 Bloqueo; la actual no se puede pagar. Con energía disponible, la versión actual entrega 14: existe una renuncia real. |
| Combate largo con varias vueltas de mazo y ataques críticos importantes. | Apuntar+ debe volver a servir después de su primera utilización, pagando energía cada vez. Revisar que no se convierta en pick obligatorio frente a generadores de estrellas. |
| Discurso+ al final de una mano, solo y en cooperativo. | La candidata roba conservando energía y entrega 20 NP; la actual deja una energía menos pero 30 NP. Comparar manos jugables, bancos y número de selecciones, no sólo cantidad robada. |

## Implementación y validación

1. Aplicadas únicamente las cuatro reglas. Se mantienen 68 recompensas/85 modelos, mazo inicial,
   economía compartida, formas, NP, appends y ventana de Autoridad.
2. Las inversiones guardadas conservan claves y orden: Requisitoria/Discurso `NpCharge`, Apuntar
   `Stars`/`CritReady`, Evacuación `Block`. La energía nueva de Requisitoria sólo crece con la
   mejora nativa; no se ofrece como atributo apostable ni recibe antiguas apuestas de NP.
3. Verificadas mejoras normales/repetidas hasta +5, clonación, guardado/carga y downgrade.
   Card Upgrader 0.4.3, 0.9.0 y 0.9.1 pasan 2.646 comprobaciones por versión/runtime MAIN/BETA.
   La 0.9.1 instalada conservaba el contrato del adaptador al comparar assemblies; se añade
   sólo esa versión exacta, manteniendo las comprobaciones de tipos y firmas.
4. Requisitoria usa el símbolo de energía en los cinco archivos de idiomas; KOR/RUS conservan
   el fallback inglés documentado. Las 40 vistas base/mejoradas pasan el render nativo; Agotar
   desaparece en Apuntar+, los costes y cifras se corresponden con sus efectos. Pruebas aisladas
   de resolución en ambas formas: 94 por combinación MAIN→MAIN, MAIN→BETA y BETA→BETA,
   incluyendo duplicación finita, equipo vivo, destinos de pila y recursos.
5. **Pendiente de playtest:** comparar primeras vueltas, élite, jefe largo y transición a Guardiana.
   Registrar energía inutilizada, cartas que se quedan sin poder jugar y upgrades elegidos.
   Las pruebas aíslan comandos y UI; no certifican diversión, balance global ni cooperativo en red.

Cabeza de la Casa Animusphere a coste 1 conserva interés como segunda ronda del estudio previo.
No hace falta mezclar aquí ese cambio de setup ni Nacionalización/Forcejeo para resolver el
comentario principal.

## Evidencia y revisión

Para el diagnóstico se leyó el pool v0.1.6, sus poderes, mazo inicial y las compatibilidades. El inventario tiene
85 modelos/68 recompensas y hashes de fuentes; los catálogos vanilla se contrastaron de nuevo
contra los C# de MAIN 0.107.1/BETA 0.111.0. Son los targets soportados, no una afirmación sobre
la versión más reciente de Steam. Hubo una segunda lectura independiente de economía y ciclos.

Fuentes de implementación: [comunes](../UOlgaMarieBeast/UOlgaMarieBeastCode/Cards/Common/CommonCards.cs),
[poco comunes](../UOlgaMarieBeast/UOlgaMarieBeastCode/Cards/Uncommon/UncommonCards.cs),
[raras](../UOlgaMarieBeast/UOlgaMarieBeastCode/Cards/Rare/RareCards.cs),
[poderes raros](../UOlgaMarieBeast/UOlgaMarieBeastCode/Powers/RarePowers.cs) y
[perfiles de mejoras](../UOlgaMarieBeast/UOlgaMarieBeastCode/Compatibility/CardUpgraderProfiles.cs).
Inventario, hashes y lectura independiente:
`/home/Fujimaru/Reports/sts2-uolga-energy-2026-10-06/`.

Implementación y evidencia v0.1.7: `/home/Fujimaru/Reports/sts2-uolga-energy-implementation-2026-10-06/`.
Builds MAIN/BETA sin warnings ni errores; paquete de 2.588 entradas, 40 JSON y 49 fuentes C#
coincidentes con el árbol. Diez entradas cambiadas, ninguna alta/baja; arte, animaciones y
1.231 imports conservados. FGOCore v0.1.30 no cambia. El paquete está en `dist/UOlgaMarieBeast/`;
no se ejecutó Steam ni se publicó la actualización.
