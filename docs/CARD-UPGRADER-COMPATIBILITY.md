# Card Upgrader y U-Olga

U-Olga admite **Card Upgrader 0.4.3, 0.9.0, 0.9.1 y 0.9.3**
([Workshop 3805727667](https://steamcommunity.com/sharedfiles/filedetails/?id=3805727667)).
Es la ruleta de atributos; `Infinite Upgrades` es otro mod que repite la mejora normal.
La integración es opcional y también admite la combinación de ambos.

## Alcance

Los 74 modelos básicos/comunes/infrecuentes/raros de U-Olga tienen un perfil explícito.
La ruleta ofrece parámetros consumidos por la resolución de la carta: NP, estrellas,
robo, bonificaciones condicionales, bloqueo de la segunda opción y efectos de poderes.
No ofrece los NP manifestados, Decretos ni cartas de elección.

Los campos informativos permanecen excluidos: impactos constantes, umbrales y máximos del
motor, el robo fijo de `AllThatSavedUpMana`, el crítico fijo de `RulerOfThisPlanet`, el coste
fijo de `ConfiscationOrder` y otros valores que el efecto no lee de la carta. `FutileStruggle`
sólo ofrece rebajar Energía: sus tres cifras impresas son constantes del poder; la antigua
opción de Fuerza de Card Upgrader no cambiaba su efecto.

La primera mejora normal conserva sus valores. Dos reductores repetibles quedan acotados:
la cuenta de `ThreeTwoOne` no baja de 1 turno y la fatiga de `UnparalleledEx` no baja de 0.
Desde v0.1.5, la mejora normal de Sin Precedentes conserva la deuda de 1; la ruleta puede
seguir reduciéndola dentro de ese suelo, sin volver a cambiar el coste base de 0/Agotar.
No se modifica la metaprogresión ni los appends.

## Apuestas y límites

Los límites siguientes acotan **nuevas apuestas**, no recortan mejoras normales ni poderes
ya apilados. Las probabilidades, defectos y rasgos siguen perteneciendo a Card Upgrader.
Su `balance.jsonc` continúa definiendo peso, curva, probabilidades y máximo por apuesta de
cada familia; la integración respeta un máximo configurado más restrictivo.

| Atributo | Tramo | Límite del atributo al apostar | Familia |
| --- | ---: | --- | --- |
| Ganancia de NP / estrellas | 10 | 300 NP / 100 estrellas | resource |
| Coste de NP / estrellas | −10 | mínimo 10 | drawback |
| Robo inmediato / por turno | 1 | 10 / 5 cartas | draw |
| Energía de Trono de la Bestia VII | 1 | 3 por turno | energy |
| Cuenta de 3, 2, 1 | −1 | mínimo 1 turno | drawback |
| Sello de habilidad / bloqueo de curación | 1 | 3 / 5 turnos | power |
| Críticos preparados / Buffer | 1 | 3 | power / familia nativa de Buffer |
| Daño, bloqueo y bonos continuos | 1 | límites de almacenamiento del mod | damage / block / scaling |

Los suelos de coste son propios de la **rebaja apostada**. Si las mejoras normales alcanzan
un coste menor, se conserva ese resultado y se reduce el descuento almacenado que ya no cabe.
La ruleta puede seguir concediendo coste cero de Energía: es una regla del mod externo.

Olga Cutter, Double Sanction y UFO se valoran como 2, 2 y 3 golpes. El multiplicador se calcula
por objetivo; no depende de una escena ni de enemigos vivos después del combate.

Reasignación de Fondos (ajuste 2026-10-04) conserva las apuestas `StarCost` y `Cards` en su
orden original. Su devolución de 1 Energía por turno entre copias no es un atributo apostable;
la mejora nativa sólo rebaja estrellas. El NP, incluido su apoyo en Protectora, sigue excluido.
Este ajuste no amplía el contrato de versiones externas validado abajo.

## Implementación y persistencia

- FGOCore ordena su parche de `UpgradeInternal`: captura el coste después de que Card Upgrader
  retire su descuento y termina antes de que lo reponga. No cambia la API pública compartida.
- El personaje registra su tabla de etiquetas en BaseLib y escucha `ModManager.OnModDetected`.
  También comprueba los mods ya cargados. MAIN y BETA resuelven la DLL en el contexto del juego,
  sin enlazar el campo `Mod.assembly`, eliminado en BETA.
- `CardUpgraderProfiles.cs` es la lista de parámetros permitidos. Los atributos nuevos usan
  `var:UOlgaMarieBeast.<Tipo>.<Variable>` o `vardown:...`; sólo sus claves reciben etiquetas y
  familias nuevas. Daño, bloqueo y otras claves previamente funcionales conservan su formato.
- `AttributeKeys.VarName` resuelve esas claves a la DynamicVar existente, también en preview y
  reconstrucción. El ledger, clonación, serialización y comunicación siguen siendo los originales
  de Card Upgrader. No se añade una propiedad guardada ni se cambia un ID de modelo.
- Las reducciones de variables se retiran durante la mejora normal y se reaplican dentro del
  suelo permitido. Carga y downgrade usan el mismo ajuste del ledger.
- La activación comprueba versión y firmas; si no coinciden, retira sus parches y registra la
  incompatibilidad. Una versión nueva de Card Upgrader necesita revisión antes de considerarse
  compatible con partidas que contienen estos atributos.
- El orden de atributos es estable. Card Upgrader sincroniza índices: los participantes deben
  usar las mismas versiones y configuración de balance. No hay perfiles para los otros personajes.

## Guardados anteriores al rediseño v0.1.5

Las apuestas retiradas de `OlgaGazer.ThreatNpCharge` y `DontMove.AttackNpCharge` migran a
`NpCharge`: se suman Gain/Loss a la clave activa y se elimina la anterior una sola vez.
Se conservan intentos, rasgo excepcional, crecimiento y planta de recompensa. Cuando la suma
supera el límite de 1.000.000, los aliases antiguos conservan su pago sin truncarlo.
Las claves retiradas no se ofrecen ni aceptan apuestas nuevas.

Cañón conserva un campo NP de base 0 y alias de lectura: las apuestas antiguas siguen dando NP
(y texto visible), pero no se ofrecen nuevas. Segunda Línea conserva `GuardianBlock` y su
posición; pasa a representar bloqueo del próximo turno y se etiqueta así en cinco idiomas.
Daño/bloqueo actuales no se fusionan con esa inversión. ¡No Te Muevas! añade Débil a su perfil.
No se agregan IDs persistentes ni un formato nuevo de guardado.

## Energía y mejoras de v0.1.7

Requisitoria cuesta 0 y gana 1/2 Energía junto a 20 NP. Conserva su perfil de `NpCharge` y el
orden original: la Energía ganada no es una nueva apuesta. Las inversiones antiguas de NP se
suman a la nueva base 20, nunca se convierten en Energía. Mejoras normales repetidas aumentan
la Energía ganada, mientras el NP permanece en su base más las inversiones.

Evacuación mejora a coste 0 conservando 10 Bloqueo; Apuntar quita Agotar al mejorar sin aumentar
las 10 estrellas; Discurso mejora a coste 0 conservando 20 NP. Se preservan las apuestas de
Bloqueo, estrellas, NP y descuentos de Energía que sigan siendo aplicables. La reconstrucción
retira los antiguos aumentos de la mejora nativa y aplica el nuevo diseño, sin borrar apuestas.
La mejora gratuita de Evacuación se conserva en niveles posteriores; Apuntar reutilizable
mantiene suelo 1 con Infinite Upgrades, salvo descuentos comprados en Card Upgrader.

Se habilita exactamente la versión externa **0.9.1** tras comparar su DLL con la 0.9.0 y
ejecutar el adaptador real en MAIN/BETA. Los cambios externos de opciones generadas, límites
por apuesta y presentación no alteraron las firmas ni el ledger que usa la integración.
El guard de versión y las comprobaciones de miembros siguen activos; no se admite cualquier 0.9.x.

## Verificación y límites de la evidencia

Pruebas aisladas en MegaDot con DLL reales: MAIN 0.107.1, BETA 0.111.0, ambos órdenes de los
parches de coste, perfiles, familias, tramos, límites, etiquetas, clonación, `ToSerializable` /
`FromSerializable`, downgrade y mejoras sucesivas. Se comprueban también los rasgos Eco,
Inagotable y Despertar y entradas reales a los efectos de recursos/poderes.

Las pruebas de efectos sustituyen la entrega de recursos y el despacho de comandos para evitar
esperas, VFX e infraestructura de partida; no demuestran combate completo ni red. Falta playtest
gráfico de la ruleta y una partida cooperativa. Los límites de apuestas necesitan feedback de
balance; no se afirma que todas las combinaciones del mod externo estén libres de infinitos.

Evidencia detallada y comandos: `/home/Fujimaru/Reports/sts2-card-upgrader-implementation-2026-09-25/`.
La sonda de enlace del repo valida además las firmas opcionales si se define
`FGO_CARD_UPGRADER_DLL` con la ruta de la DLL externa; sin esa variable declara la comprobación
opcional como omitida. No ejecuta el inicializador de Card Upgrader.

Verificación del rediseño y de 0.9.0: 2.278 comprobaciones por combinación MAIN→MAIN / MAIN→BETA
con cada versión externa. Incluye migración con ganancias/pérdidas y metadatos, recarga
idempotente, overflow, clones, mejoras +1…+4, downgrade y efectos de inversiones antiguas.
Evidencia: `/home/Fujimaru/Reports/sts2-uolga-design-implementation-2026-10-04/upgrader-probe/`.

Verificación de v0.1.7: **2.646/2.646 por combinación** MAIN→MAIN / MAIN→BETA con cada DLL
externa 0.4.3, 0.9.0 y 0.9.1. Incluye los contratos anteriores más inversiones guardadas de las
cuatro cartas, costes, retirada de Agotar, mejoras hasta +5, clones, guardado/carga y downgrade.
Las DLL externas están identificadas por SHA-256 en cada ejecución; no se redistribuyen.
Evidencia: `/home/Fujimaru/Reports/sts2-uolga-energy-implementation-2026-10-06/upgrader-probe/`.

En BETA **0.113.1**, las cuatro DLL externas pasaron **2.646 comprobaciones cada una**. En
0.9.3, el guardado conserva el límite de 1.000.000 por contador y el canje multijugador conserva
el índice de atributo. Las familias nuevas de la ruleta y la opción de reparación garantizada
mantienen los perfiles de U-Olga.
