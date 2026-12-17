# Guía editorial para las descripciones de Workshop

## U-Olga: originales en inglés y chino simplificado (2026-09-13)

Por pedido del usuario, U-Olga tiene dos descripciones extensas escritas desde cero en sus
respectivos idiomas. Ninguna parte de una versión española ni de la traducción de la otra.
Los nombres de cartas y poderes se toman de la localización correspondiente; las reglas se
contrastan con la implementación. La revisión con humanizer conserva hechos y enlaces, elimina
frases de promoción vacías y ajusta el ritmo de cada idioma por separado.

| Campo de Workshop | Texto listo para copiar |
|---|---|
| English, descripción default | [`UOlgaMarieBeast.txt`](../tools/workshop_desc/UOlgaMarieBeast.txt) |
| Simplified Chinese (`schinese`) | [`localized/schinese/UOlgaMarieBeast.txt`](../tools/workshop_desc/localized/schinese/UOlgaMarieBeast.txt) |

Cada archivo contiene una ficha completa, con requisitos, versión y créditos, dentro de los
8.000 bytes UTF-8 por campo. No concatenarlos. `workshop_upload.ps1` sigue leyendo el archivo
default; el chino se carga en su campo mediante el editor web o Steamworks API, según el contrato
de [DECISIONS](DECISIONS.md). La preparación de estos textos no publica el mod. Esta excepción
editorial no modifica los idiomas disponibles dentro del juego.

La referencia principal es el fragmento de
[Chaos Zero Nightmare - Tiphera](https://steamcommunity.com/sharedfiles/filedetails/?id=3799519206)
aportado por el usuario. Se adopta su manera de presentar un personaje y explicar combinaciones
de mazo con decisiones concretas. La página no pudo recuperarse; el fragmento no acredita su
estado actual ni su popularidad. Sus pociones, presentación japonesa y mecánicas no se atribuyen
a U-Olga. La [comparación de siete fichas](WORKSHOP-CHARACTER-REFERENCES.md) queda como referencia
complementaria, sin atribuirles un puesto en el ranking ni inferir causas de su popularidad.

Ambos originales explican los críticos, el intercambio entre Estrellas y NP, la elección entre
Noble Phantasm y Decretos, Expuesta, la transformación y la progresión. El inglés presenta
el inventario al principio y usa Oficina y Autoridad Delegada como ejemplos; el chino desarrolla
primero la construcción del mazo, con Mi Estrella, Tres, Dos, Uno y Anexo. Sus párrafos no deben
forzarse a tener correspondencia uno a uno en futuras revisiones.

Conservar las condiciones que afectan una decisión: consumir toda la Carga y agotar la otra
opción, límite de entregas de Autoridad, exposición frente a carga del Reactor, Amenaza con
resurrección lista, coste de Vida máxima y debilitamiento de Mal en Protectora. Separar crecimiento
de Vínculo/nivel NP dentro de la partida de las cinco Habilidades Adicionales persistentes.
Los resultados de auditorías internas quedan fuera de la ficha; el estado de playtest va al final.
Para imágenes intercaladas, usar recursos con enlaces publicables reales, sin placeholders.

## Hallazgos de referencia (2026-07-28, aplicados 2026-07-29)

Se compararon fichas actuales de personajes de Slay the Spire 2 en Steam Workshop: [Marisa2](https://steamcommunity.com/sharedfiles/filedetails/?id=3747647777), [The Runesmith 2](https://steamcommunity.com/sharedfiles/filedetails/?id=3747609123), [Watcher](https://steamcommunity.com/sharedfiles/filedetails/?id=3747526116) y [The Queen](https://steamcommunity.com/sharedfiles/filedetails/?id=3747540049).

Los patrones más útiles son:

1. abrir con personaje, fantasía jugable y una mecánica diferenciadora; las primeras líneas son el resumen visible en listados;
2. separar contenido, mecánicas, dependencias, compatibilidad, estado y créditos;
3. dar cifras concretas de cartas, reliquias, formas e idiomas;
4. declarar claramente placeholders, rama compatible y estado de desarrollo;
5. enlazar dependencias y canal de errores;
6. usar Change Notes para el historial y conservar sólo la versión/aviso actual en la descripción;
7. usar BBCode de Steam (`[h1]`, `[h2]`, `[list]`, `[b]`, `[url]`), no encabezados Markdown `###`.

## Orden estándar

1. resumen en inglés de una o dos frases;
2. aviso importante: versión, playtest o incompatibilidad;
3. mecánicas principales, con tres a cinco puntos cortos;
4. contenido cuantificado;
5. requisitos y versiones del juego;
6. idiomas y multijugador;
7. estado honesto de pruebas/placeholders;
8. fuente, feedback, créditos y aviso no oficial;
9. para las fichas combinadas, traducciones completas al español y chino simplificado, sin repetir
   changelogs antiguos; U-Olga usa los dos originales independientes definidos arriba.

## Promesa principal por ítem

| Ítem | Primera promesa de la ficha |
|---|---|
| FGOCore | Biblioteca requerida que unifica NP, Overcharge, formas, atributos y críticos FGO. |
| Mash | Baluarte: guardar Bloqueo y convertir defensa en un cierre de Lord Camelot. |
| Morgan | Maldición y Buster/críticos con evolución visual de Aesc a Reina. |
| Artoria Caster | Soporte de críticos, NP y Bloqueo para el grupo a través de tres formas. |
| Mordred | Alternar Enmascarada/Rebelión para decidir entre seguridad y daño explosivo. |
| Gilgamesh | Gastar Oro en combate y desplegar Armas del Tesoro de Gate of Babylon. |
| Okita | Administrar Respiración y Tos para sostener ráfagas Quick y críticos. |
| Oberon | Tomar Deuda de NP/Estrellas ahora y pagarla con riesgo al final del turno. |
| Siegfried | Escamas persistentes y cazadragones que premia recibir/controlar impactos. |
| Tiamat | Dos barajas: control Larva y ventana temporal de Bestia. |
| Kagetora | Completar los Tres Preceptos y ascender irreversiblemente a Kenshin. |
| Shuten Dōji | Destilar Veneno en Sake y cruzar estilos Assassin/Caster dentro del mismo mazo. |
| Astolfo | Cumplir una bolsa visible de Caprichos Q/A/B y convertir Quick en Críticos/Evasión. |
| U-Olga Marie | Combinar críticos y Carga NP para elegir entre Planet Olga Marie o Decretos; con la resurrección lista, levantarse como Protectora ante el golpe letal de una Amenaza. |

Los 14 mods tienen 15 textos en `tools/workshop_desc/`: 13 fichas combinadas EN/ES/ZHS y dos
originales separados para U-Olga. Todos usan BBCode de Steam, cifras concretas, requisitos
enlazados y estado de pruebas visible. Una edición puramente editorial no requiere recompilar
binarios ni volver a exportar PCK.

Regla de mantenimiento: los textos de los 13 personajes deben declarar la versión mínima indicada
por sus manifiestos: FGO Core según el `min_version` de cada manifiesto (0.1.23+ a 0.1.28+), BaseLib
`3.4.5+` y RitsuLib `0.5.10+`, más MAIN `0.107.1` / BETA `0.111.0`, hasta que cambie el contrato real
del repositorio. `tools/audit_workshop_descriptions.ps1` verifica cada texto por separado y exige
ambos archivos de U-Olga. Las otras 13 fichas conservan sus secciones completas EN/ES/ZHS.
La ficha de FGOCore enlaza BaseLib y RitsuLib, pero no depende de sí misma.
