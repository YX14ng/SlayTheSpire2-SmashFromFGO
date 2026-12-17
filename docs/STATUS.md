# STATUS — estado actual (alta densidad)

Backlog canónico de futuros personajes: [`CHARACTER-TODO.md`](CHARACTER-TODO.md).

## 2026-12-16 — FGOCore 0.1.41, U-Olga 0.1.16 y actualización del plantel

Steam aceptó 14 paquetes para MAIN 0.111.1 y [BETA 0.115.0](https://store.steampowered.com/news/app/2868840/view/737064457493021249).
La API confirmó los 14 cambios de contenido y sus tamaños. Al cierre, la vista de autor de las
14 fichas indicaba que la última versión esperaba aprobación de un moderador. Steamworks confirmó
también el título y el texto chino de U-Olga. Los paquetes enviados coinciden con `dist/`.
Requieren BaseLib 3.4.10 y RitsuLib 0.6.23. Los 13 personajes requieren FGOCore 0.1.41.

La [ficha de U-Olga](https://steamcommunity.com/sharedfiles/filedetails/?id=3801388221) recibió
una actualización de texto en inglés y chino simplificado. Ambas versiones aclaran al inicio
que 82 de las 85 ilustraciones se generaron con IA mediante ChatGPT Images. Steamworks confirmó
los dos textos y conservó el paquete 0.1.16, los títulos, la portada y las dependencias.
La vista de autor aún indicaba que faltaba la aprobación de moderación.

La beta añadió `DamagePreviewTiming` a los modificadores de pérdida de vida. La DLL universal de
MAIN usa sus métodos originales en MAIN y adapta las tres fases afectadas en BETA. La cobertura de
Mash conserva el daño en cada golpe confirmado y evita que una vista previa lo sobrescriba.
Se probaron también Evasión, Alzarse, Guardiana, Escamas, Corona, Sueño, Pared Absoluta y Amuleto de Fou.

U-Olga incorporó [82 ilustraciones aprobadas](ART-AUDIT.md) en dos tamaños. Buster, Arts y Quick
conservan el arte original de FGO. Los ejecutables oficiales con Proton cargaron los 14 mods.
Las 172 texturas coincidieron en ambas ramas. U-Olga eligió una recompensa de Neow y llegó al
mapa con ella en las dos versiones. Pasaron las 269 regresiones, 84 casos adicionales de pérdida
de vida, la validación de las 952 cartas y los 14 PCK. No se repitieron una partida completa,
el cooperativo en red ni la visita a la tienda. Los registros conservan el aviso del adaptador
de tienda y mensajes del motor durante la precarga y el cierre del entorno de prueba.

[Informe, versiones y fichas](/home/Fujimaru/Reports/sts2-fgo-update-20261216-hWVvWw/informe.md) · [Comprobación de Steam](/home/Fujimaru/Reports/sts2-fgo-update-20261216-hWVvWw/publicacion/result.json)

## 2026-12-15 — Llamarada Solar de U-Olga Marie

Se aprobó la v8 como ilustración final y referencia visual para las próximas cartas de U-Olga.
El [proceso con Claude y ChatGPT Images](ART-CARDS-CLAUDE.md) documenta cómo verificar el ataque
en FGO, preparar las referencias y corregir la imagen. El retrato se incorporó en v0.1.16.

## 2026-11-26 — correcciones de Workshop en FGOCore 0.1.40 y los trece personajes

Steam aceptó las 14 actualizaciones para MAIN 0.111.1 y BETA 0.114.0. En los 14 ítems se verificaron la nueva versión en la ficha, el cambio de identificador de contenido y el tamaño exacto del paquete. Black Barrel de Mash conserva los poderes que controlan encuentros y entrega Estrellas por las mejoras que retiró. Mordred, Kagetora y Shuten reconocen Fuerza negativa. El Manual de Astolfo reconoce las limpiezas completas. Polilla Halcón reconoce la primera Quick del turno y los tres efectos de Oberon reconocen los NP de otros personajes. Vuelo de la Polilla usa Quick y paga 10 Estrellas una vez. El Póster de Okita paga al gastar el último Aliento y el Refuerzo de Locura de Morgan funciona desde el turno en que se juega.

Los contadores de efectos prestados usan estados separados por personaje. Los guardados previos conservan el estado nativo. Heaven’s Feel, Muro Móvil y el bono del próximo Ataque de Artoria aplican el mismo criterio al cálculo del daño y al consumo. El nivel de Vínculo reutiliza los umbrales predeterminados. Pasaron 81 casos con las DLL de la entrega en cada rama. Las 18 clases de marcadores conservan IDs propios y comparten seis claves de localización de FGOCore.

En los 13 personajes se conservaron los cuatro parlamentos del Arquitecto, repartidos entre primera visita y regreso, con botones de avance en los cinco idiomas. El analizador de compilación 0.2.1 admite el hablante que reconoce el juego. Astolfo recuperó la punta de la lanza con un render del modelo 400400 en un lienzo independiente de la resolución del monitor. Se retiraron 530 fotogramas sin uso de ocho paquetes. La vista de autor de las 14 fichas indicó que la última versión espera aprobación de un moderador antes de hacerse visible a otros usuarios. [Correcciones y pruebas](/home/Fujimaru/Reports/sts2-correcciones-workshop-2OXb9V/informe.md) · [Publicación por ítem](/home/Fujimaru/Reports/sts2-correcciones-workshop-2OXb9V/publicacion/publicacion.md)

## 2026-11-26 — FGOCore 0.1.39 y verificación cooperativa

Steam aceptó los archivos de los 14 ítems. La vista de autor del 26 de noviembre indicaba que la última versión esperaba aprobación antes de hacerse visible a otros usuarios. Los paquetes requieren RitsuLib 0.6.16 para MAIN 0.111.1 y BETA 0.114.0. En BETA, RitsuLib 0.6.15 revertía 433 parches al iniciar. Los trece personajes requieren FGOCore 0.1.39. Se conservaron las DLL verificadas y se actualizaron los manifiestos de los 14 paquetes. El cargador rechazó la dependencia antigua y aceptó la nueva en ambas ramas.

Astolfo y Okita terminaron dos partidas cooperativas con dos procesos del ejecutable oficial en una PC. Perdieron ante Vantom en el piso 16 de MAIN y ante Ruby Raiders en el piso 10 de BETA. Coincidieron los 402 y 227 checksums, respectivamente, incluida la ejecución de Hippogriff y los tramos posteriores a cargar la partida. Queda pendiente la conexión de Steam entre dos equipos físicos.

Neow habilitó sus tres opciones, entregó la reliquia elegida y permitió continuar al mapa con Astolfo y Kagetora en ambas ramas. Kagetora volvió a obtener Booming Conch en la semilla de regresión de BETA. [Pruebas y publicación](/home/Fujimaru/Reports/sts2-cooperativo-mFlPXhCn/cooperativo.md)

## 2026-11-26 — segunda revisión publicada, FGOCore 0.1.38

Steam confirmó las catorce actualizaciones de Workshop. Los trece personajes requieren FGOCore 0.1.38 para el pago de Noble Phantasms en jugadas automáticas y repeticiones. Se verificaron las DLL enviadas en MAIN 0.111.1 y BETA 0.114.0, con exenciones, sobrecarga y reembolsos. Se corrigieron los Caprichos de Astolfo, el robo de Oberon, el recuento de ataques de Okita y Siegfried, las activaciones por Veneno y los bonos de área de Shuten. Cuatro poderes conservan el valor de las mejoras repetidas con Infinite Upgrades.

La vista previa de crítico y la actualización del sprite en reposo asignaron cero bytes en las mediciones. Las cinemáticas siguen el bus SFX. La preparación de Workshop verifica el contenido que se enviará y las huellas de la DLL y los recursos de cada exportación. Los escenarios de combate corrieron en un proceso. Queda pendiente una partida multijugador completa entre dos equipos.

Versiones, ítems y pruebas en `/home/Fujimaru/Reports/sts2-correcciones-segunda-QzcSOlUi/publicacion.md`.

## 2026-11-26 — correcciones publicadas en MAIN 0.111.1 y BETA 0.114.0

Steam confirmó las actualizaciones de [FGOCore 0.1.37](https://steamcommunity.com/sharedfiles/filedetails/?id=3747876334), Mash, Morgan, Artoria, Okita, Oberon, Tiamat y Kagetora. Las mismas DLL se verificaron contra las dos versiones oficiales, incluidos los seis personajes que conservan la publicación del 24 de noviembre. Se cotejaron contenido, tamaños, versiones y visibilidad de los ocho ítems con la API pública.

Morgan completa los efectos de área si un enemigo muere durante la resolución. Fou salva a Mash una vez incluso a 1 PV. Cobertura respeta las defensas del aliado y de Mash. Velo de la Noche reconoce los Noble Phantasms de los trece Servants. Herencia de Galahad y Arma del Caballero generan cartas mejoradas en las dos ramas. Los efectos compartidos de las reliquias fundidas respetan la regla de Toy Box. El duplicado conserva su garantía en la tercera tirada y el fallback de pools deja pasar los errores ajenos.

Se probaron la carga y la liberación de las ocho formas alternativas, las consultas de disponibilidad de NP y de brillo de Okita, y el rechazo de paquetes obsoletos o incompletos antes de sustituir una entrega anterior. La verificación multijugador cubrió roles simulados de anfitrión y cliente. Queda pendiente una partida entre dos equipos.

Versiones por ítem y resultados en `/home/Fujimaru/Reports/sts2-correcciones-noviembre26-UwtMVa/publicacion.md`.

## 2026-11-24 — limpieza publicada en los 14 ítems de Workshop

SteamCMD actualizó [FGOCore 0.1.36](https://steamcommunity.com/sharedfiles/filedetails/?id=3747876334)
y los 13 personajes. En cada ítem la API pública confirmó la nueva versión, un identificador
de contenido distinto y el tamaño exacto de la DLL, el manifiesto y el PCK enviados. Los títulos
y las portadas coinciden con los que tenía cada publicación antes de la actualización.

La prueba de enlace de BETA 0.113.1 pasó para los 14 módulos con Card Upgrader 0.9.3.
Las DLL y 23.742 entradas de recursos coinciden por SHA-256 con el staging probado el 23 de
noviembre. Sólo cambió la versión de los manifiestos. La prueba de MAIN 0.111.1 queda pendiente
por falta de la instalación, al igual que una partida cooperativa completa.

Steamworks confirmó el título original y la descripción 0.1.12 en chino simplificado de U-Olga.

Versiones, tamaños y enlaces por ítem en `/home/Fujimaru/Reports/sts2-workshop-limpieza-Mz2oGrzz/publicacion.md`.

## 2026-11-23 — limpieza local de FGOCore y los 13 personajes

Los 14 proyectos comparten la detección de rutas y los targets de build y exportación.
Se retiraron 11 escaneos de Harmony en ensamblados sin parches y 98 consultas de existencia
de imágenes. En MegaDot, las 3.140 consultas a rutas de arte devolvieron el mismo recurso
que en Workshop. En los siete personajes que emitían 253 avisos al buscar retratos alternativos,
la misma prueba terminó sin avisos de retratos.

Los PCK de BETA 0.113.1 contienen 1.177 fuentes C# y 28 imágenes obsoletas menos que los
publicados y pesan 10.352.480 bytes menos en total. El auditor de paquetes comprueba que
la DLL se distribuye por separado y que el PCK excluye código .NET y archivos de proyecto.
MegaDot emitió avisos de exportación. Los 14 PCK pasaron el auditor y se montaron juntos
para cargar recursos y cotejar sus 405 tablas localizadas.
El inventario queda en 952 cartas de personaje. Las siete cartas compartidas que figuraban
también en Mash siguen en FGOCore con su arte y sus textos en los cinco idiomas.

En FGOCore se probaron la carga y liberación de formas, el reintento de recompensas con un
pool agotado y la sincronización de NP y estrellas ante llamadas simultáneas. La comparación
de Neow reprodujo las mismas opciones en 32 semillas por personaje con Astolfo, Kagetora e
Ironclad. Pasó la matriz de los 14 mods en BETA. U-Olga admite Card Upgrader 0.9.3 y las tres
versiones anteriores verificadas. Esta limpieza está en staging local. Quedan pendientes la
prueba en MAIN 0.111.1 y una partida cooperativa completa.

## 2026-11-23 — corrección de Neow publicada para Astolfo y Kagetora

En BETA 0.113.1, los paquetes publicados 0.1.17 de Astolfo y Kagetora fallaron al generar
las opciones iniciales de Neow. La ayuda de Booming Conch intentaba cargar un icono de energía
ausente incluso si la reliquia no iba a salir sorteada. Con las DLL y los PCK 0.1.18,
Neow generó tres opciones desbloqueadas para cada personaje en las mismas 32 semillas que
fallaban con 0.1.17. Cuatro semillas ofrecieron Booming Conch. Ironclad ofreció tres opciones
en las 32 semillas con ambos lotes. Filósofos de Colores conserva las claves propias de los dos.
En la prueba de interfaz de MegaDot, la sala habilitó los tres botones de recompensa y recibió
el índice y la opción esperados al pulsar cada uno con Astolfo, Kagetora e Ironclad.
La sonda registró la elección al recibirla en la sala, antes de otorgar la reliquia.

El control de recursos abarcó los 39 pools de cartas, reliquias y pociones de los 13 Servants.
Con el arreglo, MegaDot cargó los iconos grandes y de texto de los 39. El ZIP local contiene
ambos mods. Se verificaron las seis piezas y se comparó cada PCK con el publicado.
El exportador emitió avisos de su editor y los dos paquetes resultantes pasaron el auditor.
La prueba en MAIN 0.111.1 queda pendiente por falta de esa instalación.

SteamCMD publicó la versión **0.1.18** de ambos mods. La API pública confirmó la versión,
un nuevo identificador de contenido y el tamaño exacto de cada paquete. [Astolfo](https://steamcommunity.com/sharedfiles/filedetails/?id=3774222236) · [Kagetora](https://steamcommunity.com/sharedfiles/filedetails/?id=3773261707).

Paquete en `/home/Fujimaru/Reports/sts2-neow-hotfix-sy1Zp3/FGO-Neow-BETA-0.113.1.zip`.
Se repitieron las semillas con las DLL instaladas de Workshop de BaseLib 3.4.8 y RitsuLib 0.6.15.
Resultados en `/home/Fujimaru/Reports/sts2-neow-workshop-deps-cb6ncnsc/summary.json`,
recursos en `/home/Fujimaru/Reports/sts2-neow-resources-oQqlXQ/` y pruebas del formateador
de iconos en `/home/Fujimaru/Reports/sts2-neow-inline-xSse8h/new.json`.
La comprobación de los botones figura en `/home/Fujimaru/Reports/sts2-neow-buttons-kwaISk/`.

## 2026-11-20 — ajustes de balance publicados para BETA 0.113.1

Steam Workshop recibió FGOCore **0.1.35**, U-Olga **0.1.11**, Okita **0.1.23**, Oberon **0.1.24**,
Tiamat **0.1.25**, Mash **0.1.27** y Artoria **0.1.27**.

- Okita conserva el robo de las dos primeras jugadas de Paso y las dos primeras de Velocidad por
  jugador y turno. Las siguientes conservan sus demás efectos. Los cuatro ciclos anteriores
  terminaron en 5, 3, 3 y 6 jugadas, también con Flor activa cuando correspondía.
- Planet Olga Marie concede el bono Buster por cada ejecución que sí paga. Contra un blanco
  neutral, una duplicación con 100 NP pidió 35 de daño y 2 Fuerza. Con una recarga entre
  las dos ejecuciones pidió 70 de daño base y 4 Fuerza. La prueba interceptó el daño y la
  aplicación de Fuerza para contar cada efecto independientemente de los modificadores.
- Artefacto impide que Sello o Sueño cancelen la intención cuando bloquea el estado.
  Canción de Cuna del Fin+ cuesta 1 energía y mantiene un turno de Sueño.
- Palingénesis y QP insuficientes salen de la generación en combate. Las copias adquiridas
  siguen funcionando. QP también sale de las ofertas de Blitz.
- Once Bel Laḫmu+ da 1 Crianza por larva creada y 2 adicionales si creó alguna. La primera
  mordida del caso de cinco huecos pasó de 72 a 54. Mantenimiento del Ortinax+ exige sacrificar
  al menos 10 Bloqueo para la segunda energía. Plegaria Viajera da 10/13 Bloqueo en Berserker
  y 8/11 en Caster y Avalon, antes de Destreza.

La matriz de BETA compiló los 14 módulos y comprobó su enlace. En MegaDot se verificaron los
23 casos de Okita, 73 comprobaciones de control, 60 de cartas y textos, las repeticiones de NP,
las incoloras adquiridas y el pool de Spectrum Shift. Se actualizaron los textos en cinco idiomas
y la descripción del Tesoro de Gilgamesh. El [análisis previo](BALANCE-ROSTER-0.113.1.md)
conserva los valores publicados que motivaron el ajuste. Quedan por medir la frecuencia de los
picos en partidas y el resultado en MAIN 0.111.1, sin fixture local.

Los siete PCK se montaron juntos en MegaDot. Se cotejaron sus entradas con las del lote publicado
y sus manifiestos y textos con los del proyecto. El editor de exportación emitió avisos por las
soluciones C# ausentes y el socket del editor. La validación del contenido y la carga se hicieron
directamente sobre los paquetes obtenidos. El ZIP local contiene las 21 piezas verificadas
(DLL, PCK y manifiesto por mod). Evidencia y paquete en
`/home/Fujimaru/Reports/sts2-balance-cambios-CWQrj8/`.

SteamCMD confirmó las siete subidas a sus ítems públicos. En cada uno, la API pública confirmó
la versión en la descripción, el cambio de identificador de contenido y el tamaño exacto del
paquete. Los enlaces y tamaños están en `/home/Fujimaru/Reports/sts2-balance-cambios-CWQrj8/workshop-WAfu6a/publicacion.txt`.

La ficha pública de Gilgamesh **0.1.26** explica el Tesoro y la Puerta de Babilonia en los tres
idiomas. La API confirmó el texto y el mismo identificador de contenido. Steamworks confirmó
la descripción de U-Olga **0.1.11** en chino simplificado y su título localizado original.

## 2026-11-20 — balance del roster frente a vanilla en BETA 0.113.1

El [informe de balance](BALANCE-ROSTER-0.113.1.md) compara los 13 Servants con los seis personajes
vanilla de la beta. El [inventario](BALANCE-CARTAS-0.113.1.csv) contiene 1.511 modelos con costes,
mejoras y referencias al código. Las pruebas en motor reprodujeron cuatro ciclos de Okita, la
generación de dos incoloras con recompensas permanentes y el bono Buster de una ulti que U-Olga
abandonó por falta de NP. Los ajustes de cifras están propuestos para pruebas emparejadas.
Las sondas y sus resultados están en `/home/Fujimaru/Reports/sts2-balance-20261120-3qWfta/`.

## 2026-11-20 — cinemáticas de NP para los 13 personajes

FGOCore v0.1.34 y los 13 personajes comparten un reproductor para las 20 cartas de ulti que
se generan con NP. El lote suma 21 videos al de Gilgamesh. Cada mod incluye sus propios
recortes de 720p a 30 fps. Las preferencias de FGOCore se aplican antes de cargar el video.
En cooperativo, dos jugadores pueden lanzar sus ultis seguidas y cada cliente ve en orden
las que eligió mostrar. [Movimientos, variantes y créditos](ANIMATIONS.md#cinemáticas-de-las-ultis-generadas-con-np).

La matriz BETA 0.113.1 compiló los 14 módulos. En MegaDot se montaron los 14 PCK, se
reprodujeron los 22 videos hasta el final y se capturó un fotograma de cada uno.
La prueba de cartas instrumentó el pago y comprobó qué video y jugador entregan las 20
implementaciones de `OnPlay`, incluidas las variantes de forma. Se probaron el salto,
la salida de la sala, el modo instantáneo y los filtros de anfitrión y cliente en un proceso.
Quedan pendientes MAIN 0.111.1 y una partida por red entre dos equipos.

ZIP instalable, vista previa y resultados locales en `/home/Fujimaru/Reports/sts2-roster-cinematics-6QvO7l/`.
SteamCMD confirmó la publicación de los 14 ítems. La API pública de Steam confirmó para cada uno la versión, un identificador de contenido nuevo y el tamaño exacto del paquete. El listado de versiones y enlaces está en `/home/Fujimaru/Reports/sts2-roster-cinematics-6QvO7l/workshop-IH5nLE/publicacion.txt`.

## 2026-11-20 — preferencias de cinemáticas de NP en FGOCore

En FGOCore v0.1.33, **Cinemáticas de Noble Phantasm** permite elegir entre todas (predeterminada),
solo las mías en multijugador y desactivadas. En solitario las dos primeras
permiten ver la ulti. Si Enuma Elish estaba desactivada en el paquete anterior de Gilgamesh,
FGOCore conserva esa elección al actualizar. Una elección posterior en FGOCore tiene prioridad.

Gilgamesh Archer v0.1.25 filtra por el jugador que lanzó la carta antes de cargar el video o el audio.
La carga de la escena es asíncrona. Cada cliente sigue resolviendo el combate con independencia
de su preferencia. Se verificaron los 14 módulos en la matriz BETA 0.113.1 y las 63 comprobaciones
en MegaDot cubrieron el filtro en los modos anfitrión y cliente, la persistencia, el consumo de NP
y los impactos. La prueba de red fue en un proceso. Faltan dos equipos y las referencias exactas
de MAIN 0.111.1. Los paquetes son locales.

Pruebas y paquetes en `/home/Fujimaru/Reports/sts2-np-cinematic-settings-eysTHW/`.

## 2026-11-20 — cinemática local de Enuma Elish

Gilgamesh Archer v0.1.24 reproduce la cinemática al jugar **Enuma Elish: Desatado**, después
de consumir la carga y una vez por jugada. En solitario el impacto se resuelve al final del
clip y se puede adelantar. En cooperativo la presentación es local. La opción de Gilgamesh y el
modo instantáneo permiten omitirla. Workshop sigue en v0.1.23.

El recorte conserva el audio y el formato 16:9 del video oficial, del segundo 14,65 al 18,45,
en Theora/Vorbis a 720p y 30 fps. [Video de FGO](https://www.youtube.com/watch?v=Nejs7r77kog)
· [Página de origen](https://news.fate-go.jp/2019/binny2019_pu/).

La prueba en MegaDot con BETA 0.113.1 montó el PCK de distribución y ejecutó las dos cartas
de Enuma Elish contra dos objetivos con los comandos de pago y daño instrumentados. Se comprobó
el orden del impacto, los controles para saltar, el volumen, la salida de la sala y un
decodificador detenido. Se probaron los modos anfitrión y cliente en un proceso. Quedan pendientes
una partida cooperativa entre dos equipos y la comprobación en MAIN 0.111.1.

Los manifiestos japoneses de los 25 modelos del pipeline contienen recursos de Unity 6000.0.68f1.
Los atlas principales miden 2048 × 2048. Para Gilgamesh (200200) se extrajeron y se importaron
23 clips del rig actual. En la misma pose de reposo, el modelo actual y el sprite del mod en Alta
tienen un 99,98 % de coincidencia de silueta. Se conserva el sprite existente. [Modelo de Gilgamesh](https://static.atlasacademy.io/JP/Servants/200200/manifest.json).

Paquete, capturas y evidencia en `/home/Fujimaru/Reports/sts2-enuma-cine-XNFOcl/`.

## 2026-11-20 — cartas de NP según el destinatario

FGOCore v0.1.32 reconoce los personajes que registran el recurso de NP. La elegibilidad se
evalúa para el jugador que recibe la carta, incluso con carga cero y tras reemplazar sus
reliquias. Las cuatro incoloras de NP y 363 cartas de personaje declaran esta dependencia.
El filtro se aplica antes del sorteo de recompensas, tiendas, cartas temporales y transformaciones,
incluidos los efectos que mezclan varios pools. También se filtran las opciones de reliquias,
el arsenal de Gilgamesh y las cartas que se crean directamente en la mano, como Mold Camelot
con Herencia de Galahad. La biblioteca y la carga de mazos guardados siguen usando los modelos originales.

Los 14 paquetes locales se verificaron en BETA 0.113.1. En una prueba automatizada con tres
jugadores en la misma partida, 86 de 150 comprobaciones fallaron con el lote de FGOCore v0.1.31 y
las 150 pasaron con el de v0.1.32. La verificación del catálogo cubrió los 952 modelos de personaje.
Los 13 personajes requieren FGOCore v0.1.32. La comprobación de MAIN 0.111.1 requiere sus referencias exactas.

SteamCMD confirmó la actualización de los 14 ítems existentes. La última se publicó el 20 de noviembre
a las 14:09:32 de Argentina. La API pública de Steam confirmó las 14 versiones, con un identificador de
contenido nuevo y el tamaño exacto del paquete en cada caso. El listado de versiones y enlaces está en
`/home/Fujimaru/Reports/sts2-np-card-eligibility-UtIVsi/workshop-c3ixxhp8/publicacion.txt`.

Paquetes y evidencia en `/home/Fujimaru/Reports/sts2-np-card-eligibility-UtIVsi/` (`staging/build-beta/`, `native/` y `catalog-probe/`).

## 2026-11-20 — actualización pública de FGOCore y los 13 personajes

SteamCMD confirmó las 14 actualizaciones en los ítems existentes. La API de Steam confirmó las
14 versiones en las descripciones públicas, con títulos y portadas conservados. Cada ítem tiene
un identificador de contenido nuevo y el tamaño remoto coincide con la suma de su DLL, JSON y PCK.
La última actualización fue a las 03:35:40 de Argentina.

Se publicó [FGOCore v0.1.31](https://steamcommunity.com/sharedfiles/filedetails/?id=3747876334)
y el lote de personajes verificado en BETA 0.113.1. Las fichas predeterminadas indican BaseLib
3.4.8+, RitsuLib 0.6.14+ y la verificación pendiente de MAIN 0.111.1. Para los personajes se
requiere también FGOCore 0.1.31+. SteamCMD actualizó el campo de descripción predeterminado.
El listado de versiones y enlaces está en `/home/Fujimaru/Reports/sts2-workshop-roster-2026-11-20-TcbVCA/publicacion.txt`.
Las copias enviadas, los hashes y el comprobante de Steam quedaron en el mismo directorio.

## 2026-11-20 — limpieza de código y rendimiento del roster

Se revisaron FGOCore y los 13 personajes sobre el árbol de trabajo actual. Se retiraron tres
parches Harmony para la rama antigua 0.107 y 16 archivos `.cs.uid` huérfanos. Se usan las
llamadas nativas compartidas por MAIN/BETA para daño, pérdida de Bloqueo y agotamiento. Los
puentes para las firmas que todavía difieren entre ramas siguen en FGOCore.

- Las cargas asíncronas de formas se invalidan al salir de la sala. Una petición abandonada
  puede ser reutilizada por otro sprite o se consume al terminar. En la prueba de MegaDot, el
  código anterior fallaba 11 de 24 casos y el actual pasa los 24.
- En el controlador de animación, las asignaciones administradas por fotograma medidas en
  MegaDot bajaron de aproximadamente 385 a 96 bytes en reposo y de 710 a 96 en ataque.
  Se comprobaron 432 casos de comportamiento. Los listeners compartidos evitan crear listas
  cuando nadie escucha. También se redujeron recorridos en recompensas de NP, pilas de cartas
  y Ráfaga de Okita, y colecciones temporales en la vista previa de U-Olga.
- BETA 0.113.1 compiló los 14 proyectos sin advertencias. La sonda resolvió los 30 destinos de
  Harmony. Pasaron 180 casos de críticos y 30 de las correcciones anteriores de personajes.
  Las DLL de los 14 paquetes coinciden con las compiladas y conservan la superficie pública y
  protegida comparada. Los PCK pasaron la verificación de contenido pese a los avisos del
  exportador por sockets y soluciones ausentes.

El informe y el lote BETA local están en `/home/Fujimaru/Reports/sts2-roster-performance-review/`
(`informe.txt` y `staging/build-beta/`). Quedan pendientes MAIN 0.111.1, que requiere sus
referencias exactas, y la prueba de rendimiento en una partida completa y en cooperativo.

## 2026-11-20 — adaptación local a BETA 0.113.1 y correcciones del roster

Pedido: adaptar estructura/API a la versión oficial nueva, aprovechar sus contratos y corregir
los hallazgos de revisión. Se conserva el diseño del Grial: evento de Acto 2 por 200 de oro;
Blitz no recibe una ruta alternativa. IDs persistentes y RNG de recompensas preservados.

- Dependencias mínimas BaseLib 3.4.8 y RitsuLib 0.6.14. FGOCore v0.1.31 y los 13 consumidores
  reconstruidos en un lote; manifiestos alineados. Matriz descubre proyectos con manifiesto,
  acepta únicamente main/beta y rechaza referencias ausentes. MAIN 0.111.1 no está
  disponible localmente: no se sustituye por otra versión ni se declara probado.
- Puentes compartidos cacheados para VFX y LoseMaxHp; selección de hooks por capacidad CardPlay.
  Adaptados ambos parches CreateForMerchant a la nueva blacklist; el fallback de tipo la respeta.
  La sonda comprueba firmas Harmony además del enlace CLR y resuelve Ritsu por assembly y ruta
  explícita, sin heredar accidentalmente el runtime BETA del deps.json del ejecutable.
- Críticos reservados por CardPlay sobreviven a autoplay anidado, incluso de la misma carta.
  Kagetora conserva Cortina/Contraataque hasta su siguiente turno. Anti-Purga conserva el contador
  tras consumir la última carga mediante un power oculto con Amount. Astolfo compara porcentajes
  de Vida con decimales. Morgan usa BlockVar también para su Bloqueo alternativo.
- Todos los Griales son Event y quedan excluidos de generación aleatoria por un filtro común;
  corregidos también los Rare de Astolfo/Kagetora/Shuten además de U-Olga. La metaprogresión de
  U-Olga excluye Standard con IsCustomGame. Añadidos shortTitle para Dread en los 65 archivos
  de personajes. El auditor de assets reconoce iconos reutilizados explícitamente y verifica
  el archivo referenciado.

**Selección final de versiones:** se consultó el feed oficial y se retiraron los targets y enlaces
anteriores a pedido del usuario. Sólo MAIN 0.111.1/BETA 0.113.1; `decompiled/` apunta ahora a BETA
0.113.1. El candidato final usa las DLL BETA con hooks nativos; los lotes viejos son evidencia
externa, no targets mantenidos ni una prueba de MAIN actual.

Verificación y paquetes: ver el informe externo. Los 14 proyectos y la sonda pasan en BETA 0.113.1.
Antes de retirar targets se hicieron regresiones con 0.107.1 y 0.111.0; se conservan como evidencia
histórica del arreglo, no del candidato final. Prueba de críticos:
baseline 180/27 fallos, candidato 180/0 en los tres motores reales con límites instrumentados.
Otros cuatro arreglos: baseline 30/17 fallos, candidato 30/0 con dobles del motor. Paridad en cinco
idiomas, SimpleLoc sin ambigüedades, VFX, contratos vanilla, contextos de elección e iconos correctos.
La sonda completa del lote BETA pasa; la evidencia histórica conserva los cruces antiguos:
2.092 tipos y 2.659 miembros resueltos por cruce; 30/33 destinos Harmony, 13 Griales Event y
casos de tienda/custom-run correctos. La integración opcional Card Upgrader no se ejecutó.
Los 14 PCK nuevos contienen manifiestos/textos exactos, MD5 válidos y ninguna DLL embebida.
El exportador emitió advertencias por sockets restringidos y ausencia de soluciones .sln; por eso
los paquetes se comprobaron directamente, sin equiparar el exit 0 de publish a un export limpio.

Staging aislado: `/home/Fujimaru/Reports/sts2-beta113-adaptation-2026-11-20/staging/candidate/`.
Evidencia: `/home/Fujimaru/Reports/sts2-beta113-adaptation-2026-11-20/` (baseline preservado,
logs, pruebas y hashes). Sin instalar ni publicar. Falta playtest de partida completa/cooperativo,
preview renderizado de Morgan y referencia exacta MAIN 0.111.1. Un harness no reemplaza esos checks.

## 2026-10-08 (2) — Shuten v0.1.12 publicada

Pedido explícito: «subi la update». SteamCMD confirmó **1/1 update**, exit 0, en el ítem público
existente [Shuten 3774222164](https://steamcommunity.com/sharedfiles/filedetails/?id=3774222164).
La API confirmó v0.1.12 y la descripción enviada a las **23:09:22 UTC** (20:09:22 Argentina).
Título y portada conservados. Los 14 ítems siguen públicos; los otros 13 conservan sus metadatos.

DLL/JSON/PCK coinciden por SHA-256 con el candidato verificado del bloque (1), el contenido enviado
y el snapshot, antes y después de publicar. Se reutilizaron las pruebas MAIN/BETA del mismo estado;
no hubo recompilación ni cambios de gameplay. Descripción combinada ENG/ESP/ZHS y notas actualizadas;
auditor de las 15 fichas correcto. Los campos localizados independientes de Workshop no se modifican
con SteamCMD. La descripción ya no atribuye procedencia oficial al nuevo fondo ni anuncia una
publicación futura; conserva el aviso de playtest.

Incluye los siete ajustes, arreglos de texto/energía/debuffs y el fondo solicitado. El reporte del
botón ausente sigue sin causa confirmada: multijugador requiere al menos dos jugadores listos y
al confirmar oculta el botón mientras espera; no se incluyó un parche del arranque. Siguen los
límites de partida real/UI/cooperativo del bloque (1). Evidencia y confirmación remota:
`/home/Fujimaru/Reports/sts2-workshop-shuten-2026-10-08/`.

## 2026-10-08 (1) — Shuten v0.1.12 local: fluidez, textos, energía y fondo de selección

El usuario reanudó explícitamente Shuten, con diseño delegado en paralelo al diagnóstico del
botón Iniciar/Listo. Revisados los 80 modelos y las 68 recompensas; aplicados siete ajustes en
[REDESIGN-ROSTER-2026-10.md](REDESIGN-ROSTER-2026-10.md) y [DESIGN-SHUTEN.md](DESIGN-SHUTEN.md).
Aliento, Agarre y Antigüedades pasan a 0E; Aliento/Antigüedades Agotan. Última Gota convierte
20 Sake en 1/2 Energía, conservando +5 al próximo Veneno. Trago Protector y Magia Oni mejoran
reduciendo coste; Banquete cuesta 2/1E y mantiene su pago y energía diferida. No cambian IDs,
rareza, formas, recursos ni los NP.

Fallos confirmados y corregidos: 375 descripciones con Estilos que rompían BBCode; los tres pools
resolvían iconos de Energía inexistentes; Fuerza negativa no habilitaba los bonos de Agarre/Copa.
Los cinco tooltips de Sake ya no restringen su gasto a Caster. KOR/RUS de cartas conservan el
fallback inglés existente. A pedido del usuario, el fondo usa `酒吞童子.jpeg`, copiado sin editar:
524×381, procedencia registrada, con la pérdida de nitidez esperable al ampliarlo.

**Botón ausente: causa no confirmada.** El log del jugador (Windows MAIN 0.107.1, BaseLib 3.4.7,
RitsuLib 0.6.7) muestra dos partidas individuales iniciadas y una sala multijugador de un solo
participante que confirma Listo dos veces, sin excepción de selección. La captura tiene menos
anchura que la resolución registrada; podría faltar la franja derecha, pero el usuario no sabe
si fue recortada. No se añadió un parche de visibilidad ni se declara solucionado. Si persiste,
falta captura completa y momento antes/después de Listo. El log contiene además un fallo del
bridge de animación que activa el guard existente de FGOCore; queda documentado aparte en FINDINGS.

Verificación del candidato:

- Builds MAIN 0.107.1 y BETA 0.111.0: cero warnings/errores. DLL de entrega MAIN y BETA aislada.
- **5.777 comprobaciones por cruce** MAIN→MAIN, MAIN→BETA y BETA→BETA: modelos, guardado/clones,
  efectos instrumentados, pagos, glows, Infinite Upgrades real hasta +5, formato/BBCode en cinco
  idiomas y rutas de Energía. Baseline con 759 fallos de comprobación; candidato sin fallos.
- Paridad y SimpleLoc correctos, cero ambigüedades. Pruebas nativas con las dependencias mínimas
  del proyecto (BaseLib 3.4.5/RitsuLib 0.5.10); dependencias del reporte examinadas por decompilación.
- PCK **1.373 entradas, 43.104.316 bytes**, SHA-256 `e42d73a0…d881a50`: textos/manifiesto exactos,
  hashes de entradas correctos, ningún archivo eliminado ni DLL embebida. El recurso nuevo es
  el JPEG importado y su UID; sólo cambia además la escena de selección, textos y manifiesto.
- Carga y render gráfico de la escena desde el PCK final a 1920×1080: textura 524×381 correcta,
  sin errores de recursos. Es un fondo aislado con el layout nativo, no el menú completo.
- Los 128 archivos de fuentes/manifiesto/locales y DLL/JSON/PCK de FGOCore conservan sus hashes
  respecto al inicio de esta tarea. El paquete final conserva las DLL probadas.

Preparado inicialmente en `dist/ShutenDouji/`, sin publicar ni instalar; publicación posterior en
el bloque (2). Las pruebas instrumentan límites
de animación/red/selección; faltan partidas de balance, UI y cooperativo real. Los otros siete
rediseños siguen en pausa. Evidencia, log privado y copia verificada del paquete fuera del repo:
`/home/Fujimaru/Reports/sts2-shuten-start-design-2026-10-08/`.

## 2026-10-06 (6) — Mash, Morgan, Artoria y Mordred publicados

Pedido explícito: «subilos todos», referido a las cuatro actualizaciones enumeradas en el turno
anterior. SteamCMD confirmó **4/4 updates**, exit 0, en sus ítems públicos existentes:

| Personaje | Versión | Workshop |
|---|---|---|
| Mash | v0.1.23 | [3747876464](https://steamcommunity.com/sharedfiles/filedetails/?id=3747876464) |
| Morgan | v0.1.22 | [3747876731](https://steamcommunity.com/sharedfiles/filedetails/?id=3747876731) |
| Artoria Caster | v0.1.23 | [3747876956](https://steamcommunity.com/sharedfiles/filedetails/?id=3747876956) |
| Mordred | v0.1.21 | [3751610432](https://steamcommunity.com/sharedfiles/filedetails/?id=3751610432) |

La API de Steam confirmó versiones y descripciones entre **01:54:41 y 01:55:08 UTC del 07/10**
(22:54–22:55 del 06/10 en Argentina). Se conservaron títulos y portadas. Los 14 ítems siguen
públicos y sin bloqueo; los otros diez, incluidos FGOCore y U-Olga, conservan sus metadatos.

DLL/JSON/PCK coinciden por SHA-256 con los paquetes y snapshots verificados durante el rediseño,
antes y después del envío. Auditor de PCK: 4/4, manifiestos idénticos y cero DLL internas.
Se reutilizó la evidencia funcional MAIN/BETA del mismo estado; no hubo recompilación ni nuevos
cambios de gameplay. Notas de cambios y descripción predeterminada actualizadas; los campos
separados por idioma de Workshop no se modificaron con SteamCMD.

Continúan los límites de partida real/UI/cooperativo documentados en el bloque (5). El rediseño
permanece detenido después de Mordred; no se iniciaron los ocho personajes restantes.
Evidencia y confirmación remota: `/home/Fujimaru/Reports/sts2-workshop-roster-2026-10-06/`.

## 2026-10-06 (5) — cuatro candidatos locales verificados; detenido tras Mordred

Pedido: aplicar el rediseño de fluidez/claridad a los doce personajes distintos de U-Olga,
uno por uno. Diseño y resultados: [REDESIGN-ROSTER-2026-10.md](REDESIGN-ROSTER-2026-10.md).
Mash v0.1.23: seis cartas ajustadas, builds MAIN/BETA y pruebas nativas de efectos,
guardado y mejoras repetidas correctas; textos en cinco idiomas y PCK verificados.
Morgan v0.1.22 también cerrado: siete cartas, contador apilable de Soberana y bono de ventana
NP limitado por turno; builds, pruebas nativas y PCK verificados. Artoria v0.1.23 cerrada:
ocho ajustes de diseño, tres riders críticos corregidos y contador de Recarga; 3.838 pruebas
nativas por cruce, 240 de formato y PCK verificado. Mordred v0.1.21 cerrado: siete cartas
rediseñadas, pago de Cien Espadas y previews críticos corregidos, contador de Odio sin overflow.
Builds MAIN/BETA, 3.444 comprobaciones nativas por cruce, 380 de formato y PCK de 1.519 entradas
verificados. Las cuatro entregas quedaron inicialmente en dist; publicación posterior en el
bloque (6). La partida real sigue pendiente.
Por pedido del usuario, el trabajo se detuvo después de Mordred. Gilgamesh, Okita, Oberon,
Siegfried, Tiamat, Kagetora, Shuten y Astolfo no se iniciaron y conservan fuentes/artefactos.
FGOCore y U-Olga conservan los artefactos publicados; no forman parte de la subida del bloque (6).
Evidencia y snapshot anterior: `/home/Fujimaru/Reports/sts2-roster-redesign-2026-10-06/`.

## 2026-10-06 (4) — Oberon v0.1.20 y U-Olga v0.1.7 publicados; Steam reiniciado

Pedido explícito: «subilos a steam y reinicia steam». SteamCMD confirmó **2/2 updates**, exit 0,
sobre los ítems existentes [Oberon 3751610867](https://steamcommunity.com/sharedfiles/filedetails/?id=3751610867)
y [U-Olga 3801388221](https://steamcommunity.com/sharedfiles/filedetails/?id=3801388221).
La API pública confirmó las versiones/descripciones y actualizaciones a las **20:57:27 UTC**
y **20:57:36 UTC**, respectivamente. Los 14 ítems continúan públicos y sin bloqueo; los otros
12 conservan sus metadatos. Se preservaron los títulos y portadas de ambos ítems.

DLL/JSON/PCK de ambas entregas coinciden por SHA-256 con los paquetes verificados en los bloques
(2) y (3), antes y después del envío. No hubo recompilación ni cambios adicionales de gameplay.
Descripción predeterminada y notas actualizadas; los campos independientes por idioma no se
modifican mediante SteamCMD. La ficha ZHS local de U-Olga sigue disponible para el editor web.

Steam se cerró mediante `steam -shutdown` (exit 0) y se abrió de nuevo: proceso anterior terminado,
PID nuevo y ventanas del cliente comprobados. La suscripción local de U-Olga ya descargó v0.1.7
y sus tres archivos coinciden con lo publicado. Se mantienen los límites de playtest de los
bloques anteriores. Evidencia de publicación, hashes, API y reinicio:
`/home/Fujimaru/Reports/sts2-workshop-oberon-uolga-2026-10-06/`.

## 2026-10-06 (3) — Oberon v0.1.20 local: cabeza separada al atacar

Reproducido el reporte de Workshop en los frames publicados de Rey del Cuento (2800100)
y Príncipe del Invierno (2800110). El export antiguo perdía los coeficientes cúbicos Unity;
desactivar sólo el optimizador de MegaDot no corregía la separación. El muestreo de las curvas
originales a 30 fps, ya disponible para U-Olga, conserva la unión de cabeza/cuerpo en ambas formas.
El renderer ahora exige el comprobante de ese export y valida también el FBX conductor de Invierno.

Regenerados **300 fotogramas usados**, copiados a normal/High (**600 texturas**). Se preservaron
los encuadres publicados, pivotes, escalas, duraciones, recursos SpriteFrames y límites 768/1024.
Vortigern y la DLL de Oberon permanecen idénticos. FGOCore v0.1.30 y el candidato U-Olga v0.1.7
también conservan los tres archivos de entrega por SHA-256.

Verificación: comparación nativa del ataque fuente 28 con export antiguo, optimización desactivada
y curvas muestreadas; revisión visual de las ocho secuencias; auditor de frames sin
errores/avisos. **13 tests** del renderer pasan, con fallo previo observado de la regresión nueva.
MegaDot cargó el PCK final: **3.826 comprobaciones**, 600 texturas visibles/sin recortes, ocho
capturas de ataque/habilidad normal y High. Los cinco nombres de animación y sus tiempos coinciden.

PCK de **2.238 entradas, 116.553.584 bytes**, SHA-256 `a8f96fb4…c6ebd7e`: exactamente
600 texturas importadas y el manifiesto cambiados; ninguna alta/baja. Se verificaron los hashes
de todas las entradas, los 1.032 imports intactos y la ausencia de DLLs internas. Export exit 0
con los avisos conocidos de GodotTools/System.Runtime 10, ausencia de solución C# y sockets
restringidos; la carga gráfica posterior no tuvo errores de recursos. No se recompiló C#.

Preparado en `dist/OberonPretender/`, inicialmente sin publicar; publicación posterior en el
bloque (4). La descripción local lleva v0.1.20.
Pendiente comprobar el ataque dentro de una partida real; la prueba visual aislada no ejecuta
el combate ni el cambio de forma de FGOCore. Evidencia, fuentes, hashes y copia del paquete:
`/home/Fujimaru/Reports/sts2-oberon-head-2026-10-06/`.

## 2026-10-06 (2) — U-Olga v0.1.7 local: energía y mejoras aplicadas

Pedido explícito: «aplica el cambio recomendado». Aplicadas las cuatro cartas de
[`DESIGN-UOLGA-ENERGY-REVIEW.md`](DESIGN-UOLGA-ENERGY-REVIEW.md):

- Requisitoria: coste 0; gana 1 Energía (2 mejorada) y 20 NP; conserva Agotar.
- Evacuación de Personal: mejora a coste 0 y conserva 10 Bloqueo.
- Apuntar y Derribar: mejora quita Agotar; conserva coste 1, un Crítico Listo y 10 estrellas.
- Hora del Discurso: mejora a coste 0; conserva robo 2 al equipo, 20 NP propios y Agotar.

Pool intacto de 68 recompensas/85 modelos, ahora 10 recompensas gratuitas base y 13 mejoradas.
Las inversiones guardadas conservan claves/orden, descuentos aplicables y ganancias; la Energía
de Requisitoria no entra en la ruleta. Se habilitó Card Upgrader **0.9.1**, instalado actualmente,
tras comparar su DLL con la 0.9.0 y verificar contratos. Guard exacto y validación de firmas activos.
FGOCore v0.1.30, arte, modelos y animaciones no cambian.

Verificación del artefacto final:

- Builds MAIN 0.107.1/BETA 0.111.0: cero warnings/errores. DLL MAIN final
  `8e1423e8…e66f8f`; BETA aislada, sin sobrescribir la entrega MAIN.
- **94/94** comprobaciones de efectos por combinación MAIN→MAIN, MAIN→BETA y BETA→BETA:
  ambas formas, recursos al propietario, robo al equipo vivo, repetición finita, destinos de
  pila, clonación, guardado/carga y mejoras repetidas hasta +5 con Infinite Upgrades.
- **2.646/2.646** por combinación MAIN→MAIN / MAIN→BETA con cada Card Upgrader 0.4.3,
  0.9.0 y 0.9.1: perfiles, inversiones anteriores, descuentos, Agotar, reconstrucción y downgrade.
- **214/214**, 40 capturas de `NCard` nativas: cuatro cartas base/mejoradas en cinco idiomas,
  sin desbordes ni tokens crudos. Se inspeccionaron las seis vistas ZHS relevantes; Requisitoria
  muestra uno/dos sellos femeninos. KOR/RUS conservan su fallback inglés documentado.
- Paridad y SimpleLoc correctos, cero ambigüedades. Descripciones locales de Workshop ENG/ZHS
  actualizadas a v0.1.7; auditor de 15 fichas correcto.
- PCK **2.588 entradas, 149.029.868 bytes**, SHA-256 `dae663ed…cbb4e9`. Exactamente diez
  entradas cambiadas (cuatro C#, cinco JSON de cartas y manifiesto), ninguna alta/baja.
  Los 40 JSON y 49 C# empaquetados coinciden con el árbol, se preservaron 1.231 imports y los
  tres archivos de FGOCore coinciden con la entrega previa. No hay DLLs embebidas.

Paquete preparado en `dist/UOlgaMarieBeast/` y copia verificada en
`/home/Fujimaru/Reports/sts2-uolga-energy-implementation-2026-10-06/package/`.
Al cerrar la implementación aún no se había publicado y Workshop seguía en v0.1.6; ver la
publicación posterior en el bloque (4). Durante la implementación no se abrió Steam,
instaló al juego ni modificó ninguna partida. El export registró errores conocidos del editor
(System.Runtime 10 en GodotTools y sockets restringidos), terminó en 0 y su contenido se comprobó
íntegramente. No aparecieron en las pruebas de ejecución del mod. Xvfb aislado mostró avisos de
entrada X11/cache, sin errores de recursos.

Las pruebas instrumentan límites de comandos/UI y persistencia nativa; no sustituyen partidas
completas ni cooperativo en red. Pendiente: comparar ritmo/picks en primeras vueltas, élites y
jefes largos; persiste el riesgo anterior de ciclos de Maná Tan Bien Guardado descrito en el
estudio. Evidencia, hashes y comandos en el directorio de Reports indicado arriba.

## 2026-10-06 (1) — U-Olga: revisión previa de energía y mejoras por comentarios de Workshop

El usuario comparte el feedback de pocas cartas gratuitas/recuperación de energía y mejoras
demasiado centradas en cifras; confirmó alcance U-Olga. Revisión contra v0.1.6: 68 recompensas,
9 de coste 0 base/11 mejoradas, ninguna gratuita con daño o Bloqueo inmediato; tres mejoras
bajan energía y ninguna quita Agotar. Reasignación es la única recompensa con devolución de
energía inmediata. El porcentaje gratuito se parece al de algunos personajes vanilla; la
carencia concreta es la distribución de funciones y el coste de arrancar el motor.

Propuesta documentada, **sin implementar**: Requisitoria 0E, +1/2 energía y 20 NP/Agotar;
Evacuación mejora a 0E conservando 10 Bloqueo; Apuntar mejora quitando Agotar, conservando 10★;
Discurso mejora a 0E conservando 20 NP y robo 2 al equipo/Agotar. Pasarían a 10 gratuitas base/13
mejoradas. Partida de Defensa gratuita se descarta para esta ronda por su NP recurrente;
abaratar Presupuesto Auxiliar permitiría reciclar dos copias a coste 0. Maná Tan Bien Guardado
mantiene un riesgo anterior de ciclos que no queda resuelto por esta revisión.

Detalle, precedentes MAIN/BETA, estados de papel y contratos de compatibilidad en
[`DESIGN-UOLGA-ENERGY-REVIEW.md`](DESIGN-UOLGA-ENERGY-REVIEW.md). Segunda lectura independiente
de economía/ciclos; inventario con hashes en `Reports/sts2-uolga-energy-2026-10-06/`.
En esa revisión no hubo pruebas de combate, cambios de código, build ni upload; el paquete
seguía idéntico a v0.1.6 publicada. La aplicación y verificación posteriores están en el bloque (2).

## 2026-10-04 (9) — U-Olga v0.1.6 publicada y pública

Pedido explícito: «subilo». SteamCMD confirmó **1/1 actualización**, exit 0, sobre el ítem
existente [3801388221](https://steamcommunity.com/sharedfiles/filedetails/?id=3801388221).
La API pública confirmó **v0.1.6**, actualización a las **20:23:08 UTC** y visibilidad 0.
El paquete incluye el lote de cartas v0.1.5 y los cambios del bloque (8): tercera firma de
Decreto (+2 Fuerza/+2 Destreza), localización/tooltip y sello de energía femenino original.

DLL/JSON/PCK coinciden por SHA-256 con el paquete que pasó las pruebas, tanto antes como después
de subir: DLL `b8efd493…e2fd5`, PCK `193fa51c…b9a635`. Se conservaron título y portada remotos.
Descripción predeterminada y notas actualizadas; SteamCMD no modifica campos de idiomas
independientes, por lo que el texto ZHS local sigue disponible para el editor de Workshop.

Los **14 ítems siguen públicos y sin bloqueo**. Sólo se actualizó U-Olga; FGOCore v0.1.30 y los
otros 12 personajes conservan sus metadatos y fechas de actualización. No se recompiló,
instaló al juego ni modificó ninguna partida. Se mantienen los límites de playtest del bloque (8).
Evidencia de hashes, envío y consulta posterior:
`/home/Fujimaru/Reports/sts2-workshop-uolga-v016-2026-10-04/`.

## 2026-10-04 (8) — U-Olga v0.1.6 local: Guardiana, tooltips, sello femenino y Refuerzo

Pedido del usuario: corregir 防人 consultando la wiki china, resolver los tokens crudos del
power de Autoridad, usar el sello de comando de la protagonista femenina como energía y dar
buffs mediante la conversión. Aplicado **人理的守护者 / 守护者** en las 39 apariciones de ZHS y
la descripción local de Workshop, con fuente Mooncell. IDs persistentes intactos.

Cada Decreto ofrece ahora **daño, Bloqueo o 2 Fuerza + 2 Destreza durante el combate**.
Refuerzo no escala por NP, mejoras, appends ni bonos de daño; conserva Anexo y cobra las estrellas
de Autoridad Delegada+. Duplicaciones nativas pueden repetirlo. La entrega sigue limitada a una
por turno; reconvertir reemplaza lo pendiente y conserva el vencimiento de los tokens recibidos.
85 modelos / 68 recompensas; nueva opción Event con retrato oficial ya aprobado reutilizado.
Ver diseño vigente en `DESIGN-UOLGA.md` §14.2–14.3 y `DECISIONS.md`.

Causa del tooltip: SimpleLoc convierte `!Variable!` a `diff()`, que exige `DynamicVar`, mientras
Authority/Guts entregaban números ordinarios. Turns/Magnitude/Floor ahora usan DynamicVar;
37 usos por idioma de Amount pasan al contrato decimal vanilla `{Amount}`. Barrido de los
26 poderes y cinco idiomas; baseline reproduce los fallos. Descripciones de conversión más
cortas conservan presupuesto, momento de entrega, tres alternativas y reemplazo. Se detectó y
corrigió un desborde de ZHS Guardiana con pendientes; el render final usa fuente 12 en ese caso.
ENG Guardiana con pendientes cabe con fuente 11; comodidad a escala de mano requiere playtest.

Energía: `CommandSpell/cs_0002.png` original de FGO/Atlas, variante femenina corroborada contra
Bandai oficial y el sello masculino. PNG byte-idéntico, blanco con halo rojo; AtlasTexture128/74/24
para contador/coste/texto. Nueva escena NEnergyCounter con sello fijo y borde numérico opaco;
no cambia el máximo de Energía. El normalizador preserva los atlas148/48. Se corrigió el auditor
para leer AtlasTexture y para distinguir títulos de modelo de subtítulos UI. Fuentes permanentes
en `assets/reference/command_spells/` y `ART-AUDIT.md`.

Verificación del candidato final:

- Compilación MAIN y BETA sin warnings/errores. DLL MAIN final `b8efd493…e2fd5`; DLL BETA
  aislada `87fd05fc…ed7f32`. FGOCore v0.1.30 (fuentes y paquete) no cambia.
- **396/396** comprobaciones de efectos por combinación MAIN→MAIN, MAIN→BETA y BETA→BETA:
  tres firmas, bonos, Anexo/Delegada, duplicaciones vanilla, guardas, entrega y vencimiento.
- **380/380** por runtime MAIN/BETA: formatting nativo de powers/canonical/live con BaseLib.
  **32/32** por runtime: NEnergyCounter real, conversión de escena y 3/3→0/3→3/3.
- **259/259**, 45 capturas `NCard` nativas del paquete final: 30 estados de conversión y 15
  Decree/AreaDecree/Refuerzo, en cinco idiomas. Cero desbordes o tokens sin resolver en el lote.
- Contratos vanilla **728/728**; paridad de cinco idiomas; SimpleLoc sin ambigüedades.
  Arte **959/959** con referencia, tamaños y procedencia; cobertura de 13 personajes sin
  errores. Auditor AtlasTexture con nueve tests focalizados; escena/inventario con siete.
- PCK **2.588 entradas, 149.029.308 bytes**; 28 cambios esperados y 18 recursos añadidos,
  ninguna baja ni DLL interna. 40 JSON y 49 C# empaquetados idénticos al árbol; 1.229 imports
  existentes preservados. Arte y animaciones existentes sin cambios. Nuevos dos imports de
  retratos conservan compresión sin pérdida, mipmaps y límite1024. Hash PCK `193fa51c…b9a635`.

**Preparado en `dist/UOlgaMarieBeast/`, sin publicar.** Workshop sigue en v0.1.4; el paquete
local incluye también los cambios de cartas v0.1.5 del bloque anterior. Descripciones locales
ENG/ZHS preparadas para v0.1.6. No se abrió Steam, no se instalaron mods ni se tocaron partidas.
Exportador Mono conserva avisos de solución C# ausente y sockets del sandbox; las exportaciones
terminaron en 0 y el contenido se comprobó. Xvfb necesitó ejecución local fuera del sandbox;
las capturas usan proyectos y datos aislados.

Evidencia, hashes, fuentes, capturas y revisión:
`/home/Fujimaru/Reports/sts2-uolga-seals-buffs-2026-10-04/`.
Pendiente: balance y legibilidad en una partida completa solo/co-op. Las sondas ejecutan motor
nativo con fixtures; no demuestran diversión, balance global ni una sesión de red completa.

## 2026-10-04 (7) — U-Olga v0.1.5 local: primera ronda de cartas y texto de Autoridad

Pedido aprobado: aclarar la carta de la captura y aplicar los siete cambios propuestos en (6).
Implementados Gazer 9/12 +30 NP; ¡No Te Muevas! 8/11 +10 NP y 1 Débil si el objetivo iba a
atacar; Cañón 12/16 área con Retener, sin NP propio; Segunda Línea 5/7 Bloqueo ahora y próximo
turno; Auditoría +10 estrellas por cualquier descarte; Cierre a 1E; Sin Precedentes a 0E/Agotar
con deuda fija de un robo. Mismas rarezas, 68 recompensas y 84 modelos.

Conversión en cinco idiomas: informa cuántas cartas de coste 0 compra, su elección de daño o
Bloqueo, primer momento de entrega y cargas pendientes reemplazadas. Presupuesto incluye
preparaciones de sobrecarga sin gastarlas en preview; un autoplay sin 100 NP ya no abre una
ventana gratuita. El Decreto retenido muestra su vencimiento. NP muestra daño por impacto o
rango según objetivos, con atributo antes de los modificadores; su tooltip conserva fórmula,
desglose por enemigo y Fuerza posterior del Buster. El compendio base/+ muestra 7/9.
Tooltips de cartas NP/estrellas usan saldo/cap actuales y prioridad de Crítico Listo.

P2/Guts: la DLL anterior reproduce el fallo por debajo de 10 HP; corrección local de U-Olga en
el hook de resolución, sin mutar previews ni tocar Guts compartido. Respeta máxima restante,
HealBlock y protege de repetir la transformación por daño anidado del coste. FGOCore mantiene
fuentes y artefactos publicados de v0.1.30. Preparar BETA para pruebas no reemplazó su DLL en dist.

Card Upgrader admite 0.4.3 y 0.9.0 verificadas. Migra inversiones condicionales retiradas a NP;
conserva NP legado de Cañón y clave/posición de GuardianBlock como bloqueo del próximo turno.
Mantiene metadatos del ledger y pago de claves extremas. Ver `CARD-UPGRADER-COMPATIBILITY.md`.

Verificación del paquete final:

- Build U-Olga MAIN y BETA, cero errores/avisos. Enlace MAIN→MAIN, MAIN→BETA y BETA→BETA,
  incluida ABI externa 0.9.0; auditor de contratos 728/728, paridad de cinco idiomas y SimpleLoc
  sin ambigüedades. El probe BETA final usa Core y U-Olga compilados ambos contra BETA.
- Sondas nativas: **310/310 por combinación** MAIN→MAIN, MAIN→BETA y BETA→BETA. Ejecutan
  efectos reales con comandos instrumentados, Guts, presupuesto/guardas y previews. Guts contra
  v0.1.4 falla en diez assertions esperadas; la nueva versión pasa las 39 de ese grupo.
- Card Upgrader: **2.278/2.278 por combinación** MAIN→MAIN / MAIN→BETA × 0.4.3 / 0.9.0,
  con el SHA definitivo. Incluye save/clone/+1…+4/downgrade, migración y efectos de apuestas.
- `NCard`/`MegaRichTextLabel` nativos: **226/226**, **34 capturas**. Conversión en cinco idiomas
  (100, 300 y reconversión; ambas formas), NP base/+ sin Run. Sin recortes ni glifos ausentes;
  ENG/ESP/ZHS con pendientes usan fuente 11: la comodidad en mano requiere prueba en partida.
- Revisión independiente sin hallazgos abiertos; sus dos fallos de preview NP se corrigieron y
  verificaron. `git diff --check` acotado al lote pasa; el global mantiene CRLF de CSV artísticos
  preexistentes, que no se modificaron en esta tarea.
- PCK **2.570 entradas, 148.000.012 bytes**; 32 cambios esperados (manifiesto, 15 JSON y 16 C#
  ya presentes como recursos), sin altas/bajas ni DLL internas. Los 40 JSON y 49 fuentes del
  paquete coinciden con el árbol. Arte, animaciones y 1.226 imports sin cambios.

**Preparado en `dist/UOlgaMarieBeast/`, no subido a Workshop.** DLL `946d721b…`, PCK `0a8ee2db…`.
`dotnet publish` produjo avisos del exportador Mono (sin solución C#, scripts distribuidos en DLL);
la exportación directa con runtime .NET 9 salió 0 y el contenido final se auditó por hashes.
Los logs conservan también un restore de red fallido, resuelto con cache local, y un build del
harness abortado (-11), repetido secuencialmente sin alterar el mod.

Evidencia, baseline, comandos, hashes y galería:
`/home/Fujimaru/Reports/sts2-uolga-design-implementation-2026-10-04/`.
Pendiente: partida comparativa solo/co-op (ritmo, bucles, lectura a escala real y secuencia completa
Alzarse/coste/emergencia); segunda ronda y prototipo del selector siguen como propuestas. No se
midió diversión ni balance global con estas sondas. La publicación requiere pedido del usuario.

## 2026-10-04 (6) — Estudio de cartas originales y propuesta de diseño para U-Olga

Revisados los catálogos completos de las versiones soportadas: **578 modelos MAIN 0.107.1 y
596 BETA 0.111.0**, incluido el placeholder DeprecatedCard. Comparados efectos/mejoras y deltas
de versión, con fuentes descompiladas identificadas por hashes y localización original BETA.
Cada personaje base tiene 82/85 recompensas por rareza, antes de filtros de co-op/desbloqueos;
U-Olga tiene 68 recompensas, seis modelos básicos y diez generados/de elección.

Síntesis en [`DESIGN-UOLGA-VANILLA-REVIEW.md`](DESIGN-UOLGA-VANILLA-REVIEW.md) y evaluación de
las **84 cartas** en [`DESIGN-UOLGA-CARD-REVIEW.csv`](DESIGN-UOLGA-CARD-REVIEW.csv). Recomendación:
conservar NP frente a Autoridad, P1–P5, crítico compartido, transformación y appends; mejorar
resultados/saldos visibles y comparar siete cambios de cartas, sin reducir las 68 recompensas.
Tres cartas quedan para una segunda ronda. Cifras candidatas, pendientes de prueba y decisión;
no se sustituyó el diseño aprobado ni se modificaron reglas, paquete o Workshop.

Hallazgos para esa evaluación: NP1 tiene banco de 100, Autoridad puede entregar inmediatamente,
Expuesta cuenta pérdidas reales distintas del filtro del Reactor. Guts conserva HP menor a 10
si el golpe letal llega por debajo de ese valor, en discrepancia con P2/tooltip: **corrección
pendiente**, no aplicada aquí. Tres escenarios calculados respaldan las decisiones del motor;
no se ejecutaron partidas ni se midió diversión. Evidencia y cobertura por carta:
`/home/Fujimaru/Reports/sts2-card-design-2026-10-04/`.

## 2026-10-04 (5) — U-Olga v0.1.4 publicada: arte de 80 cartas

Pedido explícito: actualizar Workshop con la revisión artística del bloque (4). SteamCMD
confirmó **1/1 actualización**, exit 0, en el ítem existente y público de U-Olga
([3801388221](https://steamcommunity.com/sharedfiles/filedetails/?id=3801388221)). La API pública
confirmó la actualización a las **14:15:37 UTC**, descripción v0.1.4 y visibilidad 0.

Los tres archivos DLL/JSON/PCK coinciden por SHA-256 con el paquete artístico verificado, antes
y después de subir. Conservados título y portada remotos; no se enviaron campos de idiomas
independientes. Los **14 ítems siguen públicos**, sin bloqueo. Sólo se subió U-Olga; FGOCore
permanece en v0.1.30 y los otros ítems conservan su fecha de actualización y metadatos publicados.

Evidencia: `/home/Fujimaru/Reports/sts2-workshop-uolga-art-2026-10-04/`.
Pendiente: revisar el arte dentro de una partida real; la publicación no sustituye esa prueba.

## 2026-10-04 (4) — U-Olga: arte de cartas revisado, v0.1.4 local

Pedido: rehacer las ilustraciones con **arte y escenas oficiales de FGO**, sin cambiar el modelo
de combate ni las mecánicas. Revisadas las 84 cartas; **80 cambian de fuente o encuadre**.
Se conservan los PNG de Buster/Arts/Quick y la CE de vínculo de `directors_custody`.

Selección: 47 capturas de animaciones originales, 25 escenas/inserts de Nahui Mictlan y U-Summer,
cinco CEs pertinentes, cuatro CharaGraph ya autorizados con nuevo encuadre y tres Commands.
Los ataques muestran sus efectos; presupuesto usa billetes/documentos propios; las cuatro
opciones de elección distinguen bloqueo, carga y daño. Se sustituyen las CEs elegidas sólo por
el título y se retiran cinco excepciones CharaGraph que ya no se usan.

Recetas reproducibles en `assets/reference/ce/mapping_uolga_{pool,spine,choices}.csv`, con 73
fuentes, URLs, hashes, tiempos y créditos en `assets/reference/card_scene_sources.json`.
Los originales de historia proceden del cliente de FGO conservado por Atlas Academy; las
grabaciones acreditan por separado el canal oficial de FGO y **bys Game ch**. Los inserts
compuestos sólo usan assets oficiales y se distinguen de capturas literales. Normal/grande se
generan desde la fuente, no desde el retrato ya instalado. Detalles en `ART-AUDIT.md`.

**v0.1.4 preparada en `dist/UOlgaMarieBeast/`**. Conservada por SHA-256 la DLL publicada de
v0.1.3: no cambian código, localizaciones, animaciones ni FGOCore. PCK de 147.969.196 bytes,
2.570 entradas sin altas/bajas; sólo cambian el manifiesto y 162 texturas. Los 162 imports del
proyecto usan compresión sin pérdida para los retratos modificados y el fallback, con mipmaps y tamaños
500×380 / 1000×760 preservados. El mayor paquete conserva los píxeles de las fuentes; no es
una ampliación que reconstruya detalle original. Exportación exit 0, con avisos de sockets del
entorno; paquete verificado directamente y sin DLLs incrustadas.

Verificación: **170/170 texturas cargadas desde el PCK con MegaDot**, 154 comparaciones RGBA
exactas y ocho con RGB idéntico y sólo alfa 254→255 en 8–90 píxeles por imagen al importar.
Quince tests de arte/procedencia aprobados; auditor global de 958 cartas y cobertura sin errores.
Lanzador PowerShell reproduce las ocho salidas de las cuatro opciones; ejecución nativa en
Windows pendiente. Descripciones locales ENG/ZHS v0.1.4 coherentes, auditor 15 textos/14 mods OK.
Galería antes/después verificada en Chromium: 84 imágenes, filtro de 80 cambios, búsqueda,
comparación y vista móvil. Evidencia: `/home/Fujimaru/Reports/sts2-uolga-card-art-2026-10-04/`.

Pendiente: revisión dentro de una partida. La publicación posterior de **v0.1.4** consta en el
bloque (5); incluye esta revisión artística.

## 2026-10-04 (3) — U-Olga v0.1.3 publicada

Pedido explícito: actualizar Workshop con los ajustes de diseño y animación de los bloques (1)
y (2). SteamCMD confirmó **1/1 actualización**, exit 0, en el ítem existente y público de U-Olga
([3801388221](https://steamcommunity.com/sharedfiles/filedetails/?id=3801388221)). La API pública
confirmó la actualización a las **06:24:18 UTC**, la descripción v0.1.3 y visibilidad 0.

Los tres archivos DLL/JSON/PCK coinciden por SHA-256 con el paquete verificado del bloque (2),
antes y después de subir. Conservados título y portada remotos; no se enviaron campos de idiomas
independientes. Auditor de descripciones: 15 textos/14 mods aprobado. Los **14 ítems siguen
públicos**, sin bloqueo; los otros 13, incluido FGOCore v0.1.30, no cambiaron.

Evidencia: `/home/Fujimaru/Reports/sts2-workshop-uolga-2026-10-04/`.
Pendiente: partida real solo/co-op. La publicación no sustituye esa verificación. El pedido
posterior de rehacer las ilustraciones de cartas no está incluido en esta versión.

## 2026-10-04 (2) — U-Olga: piezas unidas y animaciones regeneradas

Corregidas dos causas de la separación durante ataques/habilidades: simplificación excesiva de
curvas al importar el rig en MegaDot y pérdida de tangentes Unity al exportar con AssetStudio.
Ahora se muestrean las curvas oficiales a 30 fps y se conserva su precisión al importar. No se
añadieron desplazamientos manuales de manos ni se cambiaron las armas flotantes del personaje.

Regenerados los 477 frames de Bestia/Protectora; integrados en normal y High (954 archivos).
MSAA 4×, cobertura alfa y fuentes WebP sin pérdida. Conservados canvas 2521×1500, perfiles,
duraciones, pivotes y límites de textura 768/1024. No hay píxeles cortados por los bordes.

**U-Olga v0.1.3 actualizada en `dist/UOlgaMarieBeast/`**, incluyendo los cambios de diseño del
bloque (1). El PCK cambia exclusivamente 954 texturas `.ctex`: ninguna entrada añadida/eliminada,
40 tablas de localización coincidentes y recursos/manifiesto idénticos. Se retiene la DLL v0.1.3
ya verificada en MAIN/BETA; FGOCore no cambia. El rebuild compila; el exportador vuelve a emitir
sus advertencias conocidas de sockets/ausencia de solución y salida -1, por lo que el paquete
se verificó directamente. Restaurados cinco imports ajenos reescritos por el exportador.

Verificación: 70 comprobaciones de curvas, 12 pruebas CLI, auditor de presentación aprobado y
**341/341 comprobaciones del PCK con MegaDot gráfico**. Se cargaron los 954 recursos de textura,
se verificaron escala/pies, retorno a idle, caída y 12 cambios de forma. Revisadas secuencias
de ataque/habilidad del PCK. Vista interactiva con controles y reproducción verificados en Chromium.
Evidencia y preview: `/home/Fujimaru/Reports/sts2-uolga-animation-polish-2026-10-04/`.

Pendiente: comprobación en una partida real, incluidos los ajustes de diseño solo/co-op. La subida
posterior consta en el bloque (3); no se instaló al juego. No se afirma igualdad visual con FGO.

## 2026-10-04 (1) — U-Olga: Energía accesible y apoyo del NP en Protectora

Aplicado el ajuste aprobado tras los comentarios de Workshop. **U-Olga v0.1.3** preparada en
`dist/UOlgaMarieBeast/` (DLL/JSON/PCK), con FGOCore v0.1.30 sin cambios de código/API.

- Reasignación de Fondos conserva coste 0, pago de 20/10★ y robo de 1. Añade 1 Energía una vez
  por turno personal entre todas sus copias, clones y repeticiones; los usos siguientes siguen
  pagando estrellas y robando. Marca en `FgoTurnStatePower`, bit 12, sin nuevo ID persistente.
- El NP conserva sus cinco impactos y todas sus cifras. Como Protectora, después del daño da
  2 de Fuerza temporal este turno y 1 Energía en el próximo turno de cada jugador vivo, incluida
  U-Olga. Usa poderes existentes con expiración por destinatario; no afecta invocaciones. Lee la
  forma al resolver, así que funciona con un NP retenido desde Bestia. Sigue compitiendo con
  Autoridad y agotando a su hermana; no se genera una tercera carta.
- La resolución del NP verifica nuevamente los 100 NP mínimos: Eco/autoplay no dan daño ni apoyo
  gratis tras vaciar el medidor. Las cinco tablas de cartas están actualizadas; kor/rus mantienen
  su fallback inglés documentado. Card Upgrader conserva claves/orden; la Energía fija de
  Reasignación no se apuesta y el NP sigue excluido. Appends intactos.

Verificación: builds Release MAIN 0.107.1/BETA 0.111.0 sin advertencias C#; **207/207** controles
nativos en MAIN→MAIN, MAIN→BETA y BETA→BETA, con comandos instrumentados. Cubren pagos, copias,
clonación/serialización de cartas, reentrada durante el retorno de Energía, turnos extra, daño
base/mejorado a 100/200/300 NP, apoyo/expiración por jugador, retención y formato nativo en cinco
idiomas. Las DLL anteriores dan **52 fallos esperados, 99 aciertos y cero errores del fixture**.
MAIN usa BaseLib 3.4.5/RitsuLib 0.5.10; BETA usa los instalados 3.4.7/0.6.5.

Paridad, SimpleLoc (cero ambigüedades), contratos y descripciones aprobados. PCK: 2.570 entradas,
40 JSON de localización idénticos a fuente, cero DLL internas; sólo cambian manifiesto, cinco
tablas de cartas y tres fuentes C#. Se verificó el paquete tras las advertencias conocidas del
exportador (sockets y ausencia de solución); restaurados cinco imports reescritos por él.
Evidencia: `/home/Fujimaru/Reports/sts2-uolga-feedback-2026-10-04/`.

**Calidad visual investigada:** rigs oficiales 4000100/4000120, atlas 2048×2048, 477 fotogramas
2521×1500; imports Balanced 768 y High 1024. La configuración local ya usa High. La inspección
del fotograma fuente muestra bordes escalonados: ampliar sólo el import conserva esos bordes.
El renderer usa recorte alfa a 0,4, un punto concreto para probar junto con antialiasing y orden
de transparencias. Cargar todo a 1536 elevaría la estimación RGBA+mipmaps de ~0,74 a ~1,66 GiB
por forma; es una estimación, no VRAM medida. Para acercarse al original conviene primero probar
el render y después decidir entre fotogramas mejores o integrar el rig animado directamente.
Los recursos visuales del paquete son idénticos a v0.1.2; no se presenta esta revisión como una
mejora gráfica aplicada ni como equivalencia visual con FGO.

**Pendiente:** playtest real solo/co-op del ritmo y de la competencia NP/Autoridad, y prototipo
visual comparativo. El paquete está en staging; no hubo instalación, commit ni subida a Workshop.

## 2026-09-25 (4) — Compatibilidad con Card Upgrader publicada

Pedido explícito: subir los cambios del bloque (3). SteamCMD confirmó **2/2 actualizaciones**,
exit 0, en los ítems existentes y públicos: FGOCore **v0.1.30**
([3747876334](https://steamcommunity.com/sharedfiles/filedetails/?id=3747876334)) y U-Olga **v0.1.2**
([3801388221](https://steamcommunity.com/sharedfiles/filedetails/?id=3801388221)). Incluyen el
adaptador opcional para Card Upgrader 0.4.3, el orden de descuentos y los suelos de mejora repetida.

Los seis archivos DLL/JSON/PCK de staging y dist coinciden por SHA-256 con los paquetes probados
del bloque (3), antes y después de la subida. Auditor de descripciones aprobado: 15 textos/14 mods.
Se conservaron títulos remotos y portadas; las descripciones default reflejan las versiones y
requisitos actuales. Los campos de idiomas independientes no se sobrescribieron.

La API pública confirmó ambas actualizaciones (19:38:42 y 19:38:51 UTC), las descripciones enviadas
y **14/14 ítems públicos, sin bloqueo**. Los otros doce ítems permanecen idénticos a la consulta
previa. Evidencia: `/home/Fujimaru/Reports/sts2-workshop-card-upgrader-2026-09-25/`.
**Pendiente:** playtest gráfico de la ruleta y cooperativo; la publicación no sustituye esas pruebas.

## 2026-09-25 (3) — Compatibilidad opcional con Card Upgrader preparada

Pedido: aplicar los ajustes del análisis del ítem **3805727667**, Card Upgrader **0.4.3**.
FGOCore **v0.1.30** y U-Olga **v0.1.2** en `dist/` (DLL/JSON/PCK); U-Olga requiere Core 0.1.30.
La publicación de este lote se completó por pedido posterior, como consta en el bloque (4).

- Core ordena los parches de coste con `cardupgrader`: retira descuento → mejora nativa y
  política FGO → repone descuento. Se conserva la primera mejora; no cambia la API pública.
- U-Olga incorpora 74 perfiles explícitos y un adaptador opcional, sin dependencia de compilación.
  **73 cartas** tienen ahora un atributo numérico funcional, frente a 38 antes; la restante,
  `FutileStruggle`, sólo ofrece Energía porque sus números son constantes del power. La mejora
  +1 mantiene 73 con atributos funcionales. Excluidos NP manifestados, Decretos y elecciones.
- NP/estrellas en tramos de 10, familias y límites por parámetro, etiquetas en los cinco idiomas
  y registro de la tabla nueva en BaseLib. Las claves propias evitan cambiar atributos de otros
  mods. Multigolpes de Olga Cutter/Double Sanction/UFO valorados como 2/2/3, sin consultar combate.
- La ruleta conserva suelo 10 en sus rebajas de recursos y 1 en cuenta regresiva; el ledger se
  ajusta al mejorar/cargar. Reparados además los reductores nativos de **3, 2, 1** y
  **Sin Precedentes EX**: nunca quedan en 0 turnos o fatiga negativa con Infinite Upgrades.
  No se cambian appends, IDs, cartas normales +1 ni formato de guardado del mod externo.

Verificación: builds MAIN/BETA sin errores/advertencias C#; **1.884/1.884** comprobaciones nativas
en MAIN→MAIN, MAIN→BETA y BETA→BETA. MAIN usa BaseLib 3.4.5/RitsuLib 0.5.10; las dos pruebas BETA
usan 3.4.7/0.6.2 instalados. Cubren costes en ambos órdenes, atributos, familias, índices estables,
límites y tramos de UI, clonación, serialización real de cartas, downgrade, mejoras sucesivas,
rasgos Eco/Inagotable/Despertar y entradas a efectos. Regresión sobre las DLL anteriores:
**56 fallos esperados / 449 aciertos / 0 errores del fixture**. La prueba adicional de fatiga
reprodujo cuatro valores negativos antes de la corrección. Los efectos de comandos están
instrumentados: no es una partida ni prueba de red/animación de ruleta.

Sonda de enlace de los 14 assemblies y contrato opcional de Card Upgrader aprobados en ambas
ramas; auditores de contratos **728**, paridad, SimpleLoc y descripciones aprobados. Los PCK
contienen manifiestos actuales y ningún DLL interno; localización contrastada con fuente.
Los exports producen los paquetes, con las advertencias conocidas de MegaDot/sockets del sandbox.
Se preservan los imports/UIDs previos. Los otros personajes conservan sus DLL actuales.

Contrato y límites: [`CARD-UPGRADER-COMPATIBILITY.md`](CARD-UPGRADER-COMPATIBILITY.md).
Evidencia: `/home/Fujimaru/Reports/sts2-card-upgrader-implementation-2026-09-25/`.
**Pendiente:** playtest gráfico y cooperativo. Los perfiles
de los demás personajes y las versiones futuras de Card Upgrader requieren revisión propia.

## 2026-09-25 (2) — Arreglos publicados; los 14 ítems son públicos

Pedido explícito: actualizar Workshop con los arreglos y mantener **todos los mods públicos**.
La consulta previa a Steam ya devolvía `visibility = 0` para los 14 ítems, incluida U-Olga;
la excepción privada del 09-13 queda levantada por la nueva instrucción.

SteamCMD publicó **8/8 actualizaciones**, exit 0, en los ítems existentes: FGOCore **v0.1.29**,
U-Olga **v0.1.1**, Mash **v0.1.22**, Morgan **v0.1.21**, Artoria **v0.1.22**, Mordred **v0.1.20**,
Gilgamesh **v0.1.21** y Kagetora **v0.1.14**. Incluyen los nombres canónicos de comandos,
el botón de invocación localizado y NP/Estrellas en los powers nativos sin filas duplicadas.

Los 24 archivos DLL/JSON/PCK coinciden por SHA-256 con los paquetes verificados del bloque
anterior, tanto antes como después de la subida. No se recompilaron ni se instalaron al juego.
Auditor de descripciones aprobado: 15 textos/14 mods. Se conservaron los títulos remotos
(incluido el sufijo Testing de U-Olga) y las portadas; las descripciones default sólo cambian
versiones y requisitos. No se sobrescribieron campos localizados independientes.

La API pública confirmó los ocho timestamps nuevos, las descripciones enviadas y **14/14 ítems
públicos, sin bloqueo**. Los otros seis ítems permanecen idénticos a la consulta previa.
Evidencia: `/home/Fujimaru/Reports/sts2-workshop-ui-fixes-2026-09-25/`.
**Pendiente:** comprobar visualmente los iconos en partida real; la publicación no sustituye
ese playtest. La descripción china independiente de U-Olga y sus enlaces de dependencias de
Workshop no se verificaron en esta subida; las dependencias sí están declaradas en el manifiesto.

## 2026-09-25 — Nombres de comando, invocación y recursos bajo la Vida corregidos

Reporte con tres capturas de U-Olga en BETA 0.111.0. El log actual confirma FGOCore v0.1.28 y
U-Olga v0.1.0, idénticos a los DLL publicados; BaseLib 3.4.7, RitsuLib 0.6.2 y Remilia v1.0.3.
Registra las filas `FGO_CORE_NODEATTACHMENT_COMBAT_COUNTER_ROW` y
`REMILIA_NODEATTACHMENT_BLOOD_POOL_ROW`, además de la clave ausente `OPTION_UOLGA_DUPE.name`.

- Buster/Arts/Quick conservan esos términos en los cinco idiomas. Corregidos Arts/Quick en
  chino de U-Olga y Gilgamesh; términos coreanos de Mash, Morgan, Artoria, Mordred, Gilgamesh
  y Kagetora, junto con las etiquetas comunes de FGOCore y referencias de texto relacionadas.
  Los calificadores propios de los nombres se conservan. Inglés, español y ruso ya cumplían.
- `OPTION_UOLGA_DUPE.name` añadido a las cinco tablas compartidas `card_reward_ui` de FGOCore,
  siguiendo las opciones de invocación existentes. Faltaba en todos los idiomas, por lo que
  la antigua comprobación de paridad no lo detectaba.
- NP/Estrellas vuelven a los powers visibles en la fila nativa de buffs bajo la Vida del dueño.
  Retirada la fila FGO anclada a Energía y su estado de visibilidad dependiente del primer render.
  El filtro de RitsuLib excluye únicamente los dos recursos FGO de la UI de combate compartida:
  una fila ajena que consume el snapshot global ya no puede dibujarlos otra vez. Se conservan
  IDs, getters públicos, cantidades y puente de sincronización; no se modifica Remilia.

FGOCore **v0.1.29** y U-Olga **v0.1.1** preparados; U-Olga exige el nuevo Core para estos arreglos.
Los ocho mods afectados tienen DLL/JSON/PCK nuevos en `dist/`, con backups previos. Los demás
seis conservan sus versiones actuales hasta preparar una publicación. Los exports de Gilgamesh
y Morgan incluyen además correcciones anteriores que ya estaban en fuente; no descartarlas.
Los recursos visuales de Core/U-Olga son idénticos al paquete anterior. Preservados imports/UIDs;
se restauraron cinco imports de U-Olga que el exportador reescribió.

Verificación: Core/U-Olga Release MAIN/BETA, cero errores/advertencias de C#; enlace de los 14
assemblies MAIN→MAIN y MAIN→BETA aprobado. Prueba nativa de componentes: **59/59** en MAIN,
MAIN→BETA, BETA→BETA y MAIN→BETA con BaseLib 3.4.7/RitsuLib 0.6.2 instalados. La misma prueba
con DLL/tablas anteriores reproduce **30 fallos esperados, 29 aciertos y cero errores de fixture**.
Comprueba visibilidad directa y snapshots retenidos, saldos 0/40/100/300 NP y 0/20/50/100★,
recursos ajenos, dos dueños y resolución nativa del texto de invocación. Siembra estado controlado;
no constituye una partida, prueba gráfica completa ni sesión de red.

Auditor de contratos ampliado para nombres y alternativas derivadas del código: 29 fallos antes,
**727 checks aprobados** después. Paridad 14 proyectos × 5 idiomas y SimpleLoc sin hallazgos;
descripciones coherentes; ocho PCK aprobados, 240 JSON localizados idénticos a fuente.
Evidencia: `/home/Fujimaru/Reports/sts2-ui-localization-2026-09-25/`.
**Cierre posterior:** los ocho paquetes se publicaron con visibilidad pública en el bloque (2).
Sigue pendiente confirmar la disposición visual en partida real.

## 2026-09-14 — FGOCore v0.1.28 actualizado en Workshop público

Pedido explícito del usuario: actualizar también FGOCore. Actualizado el ítem existente
[`3747876334`](https://steamcommunity.com/sharedfiles/filedetails/?id=3747876334), conservando
`visibility = 0`. SteamCMD confirmó `Committing update...Success`, exit 0; nuevo manifest del
depot: `9210373922883803187`. La API pública de Steam confirmó la visibilidad pública, el ítem
sin bloqueo y la descripción v0.1.28 idéntica al texto enviado (2026-09-14 22:29:15 UTC).

Subidos los tres archivos de `dist/FGOCore/` verificados en el bloque 09-13 (3), sin recompilar
ni modificar el paquete: DLL de 229.376 bytes, JSON de 831 y PCK de 14.341.988 (294 entradas).
Staging y dist coinciden por SHA-256 antes y después de la subida. Auditores PCK/descripciones
aprobados. Incluye soporte compartido para U-Olga, Invencible/Bloqueo de Curación, bonos críticos,
correcciones de Guts y cambios de forma/animación.

Reverificada la compatibilidad binaria del Core enviado con los 13 personajes en MAIN 0.107.1
y BETA 0.111.0: 14 assemblies, 2.072 tipos y 2.612 miembros resueltos en cada rama, BaseLib 3.4.5
y RitsuLib 0.5.10. Consumidores: Morgan/Tiamat instalados desde Workshop, diez DLL conservadas
del staging de publicación del 09-02 y U-Olga idéntica a la subida privada. Las diez copias
retenidas no se descargaron nuevamente de Steam. Cambios aditivos con las firmas anteriores
conservadas; las 28 reconstrucciones MAIN/BETA del roster constan en el bloque 09-11.
Esta comprobación de enlace y publicación no sustituye una partida real.

U-Olga conserva su ítem privado; su staging permanece idéntico y no se modificaron sus metadatos.
La dependencia FGOCore v0.1.28 ya está publicada: resuelto ese pendiente del bloque siguiente.
El chino de U-Olga se entregó al usuario para carga manual; no ejecutar el helper `--apply`
sin comprobar primero el contenido remoto, porque podría sobrescribir una edición posterior.
Siguen sin verificarse esa carga manual, sus tres enlaces de dependencias y el playtest.
Evidencia: `/home/Fujimaru/Reports/sts2-fgocore-workshop-2026-09-14/`.

## 2026-09-13 (5) — U-Olga subida a Workshop en privado; metadatos localizados pendientes

Pedido explícito del usuario: subir U-Olga en modo privado. Creado el ítem
[`3801388221`](https://steamcommunity.com/sharedfiles/filedetails/?id=3801388221), versión `v0.1.0`,
con `visibility = 2`. SteamCMD confirmó `Committing update...Success` y terminó con exit 0.
Subidos DLL, JSON y PCK del bloque (3), portada y descripción inglesa del bloque (4).
El staging coincide con `dist` por SHA-256; PCK de 72.394.180 bytes y 2.563 entradas,
manifiesto interno idéntico y cero DLL embebidas. El auditor de descripciones aprueba 15 textos.
Manifest del depot: `3817914680870995470`.

ID persistido en `tools/.workshop_id_UOlgaMarieBeast.txt` y añadido a la herramienta de dependencias.
DECISIONS registra la excepción privada hasta nueva instrucción. No crear otro ítem ni cambiar
su visibilidad al continuar. El paquete incluye las animaciones oficiales y los ajustes de cartas
ya verificados; esta subida no prueba una partida.

**Pendiente de reconexión de Steam:** descripción `schinese`, los tres enlaces de dependencias
y lectura posterior de visibilidad/descripciones mediante Steamworks. SteamCMD reemplazó la
sesión de escritorio; la API local inicializa con la cuenta correcta pero devuelve `LoggedOn=False`.
Se pidió al usuario reconectar, sin solicitar contraseña ni códigos. Preparado un helper acotado
en `/home/Fujimaru/Reports/sts2-uolga-workshop-private-2026-09-13/workshop_metadata.py`:
por defecto consulta; `--apply` agrega los enlaces y el chino sólo a este ítem, mantiene privado
y verifica ambos textos. No se ha ejecutado una mutación con ese helper. Para los metadatos no
volver a iniciar sesión en SteamCMD, porque volvería a desconectar el cliente.

En esta operación, U-Olga exigía FGOCore `v0.1.28` y la copia instalada desde Workshop era `v0.1.27`.
FGOCore `v0.1.28` estaba preparado y pasó el auditor de paquetes; se publicó por pedido posterior
el 09-14, como consta arriba. Antes de jugar, Steam debe descargar esa dependencia compatible.
Evidencia: `/home/Fujimaru/Reports/sts2-uolga-workshop-private-2026-09-13/`.

## 2026-09-13 (4) — Workshop de U-Olga: originales extensos en inglés y chino simplificado

Rehechos desde cero por separado, sin texto base español ni traducción entre las dos versiones,
y revisados con humanizer. El fragmento de Tiphera aportado por el usuario guía la presentación
de estilos y combinaciones; las reglas y los nombres se contrastan con C# y cada localización.
El inglés desarrolla unas 900 palabras y el chino unos 1.500 caracteres chinos. Ambos explican
críticos e intercambio NP/Estrellas, Planet Olga Marie/Decretos, Expuesta, Protectora y progresión.
Declaran 68 cartas de recompensa, 12 reliquias, dos formas animadas y cinco Habilidades Adicionales.
Requisitos, idiomas del juego y playtest pendiente aparecen en cada texto.

Default inglés: `tools/workshop_desc/UOlgaMarieBeast.txt`. Campo Simplified Chinese (`schinese`):
`tools/workshop_desc/localized/schinese/UOlgaMarieBeast.txt`. Cada archivo ocupa menos de 6.000
bytes UTF-8; no concatenarlos. La [guía editorial](WORKSHOP-DESCRIPTIONS.md) documenta la excepción
de U-Olga al formato combinado EN/ES/ZHS de las otras fichas y el uso de cada campo. El uploader
conserva su lectura del default; el chino se carga por editor web o API cuando se publique.

Auditor actualizado y aprobado: 15 textos para 14 mods. Seis casos de rechazo comprobados en
copias temporales, además de la copia válida: chino ausente, exceso de bytes, versión incorrecta,
español faltante en una ficha combinada, varios idiomas en un campo independiente y archivo
localizado inesperado. Verificados UTF-8, anidamiento BBCode, enlaces y ausencia de encabezados
españoles en ambos originales. No se modifican gameplay, assets ni paquetes; sin publicación.
Evidencia: `/home/Fujimaru/Reports/sts2-uolga-workshop-native-2026-09-13/`.

## 2026-09-13 (3) — Ajustes de cartas de U-Olga implementados y empaquetados

Aplicadas las siete recomendaciones aprobadas en [DESIGN-UOLGA](DESIGN-UOLGA.md): Mi Estrella
da +20★ adicionales si estás Expuesta; Oficina retiene; Marine devuelve 30/40★ propias al criticar;
Anexo conserva +10 al Decreto y su mejora agrega +10★; Grand Order da 20/40 NP, mejorada 30/50;
Forcejeo cuesta 1. Tres, Dos, Uno paga al inicio del tercer/segundo turno siguiente, con relojes
independientes por copia. Parte de Batalla conserva sus pagos y limita cada copia a una jugada
por turno personal, incluida repetición/autoplay; el estado se guarda en la carta.

Cálculo y Decreto muestran cifras con los modificadores y el contexto originales; Protectora
desglosa el daño por enemigo. Tooltips de poderes muestran los pagos mejorados y el uso de Fuerza
restante de Forcejeo. Paridad de cinco idiomas y SimpleLoc aprobados; `kor`/`rus` conservan su
fallback inglés. Se mantienen los caps, las decisiones P1–P5 y los rediseños diferidos.

FGOCore y U-Olga compilan Release MAIN 0.107.1/BETA 0.111.0 sin errores ni advertencias de C#.
Sondas de enlace aprobadas en MAIN→MAIN, MAIN→BETA y BETA→BETA. Pruebas de componentes con DLLs
reales: **165/165 en cada combinación**, mismo fixture; el checkpoint anterior de animación da
73 aciertos, 53 fallos esperados y cero errores de fixture. Cubren límite por copia, serialización
nativa, reentrada, relojes, mejoras y cálculos de elección; interceptan recursos/VFX y no son una
partida ni una prueba de red. Auditor de contratos: 487 comprobaciones; contexto: cero hallazgos.
Dos revisiones independientes del delta cerradas sin defectos accionables.

Paquetes MAIN actualizados en `dist/FGOCore/` y `dist/UOlgaMarieBeast/`; DLLs idénticas a las
probadas. U-Olga: **72.394.180 bytes, 2.563 entradas**, SHA256
`9e5b6a1eb0c7fa7b1a2edbff3ea9152db226ac33a0fbedc7b6e1152cc9d710c4`.
Los 35 JSON coinciden con fuente; los 1.226 recursos de textura compilada y todos los visuales
son idénticos al paquete de animación del bloque anterior. FGOCore también tiene PCK fresco;
ambos pasan el auditor de paquetes. El exportador mantiene advertencias de `.sln`/sockets:
se verificó contenido y hashes; no se afirma una ejecución gráfica nueva. Preservados los
1.274 imports/UIDs de U-Olga y el resto del WIP.

Evidencia: `/home/Fujimaru/Reports/sts2-uolga-card-changes-2026-09-13/result.md`.
**Pendiente:** playtest del ritmo NP/Estrellas, elección con varios enemigos/nombres largos y
partida real solo/co-op con guardar/cargar. Sin instalación ni Workshop.

## 2026-09-13 (2) — Modelos oficiales de U-Olga animados e integrados

Bestia usa el rig oficial **4000100** y Protectora **4000120**. Corregida la confusión histórica
con 4000110, la segunda apariencia: `spriteModel.ascension` indexa `limitCount` 0..4, distinto
de CharaGraph 1..4. Los bundles, FBX y atlas originales se conservan con hashes en la caché Linux
`~/.local/share/sts2-tools/fgo-models/`; reproducción documentada en TOOLCHAIN-LINUX.

Render nativo MegaDot: **477 WebP de 2521×1500**, ninguno vacío ni cortado por el borde, con copias
HD idénticas. Reposo completo 155 frames a 30 fps; ataque 34, habilidad 31/34, daño 17 por forma.
Caída reutiliza siete frames de impacto y mantiene el último: los rigs no incluyen muerte.
Se corrigió la interpolación cúbica de selectores binarios sólo en copias temporales de estos FBX;
las fuentes permanecen intactas. El último frame del reposo elimina el salto introducido por
truncar la duración flotante del clip. No se re-renderizaron otros personajes.

Escenas calibradas por altura corporal de 362 px y aros completos; pivotes por forma, Bounds, intent
y Hitbox ajustados. Combate, tienda y fogata arrancan con un fotograma ligero. `FormVisuals`
acepta metadata inicial opcional sin cambiar su API pública, respeta el power guardado y carga
la forma visible. `OlgaVisuals` resuelve la Protectora persistida por reliquia y por dueño; fuera
de combate sólo solicita el reposo. Cargas compartidas en vuelo con cancelación por sala y
drenaje hasta terminar. Corregido el signo de X fuera del combate tras revisar el motor/BaseLib;
el callback GDScript vuelve a reposo aunque el suavizado esté desactivado.

Verificación: 11 tests del CLI; FGOCore y U-Olga Release MAIN 0.107.1/BETA 0.111.0, cero errores
y advertencias de compilación. Sondas del contrato asíncrono: MAIN 36/36, MAIN→BETA 31/31,
BETA 31/31; la calibración posterior se probó con las texturas finales. Auditores de perfiles,
presentación 13/13, HD 23 recursos/3.801 frames y PCK aprobados. Auditor de animaciones: cero errores,
tres advertencias revisadas visualmente y explicadas por el aro flotante de Protectora.

PCK nuevo: **72.379.268 bytes, 2.563 entradas**, SHA256
`c1aeb7e08c2d361311427b0fc097453fda0095d110fd0c3929e5f28faa2c2528`.
954 texturas compiladas y 35 JSON coinciden con fuente; 170 retratos de cartas idénticos al paquete
anterior. El exportador advierte la ausencia de `.sln`; el paquete se acepta por contenido y
prueba nativa: **341/341**, siete SpriteFrames, tres escenas, callbacks naturales, caída detenida,
12 cambios interrumpidos y 12 casos de alineación Balanced/HD. Error de pies ≤0,543 px; ningún error
de carga/script. Conservados los 272 imports anteriores y el WIP ajeno al alcance.

Evidencia, visor y staging MAIN/BETA: `/home/Fujimaru/Reports/sts2-uolga-animation-2026-09-13/`.
**Pendiente:** partida real en solitario/co-op, incluyendo transformación y persistencia entre
salas; las sondas de componentes/escenas no prueban esa partida. Sin instalación ni Workshop.

## 2026-09-13 — Procedencia completa y fuentes de pinturas recuperadas

Completados los puntos 2 y 3 del cierre de arte: 330 filas añadidas y una fila retirada de Artoria
eliminada del inventario, conservando sus imágenes. La procedencia cubre ahora 958/958 cartas de
los 13 personajes. Se añadieron 688 referencias limpias después de contrastar los retratos con
sus commits Git/LFS. Las 73 excepciones CharaGraph quedan explícitas por proyecto/carta/asset,
mapping y commit. Corregido el campo CSV de `spear_wall`, cuyo nombre Commons contiene una coma.

Recuperados los 17 originales que faltaban de Morgan: catálogo completo 23/23, 106.041.364 bytes.
También recuperados los dos originales de Kagetora y tres CEs faltantes; otras 32 fuentes se
copiaron del disco anterior con SHA256 idéntico. La revisión recuperó otras cuatro fuentes de
Commands, completó 18 rutas de procedencia y corrigió tres etiquetas históricas de Mordred:
sus cartas básicas usan las CEs 9301850, 9307770 y 9310900, conservando los retratos. Las
25 pinturas coinciden con tamaño, SHA1 y dimensiones publicados por Commons y decodifican
correctamente. No se usaron miniaturas.

El auditor exige cobertura completa y clasificación coherente; protege referencias normal/grande
también en Command Cards. Resultado Linux: 958 filas/localizaciones, cero errores de inventario,
pares, dimensiones, fuentes, fallbacks, excepciones o referencias. Diez tests Python aprobados;
las regresiones de cobertura fallaron previamente con el auditor anterior. El adaptador
PowerShell también pasa en Linux; revisión independiente cerrada con dos hallazgos de procedencia
corregidos y revalidados, ninguno pendiente. Las 958 filas tienen ruta de fuente registrada. Contrato:
[ART-AUDIT](ART-AUDIT.md). Evidencia: `/home/Fujimaru/Reports/sts2-art-provenance-2026-09-11/`.

Este bloque sólo cambia procedencia, referencias/cachés y auditoría/documentación. Conserva los
retratos, gameplay, localización, imports y staging del checkpoint anterior. Siguen pendientes
el playtest cooperativo real de U-Olga y la ejecución del tooling en Windows. Sin commit,
instalación ni Workshop.

## 2026-09-11 (3) — Inventario reconciliado y iconos de Morgan empaquetados

Añadidos los dos iconos `woodwose_loyalty_power` desde el escudo oficial ya usado por Baluarte;
receta Python por CSV y tabla histórica de Morgan actualizada. Imports nuevos normalizados sin
reescribir los anteriores. Cobertura: 13 personajes, 958 cartas, 284 poderes y 137 reliquias, sin
recursos faltantes ni dimensiones incorrectas.

Recuperadas 401 fuentes originales del disco anterior (264.438.560 bytes, SHA256 idénticos),
además del icono y el CharaGraph de Morgan. Las 50 discrepancias eran referencias obsoletas:
los 25 pares de Morgan coinciden con los OID LFS de `c356fe5e`. Actualizados el inventario y las
referencias limpias, conservando todos los retratos. El auditor admite sólo las 23 pinturas de su
catálogo y el CharaGraph exacto de `fairy_queen_form`; mantiene el chequeo de ambos tamaños.
Astolfo/Kagetora/Shuten usan Quick como fallback: corregidos los seis falsos positivos sin tocar
imágenes. El wrapper PowerShell comparte el auditor Python; el generador legado rechaza Morgan
antes de escribir para no perder los recortes curados. Contrato: [ART-AUDIT](ART-AUDIT.md).

Cinco tests Python aprobados, con fallos observados previamente; dos casos de rechazo temprano
del generador sin crear salidas. Revisión independiente de código, 25 filas y 50 hashes cerrada
sin hallazgos. Publicado a staging el PCK Morgan: 182.998.872 bytes, 3.097 entradas, 35 JSON de
localización idénticos; los dos iconos compilados coinciden con fuente y cargan en MegaDot.
El publish registró advertencias por acceso a NuGet, sockets y solución C# del exportador; se
acepta por el contenido verificado. DLL/json/pdb de los 14 mods: los 42 archivos son idénticos al
lote MAIN anterior, por lo que conserva sus sondas MAIN/BETA. Auditor PCK aprobado para los tres
paquetes preparados: FGOCore, U-Olga y Morgan. No se probó Windows ni una partida real.

**Pendientes de este checkpoint, resueltos el 09-13:** seis originales de pinturas recuperados;
faltaban 17. Commons respondió HTTP 429
y la revisión automática de aprobación bloqueó el siguiente intento de descarga por límite de
uso. El auditor conserva esos 17 errores de fuente; diferencias de referencias y fallbacks: cero.
La procedencia sólo cubre 629 filas de nueve personajes: faltan 330 cartas actuales (Astolfo 80,
Kagetora 82, Shuten 80, U-Olga 84 y Morgan 4), y hay una fila histórica de Artoria por revisar.
También sigue pendiente el playtest cooperativo real de U-Olga indicado abajo.

Evidencia y staging actual: `/home/Fujimaru/Reports/sts2-art-inventory-2026-09-11/`.
Sin cambios de gameplay, commit, instalación ni Workshop.

## 2026-09-11 (2) — Appends cooperativos implementados y verificados en transporte de prueba

`OlgaAppendSync` transmite máscara y dos contadores de puntos del perfil dueño por el canal vanilla
de elecciones; la starter los guarda como tres `[SavedProperty]`. Inicializa fuera de combate,
después de `Launch`. El Informe de la Dirección usa esa foto para elegibilidad/opciones y sólo el
dueño escribe el perfil; éxito y fallo se propagan a los peers. Orobas conserva los tres campos.
Se cerró la restricción a solitario del WIP, preservando el diseño §6/§17 y el balance aprobado.

No se espera red en `AfterObtained` (buffer de arranque) ni se inicia el perfil entrando directamente
a combate (snapshot del replay ya tomado). Saves viejos/debug sin foto esperan la próxima sala no
combativa; conservan cualquier máscara existente. Los replays no leen perfiles ni reservan elecciones.
Excepciones o un perfil con `Levels:null` producen un resultado de fallo sincronizado.

U-Olga recompilada MAIN/BETA; sondas con los 14 artefactos MAIN→MAIN, MAIN→BETA y BETA→BETA aprobadas.
24 comprobaciones nuevas pasan en cada combinación con dos sincronizadores vanilla y serialización
real de paquetes sobre transporte en memoria. Cubren perfiles distintos, llegada anticipada, errores,
hook de sala, persistencia de la foto y guard de replay. Las 36 regresiones anteriores también pasan
en cada combinación. Auditor de contexto: cero hallazgos. Revisión independiente cerrada tras corregir
la excepción que podía dejar esperando al receptor. Esto no prueba una partida co-op real.

PCK actual de U-Olga: 20.820.560 bytes, 642 entradas; sus 35 JSON de localización y la nueva fuente
de sincronización coinciden con el árbol. FGOCore conserva el PCK verificado del checkpoint anterior.
Auditor PCK aprobado para ambos; cinco imports del exportador restaurados a sus bytes previos.

Evidencia y staging actual: `/home/Fujimaru/Reports/sts2-uolga-coop-2026-09-11/`. Falta playtest de
dos clientes (host no-Olga, dos Olgas, evento, guardar/cargar y reemplazo Orobas), además del cierre
de inventario de arte registrado el 09-09. Sin commit ni Workshop.

## 2026-09-11 — Tres correcciones de U-Olga verificadas; checkpoint anterior a co-op

Decreto conserva un reloj propio copiado de su ventana: vence en mano/mazo/descarte aunque la
última carga quite Autoridad, sin afectar al Decreto de emergencia ni renovar tokens al reconvertir.
FGOCore compone el crítico con `ICriticalDamageBonus` antes de multiplicar el daño; U-Olga aporta
0,1/0,2 y obtiene ×1,6/×1,7 exactos, también en preview. El resolver conserva el factor por CardPlay.
`AfterObtained` en solitario ya no depende de `LocalContext`, que se inicializa después de las starters.

Nueva API aditiva: reconstruidos FGOCore y los 13 personajes contra MAIN y BETA (28 builds sin
errores/advertencias). Sondas MAIN→MAIN, MAIN→BETA y BETA→BETA aprobadas. Prueba con DLLs reales
en MegaDot y estado controlado: 36 comprobaciones pasan en cada combinación; las DLL previas fallan
en diez casos de la misma prueba. Se interceptan gasto de estrellas y agotamiento para observar las
solicitudes sin animaciones: prueba de componentes, no playtest de combate ni de red. Revisión
independiente de los seis diffs concluida sin defectos nuevos confirmados.

Completadas las diez claves del pool U-Olga en Colorful Philosophers. Auditor vanilla: 485 checks,
13 personajes, dos runtimes. Paridad y SimpleLoc de FGOCore/U-Olga: cinco idiomas, cero ambigüedades.
Dos PCK nuevos en staging aislado: FGOCore 14.341.700 bytes y U-Olga 20.815.548 bytes; manifiestos
idénticos, cero DLL embebidas, 25/35 JSON de localización idénticos a fuente. El export conserva las
advertencias conocidas de solución C# ausente y sockets del sandbox; se verificó el contenido real.
Cinco imports reescritos por el exportador se respaldaron y restauraron a sus bytes previos.
El auditor PCK admite `-Mods`/`-StagingPath` y compara las claves del evento con fuente, sin fijar 24.

Evidencia, backups, reproducción y paquetes: `/home/Fujimaru/Reports/sts2-uolga-closing-2026-09-10/`.
Sin commit ni Workshop. **Pendiente en este checkpoint, resuelto en código arriba:** sincronizar appends y puntos del perfil en co-op;
el gate solitario del WIP contradice §17 y no es una decisión de balance aprobada. Se investiga el
canal vanilla `PlayerChoiceSynchronizer` antes de combate. Siguen pendientes playtest y los problemas
de inventario de arte registrados el 09-09.

## 2026-09-10 — Render nativo y corrección de identidad de la muestra

Los ocho `render_all*.ps1` y `probe_animation_clips.ps1` ahora delegan en `tools/render_fgo.py`:
MegaDot detectado por plataforma, entradas explícitas, proyectos aislados y salidas en staging.
Conservan los presets y el renderer existente; ya no modifican `const PASS` ni reemplazan frames
del mod. Detectan errores del motor, secuencias incompletas y timeouts. Guía: [TOOLCHAIN-LINUX](TOOLCHAIN-LINUX.md).

Diez tests de orquestación aprobados; propagación de errores comprobada en los nueve adaptadores.
La revisión independiente encontró seis problemas, corregidos y re-revisados sin hallazgos abiertos.
Prueba real con PowerShell/MegaDot Linux: Mash 800100, 19 clips y 152 WebP visibles de 1110×1709.
Xvfb local y acceso gráfico aprobado; backend OpenGL/NVIDIA. No se ejecutó Windows ni todo el roster.

**Errata:** el bundle 9937130 probado el 09-09 es Lahmu, no U-Olga. La inspección visual detectó
el error y los metadatos de Atlas lo confirmaron. U-Olga es 4000100; el bundle de prueba 4000110
se descargó, exportó e importó con 22 clips y seis snapshots de `wait`/`damage_01`. **Corrección
del 09-13:** corresponde a la segunda apariencia, no a la primera; el par aprobado usa 4000100
y 4000120 (ver `TOOLCHAIN-LINUX.md`).
Los informes históricos conservan sus rutas originales con una errata; no se instaló ningún modelo
de prueba en los mods. Evidencia: `/home/Fujimaru/Reports/sts2-render-port-2026-09-10/`.

Este checkpoint conserva el WIP de gameplay/localización previo. Continúan los pendientes de
U-Olga e inventario enumerados abajo; el siguiente paso es corregir Decreto y appends contra los
contratos MAIN/BETA y verificar el comportamiento afectado.

## 2026-09-09 (2) — Herramientas Linux verificadas y referencias locales

**Arte.** Los cinco productores Python/Pillow se ejecutaron en salidas aisladas: ocho invocaciones,
272 PNGs y 722 comprobaciones aprobadas. Corregido `make_icons.py`: el CDN de `Shieldergold.png`
entrega WebP; ahora se convierte a PNG conservando píxeles y alfa. Los PNG verdaderos se conservan
byte a byte. Regresión observada fallando con el código anterior y pasando con el corregido.
MegaDot 4.5.1-m.13 importó, normalizó, empaquetó y cargó las 272 texturas desde un PCK nuevo.
Fue necesario regenerar sólo los dos imports inválidos del intento anterior. No se reemplazó arte
de los mods ni se tocaron sus imports durante estas pruebas.

**Animaciones.** `tools/export_fgo_animator.py` compila y ejecuta el helper con AssetStudioMod
0.19.0 portable y librerías Linux. Usa libxml2.so.2 local sin modificar bibliotecas del sistema.
Extraídos Mash 800100 (19 clips) y Lahmu 9937130 (9; identidad corregida el 09-10); ambos FBX importados en MegaDot con cambios
de huesos comprobados en 24 muestras de idle/ataque/spell/daño. La GUI de Windows deja de ser un
requisito para extraerlos. Guía reproducible: [TOOLCHAIN-LINUX.md](TOOLCHAIN-LINUX.md).

**Referencias.** Copiados y contrastados por SHA256 los assemblies MAIN 0.107.1 (`59260271`) y los
fixtures/decompilados históricos que dependían de `/mnt/Programs`. BETA 0.111.0 (`41cef1ea`) ya era
local. `ilspycmd` 10.1.1.8388 disponible en PATH; nuevos decompilados de MAIN, BETA y BaseLib 3.4.5
con manifiestos de procedencia. `decompiled/` ahora corresponde a MAIN; BETA vive en
`.compat/decompiled-beta-0.111.0/`. DecompilerServer MCP sigue sin estar expuesto; funciona la CLI.
Los caches históricos de bundles/extracciones de arte aún pueden requerir el disco externo o una
descarga/copia local de la entrada. Las referencias de compilación ya no dependen de ese disco.

**Compilación y límites.** FGOCore y U-Olga compilaron Release contra MAIN y BETA: cuatro builds,
cero errores y cero advertencias, staging aislado. Confirmado estáticamente `BeforeHandDraw(Player,
PlayerChoiceContext, ICombatState)` en las dos ramas y su llamada antes de `BeforeHandDrawLate`.
Esto cierra la duda de existencia/firma en MAIN; no demuestra el orden de efectos de Olga en combate.
El primer restore necesitó NuGet para el analizador faltante. No se ejecutó publish de mods ni Workshop.

**Pendientes del producto.** Siguen abiertos el vencimiento propio del Decreto, el redondeo del
append de crítico, el gate de solitario en `AfterObtained` y la discrepancia de appends co-op con §17
del diseño. Después hacen falta validación de runtime, paquete y playtest. Además, los auditores
operativos detectan diez claves de `COLORFUL_PHILOSOPHERS` ausentes en FGOCore (título/descripción
del pool U-Olga × cinco idiomas), dos iconos `woodwose_loyalty_power` faltantes en Morgan y
problemas del inventario de arte: 610 fuentes sin caché, seis fallbacks y 50 diferencias respecto
de referencias limpias. Los 93 grupos duplicados entre personajes son informativos. No se
alteraron traducciones ni referencias para ocultar estos resultados.

Evidencia, comandos, hashes, backups y pruebas aisladas:
`/home/Fujimaru/Reports/sts2-linux-toolchain-2026-09-09/`. Workflow y referencias de la skill FGO
actualizados al procedimiento probado. El WIP de gameplay/localización de Claude permanece intacto.

## 2026-09-09 — Flujo actualizado para Codex y punto de reanudación de U-Olga

**Workflow y skills.** Actualizadas las dos skills FGO canónicas y sus referencias de diseño,
revisión, diagnóstico, arte y coordinación. `WORKFLOW-FGO`, `CODEX-REVIEW`, `AGENTS` y `CLAUDE`
remiten al flujo vigente; los JS de Claude y el baseline de diseño 0.103 quedan como antecedentes.
`tools/sync_fgo_skills.py` comprueba/sincroniza las copias locales de Codex y Claude: 10 archivos
fuente × 2 destinos, sin diferencias al cierre. Ajustadas también seis skills personales de review,
diagnóstico, TDD, verificación e entrevista, conservando políticas de invocación y configuración de modelos.

**Verificación del cambio de flujo.** 41 skills locales válidas; cinco pruebas aisladas del
sincronizador aprobadas; una pasada independiente de tres casos (review de un archivo untracked,
errata española y excepción de appends) completada. No es un benchmark entre modelos ni evidencia
de mejora cuantificada. Respaldos e informes de esta migración se guardaron fuera del repo.
Este trabajo no modifica C#, localización ni arte del WIP de Claude; no requirió build/publish del mod.

**Referencias disponibles ahora.** MAIN vuelve a ser legible: fixture 0.107.1, commit `59260271`,
aún enlazado a `/mnt/Programs`. MSBuild de U-Olga resuelve ese fixture y staging `dist/`, con
`DeployToGame=false`. BETA local declara 0.111.0 (`41cef1ea`); `decompiled/` sigue apuntando a su
decompilado. Esto corrige la disponibilidad registrada el 09-05, no valida los binarios de staging.

**Siguiente trabajo de U-Olga.** Cerrar los cuatro hallazgos abiertos: vencimiento propio del token
Decreto, redondeo del append de crítico, gate de solitario en `AfterObtained` y contrato de
`BeforeHandDraw` en MAIN. Contrastar además §17 del diseño (appends en co-op) con el WIP actual
(activación desde perfil sólo en solitario); conservar las decisiones P1–P5 y la excepción de balance
de appends. Después verificar MAIN/BETA, regenerar el PCK afectado y hacer playtest. Conviene copiar
las referencias MAIN al disco local antes de depender de ellas. Workshop queda sujeto a pedido explícito.

## 2026-09-05 (2) — U-Olga: pool completo con arte, veredicto de diversión (P1-P5 aplicados), revisión de cierre y caída del 990 PRO

**Pool y arte.** Las 68 cartas, 15 powers y 6 reliquias del pool se escribieron con 4 agentes en
paralelo + integrador (Opus); 80 retratos por matching de CEs contra el catálogo con deduplicación
contra las 386 CEs ya usadas por los otros mods (`assets/reference/ce/mapping_uolga_pool.csv`,
`icons_uolga*.csv`); cobertura de assets e identidad de arte en 0 para U-Olga; poses estáticas con
pivotes recalculados para el límite de import 1024 (escala 0,753 / 0,835, Y −181); `.pck` de 19,7 MB con
imports normalizados y manifiesto interno verificado (lector propio: `audit_pck_packages.ps1` se frena en
Mash por el desfase pck/json del lote del 09-02, preexistente). FGOCore re-exportado con manifiesto v0.1.28
(77 imports trackeados que el parcheador reescribió fueron restaurados: DECISIONS). Sonda OK con 14 artefactos.

**Veredicto de diversión (lente 4, Fable):** [`PANEL-UOLGA-VEREDICTO-DIVERSION.md`](PANEL-UOLGA-VEREDICTO-DIVERSION.md).
Divertida en el hilo del presupuesto, floja en la exposición (Reactor = 18 % del NP en Acto 1, Desdén sin
disparar) y en el Alzarse (1 de Vida = «ataúd»). Decisiones del usuario: **P1** Decreto dual daño/Bloqueo
(Garantía → +10★/carga), **P2** piso 10 al levantarse + Decreto de emergencia en área, **P3** Desdén Absoluto
(y Redistribución/Parte de Batalla) por CONTADOR de Expuesta (reemplaza A42), P4 UI del presupuesto
(conversión imprime cargas y magnitud vivas, Decreto imprime el total, Autoridad imprime reloj y magnitud
vía `IAddDumbVariablesToPowerDescription`), P5 Cálculo Correcto con elección (5 Bloqueo, o 2 y +20 NP);
**P7 rechazado** (crítico como el roster), P12 no aplicado. Commit 9afe6813; DESIGN-UOLGA §9/§11-§16 al día.

**Revisión de cierre (Fable ×3 → Opus → Fable): 35 hallazgos.** Dos bloqueantes reales: (1) la ventana de
Autoridad cerraba en el MISMO hook que entregaba el último Decreto y lo agotaba antes de poder jugarlo →
la entrega se mudó a `BeforeHandDraw` *(a confirmar en MAIN)* y el cierre corre solo el reloj; (2) el piso
10 hacía inmortal a Olga entre 1 y 10 de Vida contra Amenazas: `GutsPower.AfterDamageReceived` (FGOCore)
sólo resetea `_triggered` si la Vida está por encima del piso — fix general, aditivo. Importantes: re-convertir
ya no agota el Decreto en mano; el append anti-Amenaza y `Unpowered` se computan adentro del Decreto y de
Veda de Regeneración; fallbacks MAIN para `Criticals.IsCritical` sin `cardPlay`; ×1,6/×1,7 total del
append de crítico; Forcejeo Inútil con bit de combate en vez de campo privado; `DirectorateReport` y
`AppendMask` sólo en solitario (co-op determinista: `Unset` en todos los peers); acreditación por `NetId`
local; limpieza de Estrellas al terminar la run; re-marcado de Amenazas al empezar cada turno (adds);
`guardian_frames.tres` en `ExtraAssetPaths`; 5 keywords con tooltip (`OlgaKeywords` + `card_keywords.json`,
patrón Mash); textos de Desdén/Amenaza/Protectora/Contraluz/NP/Expuesta realineados al código.

**⚠️ Toolchain: el 990 PRO (`/mnt/Programs`) se cayó del bus otra vez (~14:30).** `decompiled/` y
`.compat/sts2-main-0.107.1` / `sts2-beta-0.110.1` ilegibles. Mitigación local: `.compat/sts2-beta-0.111.0` →
`~/.local/share/sts2-compat/sts2-beta-0.111.0` (copia del juego instalado) y `decompiled` → decompilado
ilspy de 0.111.0 (TEMPORAL). Consecuencias: **el build «main» resuelve contra el 0.111.0 instalado**
(U-Olga compila; **FGOCore NO compila en modo main** — los overloads sin `CardPlay` no existen en BETA —
y quedó en `dist/` compilado con `-p:Sts2TargetBranch=beta`). Sirve para playtest local en BETA 0.111.0;
**NO es el artefacto universal**: antes de publicar hay que recompilar FGOCore y U-Olga contra MAIN 0.107.1 y
correr la sonda MAIN/0.110.1 (pendiente hasta que vuelva el disco; luego mover TODAS las referencias a local).

**Pendiente:** cerrar los 4 hallazgos abiertos de la re-verificación (vencimiento horneado en el token,
redondeo del append de crítico, gate por solitario en `AfterObtained`, `BeforeHandDraw` en MAIN); publish
local del `.pck` de U-Olga; playtest del usuario (watch-list §19 + verificar en runtime `MeterPreviewVar`,
`skipVisuals: false`, la pareja, el Decreto de emergencia, appends); publish a pedido.

## 2026-09-04/05 — U-Olga Marie: panel cerrado, FGOCore v0.1.28 e implementación completa del mod (sin arte de pool ni publish)

**Diseño.** Corrió el juez 3 (fidelidad y legibilidad, [`PANEL-UOLGA-VEREDICTO-FIDELIDAD.md`](PANEL-UOLGA-VEREDICTO-FIDELIDAD.md):
50 renombres, parches 29-47) y el usuario arbitró los tres choques con balance (Desdén Absoluto =
Expuesta Y sin Bloqueo; ¡Nuevo Récord! = 50+★ al inicio de turno; Storm Border = Retener la carta). La
síntesis final vive en [`DESIGN-UOLGA.md`](DESIGN-UOLGA.md) §9-§21 (pool 20/28/20, 12 reliquias, NP/
conversión/Decreto, formas, appends, registro de los 50 parches) y fue refutada por tres lentes más una
pasada de corrección. **Dos correcciones de hecho sobre los jueces:** el crítico del motor es ×1,5
(`Criticals.cs:52`, el juez de balance asumió ×2 → pico recomputado: línea Mal 203, Protectora 195,
appends ≈263, excepción registrada en DECISIONS) y `StackType.Single` NO reemplaza estado al re-aplicar
(la conversión reescribe cargas/magnitud/turnos a mano). Decisiones del usuario: arte en Python/Pillow,
Invencible y Bloqueo de Curación en FGOCore, 追加技能 en v0.1.0, ascensión 1 = Bestia / 3 = Protectora,
desarrollo en Opus 5 y revisión de cierre en Fable 5.1.

**Toolchain (esta máquina Linux).** MegaDot Linux **SÍ** exporta `.pck`: la nota del 09-02 estaba mal
(prueba de humo con Siegfried: 1335 entradas idénticas por contenido al publicado, salvo el manifiesto
bumpeado después). Referencia BETA **0.111.0 congelada** (`.compat/sts2-beta-0.111.0`, `BetaSts2Version`
bumpeado) y las **13 fichas** llevadas a BaseLib 3.4.5+ y a sus versiones vigentes (auditor actualizado).
El pipeline de arte `.ps1` usa System.Drawing y no corre acá → **portado a `tools/py/`** (Pillow;
verificado contra assets publicados: outline idéntico, retratos equivalentes incl. el corrimiento de
medio píxel de GdiPlus); soporta ids de 7 dígitos. `scaffold_fgo_character.ps1` portable a Linux.

**FGOCore v0.1.28 (commiteado, SIN publicar; Workshop sigue en v0.1.27).** `InvinciblePower` (無敵: anula el
próximo Ataque enemigo antes del Bloqueo, máx. 3) y `HealBlockPower` (×0 curación vía `IHealAmountModifier`
de BaseLib, baja al cerrar el turno enemigo); alta de `UOlgaMarieBeast` en las **tres** listas hardcodeadas
(`InfiniteUpgradeCompatibility`, `FgoAnimationSmoothing`, `SeaGlassCompatibility`). Cambio aditivo: la sonda
resuelve los 12 DLL publicados contra MAIN 0.107.1, BETA 0.110.1 y BETA 0.111.0 (`Compatibility OK` ×3).

**UOlgaMarieBeast v0.1.0 (todo commiteado, build 0/0, `choice_context_audit` 0, VFX OK, SimpleLoc 0).**
Espina (personaje HP 70, mazo QAABB + Grand Order + Cálculo Correcto, starter Reactor de Maná con cap 3
vía `FgoCombatState.IncrementTurn`, Ancient Salida Original con parche Orobas, Bond, NP store, Grial) ·
pareja manifestada a 100 (Planet Olga Marie: Desatado 5 impactos + Perfección Absoluta EX / Ultimate U EX)
· Decreto como **Habilidad** con daño horneado (`10 + Carga÷10`, tope 30, cap +15 interno, `Unpowered`) y
`AuthorityPower` (1/turno, reloj 5, re-convertir reemplaza) · Amenaza (`ThreatMarking`: jefes, monstruos
de assemblies ajenos = Estrella con `FgoAttributes.RegisterOverride` + limpieza en `AfterCombatEnd`, élites
sólo si no hay modelos custom cargados) · `GuardianGutsPower` gateado por el atacante → `Guardian.Rise`
(Forma 3 permanente, −10 MaxHP, quita `IMalPower`, Invencible, +30 NP, Contraluz EX 3 turnos, capstone
del Bond) · 驚天動地 como carta manifestada con el bit `PayingUnstoppable` · 追加技能 (`ModDataStore`
por perfil, `RunEndedEvent`, evento Informe de la Dirección en el Acto 1, `AppendMask` en la starter) ·
**pool de 68 cartas, 15 powers y 6 reliquias** (4 escritores en paralelo + integrador, que además arregló
una colisión de bits de turno entre reliquias y raras) · loc en 5 idiomas (kor/rus = eng) · poses estáticas
(charaFigure asc. 1 y 3), charui, retratos de básicas/especiales, iconos oficiales de los 26 powers y 12
reliquias · ficha de Workshop (7,4 KB, auditor OK).

**Gotchas nuevos (reutilizables):** Expuesta se limpia al EMPEZAR el turno ENEMIGO (los bits de
`FgoTurnState` se resetean al empezar TU turno y las lectoras necesitan el marcador después de la volea);
`GaugeDropped` también dispara al gastar NP con espejos (sólo desarma el marcador; la hermana se agota desde
el `OnPlay`); lecturas puras de glow con `IsMutable &&`; no existe `BeforeTurnStart`; `Flash()` es
protegido; `CardType.Skill` que pega = patrón vanilla `CaptureSpirit`; el límite de sesión (reset 3:10 AR)
mata subagentes en paralelo — inventariar antes de relanzar.

**Pendiente:** retratos de las 66 cartas del pool (workflow `match-ce-art` en Opus corriendo),
`patch_webp_imports`, `dotnet publish` (.pck) + `audit_pck_packages`, matriz MAIN/BETA completa,
`audit_asset_coverage`/`audit_card_identity` (Python), revisión de diversión (Fable, corriendo) y la
revisión de cierre con Fable, playtest del usuario (watch-list §19), **publish sólo a pedido** (FGOCore
v0.1.28 + U-Olga v0.1.0, privado primero). Animación = v0.1.1 (FBX vía AssetStudio en Windows).

## 2026-09-02 — BETA 0.111.0 rompió `CardCmd.Exhaust`; baseline BaseLib a 3.4.5 y guard de Embark retirado

**Auditoría de actualizaciones.** El BETA instalado pasó a **v0.111.0** (build `24724944`, commit
`41cef1ea`, 2026-08-13) mientras el repo apuntaba a 0.110.1. MAIN sigue en 0.107.1 (no confirmado por
fuente directa — SteamDB da 403 —, pero BaseLib 3.4.5 declara `min_game_version 0.107.1` y RitsuLib
0.5.18 sigue publicando la variante compat `0.107.1`). Método: volcado completo de firmas de los tres
`sts2.dll` con Mono.Cecil + resolución forzada de todas las `MemberReference` de los 13 DLL contra cada
runtime, más un detector de overrides huérfanos. Detalle en
[`COMPATIBILITY-0.111.md`](COMPATIBILITY-0.111.md).

**Un solo rompimiento:** `CardCmd.Exhaust` cambió su retorno de `Task` a `Task<CardPileAddResult?>`.
Afectaba a Gilgamesh, Okita y Shuten (4 call sites). Resuelto con
`FGOCore/FGOCoreCode/Compatibility/CardCmdCompatibility.cs`, sin ramificar: los parámetros son
idénticos entre ramas y el binding relajado de delegates liga `Task<T>` a un delegate `Task`
(comprobado empíricamente antes de escribirlo).

**BaseLib: baseline 3.4.0 → 3.4.5, `min_version` v3.4.1 → v3.4.5 en los 13 manifiestos.** La premisa
«NuGet termina en 3.4.0» de DECISIONS estaba vieja. Compilar contra la versión que corre en Workshop
recupera chequeo en compilación: 3.4.1-3.4.5 rompieron `CustomResource.PrepForCombat()`, el ctor de
`ResourceHandler` y `CardTransformReward.Amount`, y con baseline 3.4.0 el compilador no los veía (el
repo no usa ninguno; se verificó por grep).

**`BaseLibCharacterSelectCompatibility` borrado.** 3.4.5 arregló el mismatch de raíz vía
`BetaMainCompatibility.LobbyLocalReady()` (reflexión por nombre). Se borró también su reproductor en el
probe y las variables `FGO_EXPECT_BASELIB_MAIN_LOBBY_MISMATCH` / `FGO_BASELIB_RUNTIME_DLL`. Va atado al
`min_version >= v3.4.5`: bajarlo obliga a reponer el guard.

**Verificación:** los 13 proyectos compilan contra MAIN con **0 warnings / 0 errores**; los 13 DLL
resuelven limpio contra MAIN 0.107.1, BETA 0.110.1 y BETA 0.111.0; el probe pasa contra los tres
(`ExhaustResult` = False/False/True, 26 targets de Harmony, 2334 miembros de runtime).
**Omitido:** `build_compat_matrix.ps1` completa (no hay referencia `.compat` congelada de 0.111.0),
export de `.pck` (MegaDot no instalado en esta máquina) y playtest en runtime.

**PUBLICADO 2026-09-02 05:26-05:27 UTC — los 13 items en una sola sesión de SteamCMD.** FGOCore
`v0.1.27` (`3747876334`) + los 12 personajes con un patch cada uno. Gilgamesh (`v0.1.21`), Okita
(`v0.1.19`) y Shuten (`v0.1.11`) suben además su `FGOCore min_version` a v0.1.27, porque llaman a
`CardCmdCompatibility` y con FGOCore v0.1.26 se comerían un `TypeLoadException`; los otros nueve no lo
usan y conservan el suyo. Sólo cambiaron DLL y manifiesto: los `.pck` se subieron **byte a byte
iguales** a los publicados (FGOCore sigue en `md5 dabba76d…`, sin re-exportar con MegaDot, que no está
instalado en esta máquina). Confirmado por la API de Steam: `time_updated` nuevo en los 13,
`visibility 0`, `banned 0`. **Falta bumpear las fichas de Workshop** (EN/ES/ZH) y el playtest en
runtime contra 0.111.0.

**Diferido con razón, no olvidado:**
- **`ModCredits` (BaseLib 3.4.5)**: resuelve el texto desde la loc table `credits` con claves
  `<MODID>-<SECCION>.header`/`.names`, o sea `credits.json` en 5 idiomas × 13 mods. Sólo Morgan tiene
  procedencia estructurada y verificable (`assets/reference/paintings_morgan.csv`: autor, obra, año,
  licencia); para el resto habría que inventar atribuciones de arte de terceros. Hacerlo cuando haya
  datos de procedencia por personaje.
- **Pin de RitsuLib 0.5.10 → 0.5.18**: no hay nada que ganar hoy. El bug de la fila de medidores **no**
  se arregló de raíz en 0.5.18 (`RegisterCombatUpdater` sigue pasando el snapshot global), así que
  `OwnVisibleDefinitions` se queda. Lo aprovechable de 0.5.18 es runtime (el panel de DebugTools ya
  lista NP/★ con el 0.5.18 de Workshop instalado, sin recompilar) o sirve sólo a U-Olga
  (`ContentSourceResolver`), que puede pinnear 0.5.18 en su propio csproj sin mover el monorepo.
- **Recuperar el tween del Agotar silencioso**: 0.111.0 hizo pública
  `CardPileCmd.GetTweenForCardsChangingPiles(..., fromSilentAdd)`, que dispararía los callbacks que
  `skipVisuals: true` saltea. Sólo-BETA; adoptar cuando MAIN alcance a BETA.
- **`DESIGN-UOLGA.md` §6 tiene dos supuestos falsos** (a corregir cuando se scaffoldee U-Olga):
  `RunEndedEvent(SerializableRun, IsVictory, IsAbandoned, OccurredAtUtc)` existe en RitsuLib desde
  ≤0.5.10, así que «no hay hook de fin de run» es falso; y el storage correcto es
  `ModDataStore.For(modId).Register<T>(..., SaveScope.Profile, ...)` con migraciones, no el precedente
  `SimpleModConfig`, que es ciego a perfiles. `Saves.RawProgress.*` de 0.5.18 se evaluó y se **descarta**
  para esto: muta el documento de progreso vanilla, y un bug propio dejaría el perfil entero en recovery.

## 2026-08-23 (2) — U-Olga Marie: acta de diseño cerrada y panel a mitad de camino

Personaje nuevo en el backlog: **U-Olga Marie (UnBeast)**, mod `UOlgaMarieBeast`. El acta de
identidad quedó cerrada por interrogatorio (22 decisiones del usuario) en
[`DESIGN-UOLGA.md`](DESIGN-UOLGA.md): el medidor NP como **moneda** (convertirlo en Autoridad =
ataques extra, compite con dispararlo), el **Guts de 人理の防人** como puerta única e irreversible a la
Forma 3, el marcador de **Amenaza para la Humanidad** (jefes siempre + enemigos de otros mods como
Estrella; élites de fallback) y la primera **metaprogresión entre runs** del proyecto (追加技能
desbloqueables al completar runs, elección por evento estilo Grial).

**Canon verificado** contra Atlas `4000100`/collectionNo 444 + fgo.wiki, con dos correcciones sobre
el resumen del wiki chino: el Guts se dispara **cuando una Amenaza te MATA** (「〜にやられた時」), no
cuando vos la matás; y su mazo canónico es **QAABB**, idéntico al estándar §4.6.1 del proyecto.

**Panel §4.6.7 — hecho a medias:** las tres propuestas de pool completas están guardadas
([A](PANEL-UOLGA-A-RAFAGA.md), [B](PANEL-UOLGA-B-CAZA.md), [C](PANEL-UOLGA-C-PRESUPUESTO.md)) y el
**juez de balance** ya dictaminó (base **B** + injertos, 17 parches obligatorios, fórmula del token
`10 + tier÷10` tope 30, pico corregido 212 sin appends):
[PANEL-UOLGA-VEREDICTO-BALANCE.md](PANEL-UOLGA-VEREDICTO-BALANCE.md). **Los jueces de fidelidad y de
implementabilidad murieron por límite de sesión y hay que relanzarlos** — el encargo de cada uno está
escrito en `DESIGN-UOLGA.md` §9. Sin código todavía: no hay proyecto, ni assets, ni localización.

## 2026-08-23 — Medidores NP/★ duplicados jugando Tiamat: choque de filas con Remilia

Reporte del usuario con captura (Tiamat, cuatro contadores: ★ 0/100, NP 20/100, ★ 0/100, NP 20/100).
**Causa: no es Tiamat.** Con Remilia v1.0.2 instalado hay **dos** filas de medidores registradas
sobre `NCombatUi` (`FGO_CORE_NODEATTACHMENT_COMBAT_COUNTER_ROW` + `REMILIA_NODEATTACHMENT_BLOOD_POOL_ROW`,
ambas en `godot.log`) y RitsuLib le pasa a cada una la lista de visibles **global**, no la del mod
dueño. Detalle del mecanismo en [`FINDINGS.md`](FINDINGS.md).

**Hecho:** `FgoSecondaryResources.RefreshCounterRow` recorta ahora a los dos IDs de FGOCore
(`OwnVisibleDefinitions`), y el `LegacyPowerBridge` reusa el mismo predicado `IsOwnResource`. Esto
elimina el error espejo — nuestra fila ya no dibuja recursos ajenos (p. ej. el Blood Pool jugando
Remilia) — pero **no borra por sí solo el duplicado de la captura**: la fila de Remilia sigue
dibujando NP/★ hasta que ese mod filtre igual. Queda pendiente avisarle a su autor (y a Ritsukage:
la API se presta al bug — `VisibleDefinitions` global + una fila por mod = duplicado garantizado
entre cualquier par de mods que la usen).

**Verificación:** `dotnet build FGOCore -c Release` en Linux, 0 warnings / 0 errores. Cambio interno
(métodos privados), sin tocar la superficie pública → no obliga a republicar los 12 personajes (todos
piden `FGOCore >= v0.1.25`, satisfecho por v0.1.26).

**PUBLICADO 2026-08-23 05:28:55 UTC — FGOCore `v0.1.26`, item `3747876334`.** Sólo cambió el DLL: el
PCK subido es **byte a byte el mismo** que el publicado el 08-20 (`md5 dabba76d…`, sin re-exportar con
MegaDot, que no está instalado en esta máquina); el DLL sí cambió (`md5 b2d3af4c…` → `cb0f4b97…`, mismo
tamaño por padding, de ahí que el `file_size` del item no se mueva). Confirmado por la API de Steam:
`time_updated` nuevo, `visibility 0`, `banned 0`. Ficha de Workshop bumpeada a v0.1.26 en el mismo lote
(EN/ES/ZH).

**Omitido:** matriz MAIN/BETA (PowerShell/Windows) y playtest en runtime.

## 2026-08-20 (2) — Mash V2 IMPLEMENTADO: el Baluarte se gasta y el muro es munición

Orden del usuario tras la revisión. **FGOCore v0.1.25 · Mash v0.1.21 · Siegfried v0.1.22 · Tiamat
v0.1.20.** Diseño completo en [`REDESIGN-MASH-V2.md`](REDESIGN-MASH-V2.md) (§9.3.bis = los parches
F1-F11 de la revisión adversarial).

**Los tres candados, ya en código:**
- **Baluarte dura UN turno.** `BulwarkPower.AfterBlockCleared` se remueve a sí mismo. Ese hook —y no
  `BlockRetention.Enforce`— porque el juego elige UN SOLO preventer y re-aplicar el power lo manda al
  final del orden de listeners: `DistantUtopiaCastlePower` le ganaría la carrera siempre. `AfterBlockCleared`
  corre para toda criatura que empieza turno, incondicionalmente (precedente vanilla `BlockNextTurnPower`).
- **Keyword `Descargar`** (`[CustomEnum]` en `MashKeywords`, 5 idiomas, glow condicional + flotante
  «¡Descarga! X» sobre `vfx_blocked_text`): `CamelotRam` (2⚡→1⚡), `RoundTablePunishment` (3⚡→2⚡ y
  `Unpowered`) y `LordCamelotCharge` (×1.5, sin candado 1/turno) **ahora consumen el muro**;
  `Crush`/`BunkerBolt`/`OrtinaxMaintenance` quedan etiquetadas. Motor único en `Powers/Descarga.cs`.
- **Las formas deciden**: Shielder Baluartea la primera carta de Bloqueo del turno; Ortinax/Paladín
  convierten ×1.5 al Descargar.

**Marcadores nuevos y por qué existen:** `IDischargeCard` apaga el peaje de Ortinax en las cartas que
ya se llevan todo el muro — incluida su rama de *preview*, que en MAIN (donde el fallback es
`_resolvingAttack`) les habría sumado daño REAL; `IBulwarkCard` evita que la pasiva nueva de Shielder
aplique stacks dos veces sobre una carta que ya da Baluarte.

**Números:** `FirmStance` 6→7, `ShieldsUp` Intercepción 3→5, `IronWill` 4→5, `DemiServant` 5→6,
`Reprisal` 4→5, `SwitchOrtinax` 1⚡/10→0⚡/8, `FormDrill` PC→**COMÚN**, `DefensiveFormation` 99→**2**,
`PrayerToGalahad` 18→15, `UtopianFortress` 60→40, `DistantUtopiaCastle` infinito→**40 (mejora 60,
y la mejora ya no abarata)**, `LordCamelot` +3 de Intercepción **permanente** (también en su Unleashed).
Cero cartas nuevas, cero demotes, cero renombres de ID.

**Radio: `DragonScaleAegis` (Siegfried) estaba ROTA de antes** — implementaba `IBlockRetentionSource`
sin `ShouldClearBlock`/`AfterPreventingBlockClear`, o sea funcionaba de prestado gracias a que siempre
había un `BulwarkPower` cuasi-permanente. Con Baluarte de un turno habría quedado muerta. Ahora cumple
el contrato. Tiamat sólo recibe el cambio de reglas (`Carapace` es básica y tenía la misma
degeneración); su compensación `+2` de Bloqueo queda como knob, sin aplicar.

**Verificación:** build 0 warnings / 0 errores en los 13 proyectos · matriz **3/3** (main, beta,
probe universal main→beta) · `audit_simpleloc` 0 ambigüedades · paridad de localización 13×5 ·
`audit_vfx_paths` OK (290 refs) · publish local de los 4 con PCK verificado por contenido
(`Discharge`/`倾泻`/`Descargar` dentro del PCK de Mash) y **cero churn de `.import`** (sólo los 4
`.cs.uid` nuevos).

**PUBLICADO 2026-08-20 14:14-14:15 UTC** — los 4 en una sola sesión de SteamCMD, `Success` ×4 y
verificado por la API de Steam: FGOCore `3747876334` (14.535.075 B), Mash `3747876464` (121.491.858 B),
Siegfried `3751611015` (66.400.678 B), Tiamat `3751611145` (131.183.609 B); los cuatro con
`visibility 0` (ya eran públicos) y las fichas mostrando las versiones nuevas + `FGO Core 0.1.25+`.
Las fichas se bumpearon **en el mismo lote** que el contenido, sin repetir el olvido histórico.

**Falta: playtest, responder a Moopamoop con el callout carta por carta (parche F11) y a los demás
reporters acumulados.**

## 2026-08-20 — Mash: el reporte de invulnerabilidad y el rediseño V2 (PROPUESTA, sin implementar)

Reporte en Steam de **Moopamoop**: «Agreed with previous comments about the character being way, way
too powerful. She's very fun but it's trivially easy to build up absurd amounts of block and become
practically invincible, from there how you win is trivial.» Encargo del usuario: rediseñar a Mash
**bajo los mismos términos que Morgan V2**. Resultado: [`REDESIGN-MASH-V2.md`](REDESIGN-MASH-V2.md).

**El defecto, verificado en código (no inferido):** `BlockRetention.Cap` (`BlockRetention.cs:66`)
devuelve **la SUMA de los stacks de `BulwarkPower`** más el máximo de las fuentes, y `BulwarkPower`
**no decae en ninguna parte** — `GainBulwarkBlock` aplica stacks iguales al Bloqueo ganado
(`:90`, `:100`). O sea: **cada punto de Bloqueo con Baluarte sube el techo de retención para siempre
en ese combate**, y `FirmStance` es una **COMÚN de 1⚡ que vende Barricade**. Encima `IronWill` (+4/turno)
y `DemiServant` (+5/turno) suben ese techo **solos, sin gastar cartas**, y los tres payoffs de
«daño = tu Bloqueo» (`CamelotRam`, `RoundTablePunishment`, `LordCamelotCharge`) **leen la pila sin
gastarla** — defensa y ofensa son el mismo recurso gratis. Pico medido al turno 6: **~87 de Bloqueo
permanente creciendo +9/turno** y **~174 de daño/turno con 5⚡ y el muro intacto, repetible**.

**El arreglo propuesto (3 candados):** (1) **Baluarte pasa a ser una prórroga de UN turno** — se gasta
después de retener; el reset va en `BlockRetention.Enforce`, no en el hook del power (gotcha del
preventer único), y `Enforce` deja de cortar con `block == 0`. (2) **Keyword `Descargar`** (dorado,
5 idiomas, glow + flotante propio): todo lo que convierte el muro **lo consume** — cero API nueva,
`BlockExtensions.ConsumeAllBlock`/`ConsumeBlockUpTo` ya existen. (3) **Las formas vuelven a decidir**:
Shielder Baluartea la primera carta de Bloqueo del turno, Ortinax convierte ×1.5.

**Costos declarados:** cero cartas nuevas, cero demotes, cero renombres de ID — pero **toca FGOCore**,
así que el pase publica **FGOCore + Mash + Siegfried + Tiamat juntos** (Tiamat es la más afectada:
`Carapace` es **básica** y tenía la misma degeneración). Variante de radio cero registrada y descartada
por el panel (`IBulwarkCeiling` sólo para Mash).

**Revisión adversarial (Fable 5, sólo lectura, mismo día):** el diseño se sostiene, la enmienda es de
**mecanismo**. Hallazgos aplicados al doc como parches **F1-F11**. Los dos que importan:
- **El reset de Baluarte NO puede ir en `BlockRetention.Enforce`.** `DistantUtopiaCastlePower` es un
  preventer propio que **no** llama a `Enforce`, y como el reset re-aplica `BulwarkPower`, el power
  reaplicado cae al final del orden de listeners ⇒ el Castillo gana siempre la carrera y no habría ni
  reset ni trim. Anclaje correcto: el hook vanilla **`AfterBlockCleared`** (`CombatManager.cs:500-507`),
  que corre incondicionalmente para toda criatura que empieza turno — el mismo del vanilla
  `BlockNextTurnPower` y el mismo que arregló el Bloqueo diferido de Astolfo.
- **`DragonScaleAegis` (Siegfried) se ROMPE**, no queda igual: implementa `IBlockRetentionSource` pero
  no overridea `ShouldClearBlock`/`AfterPreventingBlockClear`, o sea funciona **de prestado** gracias a
  que hoy siempre hay un `BulwarkPower` cuasi-permanente. Hay que completarle el contrato en el lote.

También corregidas a la baja las cuentas de pico (78 de Bloqueo, no 87; ~140-155 **una vez**, no 174
**por turno** — la primera versión contaba mal los procs y gastaba la energía dos veces) y cuatro datos
del inventario (`Provoke` ya era 4, `LordCamelot` da 3 Fuerza, `FirmStance` arranca en 7 por la propia
tabla de la skill, la mejora de `CamelotRam` no puede ser `-1⚡`).

**Estado: PROPUESTA. No se implementa nada hasta el visto bueno del usuario.** Pendiente además:
responder a Moopamoop y a los reporters acumulados.

## 2026-08-21 — Mordred V2 y auditoría de Kagetora (rediseño + revisión Fable 5)

Encargo: *«rediseñá con Opus 5 los diseños de Mordred y Kagetora para ver si son mejorables, después
una revisión con Fable 5, después implementalos»*. Diseño en
[`REDESIGN-MORDRED-V2.md`](REDESIGN-MORDRED-V2.md) y
[`AUDIT-KAGETORA-2026-08-21.md`](AUDIT-KAGETORA-2026-08-21.md); registro de la revisión adversarial
en `REDESIGN-MORDRED-V2.md §10`.

**Mordred: el motor estaba invertido, y el techo estaba mal medido.**

- **El mazo inicial no podía cargar.** El Arts básico daba **10 NP** donde el estándar §4.6.1 (y
  Kagetora y Artoria) da **30** ⇒ primer NP en el **turno ~6** contra el objetivo de turno 3. Y el
  mazo real tiene **un solo Arts** (`Character/Mordred.cs`), no dos como decía `DESIGN-MORDRED.md`,
  así que ni siquiera era QAABB. Arts a 6/30, Buster a 10 de daño, Quick a 6, Visera a 10 NP, y el
  `Strike` del mazo inicial pasa a ser el **segundo Arts** ⇒ turno 3 y QAABB real.
- **Una común de 0⚡ daba más que todo el mazo.** `ManaIgnition` a 30 / mejorada **50** contra la
  banda de 10-20 que el proyecto fijó tres días antes en la recalibración de Artoria. Ahora 20 / 30.
- **Dos poco-comunes vendían un payoff de FORMA que pagaba CERO.** `LightningSpeed` y `DentedHelm`
  tenían `BaseStars = 10` y `Stars = 10`: el borde se doraba y el tooltip prometía un bonus
  inexistente. Efecto colateral: la **común** `SlashOfClarent` dominaba estrictamente a la **poco
  común** `LightningSpeed`. Ahora la rama de forma paga +10 y la mejora la sube a 30.
- **El cambio de forma era un motor gratuito y card-positivo.** `RoarOfRebellion` (0⚡, mejorada
  robá 2) + `BannerOfRebellionPower` y `SecretRevealedPower` pagando por **cada** switch, sin tope
  por turno y escalando por stacks: un 0⚡ daba +20★, +10 NP y **4 cartas**. Los dos poderes quedan
  capeados a **2 activaciones por turno** (bits 10-11 y 12-13 del campo de turno de FGOCore) y la
  mejora del Rugido pasa de robar a dar Estrellas.
- **El par espejo mejorado era positivo-suma** (la mejora bajaba el costo de las **dos** direcciones
  ⇒ +20 NP/+20★ netos por dos cartas de 0⚡). Ahora la mejora sube la **salida** +10 y el costo queda
  fijo: neto +10/+10, umbral 30→50. No llega a cero, y está declarado como perilla, no escondido.
- **BUG EN PRODUCCIÓN, encontrado por la revisión:** `HundredShatteredSwords` hacía **0 de daño**.
  `CriticalResolverPower.BeforeCardPlayed` corre **antes** del `OnPlay` de todo Ataque elegible y, sin
  Crítico Listo, se lleva 50★ solo; la carta volvía a pedir 50★ y retornaba sin pegar, después de
  haber quemado el banco, con el borde dorado puesto. Arreglado con el patrón textual de
  `StarlitCharge` (Kagetora): gastar primero y pegar si pagó **o** si la carta está criticando.
- **La auditoría de pico estaba INVERTIDA.** La primera versión decía «~40% por debajo del techo»;
  usaba **×2** cuando el crítico multiplica **×1,5** (`Criticals.cs:52`), no contaba cartas mejoradas
  ni multi-hit, y facturaba 34 de daño por la carta que hacía 0. Rehecha: los dos poderes de crítico
  cobraban su bonus **por impacto** (`ModifyDamageAdditiveFgo` corre una vez por golpe) y el ×1,5 de
  Críticos v2 aplica a todos los impactos ⇒ **~302 de daño en un turno de 3⚡, ~40% POR ENCIMA** de la
  banda 180-220. El bonus de crítico pasa a cobrarse **una vez por carta, en el primer impacto que
  pega de verdad** (patrón `DivinityPower` de Kagetora: ligadura al `CardPlay`, marcado en
  `AfterDamageGiven`, hook de preview **puro**) ⇒ **~212**. Ese es el cambio de mayor impacto del lote.

**19 IDs re-especificados**, cero renames, cero borrados, cero cambios de rareza, cero cartas nuevas,
FGOCore intacto. El único cambio no-numérico es el mazo inicial, que sólo afecta runs nuevas.

**Kagetora: NO se rediseña, y la razón está medida.** La V2 se cerró el 2026-08-16 con panel 3–0 y
~50 parches de juez, se publicó como v0.1.12 y **nunca se jugó**. Auditado: **93% de conectividad**
al recurso propio (72/77 cartas con precepto), reparto **23/25/24** entre Cielo/Pecho/Pies,
**cero riders muertos**, cota de **≤1⚡ de refund por turno demostrada en el código** con la
prohibición explícita del contador de 2 bits, y **1 crítico por turno** con válvula. Es la
arquitectura más sana del repo. Único cambio: `PrayerToBishamonten` (común 0⚡) dominaba en tasa **y**
en umbral a `TurnTheReins`; baja de 20★→30 NP (mejorada 50) a **20★→20 NP (mejorada 30)**.

**Revisión adversarial (Fable 5):** 14 hallazgos, **12 aceptados**, 1 reclasificado y 1 rechazado con
evidencia (el revisor argumentó que `PrayerToBishamonten` se diferencia de `TurnTheReins` por ser de
precepto Cielo — **las dos son `Precept.Heaven`**). Los tres de más valor —la composición real del
mazo inicial, el ×1,5, y el whiff de Cien Espadas— eran errores míos o bugs que mi diagnóstico no vio.

**Verificación:** build **0 warnings / 0 errores** en los dos proyectos · matriz de compatibilidad
**3/3** (`main`, `beta`, y el cruce `main -> beta`, una rama por invocación por el OOM conocido) ·
`audit_simpleloc` **0 ambigüedades** · `audit_localization_parity` **OK: 13 proyectos, 5 idiomas** ·
`audit_vfx_paths` **OK (290 referencias)** · publish local a `dist/` con los textos nuevos verificados
dentro del PCK (`Twice per turn`, `Dos veces por turno`, `每回合至多2次`, `primer impacto de un
Crítico`) y **cero churn de `.import`**.

**NO publicado a Workshop** (falta pedido explícito). **Sin playtest**: nada de esto está validado en
runtime, y el gate de primer impacto (−30% al pico) es lo primero a mirar si Mordred queda floja.

## 2026-08-21 — Gilgamesh v0.1.20: el Enuma congelado NO estaba arreglado (reporte de Kduong)

Segundo reporte del MISMO síntoma, y esta vez **posterior al fix**: Kduong, 2026-08-20 18:20 PDT
(«the NP is bugged to where it stays stuck to the middle of the screen and nothing happens»),
mientras que v0.1.19 se publicó el 2026-08-19 14:40 UTC. O sea: **el hardening de v0.1.19 no
resolvió el bug**. Además responde la pregunta que partía el árbol en la entrada anterior: si le
pasa a un segundo jugador «siempre», la rama de Élite/Jefe que se tocó ni siquiera era la que corría.

**Acotado con evidencia (no por lectura):**
- **Es de Gilgamesh, no de FGOCore.** Se barrieron los comentarios de los 13 items de Workshop
  buscando el síntoma (`stuck|freez|卡住|middle of the screen|no hace nada`): los **tres** reportes
  de cuelgue del ecosistema están en el item 3751610575 y en ninguno más. Mordred, Okita y Oberon
  usan la MISMA `ManifestCards.ManifestToHand` y el MISMO `NpCharge.ConsumeAllForNpCard` sin un solo
  reporte → el defecto no está en la vía compartida.
- **`CreatureCmd.TriggerAnim` re-verificado**: `SetAnimationTrigger` + `Cmd.CustomScaledWait` de
  tiempo fijo (`CreatureCmd.cs`), no espera a la animación → no hay deadlock de anim.
- **`Cmd.Wait` re-verificado**: guarda `!(seconds <= 0f)`, así que el `CustomScaledWait(0.15f - num,
  0.3f - num)` negativo de `OnPlayWrapper` (que toda carta larga produce) no cuelga.
- **`Hook.BeforeAttack`/`AfterAttack` no pueden tirar «Collection was modified»**:
  `CombatState.IterateHookListeners` construye una `List` snapshot antes de iterar.
- **Sin parches Harmony propios** en Gilgamesh (`PatchAll` no encuentra ninguno).
- **`godot.log` local**: las únicas excepciones de los mods son la saga conocida `FgoSpriteMotion` /
  `FgoAnimationSmoothing.Prepare` (bridge engine→script en Linux nativo, pantalla de selección), sin
  relación con la resolución de cartas.

**Lo único estructuralmente único de Gilgamesh que quedó identificado:** las dos cartas del Enuma
son las **únicas del juego** (vanilla incluido) que llaman `AttackCommand.Execute` **una vez por
enemigo** dentro de un mismo `OnPlay` — el patrón vanilla para daño por-objetivo es un solo
`AttackContext` con N `CreatureCmd.Damage` (`Omnislice`, `EchoingSlash`). Eso dispara
`Hook.BeforeAttack`/`AfterAttack` e `History.CreatureAttacked` N veces y gasta N cargas de
`SureHitPower`. **Es sospechoso y es incorrecto, pero no está probado que sea la causa**, y el
método del proyecto prohíbe encadenar otro parche especulativo sobre el mismo síntoma.

**Lo que SÍ se hizo (v0.1.20):** convertir el modo de fallo de *irrecuperable* a *recuperable y
auditable*. Una carta jugada vive en el `PlayContainer` —el centro exacto de la pantalla— y sale de
ahí recién cuando su `OnPlay` **retorna**: `CardModel.OnPlayWrapper` mueve la carta a su pila
resultado **después** del `await OnPlay`, así que cualquier excepción aborta el wrapper y deja la
carta congelada ahí con el combate intacto — exactamente el síntoma. Ambos `OnPlay` del Enuma ahora
envuelven su cadena en un `try/catch` con un marcador de fase (`carga` / `arsenal` / `dano` /
`agotar arsenal`) que loguea el stack completo por `MainFile.Logger.Error` y deja que la carta
termine su resolución.

- Si la causa es una **excepción** (la clase de bug documentada en DECISIONS: «una ruta inexistente
  tira NRE y deja la carta congelada»), esto **arregla el síntoma reportado**: el NP pierde lo que
  le faltaba, pero la carta se agota, el turno sigue y la run no se brickea.
- Si la causa es un **await que nunca vuelve**, esto **no lo arregla** — y el log tampoco saldrá.
  Ese caso necesita el `godot.log` del reporter.

Sin cambio de balance: mismo daño, misma sobrecarga, mismas cartas agotadas.

**Verificación:** build 0 warnings / 0 errores · publish local a `dist/GilgameshArcher/` con PCK
85.683.204 B, marcadores nuevos (`aborto en la fase`, `RED DE SEGURIDAD`, `v0.1.20`) presentes en el
PCK y **cero churn de `.import`**. **No publicado a Workshop** (falta pedido explícito). **Sin
playtest** — nada de esto está validado en runtime.

**Pendiente y bloqueante para cerrar:** pedirle a Kduong (y a Nut Butter) el `godot.log` y las tres
cosas que parten el árbol: (1) ¿sala común o Élite/Jefe?, (2) ¿solo o en cooperativo?, (3) ¿la carta
que se traba es la que aparece sola al llegar a 100, o la Rara drafteable, o las dos?

## 2026-08-19 — Gilgamesh v0.1.19: el Enuma Elish congelado (reporte de Nut Butter)

Reporte en Steam: «everything else works except for the noble phantasm getting stuck in the middle
of the screen whenever you use it and not doing anything».

**Qué significa el síntoma (verificado en el decompilado, no inferido):** una carta jugada se
reparenta al `PlayContainer`, cuya posición es literalmente el centro de la pantalla
(`PileTypeExtensions.cs:57` → `PlayContainer.Size * 0.5f - node.Size * 0.5f`), y sale de ahí recién
cuando su `OnPlay` **retorna**. «Trabada en el medio sin hacer nada» = el `OnPlay` no vuelve: o un
`await` colgado, o una excepción que abortó la cadena. Es la misma familia que el gotcha ya
documentado en DECISIONS («un path inexistente tira NRE y deja la carta congelada»).

**Descartado con evidencia** (no por lectura): `audit_vfx_paths` OK (290 refs / 7 rutas / 13
proyectos) · `choice_context_audit` 0 hallazgos · `audit_simpleloc` 0 ambigüedades · diff de FGOCore
desde el build de Gilgamesh = **solo Lahmu**, ninguna firma pública tocada (no hay
`MissingMethodException` por skew) · API de Steam: item 3751610575 `upd 2026-08-11 23:18` = **igual
a HEAD**, el build publicado no está viejo · `CreatureCmd.TriggerAnim` **no** espera la animación
(espera un tiempo fijo), así que no hay deadlock de anim · null-lifting limpio (los 3 usos llevan
`?? 0`) · cero `.Result`/`.Wait()`/`while`/parches Harmony propios.

**También descartado tras verificar** (evita un fix inútil): `ArmsPlayedPower.ThisTurn/ThisCombat` y
`CardsThisTurnPower.Played` son campos privados del modelo, lo que *parece* violar la regla de
DECISIONS sobre estado efímero guardable — pero **el combate no se serializa** (`Saves.Runs/` no
tiene `SerializableCombat` ni `SerializablePower`), así que mueren con el combate y están bien.

**Lo arreglado (`EnumaElishUnleashed` + `NpEnumaElish`, v0.1.19):**
- **Orden invertido:** la rama que agota las Armas del Tesoro de la mano corría **antes** del daño y
  **solo en salas de Élite/Jefe** (`RoyalTrait.IsInDivineRoom`) — justo donde la gente guarda el NP,
  por eso lee como «siempre que lo usás». `CardCmd.Exhaust` con visuales entra a `CardPileCmd.Add`,
  que hace `await tween.AwaitFinished` **dentro** de nuestra propia resolución. Ahora se LEE el
  arsenal para el bonus, se pega, y recién al final se agota — si esa espera falla, el NP ya pegó.
- **`skipVisuals: true`** en ese agotado, el precedente de `ShutenDouji.ExhaustSiblingNp:74`.
- **Animación una sola vez por NP**: el loop per-enemigo hacía un `Execute` por objetivo y cada uno
  re-disparaba la animación de ataque con su espera. Ahora solo la primera (`WithNoAttackerAnim()`
  en el resto), patrón `OnlyPlayAnimOnce` de Astolfo.

Sin cambio de balance: mismo bonus de Sobrecarga, mismo daño, mismas cartas agotadas.

**Verificación:** build 0 warnings / 0 errores · matriz de compatibilidad **3/3** (main, beta y el
cruce main→beta, que es el artefacto que se distribuye; confirma que `WithNoAttackerAnim` existe en
ambas ramas) · publish limpio, PCK 85.680.900 B, **cero churn de `.import`** · `audit_vfx_paths` OK.

**PUBLICADO 2026-08-19 14:40 UTC** y verificado por API (item 3751610575, 85.802.654 B, visibilidad
0, ficha en `v0.1.19`). El changelog EN/中文 le dice al reporter qué era, que su reporte era un
defecto real, y le pide las tres cosas que faltan.

**Pendiente:** esto es hardening sobre el sospechoso más fuerte, **no un diagnóstico confirmado** —
sin el `godot.log` del reporter no hay prueba de cuál era el `await`. Falta que Nut Butter confirme,
y sus dos respuestas parten el árbol: si dice **solo contra Élites/Jefes**, el fix era exactamente
ese; si le pasa también en salas comunes, la rama que toqué ni corría y hay que seguir buscando.

## 2026-08-18 — Artoria v0.1.21: la economía de NP reconstruida (reporte de 1369642093)

Reporte muy técnico en Steam: «la potencia ya alcanza para pasar, pero (1) las cartas de Carga NP
**dan poco**, así que jugar dos veces más los Arts iniciales carga más rápido — **la recompensa de
carta vale menos que saltearla**; y (2) hay cartas que básicamente no se draftean (Destello Crítico,
Tiburón de Verano, Mirada Feérica): son de transición, el número es bajo y las estrellas no dan
beneficio inmediato. El juego original resuelve esto con Agotar o +1 energía».

- **Confirmado con números:** el Arts básico daba **25 NP** y las drafteables **4/5/8/10** (umbral
  100). La peor era Manto del Viaje: **2⚡ por 5 NP**. Además esas denominaciones violaban la regla
  4.6.3 del proyecto (10/20/30/50/100) y el Arts estaba fuera de la 4.6.1 (que fija 6 daño + 30 NP).
- **Recalibración:** Arts 25→30, los 0⚡ a 10-20, los 1⚡ a 20-30, Pulso 40→50, Núcleo de Avalon
  30→50, Bendición de Avalon 8→20/turno. Primer NP: turno 4 → turno 3; la peor carta de NP ahora
  acelera **+18%** en vez de ser ruido.
- **Cartas rescatadas:** Destello Crítico 5→8 daño +20★; Tiburón 6→8 AoE (ancla Cleave); Mirada
  Feérica da 10★ de base y su mejora **roba 1** — el reporter hablaba de EFICIENCIA DE CARTA, no de
  número (Agotar habría sido peor: Débil se re-aplica).

**Segunda pasada de análisis con otro modelo (Fable 5), que encontró lo que la primera no vio:**
- **Una dominación estricta creada por el propio fix:** al subir Destello a 8 quedó idéntico a
  Estocada de la Pradera (1⚡, 8, mejora +3) pero con 20★ incondicional contra 10★ solo-en-Berserker
  → Estocada muerta. Corregido: Estocada a **10 daño** (beater vs generadora).
- **Búho Familiar daba 1 estrella** — valor legacy anterior a la migración ×10 de la economía
  (CritCost = 50): 1/50 de un crítico por turno. Ahora 10.
- Deltas de mejora fuera de denominación y 4 comentarios stale, corregidos.
- **Riesgo anotado, NO tocado** (se mide antes de tocar): con la carga acelerada la ulti se
  re-manifiesta cada ~2-2,5 turnos y abre ventana de crítico en CUALQUIER forma, con lo que el
  candado de Berserker (que cuesta +2 de daño recibido) se vuelve opcional. No rompe números, rompe
  la decisión de identidad. Perilla si el playtest lo confirma: sacar los 30★ de la ulti.
- **Candidatas al próximo pase** (mismo defecto, no urgentes): Hidromancia de Verano (dominada por
  Escudo de Luz), Lluvia de Familiares (sin conectividad), Embate de Verano (bajo curva).

**Validación:** build 0/0, SimpleLoc 0, paridad 13×5, matriz MAIN/BETA 3/3.
**PUBLICADO 2026-08-18 14:51 UTC** y verificado por API (v0.1.21, 133,8 MB, público).

## 2026-08-17 — Morgan v0.1.20: la Reina del Invierno retiene campo (feedback de Sac2Loo2Sac)

Reporte en Steam: «la forma combinada no debería consumir los stacks de Maldición, no podés salir de
ella y se supone que es lo mejor de ambas; los stacks/escalado no deberían estar limitados».

- **Adoptado a medias, deliberadamente.** La Reina del Invierno (clímax PERMANENTE) ahora consume
  solo la **MITAD** al Detonar (redondeo arriba) y el daño extra sigue siendo la Maldición COMPLETA.
  No consumir nada quedó **descartado**: convertiría la Maldición en un multiplicador sin techo y
  choca con el techo de saturación de DECISIONS — que es justo lo que otros tres reporters pidieron
  reforzar en Tiamat («immortal every run»). La regla vive en `Sentencia.Detonar`, único lugar que
  consume.
- **Cernunnos reconvertida** (su efecto anterior ERA la media detonación): pasa a **+10 de Carga NP
  por Detonación** (mejora 20) — el knob que el propio panel dejó aprobado en
  `REDESIGN-MORGAN-V2 §15.4-4` («nunca exención de consumo»). Deja de ser redundante con el clímax y
  se vuelve el puente danza→Sobrecarga que le faltaba al arquetipo C. Su power pasó de `Single` a
  `Counter` porque ahora el número ES lo que le importa al jugador (con `Single` el motor nunca lo
  dibuja — `NPower.cs:234`).
- **El tercer pedido (quitar los caps del roster) NO se atiende** y conviene dejarlo escrito: los
  caps (Maldición 25, enjambre 6, Evasión 3, Estrellas 100, NP 300) son transversales y deliberados.
- **Validación:** build 0/0, SimpleLoc 0, paridad 13×5, matriz MAIN/BETA verde (3 probes).
  **PUBLICADO 2026-08-17 00:03 UTC**, verificado por API (v0.1.20, 183,2 MB, público).
- **Riesgo declarado:** sin playtest. Es un buff a la línea que ya era la más fuerte de Morgan —
  primer candidato a revisar si el próximo reporte dice que el Invierno quedó pasado.

## 2026-08-16 — Kagetora RE-DISEÑO V2 publicado + 19 poderes muertos resucitados (Kagetora y Astolfo)

Reporte de 七煌夜 (Steam 08-14): «三令法制很难运转，太缺费了 / 按顺序推进游戏内有点看不明白 / 进化后
没什么显著的变化，意义不明». Diagnóstico multi-agente en
[`DIAGNOSTICO-KAGETORA.md`](DIAGNOSTICO-KAGETORA.md), diseño en
[`REDESIGN-KAGETORA-V2.md`](REDESIGN-KAGETORA-V2.md) (panel 3 propuestas + 3 jueces; ganó
«motor y economía» 3-0).

**El hallazgo que reordenó todo — bug P0 en DOS mods.** `WasUsed` hacía
`(GetPower<T>()?.Mask & (int)usage) != 0`: sin el power, `null & N` es null y **`null != 0` es TRUE**
en C# (comprobado empíricamente compilando el caso). Como el power SOLO se crea dentro de `Mark` y
los call-sites de `Mark` están todos detrás de un guard `WasUsed`, el estado era absorbente: el power
nunca nacía. **12 efectos muertos en Kagetora** (entre ellos la ÚNICA ganancia de energía del kit y
la única válvula para saltarse el orden fijo — o sea, parte de «太缺费了» era este bug) y **7 en
Astolfo**, publicados. Astolfo además no reseteaba nunca su máscara «por turno». Corregidos con
`?? 0` + `BeforeSideTurnStart`. Tercer sitio del mismo patrón en `WallOfBanners`.

**Otros bugs cerrados:** Artifact + Ventana del Tesoro se consumían AMBOS con un solo debuff (faltaba
el guard `amount <= 0` del vanilla `RuinedHelmet`); `JustPath` regalaba Bloqueo sin condición
(`null < 2` es false); completar ciclo era mudo con el mazo vacío; el tutor de Pisadas traía una
carta que nunca podía avanzar; **4 spans dorados desbordados en zhs** (3 cartas del mazo inicial + el
NP, en el idioma del reporter — el `。` no cierra el span); dos cartas imprimían «Draw 0.».

**El rediseño (los tres reclamos, estructuralmente):**
- **Energía:** cerrar ciclo devuelve **+1⚡**, innato al motor. El refund es ≤1/turno **por
  construcción** (el tope de 3 avances ya existente lo garantiza: cero estado nuevo). Curva de
  costos rebajada: cadena media 3,79⚡ → 3,17⚡, cero cartas de 3⚡, 6 ceros repetibles contra 1.
  Energía libre 0,43⚡ → ~1,5⚡. Se DESCARTÓ subir a 4⚡ base (el diagnóstico midió que no cambia la
  tasa de ciclo).
- **Legibilidad:** cinco canales — `StackType.Counter` + `DisplayAmount` (el icono muestra el
  número; con `Single` el motor NUNCA lo dibujaba), `smartDescription` que dice el orden y cambia
  por forma, ordinales I/II/III en las 69 cartas, tooltip de la Doctrina en todas, y glow dorado
  usando `WouldAdvance` (que ya existía escrito como predicado puro). Breakpoint didáctico:
  **1 ciclo = 50★ = 1 crítico exacto** (la Pagoda pasó a +10★ por AVANCE, 3/turno).
- **Ascensión:** los dos `FormPower` estaban VACÍOS. Kagetora gana anti-atasco; Kenshin: doble NP
  por ciclo, retención de 5 de Bloqueo (`IBlockRetentionSource`), NP de 8 impactos que arranca el
  Bloqueo antes del daño (hacía 69 donde Kagetora hacía 91), y riders de forma 3 → 9 cartas.
- **3 cartas nuevas** (`SpearWall`, `EchigoRampart` — los primeros ATAQUES de Pecho, que tenía 0 en
  22 cartas — y `StarlitCharge`), con arte de dominio público: Kuniyoshi «川中島大合戦之圖» y un
  jinete de Toyokuni (procedencia en `assets/reference/paintings_kagetora.csv`).
- **Cero DEMOTE, cero IDs quemados, FGOCore intacto** → no se republican los 12 personajes.

**Validación:** build 0/0, SimpleLoc 0 ambigüedades, paridad 13×5, matriz MAIN/BETA verde (3 probes,
13 artefactos), y contenido del PCK verificado por `strings` (las 3 texturas nuevas adentro).

**PUBLICADO 2026-08-16 22:47-22:48 UTC** y verificado por API: Kagetora **v0.1.12** (70,1 MB) y
Astolfo **v0.1.13** (40,6 MB), ambos públicos con changelog bilingüe EN/中文.

**Pendiente:** playtest de los 4 arquetipos y del refund; el doc firma ⚠️ (no ✅) en «sin loops de
robo neto» hasta re-simular con el pool nuevo, y admite que la convergencia 1:1:1 se mitiga pero no
desaparece. Responder a 七煌夜 (reportó Morgan Y Kagetora: ambos resueltos) y a Sac2Loo2Sac
(pide que la Reina del Invierno no consuma Maldición y que se quiten los caps — lo segundo choca
con el techo de saturación de DECISIONS).

## 2026-08-15 (c) — Morgan RE-POOL V2 implementado (panel de 3 propuestas + 3 jueces)

Reportes de 七煌夜 (08-14: interruptores de forma escasos/asimétricos; confusión
Sentencia vs no-decay) + encargo del usuario de re-pool completo multi-arquetipo. Diagnóstico en
[`REBALANCE-MORGAN.md`](REBALANCE-MORGAN.md); diseño del panel e implementación en
[`REDESIGN-MORGAN-V2.md`](REDESIGN-MORGAN-V2.md) (ganó «arquetipos» 3-0; los parches de los
jueces mandaron; 5 contradicciones resueltas al más restrictivo).

- **75 drafteables (25C/30PC/20R), 4 arquetipos** (Danza/Invierno/NP/Sangre) con matriz de
  cobertura y fila anti-strip-boss por línea. ~24 re-efectos sobre IDs existentes, 4 cartas
  nuevas (`ShiftingGuard`, `BloodOath`, `PriceOfTheCrown`, `WoodwoseLoyalty` + power de retención
  de 1 turno), 1 reliquia nueva (`CrownOfThorns`), 2 re-especificadas (Ancient reinstala TODO el
  motor del cetro — hallazgo estructural del panel; Espejo del Clan a 3 Block 1/turno), cetro
  re-arma la Metamorfosis a 100 NP. **0 demotes, 0 renombres; FGOCore intacto.**
- **Keyword `Detonar`** registrado vía BaseLib CustomEnum (card_keywords.json ×5, primero del
  repo), pasivas M4 re-escritas en dos frases/dos verbos, flotante «¡Sentencia! +X» sobre la
  escena vanilla `vfx_blocked_text` (sin Nodes C# de mod — inmune al bug del bridge Linux),
  Cernunnos re-efectada (Detonaciones consumen la mitad) vía helper compartido
  `Sentencia.Detonar`. Interruptores: paridad 2-2 por dirección con puerta común (Furia de la
  Reina entra Y detona; el toggle bajó a común).
- **Versión:** Morgan **v0.1.19**. Matriz MAIN/BETA verde (3 probes `Compatibility OK`, 13
  artefactos), paridad 13×5 OK, SimpleLoc 0 ambigüedades, build 0 warnings.
- **PUBLICADO 2026-08-16 07:06-07:07 UTC** (orden explícita): lote FGOCore v0.1.24 (14,5 MB) +
  Tiamat v0.1.19 (131,2 MB) + Artoria v0.1.20 (133,8 MB) + Morgan v0.1.19 (176,9 MB), verificado
  por API (público, fichas con versiones nuevas). Morgan se subió en sesión separada con el
  changelog J2-15 completo (keyword, 4 arquetipos, cartas re-especificadas y tuneadas, aviso de
  arte placeholder, "saves safe"). Gotchas del publish: (1) el export frío regeneró los 254
  imports de Morgan y `patch_webp_imports` los tocó TODOS — se restauraron los 243 trackeados
  (DECISIONS: no reescribir assets viejos) y solo los 11 nuevos quedaron normalizados; PCK final
  176,8 MB ≈ los 176,1 publicados; (2) verificado por contenido: las 5 texturas nuevas y los 5
  `card_keywords.json` están dentro del PCK (strings sobre el .pck, no exit code).
- **Arte definitivo PUBLICADO 2026-08-16 07:19 UTC** (Morgan re-subida, 177,3 MB): los 5 items
  nuevos usan arte oficial de Atlas — Guardia Cambiante ← CE 9303440 «My Poisoned Chalice, My
  Mask», Juramento de Sangre ← CE 9401580 «Ath nGabla», El Precio de la Corona ← CE 9308210
  «Queen's Necklace», Lealtad de Woodwose ← CE 9306180 «Amulet from the Depths of the Dark
  Forest», Corona de Espinas ← item 94082502 «朽葉の冠» (icono + outline alfa). Procedencia
  registrada en `mapping_morgan.csv` y `make_morgan_icons.ps1`; dedup verificado contra los 173
  assetIds ya usados por el roster. Fanart de Pixiv: solo CANDIDATOS con link (regla del
  proyecto: nada de Pixiv sin autorización verificable del artista).
- **Pasada de arte 2026-08-16 ~10:00 UTC (Morgan re-subida, 183 MB):** re-elección con Atlas
  ampliado + dominio público — 23 cartas pasan a pinturas artúricas/prerrafaelitas PD (Sandys
  «Morgan le Fay» en Furia de la Reina, Burne-Jones «Last Sleep of Arthur in Avalon» en Desde el
  Fin del Mundo, Duncan «Riders of the Sidhe» en el Llamado, Friedrich ×3 para el invierno,
  Fuseli/Blake/Turner/Martin/Waterhouse/De Morgan/Watts/Hunt/Dicksee/Leighton/Paton ×2/Archer/
  Hughes), Forma: Reina Hada ← charagraph oficial 704000a@2, Forma: Bruja ← CE Aesc 9308590.
  Se eliminaron TODAS las CEs duplicadas dentro del pool (Self Geas ×2, Aesc ×2, Lady of the
  Lake ×2, Tower of Avalon, Purple Eyes, Gentle Rain, Blood-Thirsting Axe…). Procedencia y
  licencia por carta en `assets/reference/paintings_morgan.csv` (artistas muertos ≤1945, PD
  vida+70); mapping en `mapping_morgan.csv` con prefijos `PD:`/`CHARA:`. Cada pieza fue
  verificada visualmente antes de asignarse.
- **Pendiente:** playtest de los 4 arquetipos y del rebalance Tiamat/Artoria; responder a los
  reporters (七煌夜 ×3, OneLostGamer, transfox girlfail, gilgamesh/CinKro/Smithjf de Astolfo).

## 2026-08-15 (b) — Rebalance por reportes: Tiamat inmortal (nerf) + Artoria bajo curva (buff)

Reportes de Steam en la página de Tiamat (3, "immortal every run") + nota de Obsidian con el
comentario chino sobre Artoria. Diagnóstico, propuesta y números en
[`REBALANCE-TIAMAT-ARTORIA.md`](REBALANCE-TIAMAT-ARTORIA.md) (aprobado e implementado el mismo día).

- **Tiamat**: el bloqueo del enjambre ya no escala con Crianza (`n×2`/turno, era `n×(2+Crianza)`
  sin tope); Limo Protector pasó de Baluarte/turno (retención que componía combate entero) a
  Bloqueo plano 4 (+2); el bono por Laḫmu de Carapace es Bloqueo normal (solo el 6 base se
  retiene). La ofensa (mordidas, Maldición, Devorar, ventana Bestia) quedó intacta.
- **Artoria**: la consolidación Critical v2 había podado las tablas de crítico dejando las cartas
  en su mitad base — se devolvió el payoff con riders «con Crítico Listo» (Juicio 9+5, Anhelo
  16+8, Tajo 9+4 — este último además rompía el duplicado con Proyección), Estrella Fugaz 3→5,
  Embestida con refund 2⚡ al matar (patrón HandOfGreed), Marea 30→40★, Recarga de Hechizos 2⚡→1⚡
  con mejora a 2 Habilidades (power a Counter, contador en bits 9-10 del estado de turno).
  Vulnerable NO se agrega (el amp de Artoria es el crítico global; sería doble amp).
- **Versiones preparadas:** FGOCore **v0.1.24** (cambio interno, sin API nueva — los personajes
  siguen pidiendo `>= v0.1.23`), Tiamat **v0.1.19**, Artoria **v0.1.20**.
- **Validación:** SimpleLoc 0 ambigüedades; paridad 13×5 OK; matriz MAIN/BETA con 3 probes
  `Compatibility OK` (13 artefactos). **Pendiente:** playtest de ambos kits y publicación con
  orden explícita (basta el lote FGOCore+Tiamat+Artoria: FGOCore v0.1.24 no rompe linkage).

## 2026-08-15 — Paladin's Instinct: el Bloqueo diferido sobrevive al inicio de turno (Astolfo v0.1.12 preparado)

Dos reportes de Steam (gilgamesh 2026-08-14 en zhs, CinKro 2026-08-13): el Bloqueo de Paladin's
Instinct aparecía "al final del turno enemigo" y desaparecía al instante, en vez de otorgarse al
inicio del turno siguiente como dice la carta.

- **Causa (verificada en decompilado MAIN y BETA):** `PaladinsInstinctOwedPower` otorgaba el
  Bloqueo en `BeforeSideTurnStart`, pero el orden real del arranque de turno es
  `Hook.BeforeSideTurnStart` (`CombatManager.cs:458`) → `Creature.AfterTurnStart` → `ClearBlock()`
  (`Creature.cs:691`) → `Hook.AfterBlockCleared` (`CombatManager.cs:504`) — el juego borraba el
  Bloqueo recién otorgado en el mismo inicio de turno. Visualmente el grant caía en la transición,
  por eso los reportes lo describen como "tras el ataque enemigo".
- **Fix:** migrado a `AfterBlockCleared(Creature)` con guarda `creature == Owner` — el mismo hook
  que usa el vanilla `BlockNextTurnPower` (precedente exacto de "gana Bloqueo el turno próximo").
  Las descripciones existentes ya coinciden con el comportamiento corregido; sin cambios de loc.
- **Barrido:** ningún otro handler `BeforeSideTurnStart` del repo otorga Bloqueo al dueño en su
  propio turno (los demás son resets de contadores o efectos del turno enemigo, como LahmuSwarm).
- **Reporte de escala/encuadre (Smithjf 2026-08-05):** anterior al fix ya publicado — la escala
  0.8 salió en v0.1.8 y el re-render del attack completo en v0.1.9 (2026-08-09). No requiere
  código; responder al reporter que actualice y confirme.
- **Versión:** Astolfo **v0.1.12** (solo código + manifiesto; FGOCore no cambia, el resto del
  roster no se toca). Matriz MAIN/BETA verde: 26 builds, 0 warnings, probes `Compatibility OK`
  (13 artefactos, Harmony 24/24).
- **PUBLICADO 2026-08-15 18:11 UTC** (orden explícita) en el item `3774222236` y verificado por
  API: público, 40,6 MB, ficha v0.1.12. Mismo PCK del 08-11 (cambio solo dll+json, build Release
  fresco tras purgar el dll Debug que un build previo había dejado en `dist/`). Sesión steamcmd:
  la cacheada de `steamcmd_fgo.sh` (HOME aislado `~/.local/share/steamcmd-fgo`) — ese wrapper
  ejecuta el mismo binario de sistema `~/.steam/steamcmd/linux32/steamcmd`.
- **Aclarado el estado del lote v0.1.23:** SÍ se subió el 2026-08-11 23:17 UTC (los 13 items;
  la sesión cacheada se creó ese mismo minuto), aunque esta entrada no lo registró entonces.
  Las fichas de Workshop de los otros 12 items siguen mostrando versiones viejas (p. ej. FGOCore
  «v0.1.21», Mash «v0.1.18») porque los `tools/workshop_desc/*.txt` no se bumpearon — el
  CONTENIDO publicado es el actual; solo el texto de las fichas está desactualizado (arreglable
  vía editor web o re-upload). **Pendiente:** playtest runtime del Bloqueo diferido y responder
  a los tres reporters (gilgamesh/CinKro: v0.1.12 lo arregla; Smithjf: escala y encuadre ya
  resueltos en v0.1.8/v0.1.9, que actualice).
- **Fichas refrescadas 2026-08-15 ~18:35 UTC:** los 12 `tools/workshop_desc/*.txt` restantes
  bumpeados a sus versiones vigentes (+ requisito FGO Core 0.1.23+) y re-subidos en una sesión
  (12/12 Success, contenido idéntico al lote del 08-11). Verificado por API: las 13 fichas
  muestran su versión actual. Nota: Steam no bumpea `time_updated` si el contenido es idéntico
  y solo cambia la descripción. Push a GitHub destrabado vía `gh auth setup-git` (helper HTTPS);
  `main` sincronizado con origin.

## 2026-08-11 — Auditoría profunda de bugs (multi-agente): 11 confirmados, arreglados y re-verificados

Pasada de tres etapas (buscar → refutar → arreglar → re-verificar el diff) sobre los 13 proyectos,
con seis lentes: estado de combate, multiplayer/determinismo, entornos (Linux nativo vs Proton),
compatibilidad MAIN/BETA, saves/serialización y contratos duros del vanilla. 12 hallazgos brutos,
11 confirmados, 1 rechazado (el modo Auto de calidad visual en Linux nativo — decisión de diseño ya
cerrada en DECISIONS.md:60, no un defecto). Dos rondas de re-verificación adversarial encontraron
problemas en los primeros arreglos, así que lo que sigue es el estado final.

**Crashes duros arreglados**

- **`CardModel.SelectionScreenPrompt` TIRA si falta la clave de localización**
  (`CardModel.cs:128-137`, igual en BETA; BaseLib NO lo cubre: `MissingLocPatch` parchea
  `GetLocString`/`GetRawText` pero nunca `HasEntry`, que es lo que consulta `Exists()`).
  AstolfoRider tenía 6 usos y 1 clave, KagetoraLancer 3 usos y 0 → **8 cartas crasheaban al
  jugarse**. Agregadas las claves faltantes en eng/esp/kor/rus/zhs. `RelicModel` NO tiene ese
  `throw`, pero le faltaba el texto a `SakeCup` (mostraba la clave cruda): también agregado.
- **Guarda del gacha de NP: `>= 2` no alcanzaba.** Dos agujeros. (1) *Ceder no sirve*:
  `CardReward.OnSelect` captura las alternativas UNA vez antes del loop (`CardReward.cs:189`) y
  resuelve el índice contra esa copia (`:249`), mientras `Reroll()` → `Populate()` solo refresca la
  PANTALLA — con Driftwood el clic sobre el gacha regenerado caía en el REROLL viejo → rerolls
  gratis infinitos y gacha inalcanzable. (2) *Mirar la lista no alcanza*: `IterateHookListeners`
  recorre `Player.Relics` en orden de obtención y la reliquia de identidad es **starter**, así que
  corre primera y no ve lo que agreguen las de después — con **Pael's Wing** (Ancient, agrega
  SACRIFICE sin condición) el total llegaba a 3 y `Generate` tiraba, **rompiendo toda recompensa de
  carta del run**. Fix: `FGOCore/FGOCoreCode/Np/NpDupeAlternative.cs`, una sola implementación
  compartida por los 12 personajes, que reserva el lugar de Pael's Wing y **desplaza** el REROLL en
  vez de cederle el turno (solo cuando de verdad no entran los dos). Tradeoff asumido: con Driftwood
  y NP por debajo del tope, el reroll no se muestra; al llegar al máximo (o con Grial) vuelve.
- **Listas sin tope a `FromChooseACardScreen`** (tira con más de 3 cartas): `OptimalPath` (Astolfo)
  pasó a `FromSimpleGrid` con orden determinista para multiplayer, `FormationRelay` (Kagetora) a
  `FromCombatPile` con filtro — sin recortar candidatas.

**Corrupción de estado y saves**

- **`FgoCombatState`**: `ValidateField` prometía campos hasta el bit 61, pero `PowerModel.Amount` es
  `int` y `SetAmount` **clampea en silencio** en ±999.999.999 (`PowerModel.cs:545`, MAIN y BETA).
  Como se commitea `state+1`, el techo real es **29 bits**; con más, el Amount quedaba pegado al
  tope y todos los campos leían basura. Corregido a `TotalBits = 29` (el bit más alto en uso hoy es
  el 13) y la guarda reescrita como `offset > TotalBits - width` para que no desborde.
- **`BondRelic`**: al continuar un save hecho justo después de un evento, `AfterRoomEntered` se
  re-disparaba y re-sumaba el punto de vínculo. Ahora hay `LastBondMapPoint` (`[SavedProperty]`)
  contra el punto de mapa, y sin coordenada válida se sale en vez de premiar.
- **`ATeamDiary` (Mash)**: mismo replay, +1 Max HP duplicado. Guarda `GrantedRooms` contra el
  historial de mapa, inicializada en `AfterObtained()` (es reliquia de evento: se consigue dentro
  del room que después re-dispara el hook).
- **Guards `_isClamping` sin `try/finally`** (`CritStarsPower`, `CritReadyPower`, `EvasionPower`):
  una excepción en el `ModifyAmount` anidado dejaba el cap del recurso apagado el resto del combate.

**Entornos y UI**

- **Kill-switch del bridge con falso positivo**: el canario corría también sobre nodos huérfanos
  (hoguera/tienda), donde `_Ready` está diferido y `ReadyRan == false` no dice nada — apagaba el
  suavizado en **todos** los entornos, Windows/Proton incluido. Ahora el canario solo cuenta con el
  sprite ya en árbol (combate), y los call-sites huérfanos no agregan nada hasta que el combate
  confirme el bridge (`_bridgeVerified`). Costo conocido: si se continúa un save parado en una
  tienda, esa visita va sin suavizado; se recupera tras el primer combate.
- **`CombatMetersActive` sigue siendo un latch, y ahora está documentado por qué.** Se probó
  cambiarlo por una consulta viva sobre la fila (para recuperarse si el factory falla en un combate
  posterior) y la re-verificación lo tumbó: `NPowerContainer` muestrea `power.IsVisible` UNA sola
  vez al aplicar el power (`NPowerContainer.cs:104-112`) y nunca reevalúa, y `NSceneContainer`
  desprende la sala anterior antes de agregar la nueva — o sea que entre combates la propiedad viva
  daba false justo cuando corre `SetCreature`, y volvían los indicadores DUPLICADOS que v0.1.20
  había sacado. Revertido al latch, con la trampa explicada en un `<remarks>`. La recuperación ante
  un registro fallido ya la daba el `catch` de `RegisterCombatUi`.
- **Comentarios falsos corregidos** (`NpLevels.TryRollDupe` sobre el modelo de ejecución en MP, el
  de `FormationRelay`, el de `CombatMetersActive`): en este repo un comentario falso ya causó una
  vez que se escribiera una guarda sobre una premisa errada (`d52ea883`).

**Versiones:** FGOCore **v0.1.23** (API nueva `NpDupeAlternative` → los 12 personajes se republican
en el mismo lote y ahora piden `FGOCore >= v0.1.23`); Mash v0.1.20, Siegfried v0.1.21,
Artoria/Morgan/Mordred/Gilgamesh/Okita/Oberon/Tiamat v0.1.18-19, Kagetora v0.1.11, Astolfo v0.1.11,
Shuten v0.1.10. Matriz MAIN/BETA verde (26 builds, 0 warnings, Harmony targets 24/24/27).

**Queda pendiente (no bloqueante):** portar `FgoSpriteMotion` a GDScript adjuntado desde el `.tscn`
(como `vortigern_motion.gd` de Oberon) eliminaría de raíz el bridge C# de mod, el kill-switch y sus
dos flags estáticas; hoy el canario del primer combate sigue emitiendo ~20 bloques `0x80070057` por
sesión en Linux nativo. La sala final del Arquitecto no otorga el +1 de ATeamDiary (se entra sin
apendear historial de mapa; es terminal, sin impacto jugable).

## 2026-08-11 — Crash con Driftwood: guarda de alternativas corregida en los 12 personajes

3.er reporte de ArgoDevilian (gist `Argo11/47a09cd…`, log 2026-08-10 13:40): con la reliquia
vanilla **Driftwood** (reroll de card rewards) no se abre ninguna Card Reward tras combate, y al
continuar la run a veces crashea. El log confirma dos cosas:

1. **El kill-switch de v0.1.22 FUNCIONA**: 20 bloques `0x80070057` (vs 96) — el ruido del único
   canario al recrear el combate en `mode=FinishedCombat` — y después el warn "suavizado …
   desactivado para la sesión"; cero errores de bridge desde ahí.
2. **Bug nuevo, nuestro:** `InvalidOperationException: More than 2 card reward alternatives are
   not supported` en `CardRewardAlternative.Generate` ← `CardReward.OnSelect` al clickear la
   reward. **`Generate` TIRA con más de 2 alternativas en MAIN v0.107.1 Y BETA v0.110.1**
   (verificado en ambos decompilados). Con Driftwood, Skip + Reroll ya son 2; nuestras 12
   reliquias de identidad (gacha de NP) agregaban la suya con guarda `alternatives.Count >= 3`
   → 3 → throw. Esa guarda venía del fix de junio `d52ea883`, cuya premisa ("la pantalla no topa
   en 2, vanilla muestra 3") era falsa contra el juego actual.

**Fix:** guarda `>= 2` en las 12 reliquias (`TryModifyCardRewardAlternatives`). Versiones
bumpeadas: Mash v0.1.19, Morgan/Mordred/Gilgamesh/Okita/Oberon/Tiamat/Artoria v0.1.17-18,
Siegfried v0.1.20, Kagetora v0.1.10, Shuten v0.1.9, Astolfo v0.1.10. FGOCore NO cambia.
Matriz MAIN/BETA verde (13 artefactos, 0 warnings).

> **Corrección (2026-08-11, auditoría profunda):** este texto decía que "no se pierde el gacha con
> Driftwood porque `Reroll()` → `Populate()` → `Generate` regenera Skip + gacha". **Es falso** y la
> guarda `>= 2` quedó **reemplazada** — ver la entrada de la auditoría más abajo.

## 2026-08-10 — FGOCore v0.1.22: kill-switch del smoothing (respuesta al 2.º gist de ArgoDevilian)

ArgoDevilian reportó que el crash sigue con v0.1.21 (gist `Argo11/db13665c…`, log del 2026-08-09
18:31, FGOCore actualizado confirmado por timestamp del item y por los logs de `RelicPoolFallback`
funcionando en producción). Forense: 96 errores `ArgumentException 0x80070057`, TODOS de
`FgoSpriteMotion`, ahora desde `InvokeGodotClassMethod`/`HasGodotClassMethod` durante el `AddChild`
de `Prepare` y el teardown de sala (`RemoveChildSafely` en `SetCurrentScene`); el log muere justo
en la transición al rest site — mismo patrón que su crash original del Treasure Chest.

**Hallazgo:** en el build NATIVO Linux del juego (Argo corre el binario Linux, no Proton), toda
llamada engine→script sobre un Node C# instanciado con `new` desde un assembly de mod falla —
no era solo `set_name`. Las clases del juego pasan por node factories (BaseLib logea "Created
node factory for X"); RitsuLib inicializa las suyas; `FgoSpriteMotion` era el único Node de mod
`new`-eado crudo. **Fix (v0.1.22, `b6bae9b9`):** canario con kill-switch de sesión — si el
`_Ready` del primer `FgoSpriteMotion` no corrió sincrónicamente dentro del `AddChild`
(`ReadyRan==false`), se retira el nodo y el smoothing (puramente cosmético) queda desactivado.
En Windows/Proton el canario pasa y no cambia nada. Matriz MAIN/BETA verde (13 artefactos).

**PUBLICADO 2026-08-10 21:32 UTC** y verificado por API (item 3747876334, público, 14,5 MB).
La credencial de la copia `tools/steamcmd/` había expirado; el usuario re-logueó en el steamcmd
DE SISTEMA (`/usr/sbin/steamcmd`) y el uploader ahora resuelve el binario desde
`tools/.steamcmd_path.txt` (gitignoreado, `85701f97`) para reutilizar siempre esa sesión cacheada
— usar UNA sola instalación de steamcmd es lo que mantiene el login persistente.

## 2026-08-09 (e) — re-render de Astolfo: attack completo, preparado v0.1.9

- **Causa cerrada:** `MEASURE_SKIP["400400"]` excluía el attack del union de crop asumiendo props
  en el borde, pero el `attack_q` es galope terrestre de la FIGURA — 54/55 frames amputados en el
  WebP. Re-render con el attack incluido: canvas 1513×1010 → **1909×1541**, mismos conteos
  (78/55/30/17) y misma lista de archivos. Residual aceptado: la punta de la lanza roza el borde
  izquierdo en 21 frames del galope (banda de 13-33 px, el cuerpo nunca — mismo criterio que los
  props de Aesc/704710).
- **Transform recalculado** (fórmula WORKFLOW-FGO, `cx_idle=1264.6`, `alphaBottom=1433`, factor
  `768/1909`): escala `1.009`, combate `+126/−269`, tienda/fogata `−126/−269`; altura visible
  ~362 px (baseline, sin cambio de tamaño percibido). Bounds/markers sin cambios. HD sigue con el
  multiplicador default 0.75 (ambas variantes clampean el mismo canvas).
- **Gotcha del pipeline en frío:** el `render_all` borra la carpeta de frames y el reimport
  regenera los `.import` con params DEFAULT (lossless, sin mipmaps) y uids nuevos — el PCK saltó a
  98 MB. `patch_webp_imports.ps1` los renormaliza (lossy 0.85 + mipmaps + 768/1024) → PCK final
  **40,4 MB** (menos que los 46 del v0.1.8 pese al canvas mayor). El churn de uid es inocuo (los
  `.tres` referencian por path). Portabilidad arreglada: `-MegaDot` en `render_all_astolfo.ps1` y
  separadores en el match de `patch_webp_imports.ps1`.
- **Verificación:** inventario del PCK idéntico al v0.1.8 publicado (1325/1325); alpha de los
  frames medido con PIL (idle/cast/hurt sin contacto de borde). Fuentes de render enlazadas desde
  la copia hermana (`assets/reference/{extracted,bundles}`, ahora gitignoreados).
- **PUBLICADO:** `v0.1.9` subido al item `3774222236` con orden explícita del usuario y
  verificado por API (visibility=0, 40,6 MB, descripción actualizada). El conteo de éxitos del
  uploader ya funciona en Linux (fix de la regex de la entrada (d)). Pendiente sólo el playtest
  visual del galope y del tamaño en pantalla.

## 2026-08-09 (d) — lote publicado en Workshop desde la máquina Linux

- **Publicado con orden explícita del usuario:** FGOCore `v0.1.21` (`3747876334`), Artoria
  `v0.1.17` (`3747876956`) y Astolfo `v0.1.8` (`3774222236`) en UNA sesión de SteamCMD Linux,
  `-Visibility 0` explícito (el stage fresco de esta máquina defaultea privado — gotcha a
  recordar). Verificado contra la API de Steam: los tres `time_updated` al momento del upload,
  `visibility=0`, descripciones con las versiones nuevas. El resto del roster no cambió
  (FGOCore aditivo).
- **Login:** SteamCMD no puede tomar la contraseña vía la sesión del agente; el usuario hizo el
  `+login` interactivo una vez en una terminal propia y la credencial quedó cacheada para las
  corridas no-interactivas siguientes.
- **Fix del uploader:** el conteo de éxitos usaba un match literal `Committing update...Success`
  que en el steamcmd de Linux cuenta 0 (ANSI + avisos IPC intercalados) y hacía fallar el script
  DESPUÉS de subir bien — regex ahora Singleline con `.*?`. Los `tools/.workshop_id_*.txt` de los
  13 items se recrearon en esta máquina (gitignoreados) para nunca duplicar items.
- **Pendiente:** playtest real con los items sincronizados (medidor NP/★, tienda, Artoria co-op,
  escala de Astolfo), re-render de attack de Astolfo, responder a los reporters de Steam
  (ArgoDevilian: pedir log del cofre y avisar de OstyAnime/VoltaicAnime; reporte chino del
  Circlet: confirmar que v0.1.20+ lo arregla).

## 2026-08-09 (c) — toolchain Linux operativo; matriz MAIN/BETA verde en esta máquina

- **Herramientas nativas instaladas:** MegaDot Linux 4.5.1.m.13 (descomprimido del zip del repo,
  `GodotPath` en `Directory.Build.props` local), PowerShell 7.6.4 (`~/.local/opt`, symlink
  `~/.local/bin/pwsh`), SteamCMD Linux (`tools/steamcmd/`, gitignoreado; upload sigue requiriendo
  orden explícita). `.compat/sts2-{main,beta}` y los decompilados son symlinks a la copia hermana
  de `/mnt/Programs`; los 7375 objetos LFS (2,6 GB) se materializaron desde el store hermano
  (content-addressed, sin red) — la causa de los punteros era que los filters de LFS no estaban
  instalados en esta máquina (`git lfs install` ya corrido; los próximos pull vienen completos).
- **Matriz MAIN/BETA: VERDE local.** 454 contratos + tres probes `Compatibility OK`
  (MAIN→MAIN, MAIN→BETA, BETA→BETA; 13 artefactos, 1.846 tipos, 2.288 miembros, 24/27 targets
  Harmony). Cierra el gate BETA de la revisión (b): `EnergyCounterContainer` enlaza en BETA.
  Fixes de portabilidad para correrla acá: `Sts2PathDiscovery.props` con fallback Proton
  (`data_sts2_windows_x86_64`) y respeto del valor preseteado; `audit_vanilla_contracts.ps1`
  normaliza separadores para la allowlist; `build_compat_matrix.ps1` extrae el nombre de proyecto
  con separadores normalizados.
- **Publish + PCK verificados por contenido:** FGOCore/Artoria/Astolfo exportados con MegaDot
  Linux y montados con el motor para listar archivos — paridad EXACTA contra los PCK publicados
  del Workshop (FGOCore 285 = 283 + los 2 scripts nuevos; Artoria 2389/2389; Astolfo 1325/1325,
  con los .tscn nuevos adentro). ⚠️ El export sale con código -1 por la validación «no .sln»
  (ruido conocido, el repo no usa .sln): NO usar el exit code como verde — verificar contenido
  (dump por `load_resource_pack` + diff, script en scratchpad de sesión). Gotcha resuelto: un
  export con punteros LFS deja `valid=false` en los `.import` y el PCK pierde esos ctex —
  restaurar los `.import`, borrar los `.md5` huérfanos de `.godot/imported/` y `--headless
  --import`.
- **Pendiente que sigue igual:** playtest visual (medidor NP/★ y escala de Astolfo), re-render de
  attack de Astolfo (ahora POSIBLE en esta máquina: assets LFS reales + MegaDot), y upload a
  Workshop con orden explícita.

## 2026-08-09 (b) — revisión de dos ejes + caza de defectos sobre el lote

- **Corregido [ALTA]:** `RelicPoolFallback` consultaba `RelicModel.Owner`, que hace
  `AssertMutable()` y tira `CanonicalModelException` en el modelo canónico (hover en biblioteca,
  fuera de run) — ahora replica el guard vanilla `IsMutable` de `EnergyIconHelper`. Además el
  finalizer sólo suprime la `InvalidOperationException` del `First()`; todo lo demás se propaga.
- **Endurecido:** la fila de medidores NP/★ aísla el anclado a `EnergyCounterContainer` (si el
  contrato difiere en BETA, degrada a posición por defecto y el `Refresh` corre igual — RitsuLib
  traga las excepciones del callback entero) y `CombatMetersActive` recién se enciende cuando la
  fila dibujó al menos una vez: si el factory/attach falla, los powers legacy quedan visibles.
  `IsVisible` de powers se lee en vivo (sin cache/serialización) → el flip es seguro.
- **Corregido (co-op):** el drain de «Dos Caras del Verano» filtra dueño
  (`cardPlay.Card.Owner != Owner.Player`), patrón vanilla universal; sin esto una carta del
  compañero podía robar para una Artoria muerta (Thorns letales mid-carta dejaban el pendiente).
  El pendiente además se limpia en `BeforeSideTurnStart` (regla de estado efímero de DECISIONS).
- **Deuda saldada — Critical v2:** la consolidación (`cc8b6669`) migró el crítico de Artoria al
  sistema global (×1.5 automático, 50★) pero dejó `ResolveCritDamage`/`ResolveCritDamageScaling`
  como stubs que devolvían el daño base y tablas `Crit`/`CritCost`/`PerStar` huérfanas en 10
  cartas — **código muerto que aparentaba mecánica**. Stubs eliminados y cartas podadas a daño
  directo; cero cambio de runtime (esos números ya no se ejecutaban). Ninguna loc usaba `!Crit!`.
- **Preventivos:** `PreviousFrame` ya no se nombra desde C# (mismo criterio del fix del bridge
  Linux); `DrainFinishedRequests` hace `Dispose()` inmediato (el unref no queda diferido al GC) y
  memoiza `Failed` como `GetFrames`.
- **Verificados sin defecto (contra decompilado MAIN):** contratos Harmony del guard de tienda
  (`_Ready` declarado en la clase, `PlayAnimation(string anim, bool)` bindea, skip seguro);
  robo diferido no reintroduce el soft-lock (la carta en curso vive en la pila Play; el reshuffle
  toma sólo Descarte+Mazo); Astolfo coherente en las tres superficies y con el flujo HD
  (0.8×0.75=0.6 sobre 1024 = invariante exacta); publish de FGOCore+Artoria+Astolfo solos es
  correcto (API aditiva). **Gate para publicar:** correr la matriz MAIN/BETA en Windows — el
  riesgo restante es que `EnergyCounterContainer` difiera en BETA (ya degradado, la matriz lo
  detecta).

## 2026-08-09 — lote de fixes por reportes de Steam (preparado en la máquina Linux)

- **Crash de tienda (ArgoDevilian, Linux MAIN):** `NMerchantCharacter._Ready` construye
  `MegaSpineBinding` sobre `GetChild(0)` asumiendo SpineSprite; el camino `TryAutoConvert` de
  BaseLib no marca `CreatedFromFactory`, así que la guardia de BaseLib 3.4.3 no corre y la escena
  raster FGO abortaba el juego al entrar a la tienda. Fix: `MerchantSpineGuard` en FGOCore
  (prefixes `Priority.Low` sobre `_Ready` y `PlayAnimation` con fallback raster; mismo chequeo
  `GetClass()=="SpineSprite"` que usa `NRestSiteCharacter`). Reportar upstream a Alchyr.
- **~100 `ArgumentException: Undefined resource string ID:0x80070057` por sesión (Linux):**
  `set_name` C# sobre `FgoSpriteMotion` propaga `NOTIFICATION_PATH_RENAMED` al bridge, roto en el
  runtime Linux recortado (MegaDot 4.5.1.m.12; misma firma documentada por carlineng/STS2Dojo).
  Fix: el nodo de suavizado ya no se nombra desde C# (dedup por tipo), guard null en `_Process`.
  FGOCore ahora loggea `FrameworkDescription`/`OSDescription` al iniciar para triaje futuro.
- **Tooltips de reliquias FGO rotos:** `RelicModel.Pool` hace `First()` y explota para TODA
  reliquia fuera de un relic pool (todas las de personajes custom; RitsuLib ya lo advertía).
  Fix: `RelicPoolFallback` (finalizer que devuelve el pool del personaje dueño o el primero).
  No se registran pools nuevos: gobiernan drops.
- **NP/Estrellas invisibles post-v0.1.20 (Smooth, AnneFlank88):** RitsuLib NO dibuja UI por
  defecto para recursos secundarios — `RegisterCombatUi` es API para el mod y nadie la llamaba,
  con los powers legacy ya ocultos. Fix: FGOCore registra `NSecondaryResourceCounterRow` anclada
  sobre `EnergyCounterContainer` (offset −72 px, ajustar en playtest); si el registro falla, los
  powers legacy vuelven a ser visibles (`CombatMetersActive`).
- **Reliquia inicial → Circlet (reporte chino 1/8):** era el mapeo de Touch of Orobas sin
  registrar, cubierto por v0.1.20 (los 12 personajes registran los 5 genéricos + adaptador que
  repara saves). Confirmar en runtime; no requiere código nuevo.
- **Artoria `v0.1.17`:** «Dos Caras del Verano» ahora difiere a `AfterCardPlayed` los robos que
  el mazo no cubre (la carta en curso sigue en la pila Play y el reshuffle sólo toma
  Descarte+Mazo; precedente vanilla GamePiece — la cita anterior a Driftwood era errónea, esa
  reliquia rerollea recompensas). «Tajo de la Espada Sagrada» 6→**9** (up 12): base al piso de
  común 1⚡ pura.
- **Astolfo `v0.1.8` (parcial):** escala 1.0→**0.8** y pivotes X/Y −102/−229→**+47/−182**
  (tienda/fogata −47 por la regla de no-espejado); Bounds/markers a valores tipo Okita. Estaba
  +24,5% sobre la baseline (~360 px visibles) por el factor de import de su lienzo 1513×1010 sin
  compensar. **Pendiente re-render:** los frames de attack están recortados EN los WebP (54/55
  tocan borde; `MEASURE_SKIP["400400"]` excluyó attack del union de crop en `render.gd:91`) —
  sacar el skip, re-medir, regenerar 768+1024 y recalcular pivotes/escala con el canvas nuevo.
- **Descartado:** la detección de VRAM ya estaba guardada por plataforma (en Linux Auto→Balanced
  768 px, seguro); `aliento_power.png` existe (WARN benigno del PreloadManager); el frame de
  `MumyouUnleashed` en los logs era ruido de OstyAnime (mod ajeno roto en v0.107.1); el crash de
  Treasure Chest no muestra mecanismo FGO en los gists — pedir log completo al jugador.
- **Versiones preparadas:** FGOCore `v0.1.21`, Artoria `v0.1.17`, Astolfo `v0.1.8` (manifiestos
  y fichas de Workshop actualizados; el resto del roster no cambia — FGOCore v0.1.21 es aditivo
  y satisface los `min_version v0.1.20`).
- **Validación:** los 13 proyectos compilan en verde en Linux contra el juego local MAIN
  v0.107.1 (Sts2DataDir del install de Steam). **Omitido en esta máquina:** matriz MAIN/BETA
  (PowerShell/Windows), export de PCK (MegaDot), `.uid` de los dos .cs nuevos (los genera el
  editor al importar), playtest visual (posición del medidor NP/Estrellas y escala de Astolfo) y
  publicación a Workshop — todo queda para la máquina Windows con orden explícita de upload.

## 2026-08-04 — migración de FGOCore a RitsuLib 0.5.10 publicada

- **Recursos interoperables:** Carga NP y Estrellas de Crítico se registran como recursos secundarios
  estables de RitsuLib. La UI nueva evita duplicados; los powers publicados conservan sus IDs y se
  sincronizan en ambos sentidos para que runs y combates guardados sigan cargando.
- **Ancient 12/12:** cada personaje registra oficialmente en RitsuLib su par de Touch of Orobas y
  su transformación de Archaic Tooth. FGOCore conserva sólo los adaptadores necesarios para reparar
  un Circlet ya guardado y transferir `NpLevel`/`DupePity` durante el reemplazo.
- **Framework actualizado:** los 13 proyectos compilan contra RitsuLib `0.5.10` y sus manifiestos lo
  exigen como mínimo. Continúan los parches FGOCore que RitsuLib no cubre: Sea Glass, historial SFX,
  firmas MAIN/BETA y el guard específico de BaseLib 3.4.3.
- **Versiones publicadas:** FGOCore `v0.1.20`; Mash `v0.1.18`; Morgan, Artoria, Mordred, Gilgamesh,
  Okita, Oberon y Tiamat `v0.1.16`; Siegfried `v0.1.19`; Kagetora `v0.1.9`; Shuten `v0.1.8` y
  Astolfo `v0.1.7`. Todos los personajes exigen FGOCore `v0.1.20`.
- **Validación:** matriz MAIN→MAIN, MAIN→BETA y BETA→BETA verde para 13 artefactos, cero errores o
  advertencias; 454 contratos, 1.837 tipos, 2.275 miembros y 21/24 destinos Harmony resueltos.
  También pasan paridad 13×5, SimpleLoc (0 ambigüedades), 288 VFX, 867 cartas, 257 poderes y
  124 reliquias. Los 13 PCK abren con manifiesto idéntico al externo y cero DLL internas.
- **Workshop actualizado:** SteamCMD confirmó `Committing update...Success` para los 13 ítems
  públicos existentes. La API pública confirmó las versiones nuevas y visibilidad pública; Steamworks
  verificó los 38 vínculos de BaseLib, RitsuLib y FGOCore. No se instaló ninguna copia local. Falta
  el playtest visual/runtime de los recursos secundarios y las transformaciones Ancient.

## 2026-08-04 — Mash v0.1.17 publicada: Paladín y Lord Chaldeas

- **Paladín legible:** su tooltip ya no obliga a recordar Shielder y Ortinax; enumera directamente
  el Bloqueo adicional, el umbral y ganancia de NP, el consumo ofensivo de Bloqueo, la ausencia de
  penalización defensiva y su permanencia en los cinco idiomas.
- **NP final corregida:** `LordChaldeasUnleashed` conserva sus 35 de Baluarte y ahora también otorga
  3 de Fuerza y 12 de Intercepción. En cooperativo replica el soporte de Lord Camelot —12 de
  Baluarte y 6 de Intercepción por aliado— y su mejora agrega 10 de Baluarte y 1 de Fuerza.
- **Artefacto publicado:** Mash `v0.1.17` compila sin errores ni advertencias. Paridad 13×5,
  SimpleLoc y ficha de Workshop aprobaron; el PCK contiene 2.610 archivos, manifiesto interno
  idéntico al externo y cero DLL embebidas. Se verificaron dentro del paquete la versión y los
  textos corregidos de los cinco idiomas.
- **Workshop actualizado:** SteamCMD confirmó `Committing update...Success` para el ítem existente
  de Mash (`3747876464`). La API pública de Steam devolvió resultado correcto, visibilidad pública
  y descripción `v0.1.17`. No se instaló una copia local; queda pendiente el playtest real de la
  transición a Paladín y de Lord Chaldeas en solitario/cooperativo.

## 2026-08-03 — hardening de transiciones y ajuste de Siegfried publicados

- **Presión de memoria acotada:** `FormVisuals` ya no precarga todas las formas alternativas al
  entrar al combate. Solicita únicamente el modelo visible, mantiene la imagen anterior durante un
  cambio asíncrono y libera las referencias fuertes al salir de `NCombatRoom`, evitando que evento,
  tienda o descanso hereden varios GiB de texturas. El reporte externo no aportó un log reproducible;
  se corrigió una causa verificable de presión de memoria sin atribuirle definitivamente el crash.
- **Siegfried más claro y flexible:** la alternativa Invocar incrementa de forma permanente las
  Escamas iniciales de 2 hasta 5 aunque falle el dupe. Cada Ataque que quite Vida otorga 5 NP, con
  límite de 3 activaciones por turno; la Hoja de Tilo conserva su debilidad canónica de ignorar una
  Escama en el primer golpe. El progreso nuevo se guarda y sobrevive al reemplazo Ancient de Orobas.
- **Versiones publicadas:** FGOCore `v0.1.19` y Siegfried `v0.1.18`, que exige FGOCore `v0.1.19`.
  La matriz MAIN/BETA completó 26/26 builds sin errores ni advertencias, incluidas las sondas
  MAIN→BETA y 450 contratos fuente. Pasan paridad 13×5, SimpleLoc, 288 VFX, 867 cartas, 257 poderes,
  124 reliquias, calidad HD (21 recursos/3.324 frames), presentación 12/12 y animaciones (0 errores).
  Los 13 PCK abren con manifiesto exacto y cero DLL internas; FGOCore y Siegfried contienen las
  versiones nuevas.
- **Workshop actualizado:** SteamCMD confirmó `Committing update...Success` para los ítems públicos
  existentes de FGOCore (`3747876334`) y Siegfried (`3751611015`). No se instaló ninguna copia
  local, por lo que no hay IDs duplicados con las suscripciones. Sigue pendiente el playtest real y
  un `godot.log` posterior del reporte externo.

## 2026-08-01 — auditoría de colisiones vanilla y referencias inexistentes publicada

- **Gate nuevo:** `tools/audit_vanilla_contracts.ps1` ejecuta 440 comprobaciones sobre los doce
  mazos y los consumidores sensibles de MAIN/BETA. La matriz lo corre automáticamente antes de
  compilar y corta ante cambios de contrato, reflexión no inventariada, llamadas directas frágiles,
  cargas síncronas o localización derivada faltante.
- **Colorful Philosophers 12/12:** los pools implementan el marcador oficial de RitsuLib 0.5.4 y
  FGOCore incluye sus títulos/descripciones en los cinco idiomas. El audit abre el PCK y verifica
  las 24 claves por idioma, evitando opciones ausentes o `LocException`.
- **Historial con audio:** el juego devolvía cero SFX para todo tipo custom. FGOCore agrega un
  fallback de sonidos vanilla únicamente para personajes de assemblies que lo referencian y sólo
  cuando el juego no produjo ningún sonido.
- **Referencias reales:** la sonda resuelve 1.823 tipos, 2.254 miembros y 19 destinos Harmony contra
  MAIN/BETA; el artefacto universal MAIN resuelve 22 destinos en BETA. Incluye `sts2`, BaseLib,
  RitsuLib, FGOCore, Harmony y Godot, además de los contratos de reflexión conocidos.
- **Validación local:** 26/26 builds con cero errores/advertencias; paridad 13×5, SimpleLoc,
  288 VFX, 867 cartas, 257 poderes y 124 reliquias verdes. Se regeneraron y abrieron los 13 PCK:
  manifiestos idénticos, localización nueva presente y cero DLL internas.
- **Workshop publicado:** SteamCMD actualizó los 13 items públicos existentes en una sola sesión y
  confirmó 13/13 commits exitosos. Se conservaron todos los IDs; Kagetora, Shuten y Astolfo también
  actualizaron sus previews desde los fondos oficiales configurados. No se realizó instalación
  local, por lo que no existe riesgo de IDs duplicados con las suscripciones de Workshop.

## 2026-08-01 — compatibilidad completa con reliquias Ancient preparada

- **Sea Glass / Orobas:** el título vanilla concatena el ID del personaje y sólo existen claves
  para los cinco personajes base. FGOCore detecta los doce prefijos FGO y usa el título genérico
  ya localizado, evitando la `LocException` que bloqueaba la opción de Orobas.
- **Archaic Tooth 12/12:** una carta firma de cada mazo inicial implementa ahora el contrato
  `ITranscendenceCard` de BaseLib y se transforma en una carta temática existente del mismo
  personaje. No se renombró ningún ID ni se alteró la composición de los mazos guardados.
- **Yummy Cookie 12/12:** RitsuLib registra una visual por personaje para la reliquia vanilla. Se
  reutiliza el icono completo de su starter identitaria (normal, contorno y grande), eliminando el
  fallback visual de Ironclad sin agregar recursos duplicados.
- **Versiones preparadas:** FGOCore `v0.1.18`; Mash `v0.1.16`; Morgan, Artoria, Mordred, Gilgamesh,
  Okita, Oberon y Tiamat `v0.1.15`; Siegfried `v0.1.17`; Kagetora `v0.1.8`; Shuten `v0.1.7` y
  Astolfo `v0.1.6`. Los personajes exigen FGOCore `v0.1.18`.
- **Validación local:** matriz MAIN/BETA 26/26 y tres sondas verdes (1.284 referencias del juego),
  incluida la carga del artefacto MAIN sobre BETA. Paridad 13×5, SimpleLoc, 288 VFX, 629
  identidades, 867 cartas, 257 poderes, 124 reliquias, 15 perfiles animados y presentación 12/12
  sin errores. Los 13 PCK contienen el manifiesto staged exacto y cero DLL internas.
- **Pendiente externo:** no se instaló ni se subió nada a Steam; el lote queda preparado para
  publicación conjunta después del playtest real de las tres reliquias.

## 2026-08-01 — hotfix global de Touch of Orobas preparado

- **Causa verificada:** Orobas refina la primera reliquia `Starter`; su tabla vanilla cae a
  `Circlet` para IDs desconocidos. BaseLib sólo evita esa caída cuando el `CustomRelicModel`
  sobrescribe `GetUpgradeReplacement()`, cosa que ningún starter FGO hacía.
- **Cobertura 12/12:** cada starter mecánica ahora declara su Ancient correspondiente. Gilgamesh
  coloca Bab-ilu primero y la refina en **Ea, la Espada de la Ruptura**; Tiamat incorpora
  **Mar de Vida: Génesis**. Ambas tienen iconos y localización en cinco idiomas.
- **Reemplazo completo:** Morgan, Artoria, Okita, Oberon, Siegfried y Kagetora reinstalan la forma,
  los contadores o el motor que antes sólo sembraba la starter eliminada. Siegfried y Tiamat
  conservan `NpLevel` y `DupePity` durante el reemplazo.
- **Protección compartida:** FGOCore evita que una futura starter FGO olvidada se convierta en
  Circlet y recalcula elecciones de Orobas ya preparadas por una versión anterior. La sonda de
  compatibilidad exige en adelante los doce mapeos.
- **Versiones preparadas:** FGOCore `v0.1.17`; Mash `v0.1.15`; Morgan, Artoria, Mordred, Gilgamesh,
  Okita, Oberon y Tiamat `v0.1.14`; Siegfried `v0.1.16`; Kagetora `v0.1.7`; Shuten `v0.1.6` y
  Astolfo `v0.1.5`. Los personajes exigen FGOCore `v0.1.17`.
- **Validación local:** matriz MAIN/BETA 26/26 y tres sondas verdes (1.283 referencias del juego);
  paridad 13×5, SimpleLoc, 288 VFX, 629 identidades, 124 reliquias, 15 perfiles animados sin
  errores, presentación 12/12, calidad visual y fichas de Workshop aprobadas. Los 13 PCK en
  `dist/` contienen manifiestos idénticos,
  cinco idiomas y ningún DLL interno; Ea y Génesis incluyen sus texturas importadas.
- **Pendiente externo:** no se instaló ni se subió nada a Steam. Falta un playtest real de Orobas
  y, cuando el usuario lo pida explícitamente, publicar el lote completo en Workshop.

## 2026-08-01 — hotfix de carga RitsuLib, energía de Kagetora y BaseLib 3.4.3 publicado

- **Reporte externo reproducido:** MAIN `0.107.1` con BaseLib `3.4.3`, RitsuLib `0.5.4`, FGOCore
  `v0.1.15` y Kagetora `v0.1.5` fallaba en tres puntos independientes: el inicializador de FGOCore
  rechazaba los IDs generados por RitsuLib, BaseLib llamaba una firma BETA de
  `StartRunLobby.LocalPlayer`, y Kagetora pedía dos texturas de energía ausentes.
- **RitsuLib corregido:** el normalizador oficial separa `FGOCore` como `FGO_CORE`; los IDs estables
  reales son `FGO_CORE_CARDTAG_COMMAND_{BUSTER,ARTS,QUICK}` y
  `FGO_CORE_MODELCAPABILITY_COMMAND_TAG`. La sonda ahora pregunta al generador de RitsuLib 0.5.4 y
  compara su salida con los cuatro contratos fijos, evitando el falso verde anterior.
- **Kagetora corregida:** sus pools ya no fuerzan `charui/big_energy.png` ni
  `charui/text_energy.png`; vuelven al fallback nulo seguro de BaseLib, igual que Shuten y Astolfo.
  El auditor de assets valida en adelante cualquier override explícito de iconos de energía.
- **BaseLib 3.4.3 protegido en MAIN:** esa DLL fue compilada con el retorno BETA
  `StartRunLobbyPlayer`, mientras MAIN devuelve `LobbyPlayer`. Un finalizer de FGOCore neutraliza
  exclusivamente la `MissingMethodException` de
  `CharacterSelectStartingRelicsPatch.OnEmbarkPressedPostfix`; cualquier excepción distinta se
  sigue propagando. La sonda reprodujo el fallo contra la DLL de Workshop y validó el filtro.
- **Versiones publicadas:** FGOCore `v0.1.16`; Mash `v0.1.14`; Morgan, Artoria, Mordred, Gilgamesh,
  Okita, Oberon y Tiamat `v0.1.13`; Siegfried `v0.1.15`; Kagetora `v0.1.6`; Shuten `v0.1.5` y
  Astolfo `v0.1.4`. Los 13 manifiestos exigen RitsuLib `v0.5.4`; los personajes exigen FGOCore
  `v0.1.16`.
- **Validación local completa:** matriz MAIN/BETA 26/26 con 0 errores y 0 advertencias; tres sondas
  con 1.277 referencias del juego y RitsuLib 0.5.4 en los 13 DLL; reproducción adicional de BaseLib
  3.4.3 en MAIN; localización 13×5, SimpleLoc, 288 referencias VFX, 629 identidades de carta,
  contextos, assets, 15 perfiles animados, presentación 12/12 y 3.324 fotogramas HD aprobados. Los
  13 paquetes de `dist/` tienen manifiesto interno idéntico por SHA-256, cero DLL dentro del PCK y
  Kagetora no contiene los recursos de energía inválidos.
- **Workshop actualizado:** SteamCMD confirmó `Committing update...Success` 13/13 sobre los ítems
  públicos existentes. Las tres previews nuevas se enviaron sólo para Kagetora, Shuten y Astolfo.
  Una consulta posterior por Steamworks dejó los 13 ítems en `OK`: FGOCore requiere BaseLib y
  RitsuLib; cada personaje requiere BaseLib, RitsuLib y FGOCore (38 vínculos en total).
- **Pendiente externo:** no se instaló ninguna copia local. Antes de declararlo validado en juego
  falta que Steam sincronice el lote y un playtest real del inicio de partida y de Embark en MAIN
  con BaseLib 3.4.3 + RitsuLib 0.5.4.

## 2026-08-01 — BaseLib 3.4.1 + integración transversal RitsuLib 0.5.3 completada

- **Contrato actualizado:** los 13 proyectos compilan contra BaseLib `3.4.0` y exigen runtime
  `v3.4.1`; además compilan contra RitsuLib `0.5.3` (`Compat.0.107.1` en MAIN, paquete regular en
  BETA). Los 13 manifiestos declaran `STS2-RitsuLib >= v0.5.3`; los personajes también exigen
  FGOCore `v0.1.15`.
- **Interoperabilidad de comandos:** FGOCore registra IDs estables para Buster, Arts y Quick y una
  capacidad de modelo de RitsuLib los agrega a toda carta `ICommandTyped`, incluidas copias y
  transformaciones. El lifecycle audit valida exactamente un tag correcto por carta.
- **Integración de los 12 personajes:** cada DLL referencia RitsuLib directamente, usa su factory de
  logger y registra el mod en `FgoRitsuIntegration`. La matriz falla si un artefacto queda fuera.
- **Telemetry abandonado:** se eliminó `FGOTelemetry` del código, build, instalador y release graph.
  La nueva ruta no captura historial, no pide consentimiento y no persiste lotes JSON.
- **Mejoras BaseLib:** `ICommandTyped` implementa `ICustomTypeTextCard`; Buster, Arts y Quick aparecen
  en la placa de tipo, localizados en los cinco idiomas. BaseLib 3.4.1 también corrige `%FormVfx`.
- **Versiones preparadas:** FGOCore `v0.1.15`; Mash `v0.1.13`; Morgan, Artoria, Mordred, Gilgamesh,
  Okita, Oberon y Tiamat `v0.1.12`; Siegfried `v0.1.14`; Kagetora `v0.1.5`; Shuten `v0.1.4`;
  Astolfo `v0.1.3`. El lote completo debe publicarse unido.
- **Validación completa:** matriz MAIN/BETA 26/26 con 0 errores y 0 advertencias; probes MAIN→MAIN,
  MAIN→BETA y BETA→BETA con las 13 referencias directas a RitsuLib; auditorías de manifests,
  Workshop, localización, SimpleLoc, VFX, identidad de cartas, contextos de elección, assets,
  presentación, calidad visual y animaciones aprobadas. Los 13 PCK fueron publicados a `dist/` e
  inspeccionados: manifiestos internos idénticos a los externos y ningún DLL de BaseLib/RitsuLib
  empaquetado.
- **Workshop actualizado:** SteamCMD confirmó `Committing update...Success` 13/13 sobre los ítems
  públicos existentes. Kagetora, Shuten y Astolfo usan ahora como `mod_image` y preview la misma
  ilustración oficial de su fondo de selección; las otras diez previews se preservaron. Las tres
  imágenes quedaron por debajo de 1 MB, Steam confirmó tres `Uploading preview image...` y
  `stderr.txt` quedó vacío.
- **Required Items sincronizados:** la API oficial de Steamworks confirmó 38 vínculos en total.
  FGOCore requiere BaseLib `3737335127` y RitsuLib `3747602295`; cada uno de los 12 personajes
  requiere esos dos ítems y FGOCore `3747876334`. Se agregaron únicamente los 10 vínculos que
  faltaban y una segunda consulta independiente dejó los 13 ítems en `OK`. La herramienta
  idempotente queda en `tools/workshop_dependencies/` para futuras verificaciones.
- **Pendiente externo:** no se instaló ninguna copia local. Falta que Steam sincronice el lote y
  realizar el playtest de carga con BaseLib 3.4.1 + RitsuLib 0.5.3, además de validar visualmente las
  tres previews en la interfaz real de Workshop.

## 2026-08-01 — calidad visual adaptativa extendida a los 12 personajes

- **Cobertura completa:** los 12 mods disponen ahora de una variante activable de combate a
  1024 px, además del fallback previo de 768 px. Son 21 recursos animados y 3.324 fotogramas WebP;
  cada variante reutiliza exactamente el render fuente y compensa su escala para no cambiar el
  tamaño del personaje en pantalla.
- **Modelos de una sola forma:** Astolfo, Gilgamesh, Shuten y Siegfried entraron en la misma ruta
  asíncrona de calidad que los personajes con transformaciones. Gilgamesh conserva sus 867 px
  nativos mediante un factor propio; Vortigern mantiene su imagen estática a resolución fuente.
- **Configuración común:** FGOCore `v0.1.14` conserva `Automática`, `Equilibrada` y `Alta`, junto con
  el suavizado opcional. No precarga personajes ajenos: sólo el modelo activo y, en solitario, sus
  formas alternativas. En cooperativo evita esa precarga adicional y mantiene el fallback seguro.
- **Versiones preparadas:** Mash `v0.1.12`; Morgan, Artoria, Mordred, Gilgamesh, Okita, Oberon y
  Tiamat `v0.1.11`; Siegfried `v0.1.13`; Kagetora `v0.1.4`; Shuten `v0.1.3`; Astolfo `v0.1.2`.
  Los 12 manifiestos exigen FGOCore `v0.1.14`, por lo que el lote debe publicarse unido.
- **Paquetes inspeccionados:** los 13 PCK contienen su manifiesto correcto, cinco idiomas y las
  escenas de tienda/fogata de cada personaje. Los imports HD presentes en cada PCK coinciden con
  su inventario esperado. SteamCMD confirmó el 2026-08-01 las 13 actualizaciones en los ítems
  públicos existentes (`Committing update...Success` 13/13). No se instaló localmente; queda
  pendiente reiniciar/sincronizar Steam y hacer un playtest visual real.
- **Validación:** matriz MAIN/BETA 26/26 con 0 errores y 0 advertencias; las tres sondas enlazaron
  1.288 referencias del juego. Las auditorías de calidad HD, animaciones, presentación, assets,
  VFX, localización, SimpleLoc y fichas de Workshop aprobaron. El auditor de fichas ahora controla
  el límite real de 8.000 bytes UTF-8 de Steam, después de detectar y corregir FGOCore antes del lote.

## 2026-08-01 — Kagetora jugable y calidad visual adaptativa preparada

- **Hotfix público:** Kagetora `v0.1.2` fue publicado en su item existente de Workshop
  (`3773261707`) y sincronizado con `main`. El diálogo Ancient propio evita que Neow quede sin
  opciones de reliquia inicial en MAIN y BETA. Falta confirmar el flujo completo en un playtest
  real después de que Steam descargue la actualización.
- **Configuración común:** FGOCore `v0.1.13` agrega, mediante BaseLib, opciones de calidad de
  modelos (`Automática`, `Equilibrada`, `Alta`) y suavizado (`Desactivado`, `Estándar`, `Mejorado`),
  localizadas en los cinco idiomas. No se agregó RitsuLib como dependencia.
- **Selección segura:** en Windows, `Automática` identifica el adaptador activo y lee su VRAM
  dedicada registrada. Sólo elige Alta en solitario con GPU dedicada de al menos 8 GiB y 3 GiB de
  margen estimado; en cooperativo, hardware desconocido o recursos HD ausentes vuelve a 768 px.
  La elección queda fija durante cada combate y las cargas siguen siendo asíncronas.
- **Piloto Kagetora `v0.1.3`:** sus formas Nagao Kagetora y Uesugi Kenshin incluyen recursos de
  1024 px con escala compensada, además del fallback de 768 px. Los 306 WebP HD conservan las
  fuentes originales, tienen imports únicos y el PCK final queda en 68,7 MB.
- **Validación:** matriz MAIN/BETA 26/26 con 0 errores y 0 advertencias; las tres sondas resolvieron
  1.286 referencias. Paridad de localización, SimpleLoc, presentación tienda/descanso, assets,
  descripciones y animaciones aprobaron. FGOCore/Kagetora `v0.1.13`/`v0.1.3` aún no se publicaron:
  falta el playtest visual y una orden explícita de upload.

## 2026-07-31 — Kagetora v0.1.2: hotfix de Neow preparado

- **Reporte externo:** al iniciar una partida con Kagetora, Neow podía quedar mostrando el diálogo
  sin habilitar las opciones de reliquia; el usuario confirmó el mismo síntoma en MAIN y BETA con
  sólo BaseLib, FGOCore y Kagetora.
- **Mitigación dirigida:** el flujo de `NEventRoom.SetupLayout` sólo agrega y habilita las opciones
  después de resolver un diálogo Ancient válido. Kagetora dependía del diálogo genérico `ANY`; ahora
  aporta un diálogo propio de Neow, de una sola línea y repetible, en los cinco idiomas. BaseLib
  obtiene así una secuencia no vacía para la primera visita y todas las posteriores, y la misma línea
  habilita las opciones sin requerir un clic intermedio.
- **Paquete v0.1.2:** se regeneraron DLL, manifest y PCK. El manifest interno y externo marca
  `v0.1.2`; el PCK contiene las cinco claves de Neow y sus archivos coinciden por SHA-256 con las
  fuentes.
- **Validación:** builds MAIN/BETA con 0 errores y 0 advertencias; sondas MAIN→MAIN y MAIN→BETA
  resolvieron 255 referencias de juego entre FGOCore y Kagetora. Paridad de localización, SimpleLoc,
  ficha de Workshop y `git diff --check` aprobados.
- **Publicación posterior:** el hotfix fue publicado el 2026-08-01. Falta el playtest real del
  inicio de partida; no se instaló una copia local ni se modificaron las suscripciones.

## 2026-07-31 — publicación global MAIN/BETA y hotfixes

- **Lote público completo:** SteamCMD confirmó `Committing update...Success` 13 veces en una sola
  sesión para FGOCore y los 12 personajes, reutilizando sus IDs existentes y visibilidad pública.
- **Versiones nuevas:** FGOCore y Siegfried quedaron en `v0.1.12`; Shuten subió a `v0.1.2` con el
  puente de `CreatureCmd.Damage` requerido por BETA v0.110.1. Los otros diez paquetes se
  reconstruyeron y republicaron para mantener el conjunto alineado.
- **Paquetes inspeccionados:** los 39 DLL/JSON/PCK de `.workshop_stage` coinciden por SHA-256 con
  `dist`. Los 13 PCK contienen un manifiesto idéntico al externo, los cinco idiomas y, para cada
  personaje, las escenas compiladas de tienda y descanso. Se corrigieron los filtros de exportación
  que excluían por error los manifiestos internos de Shuten y Astolfo.
- **Validación previa:** matriz MAIN/BETA 26/26 sin errores ni advertencias; sondas MAIN→MAIN,
  MAIN→BETA y BETA→BETA sobre los 13 DLL, paridad de localización, SimpleLoc, assets, VFX,
  presentación, animaciones, contextos y las 13 fichas de Workshop aprobados.
- **Sin instalación duplicada:** no se copiaron mods FGO a la carpeta local del juego. Falta que
  Steam sincronice los nuevos paquetes y realizar el playtest de Siegfried y `PoisonedBanquet` en
  BETA v0.110.1.

## 2026-07-31 — compatibilidad BETA v0.110.1

- **Nueva referencia verificada:** la rama `public-beta` instalada corresponde al build Steam
  `24489008`, versión `v0.110.1` y commit del juego `db5d3552`.
- **Ruptura latente corregida:** `PoisonedBanquet` de Shuten todavía enlazaba la sobrecarga MAIN de
  seis parámetros de `CreatureCmd.Damage`, eliminada en BETA. La carta pasa ahora por
  `CreatureCmdCompatibility` y conserva la atribución nula de daño que ya tenía.
- **Matriz completa endurecida:** 26/26 builds MAIN/BETA con 0 errores y 0 advertencias. Las sondas
  MAIN→MAIN, artefactos MAIN→BETA y BETA→BETA resolvieron 1.286 referencias a `sts2` en los 13 DLL;
  la auditoría de contexto terminó con 0 hallazgos.
- **Preflight y configuración corregidos:** la matriz valida ambas fixtures completas antes de
  compilar, deriva las versiones desde `Sts2Compatibility.props` y reconoce que sólo
  `Sentry.Godot.dll` es una referencia nueva de 0.110.1. Las cuatro rutas absolutas versionadas se
  retiraron del índice y permanecen como configuración local ignorada.
- **Release publicado:** `ShutenDouji` subió a `v0.1.2`; su DLL universal y PCK fueron regenerados y
  publicados dentro del lote global. Queda pendiente el playtest real de `PoisonedBanquet` dentro
  de BETA v0.110.1.

## 2026-07-31 — Mash v0.1.11 publicada

- **Cobertura endurecida:** la previsualización de daño ya no muta el objetivo/monto pendiente; el
  camino real usa `BeforeDamageReceived`, confirmación posterior y stacks por resolución para
  soportar daño reentrante y varias Mash sin omitir ni duplicar transferencias.
- **Duración cooperativa correcta:** Cobertura, Provocación y Pared Absoluta expiran al terminar el
  lado enemigo, no por un turno extra de otro jugador.
- **Paquete verificado:** el manifiesto `v0.1.11` está dentro y fuera del PCK; sus 1.709 entradas
  incluyen combate, tienda, fogata y las tres formas. DLL/JSON/PCK coinciden por SHA-256 entre
  `dist` y `.workshop_stage`.
- **Workshop actualizado:** SteamCMD confirmó `Committing update...Success` para MashShielder
  (`3747876464`), conservando visibilidad pública (`0`) y la preview existente; `stderr` quedó vacío.
- **Pendiente externo:** reiniciar Steam para forzar la descarga y probar Cobertura en cooperativo,
  especialmente con turnos extra y dos Mash.

## 2026-07-30 — paquete final publicado y hotfix de costes

- **Pagos gratuitos válidos:** FGOCore acepta correctamente costes de 0 NP y 0 Estrellas tras
  reducciones repetidas, pero sigue rechazando valores negativos. La compatibilidad con
  `Infinite Upgrades` mantiene Ráfaga con suelo 1 para que su cadena no se vuelva gratuita.
- **Workshop actualizado en un solo lote:** SteamCMD confirmó `Committing update...Success` para
  FGOCore y los 12 personajes, todos sobre sus 13 IDs existentes y con visibilidad pública (`0`).
  Los 39 DLL/JSON/PCK preparados coinciden por SHA-256 con `dist`; la auditoría de las 13 fichas
  también terminó correctamente.
- **Sin instalación duplicada:** no se copió ningún mod FGO a la carpeta local del juego.
- **Pendiente externo:** reiniciar Steam para forzar la sincronización y hacer el playtest visual y
  funcional dentro del juego.

## 2026-07-30 — tienda/fogata propias y suavizado visual global

- **Fallback del Guerrero eliminado:** Mordred, Gilgamesh, Okita, Oberon, Siegfried y Tiamat ahora
  sobrescriben `CustomMerchantAnimPath` y `CustomRestSiteAnimPath`. Los primeros cinco ya tenían
  escenas desconectadas; Tiamat recibió ambas escenas nuevas. Los 12 personajes FGO pasan la nueva
  auditoría de presentación con modelo propio en tienda y fogata.
- **Reposo animado 12/12:** las diez escenas estáticas de esos cinco personajes pasaron a sus
  `SpriteFrames` oficiales y Tiamat usa su forma Femme Fatale. Las 24 escenas de tienda/descanso
  reproducen `idle` y las 12 fogatas conservan `ControlRoot` + `%Hitbox`.
- **Suavizado compartido:** FGOCore añade una capa visual para todo `AnimatedSprite2D` FGO: mezcla
  tenue y corta del fotograma anterior más interpolación subpíxel de respiración/anticipación. No
  cambia FPS, duración de clips ni esperas del combate, y usa `Offset`, separado de los pivotes que
  actualiza `FormVisuals` al cambiar de forma.
- **Validación:** 26/26 builds MAIN/BETA con 0 errores y 0 advertencias; sondas MAIN→MAIN,
  MAIN→BETA y BETA→BETA correctas. Auditoría de 15 formas aprobada con 0 errores (48 advertencias
  conocidas), presentación 12/12 aprobada y los seis PCK afectados contienen sus cuatro entradas
  compiladas de tienda/descanso.
- **Pendiente externo:** playtest visual dentro del juego para confirmar encuadre, orientación y
  percepción del suavizado en combate, tienda y fogata. No se instaló ninguna copia local; el lote
  final se publicó en el cierre descrito arriba.

## 2026-07-30 — hotfix 0.1.12 de Sangre de Dragón de Siegfried

- **Causa confirmada:** la Hoja de Tilo anulaba toda la Sangre de Dragón en el primer ataque que
  alcanzaba al personaje cada turno. Contra enemigos que atacan una vez, la pasiva parecía no hacer
  nada aunque el contador se estuviera acumulando.
- **Regla corregida:** el primer ataque sólo ignora 1 Escama; las restantes todavía reducen ese golpe
  y los ataques posteriores usan el valor completo. El icono de Sangre de Dragón ahora parpadea en
  la resolución real cuando modifica el daño, sin efectos secundarios en previews.
- **Texto transparente:** las cinco traducciones de la Hoja de Tilo aclaran la excepción, que el +5 NP
  corresponde a ataques posteriores y que su contador visible es el nivel NP (+100 de Carga máxima
  y +15% de daño NP por nivel). Las fichas de Workshop y el documento de diseño usan la misma regla.
- **Paquetes preparados:** FGOCore v0.1.12 y SiegfriedSaber v0.1.12 están en `dist`; Siegfried exige
  Core 0.1.12. Los PCK montados contienen manifiestos y traducciones correctos.
- **Validación:** 26 builds MAIN/BETA sin errores ni advertencias, sondas MAIN→MAIN, MAIN→BETA y
  BETA→BETA correctas; paridad de cinco idiomas, SimpleLoc y las 13 fichas de Workshop aprobadas.
- **Workshop actualizado:** FGOCore y Siegfried `v0.1.12` se publicaron juntos dentro del lote global.
  Queda pendiente confirmar el comportamiento en juego después de que Steam sincronice el contenido.

## 2026-07-30 — hotfix de animación y texto de invocación de Kagetora/Kenshin

- **Animación reparada:** Kenshin deja de usar el recorte aéreo de `attack_q`; su ataque combina
  los cuadros seguros 0–20 y 56–70 de `attack_a`, evitando el salto de posición y el tramo donde el
  rig oficial se separa. Son 36 cuadros y el auditor termina con 0 errores.
- **Texto de duplicado compartido:** FGOCore incorpora `OPTION_*_DUPE.name` para los siete personajes
  que no tenían la clave, con traducciones `eng`, `esp`, `zhs`, `kor` y `rus`. También se reemplazaron
  los marcadores de Doctrina que SimpleLoc interpretaba como BBCode inválido.
- **Paquetes verificados y publicados:** los PCK montados contienen las cinco traducciones y los 36
  cuadros de ataque. SteamCMD confirmó dos actualizaciones con `Committing update...Success` para
  FGOCore (`3747876334`) y KagetoraLancer (`3773261707`), conservando visibilidad pública. Los seis
  DLL/JSON/PCK de staging coinciden por SHA-256 con `dist` y `stderr` quedó vacío.
- **Pendiente externo:** reiniciar Steam para forzar la sincronización y comprobar ambos arreglos en
  una partida nueva o recargada.

## 2026-07-30 — compatibilidad global con mejoras infinitas

- **FGOCore v0.1.11 preparado:** se verificó `Infinite Upgrades` v1.0.0 instalado. El mod eleva
  `MaxUpgradeLevel` a `int.MaxValue` y vuelve a ejecutar la mejora normal; no requiere una API propia.
- **Escalado compartido:** la primera mejora no cambia. Desde la segunda, Poderes y Habilidades con
  Agotar pueden bajar hasta 0 de Energía; las Habilidades reutilizables conservan un suelo de 1 y
  los Ataques no acumulan rebajas de coste más allá de la mejora diseñada.
- **Topes de seguridad:** costes de NP, Estrellas, Sake y Deuda, además del autodaño, no bajan de 0;
  Ráfaga conserva un suelo de 1, y divisores y turnos tampoco bajan de 1. Esto evita pagos negativos,
  división por cero y cadenas gratuitas deterministas sin quitar el escalado numérico normal.
- **Validación:** matriz completa de 26 builds sin errores ni advertencias; sondas MAIN→MAIN,
  MAIN→BETA y BETA→BETA correctas; 25 reductores auditados sin suelos faltantes y las 13 fichas
  de Workshop coherentes. El paquete MAIN final contiene el manifest v0.1.11 y los cinco idiomas.
- **Workshop actualizado:** SteamCMD confirmó `Committing update...Success` para FGOCore
  (`3747876334`) con visibilidad pública. Los DLL/JSON/PCK enviados coinciden por SHA-256 con el
  paquete v0.1.11 validado.
- **Pendiente externo:** reiniciar Steam para descargar v0.1.11 y hacer el playtest real con
  `Infinite Upgrades` activo.

## 2026-07-29 — hotfix de inicialización de Kagetora, Shuten y Astolfo

- **Causa confirmada en el log:** los tres inicializadores intentaban obtener su personaje desde
  `ModelDb` antes de que BaseLib terminara de registrarlo, provocando `KeyNotFoundException` para
  `CHARACTER.KAGETORALANCER-KAGETORA`, `CHARACTER.SHUTENDOUJI-SHUTEN` y
  `CHARACTER.ASTOLFORIDER-ASTOLFO`.
- **Hotfix v0.1.1 preparado:** el atributo Tierra se registra con el identificador estable calculado
  por `ModelDb.GetId<T>()`, sin consultar prematuramente el diccionario de modelos. FGOCore no cambia.
- **Validación y publicación:** compilaciones Release limpias y matriz MAIN/BETA completa; las sondas
  MAIN→MAIN, MAIN→BETA y BETA→BETA pasan. SteamCMD confirmó las tres actualizaciones con
  `Committing update...Success`, conservando visibilidad pública. Falta confirmar el arranque real
  después de que Steam descargue v0.1.1.

## 2026-07-29 — publicación pública de los 13 mods FGO

- **Workshop actualizado en un solo lote:** SteamCMD confirmó `Committing update...Success` 13 veces
  con visibilidad pública (`0`). Se actualizaron los once ítems existentes y se crearon
  `ShutenDouji` (`3774222164`) y `AstolfoRider` (`3774222236`). No se instaló ninguna copia local.
- **Descripciones y traducciones cerradas:** las 13 fichas de Workshop usan BBCode y contienen la
  versión completa en inglés, español y chino simplificado. La auditoría editorial cubre 68.261
  caracteres. Los 13 proyectos mantienen paridad de archivos, claves y variables en `eng`, `esp`,
  `zhs`, `kor` y `rus`; SimpleLoc informa 0 ambigüedades.
- **Calidad previa a publicación:** cobertura de 867 cartas, 257 powers y 122 reliquias, 288
  referencias VFX válidas y 15 formas animadas con 0 errores. Okita ya no usa los fotogramas con el
  brazo separado: daño reproduce los dos cuadros íntegros y derrota queda en la pose limpia final.
- **Binarios universales verificados:** 26/26 builds Release para MAIN v0.107.1 y BETA v0.109.0,
  sondas MAIN→MAIN, MAIN→BETA y BETA→BETA correctas. Los 13 PCK contienen sus recursos y los cinco
  idiomas; los 39 DLL/JSON/PCK coinciden por SHA-256 entre `dist` y `.workshop_stage`, y el `stderr`
  de SteamCMD quedó vacío.
- **Pendiente externo:** playtest dentro del juego de guardado/carga, cooperativo y balance de
  Kagetora, Shuten y Astolfo. La publicación pública ya está completada.

## 2026-07-29 — endurecimiento global y cierre visual de Kagetora

- **FGOCore v0.1.10:** `FgoCombatState` guarda flags y contadores efímeros en powers ocultos
  sincronizados. Los 12 personajes migraron sus usos «una vez por turno/combate» y configuraciones
  de carta para que guardar/cargar o reconstruir modelos no reactive beneficios.
- **Hooks de preview puros:** Shuten ya no consume contadores desde `ModifyDamageAdditive`; el gasto
  ocurre únicamente después del daño confirmado. Sus dos VFX inexistentes fueron reemplazados por
  una ruta real del juego y ahora `tools/audit_vfx_paths.ps1` evita regresiones.
- **Kagetora visualmente completa:** 79 cartas, 25 powers y 12 reliquias usan arte oficial curado;
  también tiene icono, marcador, selector bloqueado, fondo de selección, portada, mercader y fogata
  propios. Los mappings reproducibles viven en `assets/reference/ce/` e `assets/reference/icons/`.
- **Cobertura global de recursos:** `tools/audit_asset_coverage.ps1` comprueba 12 personajes, 867
  cartas, 257 powers y 122 reliquias. Astolfo y Shuten recibieron fallback propio y se eliminó el
  texto huérfano de `BondPower` en Mash.
- **Fichas de Workshop unificadas:** las 13 descripciones usan BBCode de Steam, promesa jugable y
  contenido cuantificado con inglés primero y versiones completas en español y chino simplificado.
  Dependencias, ramas, versiones y estado de playtest reflejan el repositorio actual;
  `tools/audit_workshop_descriptions.ps1` deja este contrato automatizado. Steam no se modificó.
- **Localización protegida:** paridad estricta de archivos, claves y `!Variables!` en `eng`, `esp`,
  `zhs`, `kor` y `rus`, además de SimpleLoc, para los 13 proyectos.
- **Validación de cierre:** 13 builds Release sin warnings; matriz MAIN/BETA completa y sondas
  MAIN→MAIN, MAIN→BETA y BETA→BETA correctas; contexto cooperativo 0 hallazgos; 15 formas animadas
  con 0 errores; PCK de Kagetora auditado con 1.162 entradas y optimizado de 99,3 a 39,5 MB.
- **Pendiente externo:** playtest dentro del juego, guardado/carga y cooperativo. Este trabajo no
  instala mods ni modifica Steam Workshop.

## 2026-07-29 — Astolfo Rider implementado y empaquetado

- **Personaje completo en staging:** `AstolfoRider` v0.1.0 implementa la bolsa visible de Caprichos
  Q/A/B, Críticos v2, Evasión, Derribo, mazo inicial de 10, 68 recompensas exactas (20/28/20), el NP
  Quick `Hippogriff`, 35 powers y 12 reliquias.
- **Persistencia y claridad:** bolsa, Capricho actual/anterior, usos una vez por turno y primer turno
  viven en Powers guardables; también persiste el tipo de Comando que una carta pueda cambiar durante
  la partida. Los Caprichos elegidos al inicio ya no se descartan antes de la mano y el icono visible
  identifica por texto Quick, Arts o Buster además del color.
- **FGOCore v0.1.9 en ese cierre:** Evasión es una mecánica compartida con máximo tres cargas; se consume por cada
  impacto de Ataque enemigo que alcanzaría PV después de Bloqueo y Buffer. Capricho y Derribo quedan
  locales a Astolfo.
- **Producción visual oficial:** modelo FGO `400400`, selector, marcador, portada, mercader y descanso;
  180 cuadros de idle/ataque Quick/casteo/daño, 80 modelos de carta con retratos oficiales y arte
  propio para los 35 powers y las 12 reliquias. La auditoría de animación pasa con 0 errores y un
  aviso esperado por la lanza saliendo del encuadre, sin cortar el cuerpo.
- **Localización:** inglés, español y chino simplificado están editados por completo; coreano y ruso
  mantienen paridad exacta con fallback inglés seguro. Claves, variables dinámicas y SimpleLoc pasan
  con 0 hallazgos.
- **Validación:** los 13 proyectos compilan sin errores ni advertencias contra MAIN v0.107.1 y BETA
  v0.109.0; las sondas runtime MAIN→MAIN, MAIN→BETA y BETA→BETA pasan. El PCK final optimizado pesa
  30.868.616 bytes.
- **Workshop preparado:** descripción editorial en español, inglés y chino, título y staging local
  validados para `AstolfoRider`. No hubo conexión con Steam.
- **Pendiente externo:** playtest dentro del juego, en especial guardado/carga, cooperativo y ajuste
  de balance. No se instaló localmente ni se creó/publicó un ítem de Workshop.
  Documento canónico: [`DESIGN-ASTOLFO.md`](DESIGN-ASTOLFO.md).

## 2026-07-29 — Shuten Dōji implementada y empaquetada

- **Personaje completo en staging:** `ShutenDouji` implementa Sake 0–100, Estilos Assassin/Caster,
  Cross, 68 cartas de recompensa (20/28/20), cinco cartas iniciales propias, dos NP excluyentes,
  37 powers y 12 reliquias. Los usos por turno críticos persisten mediante markers ocultos, por lo
  que guardar/cargar no vuelve a habilitar Arts, Buster ni Romper Protección Divina.
- **FGOCore compartido:** Sello de Habilidad y Certero/Sure Hit viven en el núcleo; Tiamat conserva
  sus IDs publicados y delega al comportamiento común. El lote entero se recompiló para evitar
  incompatibilidades binarias.
- **Producción visual:** el modelo oficial correcto de Assassin es `602100` (collection 112), no
  `602500`/`602510`; se integraron 193 cuadros de idle, ataque Quick, casteo, daño y muerte. La
  auditoría termina con 0 errores y dos avisos de props que rozan el borde sin cortar el cuerpo.
- **Arte e interfaz:** 80 pares de retratos 500×380/1000×760, 37 iconos de poder, 12 reliquias,
  Command Cards oficiales, selector, icono, marcador de mapa, portada, mercader y descanso. El mapeo
  semántico y la procedencia de Atlas Academy son reproducibles desde `assets/reference/` y `tools/`.
- **Localización:** inglés, español y chino simplificado están editados por completo; `kor` y `rus`
  mantienen paridad exacta de claves y variables con fallback inglés seguro. SimpleLoc informa 0
  ambigüedades.
- **Validación:** los 12 proyectos pasan MAIN; los 12 pasan BETA y las sondas runtime MAIN→MAIN,
  MAIN→BETA y BETA→BETA son correctas. La matriz ampliada también detectó y corrigió dos llamadas
  antiguas de Kagetora incompatibles con BETA. El PCK optimizado pesa 30.430.216 bytes frente a
  87.226.952 sin compresión de las nuevas ilustraciones.
- **Workshop preparado:** descripción editorial propia en español, inglés y chino, objetivo
  `ShutenDouji` registrado y staging verificado con visibilidad privada por defecto. No se creó ni
  actualizó ningún item de Steam.
- **Pendiente externo:** playtest dentro del juego (incluidos guardado/carga y cooperativo) y decidir
  publicación en Workshop. No se instaló localmente para no duplicar el `FGOCore` suscrito y Steam no
  se modificó en este cierre.

## 2026-07-28 — diseño cerrado de Shuten Dōji

- **Un personaje híbrido, no dos mods:** se reservó `ShutenDouji`; Assassin y Caster son Estilos de
  carta sin formas mecánicas ni bonificaciones pasivas de clase.
- **Motor cerrado:** Veneno nativo + Sake personal 0–100 + condición Cruce. La reliquia inicial da
  20 Sake al entrar y 10 tras la primera carta de cada Estilo por turno (máx. 2); una build pura
  funciona y la híbrida obtiene mayor eficiencia sin ser obligatoria.
- **Clímax:** al cruzar 100 NP se manifiestan dos cartas Event retenibles y mutuamente excluyentes:
  `千紫万紅・神便鬼毒` de área/control y `護法少女・九頭竜鏖殺` individual/multiimpacto.
- **Contenido diseñado:** 68 recompensas (20/28/20, exactamente 34 Assassin y 34 Caster), cinco
  cartas iniciales distintas, dos NP y 12 reliquias; auditoría previa a producción 26/27.
- **Powers FGO compartidos:** el diseño coloca Sello de Habilidad y Certero/Sure Hit en FGOCore. El
  power de Tiamat mantiene su ID publicado y delegará al resolver común para no romper saves.
- **Corrección posterior de assets:** la investigación de producción confirmó que Assassin usa
  `602100` y Caster `504000`; `602500`/`602510` pertenecen a otro personaje. La implementación y los
  assets quedaron completados el 2026-07-29; sigue pendiente el playtest dentro del juego.
- Documento canónico: [`DESIGN-SHUTEN.md`](DESIGN-SHUTEN.md).

## 2026-07-28 — animaciones oficiales de Kagetora y Kenshin

- **Workshop privado**: creado el ítem `3773261707` para `KagetoraLancer` con visibilidad `2` y
  staging idéntico a `dist` por SHA-256. SteamCMD confirmó `Committing update...Success`; no se
  modificó la visibilidad ni el contenido de los otros diez ítems.
- **Nueva ficha editorial**: Kagetora estrena descripción BBCode en inglés, español y chino, con
  promesa jugable primero, mecánicas/contenido cuantificados, dependencias enlazadas y estado de
  playtest visible. `docs/WORKSHOP-DESCRIPTIONS.md` registra el patrón para migrar los demás mods.
- **Dos formas animadas**: Nagao Kagetora (`303800`) y Uesugi Kenshin (`901820`) usan sus modelos
  oficiales de FGO con `idle`, ataque Quick, casteo, daño y muerte; son 153 cuadros por forma.
- **Transformación real**: la reliquia inicial instala la forma de Kagetora y el primer NP entra de
  manera permanente en Kenshin mediante el sistema compartido de formas, cambiando animación y
  pivote sin saltar el plano de suelo.
- **Pipeline reproducible**: un exportador propio corrige la omisión de clips del CLI de
  AssetStudioMod 0.19; manifest, hashes, ventanas, recorte y procedencia quedaron registrados.
- **Validación de staging**: FGOCore y KagetoraLancer compilan sin errores ni advertencias. El PCK
  contiene escena, ambos SpriteFrames y 306 texturas; compresión VRAM/mipmaps/tope 768 redujeron el
  paquete de 156 MB a 17,08 MB. Falta únicamente el playtest dentro del juego para ajustar escala o
  hitbox si la composición real lo exige; no se instaló localmente y el Workshop permanece privado.

## 2026-07-27 — Kagetora/Kenshin funcional y Críticos v2

- **FGOCore v0.1.8**: Críticos v2 reserva 50 estrellas antes de un Ataque elegible y aplica ×1,5 a
  todos sus impactos; Quick genera 10 estrellas (20 si es NP), con banco máximo 100 y hasta tres
  cargas de Crítico Listo. Artoria usa ahora el mismo sistema global.
- **Base FGO compartida**: Poder del Hombre/Tierra/Cielo/Estrella/Bestia y la preparación de
  Overcharge quedan en FGOCore, con defaults de encuentros y overrides por personaje.
- **Nuevo proyecto `KagetoraLancer` v0.1.0**: Doctrina Cielo→Pecho→Pies, ascensión irreversible a
  Kenshin, seis modelos iniciales, 68 cartas de recompensa, dos NP Event, tres elecciones de
  precepto, 21 poderes y 12 reliquias.
- **Localización**: `eng`, `esp`, `zhs`, `kor` y `rus` tienen paridad exacta (278 claves por idioma);
  SimpleLoc y la auditoría de contextos terminan con cero hallazgos.
- **Validación**: FGOCore y los diez personajes se compilaron juntos sin errores ni advertencias.
  El cierre de Kagetora volvió a compilar y regeneró `dist/KagetoraLancer` con DLL, manifest y PCK.
- **Pendiente real actualizado el 2026-07-29**: animaciones, arte de cartas/reliquias e interfaz ya
  están integrados. Faltan VFX/audio exclusivos y playtest en juego, guardado/carga y cooperativo.
  No se instaló localmente ni se tocó Steam Workshop.

## 2026-07-26 - localización coreana y rusa publicada
- **Cinco idiomas dentro del juego**: FGOCore y los nueve personajes incluyen ahora localización
  completa `kor` y `rus`, además de `eng`, `esp` y `zhs`. La terminología coreana prioriza el
  servicio oficial de Netmarble; la rusa sigue las convenciones comunitarias documentadas en
  `docs/LOCALIZATION-KOR-RUS-SOURCES.md` porque FGO no dispone de cliente ruso oficial.
- **Versiones**: FGOCore `v0.1.7`; Mash, Morgan, Artoria Caster, Mordred, Gilgamesh, Okita, Oberon y
  Tiamat `v0.1.9`; Siegfried `v0.1.10`. Los nueve personajes requieren FGOCore `>= v0.1.7`.
- **Validación**: 110 archivos y 2.271 valores por idioma, con paridad exacta de claves y marcadores;
  SimpleLoc terminó con 0 ambigüedades. Los diez PCK contienen las 110 rutas esperadas.
- **Workshop actualizado**: SteamCMD confirmó `Committing update...Success` diez veces en una sola
  sesión. Los 30 DLL/JSON/PCK de `.workshop_stage` coinciden por SHA-256 con `dist`, `stderr` quedó
  vacío y los diez items conservaron visibilidad pública.

## 2026-07-23 - Siegfried v0.1.9 y Mordred v0.1.8 publicados
- **Siegfried publicado**: el item publico `3751611015` quedo en v0.1.9 con la secuencia de ataque
  corta y a nivel del suelo. SteamCMD confirmo `Committing update...Success`; los DLL/JSON/PCK del
  staging coincidieron por SHA-256 con `dist`.
- **Causa del arte ajeno en Mordred**: las diez cartas que generan Bloqueo heredaban CE asignadas a
  Mash, Lancelot y otros personajes. `Defend` y `TournamentGuard`, por ejemplo, mostraban exactamente
  `The Noble Sword and Shield`, usada tambien por Mash.
- **Correccion de retratos**: esas diez cartas ahora usan seis CE oficiales centradas en Mordred,
  con recortes normal `500x380` y grande `1000x760`; el CSV de procedencia y el mapeo reproducible
  quedaron sincronizados.
- **Segundo cruce cerrado**: `form_mordred.png` era byte-identico a `form_siegfried.png` desde el
  scaffold inicial. Descanso y mercader usan ahora el CharaGraph oficial de Mordred y ya no conservan
  IDs internos `sieg`.
- **Validacion y publicacion de Mordred**: Mordred compila y su PCK v0.1.8 contiene los 21 imports
  corregidos, incluidos `Strike` y `Defend` en tamaño normal y grande, y las dos escenas remapeadas.
  Los cuatro CTEX basicos coinciden por MD5 con los imports locales. SteamCMD confirmo
  `Committing update...Success` para el item publico `3751610432`; falta playtest visual tras la
  resincronizacion de Steam.

## 2026-07-22 - Santo Grial por evento de Acto 2 (Plan 2)
- **Evento compartido**: `HolyGrailRitual` vive en FGOCore y entra solo en el pool de eventos de
  `Hive` (Acto 2). Aparece únicamente si todos los jugadores usan un personaje cuyo pool contiene
  un `ILimitBreaker` y ninguno posee ya uno.
- **Elección**: por 200 de oro entrega el Grial propio del personaje; con menos oro la opción queda
  bloqueada y siempre se puede abandonar el evento. El cobro y la entrega usan `PlayerCmd.LoseGold`
  y `RelicCmd.Obtain`, igual que los eventos base y con dueño correcto en cooperativo.
- **Sin duplicados aleatorios**: los nueve Griales son `RelicRarity.Event` y además responden
  `IsAllowed=false`, lo que también purga sus IDs de los grab bags de partidas iniciadas antes del
  cambio. `Palingenesis` permanece como carta menor de Vida máxima y no rompe límites.
- **Roster completo**: Siegfried recibe el `Santo Grial del Matadragones` y Tiamat el `Santo Grial
  del Mar de Vida`, ambos con arte e idioma eng/esp/zhs. FGOCore sube a v0.1.6 y los personajes a
  v0.1.8 con dependencia mínima sincronizada.
- **Validación local**: diez builds limpios, diez PCK regenerados y auditados, localización SimpleLoc
  sin ambigüedades y matriz MAIN/BETA 20/20 con sondas runtime correctas. Steam no se tocó.

## 2026-07-22 - cartas sin modelos 2D (personajes v0.1.7 preparada)
- **Mash en tienda/fogata**: sus frames ya estaban limitados a 768 px, pero ambas escenas aun
  conservaban la escala previa `0.5`; la figura quedaba 2.51 veces mas pequena y flotaba sobre el
  ancla. Escala compensada a `1.253906`, conservando la posicion que deja los pies en `y=0`.
- **Causa del diseño repetitivo**: el ultimo compositor pegaba un fotograma de combate del Servant
  sobre cada CE ya completa. En Morgan se veia como una segunda Morgan identica encima de Ataque,
  Defensa y el resto del pool, tapando el sujeto de la ilustracion oficial.
- **Correccion global**: las 614 cartas no-Command de los nueve personajes usan solo la CE, escena o
  item oficial completo asignado. Los 26 CharaGraph directos restantes se reemplazaron por arte
  tematico y se conservan 15 Command Cards oficiales, que son diseños de carta y no modelos de combate.
- **Regresion cerrada**: el generador ya no puede componer sprites, aceptar CharaGraph directos ni
  recurrir a un fallback de modelo 2D; un mapeo ausente hace fallar la generacion. Resultado: 629 pares
  normal/grande, 0 faltantes, 0 dimensiones incorrectas, 0 fuentes ausentes, 0 fallbacks invalidos,
  0 fuentes de modelo 2D y 0 diferencias en las 614 cartas mapeadas.
- **Publicacion**: los nueve PCK v0.1.7 contienen todos sus imports de retrato; matriz MAIN/BETA
  20/20, 0 errores y 0 advertencias. El staging publico tiene 27 DLL/JSON/PCK identicos a `dist` por
  SHA-256 y textos trilingues v0.1.7. Solo falta la autorizacion para reemplazar los items de Workshop.

## 2026-07-22 - cierre de auditoria de contexto y recorridos
- **Resolucion sincronizada completa**: se migraron 481 llamadas de cartas, powers y reliquias para
  reutilizar el `PlayerChoiceContext` que ya entrega el motor. La cobertura incluye NP, estrellas,
  Maldicion, Lahmu, Aliento, Deuda, Tesoro, Sueno, Sello y las ventanas NP.
- **Compatibilidad binaria conservada**: los helpers compartidos mantienen sus firmas anteriores y
  agregan overloads con contexto. Los listeners de Critico y Tos usan interfaces complementarias,
  por lo que un DLL viejo sigue cargando y uno nuevo conserva el contexto hasta sus recompensas.
- **Menos trabajo en rutas frecuentes**: `Listeners` ya no encadena `OfType`/`Concat`/`Any` para
  consultas de powers y reliquias; los recorridos sincronos salen temprano y los asincronos toman
  una sola snapshot segura. Estrellas y Lahmu eliminan busquedas LINQ adicionales.
- **Regresion automatizada**: `tools/choice_context_audit` analiza sintaxis C#, cubre contextos
  obligatorios y opcionales, y termina con 0 hallazgos. La sonda binaria comprueba que las firmas
  viejas y nuevas de Maldicion/Lahmu coexistan.
- **Validacion local**: matriz MAIN/BETA 20/20, 0 errores y 0 advertencias; artefacto MAIN cargable
  sobre BETA. Los diez DLL/JSON/PCK universales se regeneraron en `dist`.
- **Workshop actualizado**: FGOCore y los nueve personajes se publicaron en una unica sesion de
  SteamCMD; Steam confirmo `Committing update...Success` diez veces y `stderr` quedo vacio. Los diez
  items conservaron visibilidad publica y sus portadas existentes.

## 2026-07-22 - arte de cartas oficial por personaje y forma (v0.1.5, superado por v0.1.7)
- **Mapeo temático aplicado carta por carta**: las 588 composiciones usan la CE, escena, objeto o
  fotograma oficial asignado en los CSV de revisión como fondo legible y superponen el CharaGraph
  oficial del Servant y forma correctos. Ya no comparten una composición genérica por personaje.
- **Fuentes directas renovadas**: se regeneraron 26 retratos desde sus CharaGraph y se conservaron
  15 Command Cards oficiales. Esto corrige el iris viejo de `Around Caliburn: Unleashed` y reemplaza
  las cartas de comando antiguas de Mordred y Gilgamesh por el visor oficial de FGO.
- **Validacion**: 629 retratos auditados, 0 pares faltantes, 0 dimensiones incorrectas, 0 fuentes
  ausentes, 0 nombres oficiales vacíos, 0 coincidencias con fondos viejos y 0 duplicados exactos
  entre personajes. Procedencia completa en `docs/ART-CARD-IDENTITY.csv`; auditoria reproducible con
  `tools/audit_card_identity.ps1`.
- **Estado de publicación**: los nueve PCK locales contienen los retratos nuevos. Esta revisión no
  conectó Steam ni modificó Workshop; la publicación queda separada del cierre técnico.

## 2026-07-22 — cartas de ataque bloqueadas en BETA 0.108.0
- **Error confirmado en log**: `MASHSHIELDER-ARTS_MASH` terminaba con
  `MissingMethodException` al invocar `AttackCommand.FromCard(CardModel)`. BETA 0.108.0 ya usa la
  firma de dos argumentos; la acción fallaba antes de resolver el ataque y dejaba la carta en
  pantalla.
- **Cobertura global**: las 223 construcciones de ataques de FGOCore y los nueve personajes pasan
  ahora por `FromCardFgoCompatibility`. FGOCore detecta una vez la firma de uno o dos argumentos y
  conserva `CardPlay` cuando el runtime lo admite. Los DLL ya no dependen del adaptador equivalente
  de BaseLib, importante porque el entorno reportado cargaba BaseLib 3.3.5 mientras los manifests
  actuales requieren 3.3.6.
- **Validación**: matriz MAIN/BETA 20/20, 0 errores y 0 advertencias; sondas runtime correctas en
  0.107.1 y 0.109.0. La inspección IL de `ArtsMash` confirma que no referencia la firma antigua y la
  búsqueda binaria confirma el puente propio en los veinte artefactos. Los diez DLL/JSON de `dist/`
  fueron reemplazados; PCK, instalación local y Steam no se tocaron.
- **Error ajeno en el mismo log**: Faust no puede aplicar
  `CardPileCmd_Add_AfterAddedToHandPatch` en 0.108.0. Es independiente del bloqueo de Arts y debe
  corregirlo su autor.

## 2026-07-22 — resolución de turno MAIN/BETA y turnos extra
- **Causa del bloqueo reportado**: BETA 0.109.0 eliminó la sobrecarga completa de seis parámetros de
  `CreatureCmd.Damage` y agregó `CardPlay?`. `CursePower` la llamaba al comenzar el turno enemigo:
  el `MissingMethodException` cortaba la transición antes de ejecutar las intenciones. El mismo
  riesgo quedó corregido en Grial Negro, Morgan, Okita y Oberon mediante
  `CreatureCmdCompatibility.Damage`.
- **Puente optimizado**: la compatibilidad resuelve la firma una vez y usa delegados tipados; ya no
  crea arreglos ni usa `MethodInfo.Invoke` en cada golpe. La matriz ejecuta además una sonda .NET 9
  que fuerza el enlace real contra los DLL MAIN y BETA.
- **Cooperativo**: los efectos propios de FGOCore y los nueve personajes ahora filtran por
  `participants.Contains(Owner)`; un turno extra de otro jugador ya no resetea contadores ni
  consume/dispara poderes ajenos. Los efectos intencionales del turno enemigo se conservaron.
- **Validación**: matriz MAIN/BETA 20/20 con 0 errores y 0 advertencias; las dos sondas runtime
  inicializan correctamente los delegados de compatibilidad. No se tocó Steam ni la instalación
  del juego. Los diez DLL/JSON de `dist/` se regeneraron con el código corregido; los PCK no
  cambiaron porque no hubo modificaciones de recursos.

## 2026-07-22 — fondos de selección sin recorte de cabeza (personajes `v0.1.5`)
- **Causa**: las nueve escenas usaban `TextureRect.STRETCH_KEEP_ASPECT_COVERED`; al llenar 16:9
  recortaban verticalmente las ilustraciones menos panorámicas. Tiamat convertía un retrato 512×724
  en fondo completo y eliminaba de pantalla toda la cabeza.
- **Encuadre corregido**: todos los fondos usan `KEEP_ASPECT_CENTERED`, por lo que conservan la
  imagen completa y sus proporciones en cualquier resolución. El retrato de Tiamat ocupa el sector
  derecho para mantener visible la cara sin invadir el panel de descripción.
- **Validación y Workshop**: matriz MAIN/BETA 20/20 con 0 errores y advertencias; se regeneraron los
  nueve PCK y Steam confirmó `Committing update...Success` nueve veces en una única conexión. Los
  27 DLL/JSON/PCK coinciden por SHA-256 entre `dist/` y `.workshop_stage`; `stderr` quedó vacío.
- **Pendiente visual**: confirmar dentro del juego el balance entre ilustración y espacio lateral
  en 16:9, 16:10 y ultrawide; la cabeza ya no puede quedar fuera porque el arte no se recorta.

## 2026-07-22 — memoria de animaciones en co-op (`FGOCore v0.1.5`, personajes `v0.1.4`)
- **Causa restante**: cada jugador FGO activo precargaba también todas las formas alternativas de su
  personaje. Varias selecciones FGO en una partida podían agotar VRAM y dejar una pantalla negra.
- **Carga acotada**: en co-op `FormVisuals` carga únicamente la forma actual de cada criatura; los
  cambios de forma continúan asíncronos y conservan el sprite anterior mientras esperan.
- **Frames reducidos**: los 3.354 WebP de combate están limitados a 768 px. Se compensó la escala de
  escenas y formas con el factor real, por lo que el tamaño visible y el apoyo de los pies no cambian.
- **Validación y Workshop**: matriz MAIN/BETA 20/20 con 0 errores y advertencias; se regeneraron los
  diez PCK y Steam confirmó `Committing update...Success` diez veces dentro de una sola conexión.
  Los 30 DLL/JSON/PCK coinciden por SHA-256 entre `dist/` y `.workshop_stage`; `stderr` quedó vacío.

## 2026-07-22 — descripciones trilingües de Workshop
- **Formato unificado**: los diez items siguen la estructura de la página de referencia de Rimuru:
  presentación breve, versión reciente, mecánicas centrales, dependencias y reporte de errores.
- **Tres idiomas visibles**: español primero, inglés y chino simplificado en la misma descripción.
- **Publicación verificada**: Steam confirmó `Committing update...Success` para FGOCore y los nueve
  personajes. La página pública de FGOCore ya devuelve el texto nuevo; se conservaron los cinco
  items públicos y los cinco privados.
- **Cargador más seguro**: `workshop_upload.ps1` conserva la visibilidad previa, permite indicar una
  nota de cambio y ahora publica todo el lote dentro de una sola sesión de SteamCMD. Antes iniciaba y
  cerraba sesión una vez por item, lo que podía desconectar repetidamente el cliente de Steam.
  `-StageOnly` prepara y valida los VDF sin conectarse; para cambios sólo de texto o imágenes se puede
  usar directamente el editor web de Workshop.

## 2026-07-22 — Darv compatible con Acheron + previsión exacta de Laḫmu (`FGOCore v0.1.4`)
- **Bloqueo de Darv confirmado**: Acheron parchea `DustyTome.SetupForPlayer` y vuelve a ejecutar
  `NextItem(empty).Id` para personajes sin cartas Ancient. Según el orden Harmony, ese prefix corría
  antes del hardening de FGOCore y Tiamat quedaba tras el diálogo sin opciones de reliquia.
- **Compatibilidad cerrada**: `DustyTomeHardening` usa `Priority.First` y `HarmonyBefore("Acheron")`;
  al preparar una carta Rara segura devuelve `false` y evita que corra el prefix inseguro posterior.
  Verificado contra el DLL instalado de Acheron y las implementaciones MAIN/BETA de DustyTome.
- **Laḫmu legible**: el tooltip del enjambre muestra cantidad, Crianza, mordidas, daño por mordida,
  daño total y Bloqueo próximo. Las tres localizaciones reflejan el timing real: mordida al final del
  turno propio y Bloqueo al inicio del turno enemigo.
- **Validación y Workshop**: FGOCore y Tiamat compilan en MAIN 0.107.1 y BETA 0.109.0 con
  0 errores/advertencias; SimpleLoc informa 0 ambigüedades. FGOCore v0.1.4 fue publicado en el item
  `3747876334` y Steam confirmó `Committing update...Success`; DLL/JSON/PCK coinciden por SHA-256
  entre `dist/` y `.workshop_stage`. Pendiente confirmar el encuentro visualmente dentro del juego.

## 2026-07-19 — pies alineados con la barra de vida
- **Release**: lote completo `v0.1.3`; los nueve personajes requieren `FGOCore >= v0.1.3` para
  evitar una carga parcial con la API de posición anterior.
- **Causa cerrada**: la fórmula vertical usaba el bbox del WebP original sin el factor de
  `process/size_limit`; Godot reducía el lienzo a 768/1024 pero dejaba `Sprite.Position.Y` sin
  escalar. MAIN y BETA tienen exactamente las mismas tres escenas base de criatura/barra.
- **Nueve personajes cubiertos**: se recalcularon pies, `Bounds`, `IntentPosition` y `CenterPos`.
  Gilgamesh ya estaba correcto porque sus frames no superan 1024; los otros ocho bajaron según su
  factor real de importación.
- **Formas cubiertas**: `FormVisuals.RegisterFramesWithSpritePosition` aplica X/Y al intercambiar
  frames de Mash, Morgan, Artoria, Okita y Tiamat. La API anterior de sólo X se conserva para
  compatibilidad binaria.
- **Validación y Workshop**: matriz MAIN/BETA 20/20 con 0 errores y 0 advertencias; los diez
  DLL/JSON/PCK se regeneraron y Steam confirmó `Committing update... Success` en los diez items.
  `.workshop_stage` coincide por SHA-256 con `dist/` y `stderr` quedó vacío. Se conservaron cinco
  items públicos y cinco privados. Pendiente confirmar visualmente dentro del juego.

## 2026-07-18 — auditoría integral y retiro del proyecto abandonado
- **Hooks de cálculo corregidos**: Resistencia Mágica de Artoria y Sueño de una Noche de Verano EX
  de Oberon ya consumen su uso sólo en el hook de confirmación. Guts, Amuleto de Fou, Pared
  Absoluta, Cobertura y Sueño separan lectura de preview y commit real; Corona del Sin Par dejó de
  producir VFX durante previews.
- **Daño multigolpe y cooperativo**: Cobertura registra cada traspaso por aliado para no mezclar ni
  perder cantidades en ataques de área. La Sentencia de las formas Reina de Morgan se limpia en el
  callback que también corre al matar, evitando repetir el bono en el siguiente golpe de la carta.
- **Poderes persistentes endurecidos**: 26 cartas de Mordred, Gilgamesh, Okita y Oberon ya no pueden
  degradar campos mejorados al jugar después una copia base. Los acumuladores usan `Math.Max`, los
  descuentos `Math.Min` y las capacidades booleanas se conservan con `|=`.
- **Oberon**: El Libro del Fin de los Sueños sustituye realmente la conversión de Deuda de la starter;
  ambas reliquias ya no premian el mismo pago. Se conservó la entrada de forma inicial de la starter.
- **Limpieza**: cuatro `PowerVar` de Mash recibieron nombres estables, los robos de Mordred reutilizan
  el `PlayerChoiceContext` del hook y se eliminó un callback de daño redundante de Mash.
- **Proyecto externo retirado**: se eliminaron su fuente, configuración, staging, entrada del
  instalador y referencias de la documentación activa. El monorepo vuelve a contener sólo FGOCore y
  los nueve personajes FGO.
- **Validación**: auditor SimpleLoc 0 ambigüedades; matriz MAIN 10/10 y BETA 10/10 con 0 errores y
  0 advertencias; `git diff --check` sin errores. Pendiente playtest dentro del juego.

## 2026-07-18 — centrado horizontal de los 9 personajes (`v0.1.2`)
- **Causa cerrada**: `flip_h = true` invertía la compensación del lienzo transparente y
  `process/size_limit` reducía el offset interno de la textura sin modificar `Sprite.Position`.
  La captura de Morgan Aesc se reproduce con esos dos factores.
- **Todas las escenas corregidas**: Mash, Morgan, Artoria, Mordred, Gilgamesh, Okita, Oberon,
  Siegfried y Tiamat usan pivotes X medidos sobre sus frames `idle` ya escalados como los importa
  Godot. No cambiaron la altura, pies, `Bounds`, hitbox, barra ni anclas.
- **Formas cubiertas**: `FormVisuals.RegisterFramesWithSpriteX` guarda un pivote por `FramesPath` y
  lo aplica junto al cambio de forma. Mash, Morgan, Artoria y Tiamat permanecen centrados al
  transformarse; los fallbacks de Mordred/Okita conservan el pivote de su escena base.
- **Release completo**: FGOCore + 9 personajes `v0.1.2`, `FGOCore >= v0.1.2`; matriz MAIN/BETA
  20/20 con 0 advertencias y 0 errores. Los diez DLL/JSON/PCK se regeneraron y Steam confirmó
  `Upload finished ... OK` en los diez items. Los 30 archivos de `.workshop_stage` coinciden por
  SHA-256 con `dist/` y `stderr` quedó vacío. Se conservaron 5 públicos y 5 privados.

## 2026-07-18 — compatibilidad MAIN 0.107.1 + BETA 0.109.0
- **Un solo lote para ambas ramas**: FGOCore + 9 personajes en `v0.1.2`, dependencias
  `BaseLib >= v3.3.6` y `FGOCore >= v0.1.2`. Los DLL finales se compilan contra MAIN y usan
  puentes runtime para las firmas BETA; no hay dos variantes incompatibles en Workshop.
- **API BETA adaptada**: `AttackCommand.FromCard` conserva `CardPlay` mediante
  `FromCardCompatibility`; `CreatureCmd.Damage`/`LoseBlock` pasan por adaptadores de firma; los
  hooks `ModifyDamage*` de BETA se redirigen a los overrides legacy mediante Harmony.
- **Matriz verde 20/20**: los 10 proyectos compilan con 0 advertencias y 0 errores contra MAIN v0.107.1 y BETA
  v0.109.0 (`tools/build_compat_matrix.ps1`). BaseLib de compilación 3.3.6; runtime 3.3.7.
- **Arranque real 10/10 en ambas ramas**: los mismos DLL/JSON/PCK de `dist/` inicializaron FGOCore,
  Mash, Morgan, Artoria, Mordred, Gilgamesh, Okita, Oberon, Siegfried y Tiamat en MAIN y en una
  instalación BETA aislada. Sin `MissingMethodException`, `ReflectionTypeLoadException` ni fallo de
  Harmony atribuible a FGO. Workshop y `mods/` fueron restaurados tras cada prueba.
- **Publicado en Steam Workshop**: SteamCMD confirmó `Committing update... Success` para los diez
  items `v0.1.2`. Se conservaron públicos FGOCore, Mash, Morgan, Artoria y Tiamat; y privados
  Mordred, Gilgamesh, Okita, Oberon y Siegfried. Los 30 DLL/JSON/PCK preparados en
  `.workshop_stage` coinciden por SHA-256 con `dist/`; `stderr` quedó vacío.

## 2026-07-16 — auditoría integral de código
- **FGOCore + 9 personajes auditados de punta a punta** contra MAIN v0.107.1 / BaseLib 3.3.0:
  contratos de hooks, contextos de elección, RNG, previews, VFX, IDs, pools, mazos iniciales,
  reliquias iniciales, tipos Buster/Arts/Quick, localización y recursos. Release final:
  **10/10 proyectos, 0 errores y 0 warnings**.
- **Contextos y robos mid-play endurecidos**: los efectos que roban al cambiar de forma conservan el
  `PlayerChoiceContext` del hook y se limitan al mazo existente para no reshufflear la carta que se
  está resolviendo. `NpWindow` conserva su firma pública y agrega overload con contexto; Tiamat lo usa.
- **Tipos de comando completos**: las 31 cartas que consumen Carga NP implementan `ICommandTyped`
  con su tipo de lore, y las básicas Buster/Arts/Quick de Mash, Morgan y Artoria ya alimentan el
  sistema compartido. Las reliquias iniciales que no pasan por `BondRelic` instalan
  `CommandBonusPower`.
- **Contenido inicial reconciliado**: toda reliquia `Starter` es alcanzable desde `StartingRelics`;
  los nueve personajes arrancan con un `INpLevelStore`; Gilgamesh vuelve al mazo inicial diseñado de
  10 cartas. Los poderes temporales vanilla-locales de Mordred y Siegfried implementan
  `ICustomModel`, evitando IDs sin prefijo.
- **Previews y hooks tolerantes a null**: glows de Maldición/Sueño/Barril Negro y efectos de
  turno/cambio de forma ya no asumen que existe `CombatState` o `PlayerCombatState`. Los `OnPlay`
  declaran explícitamente la precondición garantizada por el motor. Resultado: se eliminaron las 88
  advertencias nullable que ocultaban regresiones reales.
- **Localización validada**: paréntesis explicativos y `+` literales escapados para SimpleLoc;
  `tools/audit_simpleloc.ps1` cubre dinámicamente los 10 módulos. JSON, claves eng/esp/zhs y auditor
  pasan sin diferencias, duplicados ni ambigüedades.
- **Distribución regenerada**: los nueve personajes se publicaron a `dist/<Id>/` con DLL/JSON/PCK
  frescos (49,3–126,5 MB).
- **Lote completo subido a Steam Workshop**: SteamCMD confirmó `Committing update... Success` para
  los diez items existentes. Públicos: FGOCore, Mash, Morgan, Artoria y Tiamat. Privados: Mordred,
  Gilgamesh, Okita, Oberon y Siegfried. Los DLL/JSON/PCK de `.workshop_stage` coinciden por SHA-256
  con `dist/` y `stderr` quedó vacío. No se instaló una copia local y todavía falta playtest en MAIN.

## 2026-07-16 — arte Mash completo
- **Mash 88/88 cartas con arte**: auditoría clase→retrato normal/big = 0 faltantes y 0 copias del
  placeholder. La única brecha era `LordCamelotCharge`; usa el charagraph oficial Paladín
  (`CHARA:800200a`), con Lord Camelot restaurado en primer plano.
- Mapping persistido en `assets/reference/ce/mapping.csv` y delta reproducible en
  `assets/reference/ce/mash_missing_mapping.csv`.
- FGOCore Release compila; la auditoría integral posterior dejó los 10 proyectos en 0 warnings.
  Mash Release publica a
  `dist/MashShielder/`; `MashShielder.pck` contiene ambos imports de `lord_camelot_charge`.
  **Subido al Workshop público existente** `3747876464` el 2026-07-16: SteamCMD confirmó
  `Committing update... Success`. No se instaló localmente ni se validó todavía dentro del juego.
- El publish inicial reveló que el re-render posterior había dejado los 466 `.webp.import` otra vez
  en `size_limit=0`. Se reaplicó `patch_webp_imports.ps1 -SizeLimit 768` y se republicó: los 466
  quedaron capeados y el `.pck` final bajó de 219.5 MB a **93.4 MB**.
- **Posición de Mash corregida antes del upload**: el ajuste global de 700 px dejaba la figura pegada
  al borde superior del combate (`scale=0.7231`, `y=-516.3`). Se restauró la transformación ya usada
  por tienda/fogata (`scale=0.5`, `y=-327.7`): idle base de ~484 px con pies en `y=0`; Bounds,
  IntentPosition y CenterPos se recalibraron para esa altura. Pendiente confirmar visualmente en juego.
- **Auditoría del mismo defecto en los 9 personajes**: Mash era el único corregido; Morgan, Artoria,
  Mordred, Gilgamesh, Okita, Oberon, Siegfried y Tiamat seguían entre ~687 y ~795 px. Reducidos a
  ~484–511 px (Tiamat Bestia ~558), con pies y anclas recalculados. La posición derivada de las
  burbujas de diálogo bajó de hasta `y≈-863` a `y≈-438…-473`.
- **Reportes Black Grail/Pioneer revisados**: ya corregidos/aclarados desde `72233028` y publicados el
  2026-07-06. Replay vuelve a aplicar Black Grail y suma una acumulación; Pioneer cubre la primera NP
  manual del mazo, no la ulti Event auto-manifestada. Verificación contra `CardModel.Play`,
  `PowerCmd.Apply` y `NpCharge.ConsumeAllForNpCard`.
- **Fix visual 9/9 publicado a Workshop**: Mash ya estaba actualizado; Morgan, Artoria y Tiamat
  actualizaron sus items públicos, y Mordred, Gilgamesh, Okita, Oberon y Siegfried sus items privados.
  SteamCMD confirmó `Committing update... Success` en los ocho. Los archivos de `.workshop_stage`
  coinciden por SHA-256 con `dist/`. Gilgamesh además pasó sus 249 frames de `size_limit=0`,
  `compress/mode=0` a `size_limit=1024`, `compress/mode=1`.
- **Error de arranque externo diagnosticado**: Archetto público (`3747563715`) llama una firma
  eliminada de RitsuLib 0.4.57 y aborta `ModelDb.Init` con `MissingMethodException`. No involucra
  FGOCore ni los personajes FGO. Solución pendiente de autorización: desactivar Archetto en MAIN.

## 2026-07-06 — evento de pociones + pies/barra de vida + pool Tiamat
- **CardRewardHardening (FGOCore)**: `CreateForReward` tiraba con pools chicos filtrados por rareza×tipo (evento 药水的未来 y el 天命芝士 de otro mod → "无法选牌" en Tiamat). Finalizer Harmony: reintenta permitiendo duplicados. Detalle en FINDINGS.
- **Tiamat +6 cartas** (todo combo del evento ahora ≥3): Fauces de la Larva (C/A, 9 puro), Vigilia de la Madre (U/P, robo si ≥3 Laḫmu), Limo Protector (U/P, Metallicize en Baluarte), Diluvio del Génesis (R/A, AoE +1 por 2 Maldición), Crisálida Abisal (R/S, 18 Baluarte+2 Crianza, Exhaust), Instinto Depredador (R/P, `ISwarmBiteAmplifier` +1 mordida). Pool: C 8 (A3/S4/P1) · U 18 (A6/S9/P3) · R 9 (A3/S3/P3). Loc eng/esp/zhs.
- **Arte Tiamat completo**: 20 retratos (14 de DESIGN-REVIEW-2 que estaban SIN arte + 6 nuevos) vía match-ce-art → `assets/reference/ce/tiamat_missing_mapping.csv` → make_card_art.
- **Pies→y=0 en los 9 personajes** (reporte "血条在胯部"): la barra de vida es Y-fija en el origen del creature; los sprites quedaron hundidos tras la normalización (Okita +608px). posY corregido por bbox alfa + Bounds/Intent/CenterPos al alto real. Detalle en FINDINGS.
- **v0.108.0 existe SOLO en el branch beta de Steam** (main sigue v0.107.1): "beta版没法出攻击牌" = incompatibilidad esperada (los mods apuntan a MAIN). Migrar cuando 0.108 llegue a main.
- Los 10 publicados a `dist/` (dll+pck verificados con los cambios adentro) y **subidos a Workshop 10/10 Success** (públicos: FGOCore/Mash/Morgan/Artoria/Tiamat; privados: Mordred/Gil/Okita/Oberon/Siegfried). Falta que el user re-sincronice Steam y pegue las respuestas en chino.

Fecha anterior: **2026-06-25**. Este archivo es la **fuente de verdad del estado**; reemplaza la
sección de estado de [HANDOFF.md](HANDOFF.md) (quedó vieja: hablaba de v0.103.x / BaseLib 3.2.1).
Reglas de decisión cerradas → [DECISIONS.md](DECISIONS.md). Hallazgos técnicos → [FINDINGS.md](FINDINGS.md).
El usuario se comunica en **español**.

## Línea principal actual
- El juego (Steam público) saltó a **v0.107.1 / BaseLib 3.3.0**. Los **10 mods FGO ya están portados** y compilan verde.
- **Deploy = Steam Workshop** (appid `2868840`). La carpeta `mods/` del juego **NO** lleva mods FGO locales.
- **Tiamat** (rediseño dos-pozas) **implementado + arte completo + committeado**. Falta publicarlo.

## Confirmado
- FGOCore + Mash + Morgan + Artoria: en Workshop como **4 items SEPARADOS, privados**. IDs en `tools/.workshop_id_*.txt`.
- BaseLib (dependencia) = Workshop ID `3737335127`.
- v0.107.1 carga nuestros mods limpio (log: "Finished mod initialization").
- Tiamat: 27 cartas (código verde) + arte (match-ce-art) + loc eng/esp/zhs. Commits `115c8fe` (código) + `b86d618` (arte).
- Los crashes recientes del juego son de mods de **otros autores** (ver FINDINGS §mods rotos), no nuestros.

## Hecho recientemente
- **Separación workspace/juego (staging)** implementada y verificada: build/publish → `dist/<ModId>/`; `tools/install-mod.ps1` instala al juego; FGOCore se referencia desde `dist/`. Ver DECISIONS §deploy.
- **Revisión de diseño vs Togawa** ([DESIGN-REVIEW.md](DESIGN-REVIEW.md)) + **fixes implementados, COMPILADOS verde y PUBLICADOS**: Morgan→Maldición (deja de ser clon de Castoria); Castoria re-arma su ventana; Okita NP↔Aliento; Gil Enuma consume Armas; Mordred Crítico manifiesta token; Oberon NP↔Deuda; Siegfried sink «Erupción de Escamas». REDESIGN-MORGAN.md reconciliado.
- **Republish a Workshop COMPLETO** (2026-06-25): los 10 mods FGO en Workshop, **PRIVADOS**, sin webp patch, desde `dist/`. IDs: FGOCore `3747876334` · Mash `3747876464` · Morgan `3747876731` · Artoria `3747876956` · Mordred `3751610432` · Gilgamesh `3751610575` · Okita `3751610728` · Oberon `3751610867` · Siegfried `3751611015` · Tiamat `3751611145`. **Falta**: suscribir los 6 nuevos + playtest + decidir hacerlos públicos.

- **DESIGN-REVIEW-2 (2da pasada) implementada + COMPILADA verde** (8 mods, [DESIGN-REVIEW-2.md](DESIGN-REVIEW-2.md)): **Gil** = motor de Armas (cartas generadoras + contador central `ArmsPlayedPower.AfterCardPlayed`) + módulo Tesoro (fallback del Oro, patrón `DebtPower`) + starter QAABB + reliquia Bab-ilu; **Tiamat** = **SkillSeal REAL** (cancela la habilidad enemiga vía `CreatureCmd.Stun`, patrón Sleep de Oberon) + pool Lily 15→**27** + loop ofensivo (Marea Voraz: el enjambre muerde al fin de tu turno); **Mordred** = starter QAABB + cap a Saberface (100★) + 4 riders bi-condicionales; **Siegfried** = pool 24→**32** + BalmungSwing lee SdD + payoffs de ★; pulido **Morgan/Castoria/Mash/Okita**. **Publicado a `dist/` + instalado a G: + re-subido a Workshop** (8 mods cambiados, privados, 2026-06-25). **Falta**: arte de las ~41 cartas nuevas (placeholder `card.png` hoy) + playtest de balance.
- **Bug de ojos de Castoria Berserker** arreglado (commit `9b78781`): el idle re-ventaneado `[150-154,0-4]` es solo la "subida" (no loopea → cabeza/ojos saltan en la costura 009→000); convertido a **ping-pong** en `artoria_frames_berserker.tres` reusando los frames (sin re-render). Entra con la próxima publicación de Artoria.

- **🔴 CRASH/VRAM de players arreglado + 10 mods PÚBLICOS** (2026-06-26, commit `75bddf5`): reportes de Workshop (cartas/intención/NP no renderizaban = "solo barras de vida"; crash con 3 chars; multi lageaba). Causa (godot.log + código): (1) `FormVisuals.Apply→PreloadAll()` cargaba en VRAM las formas de TODOS los mods FGO **instalados** a un `Cache` estático nunca liberado → ahora **lazy por-char** (solo el que pelea); (2) frames de **Mash sin cap** (`size_limit=0` ~1900px ~6GB) → capeados los 4 animados a **768** (`.pck` Mash 136→104 MB). Los **10 mods ahora son PÚBLICOS** (visibility 0). Detalle en FINDINGS §VRAM.

- **DESIGN-REVIEW-3 — expansión de sistemas FGO IMPLEMENTADA** (2026-06-26, commits `254208b`+`f45f6c3`, [DESIGN-REVIEW-3.md](DESIGN-REVIEW-3.md)): los **9 manifiestan su carta de ulti a 100** (escala con Sobrecarga) **tipada a su NP del juego** (Mash/Castoria=Arts, Okita=Quick, resto=Buster); **cap de NP por dupes** (sin dupes→100; dupes suben a 200/300; Grial extiende); **sistema de tipos** Buster/Arts/Quick con bonus (Buster→Fuerza temp/perm, Quick→★, Arts ulti→NP); **8 CEs 5★ colorless** drafteables por todos (Kaleidoscope/Black Grail/2030/Prisma Cosmos/Imaginary Element/Heaven's Feel/Formal Craft/Zero Over); **consolación de dupe** (oro/upgrade/encantar/elegir-carta según pity) en los 7 relics-store; ulti de Siegfried (`BalmungUnleashed`). FGOCore + 9 verde + republicado (4 públicos, 6 amigos). **Flags de playtest** en el doc (consolación pity-alto = pantalla anidada; MapoTofu daña; balance sin tunear). **Arte de las CEs pendiente** (match-ce-art).

- **🔴 Bugs de MULTIPLAYER + soft-lock arreglados y LIVE** (2026-06-26): (1) soft-lock al cambiar de forma con el mazo vacío (el robo reshuffleaba la carta jugada → `must be added to a CombatState`) — capeado el draw en 7 powers/relics; (2) **divergent states** de co-op — `NpLevels` tiraba el dado del dupe con `RunState.Rng.CombatCardGeneration` (stream compartido de combate) en flujo card-reward local-only → `PlayerRng.Rewards`; (3) **crash de Ortinax en MP** — `FormVisuals.GetFrames` hacía `Load` síncrono que congelaba el hilo → no-bloqueante + apply diferido. Reglas en [FINDINGS.md](FINDINGS.md §MP).
- **🔴 AUDITORÍA de código + remediación de 23 hallazgos LIVE** (2026-06-26, commit `07bf1dad`, [plan](../C:/Users/YX14n/.claude/plans/iterative-napping-snowflake.md)): workflow multi-agente (19 áreas, verificación adversarial) → 38 hallazgos → 23 ítems (5 High/4 Med/14 Low, 0 Critical). **Arreglados TODOS**: 2 soft-locks nuevos (Mordred `CigaretteLion`/`KairisCigarettes`, mismo draw-cap), interés de Deuda de Oberon que duplicaba el saldo, ults de Mash gateadas por forma (Shielder→Camelot, Ortinax→BlackBarrel, Paladin→Chaldeas — mapeo Mooncell, docstrings estaban invertidos), guard de amplificación NP **compartido** (FormalCraft↔GoldenRule), gauge-cross en `NpCharge`, `FormVisuals` failed-cache + token anti-race, `BlockedHits` transfer en form-switch, `FouMiracle`→`GutsPower` (Grial), Okita Counter ×Amount, Artoria doble-descuento, ExpEmber upgrade, + null-checks/docs/dead-code. FGOCore + 9 verde, republicado (4 v0 / 5 v1). `decompiled/` regenerado a v0.107.1 (gitignored, local).

## Playtest watch-list (ya compila verde)
Los fixes están **publicados y en Workshop (PÚBLICOS)** (2026-06-26). Falta **playtest** (balance) + arte de las cartas nuevas. Puntos a vigilar EN JUEGO (los riesgos de compilación ya se resolvieron):
- **Morgan**: `CreatureCmd.Damage` 6-arg en MainFile (verificado = calca CursePower ✓); `BeforeCardPlayed`/`cardPlay.Target` (degrada elegante si el target no está resuelto); cap de Maldición = 25 (no se tocó FGOCore).
- **Gil**: escaneo de mano `PlayerCombatState` (verificado canónico ✓); `KingsArrogancePower` rompe por Bloqueo remanente al fin de turno; Bab-ilu no existe → Arrogancia colgada de `OathOfUruk`.
- **Siegfried**: `DamageVar(0)` de `ScaleEruption` — chequear que no muestre "0 daño" en tooltip.
- **Todos**: correr `tools/audit_simpleloc.ps1`; balance sin playtest (Sentencia total de Morgan, +golpes de Okita, +1/Arma de Gil son perillas).

## Pendiente (orden)
1. **Re-publicar TODO a Workshop junto**: webp patch (VRAM) + NP fixes + manifests (formato nuevo) + Tiamat + los servants que faltan subir (Mordred/Gilgamesh/Okita/Oberon/Siegfried). Ahora usa el **staging** (`dist/` → install-mod / upload).
2. **Mod de optimización de VRAM** (lazy character loading) — DESPUÉS de Tiamat.
3. Playtest de carga con RitsuLib 0.5.10 y confirmar recursos NP/Estrellas, los contratos Ancient y
   el audit de tags Buster/Arts/Quick en `godot.log`.

## Bloqueado / a decidir
- ✅ **Resuelto (2026-06-25)**: el juego no estaba desinstalado — se **movió de biblioteca Steam a `G:\SteamLibrary\steamapps\common\Slay the Spire 2`** (el viejo C: quedó con restos). `Sts2Path`→G: en los Directory.Build.props. **Build verificado end-to-end**: FGOCore + los 7 personajes con fixes + Tiamat compilan VERDE → `dist/` (solo faltaba 1 `using` en Gil, arreglado). Falta: **playtest** (balance) + **publish/install**.
- Cómo hacer Tiamat jugable para playtest: **local-rápido vs re-publish a Workshop** (pendiente decisión del user).
- NP fixes que requieren decisión del user: Okita romaji vs EN oficial; Artoria "Hopewill"/"Round of Avalon". (Siegfried `失坐`→`失坠` es fix claro, aplicar.)

## Regla de mantenimiento
Antes de cerrar una sesión, actualizar **STATUS / next-task / HANDOFF**; no dejar que el código quede adelante de los docs. "Instalado" ≠ "validado en juego": leer el `godot.log` y probar.
