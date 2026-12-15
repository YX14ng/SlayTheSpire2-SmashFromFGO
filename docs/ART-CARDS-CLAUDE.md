# Ilustraciones de cartas con Claude y ChatGPT Images

Claude analiza las referencias y redacta en inglés el prompt de cada imagen y de cada retoque.
Codex reúne la evidencia, revisa el texto y genera la ilustración con la versión más reciente
de ChatGPT Images disponible en la herramienta integrada. El autor del mod decide qué versión
queda como final. Usar **Llamarada Solar v8** como referencia de acabado para U-Olga Marie.

Las **Buster, Arts y Quick básicas** conservan la Command Card de FGO con el retrato del Servant.
Una carta con nombre propio como `FlareBurst` puede tener ilustración propia aunque sea de tipo Buster.

## 1. Identificar la acción antes de dibujar

1. Buscar el ID, el nombre y el efecto en el diseño del personaje, el código y la localización.
   Distinguir ataque normal, habilidad y Noble Phantasm (NP).
2. Localizar la animación de la ascensión correcta en FGO. Una voz ayuda a encontrar el momento.
   Comprobarlo en pantalla, incluso si el retrato actual del mod sugiere otra acción.
3. Revisar la secuencia y elegir **un instante** en el que se entienda qué hace el personaje,
   de dónde sale el efecto y hacia dónde va. Si falta evidencia visual del ataque, dejarlo pendiente.
4. Anotar fuente y tiempo de cada captura. Pasar las imágenes en el mismo orden a ambos modelos.

| Orden | Referencia | Qué determina |
| --- | --- | --- |
| 1 | Retrato oficial de comando | Rostro, ojos, flequillo y rasgos reconocibles |
| 2 | CharaGraph de la misma ascensión | Traje, colores, accesorios y proporciones |
| 3 | Fotograma del instante elegido | Gesto, mirada, dirección, origen, forma y escala del efecto |
| 4 | Otra toma del mismo instante, si existe | Comprobación de la pose y detalles del escenario |
| Última, opcional | Muestra aprobada de la serie | Solo línea, sombras y nivel de detalle |

Cuando la pose del CharaGraph difiera de la de combate, seguir la de combate. Adaptar la cámara,
el encuadre y la luz al formato de carta. Evitar mezclar la carga, el lanzamiento y el impacto.

## 2. Pedido reutilizable para Claude

Completar los campos y ajustar los números al conjunto real de imágenes. En una consulta nueva
incluir las decisiones anteriores que sigan vigentes y la última observación del autor.

```text
Prepará una ilustración estática para [carta e ID] de [Servant], Fate/Grand Order,
[ascensión]. Es [tipo de acción]. El instante verificado es [gesto, origen del efecto,
escala, dirección y escenario]. El autor pidió [observación concreta].

Usá 1 para el rostro, 2 para el vestuario y 3 y 4 para la acción. Si encontrás una
contradicción, señalala antes de redactar el prompt. Conservá lo que se ve en FGO.
Evitá inventar ataques, armas, rayos o círculos mágicos. Dibujá la escena de nuevo,
sin interfaz, marcos, texto, firmas ni marcas de agua.

Ilustración horizontal 25:19, legible a 125 × 95 px. Rostro reconocible, anatomía natural,
línea exterior fina, trazos interiores de color, mechones grandes y sombras amplias con
transiciones suaves. Usá el mismo tratamiento y la misma luz en el personaje, el efecto
y el entorno. Fondo con profundidad y menor contraste. Un foco claro, sin ruido visual.

Devolvé solo JSON válido con "diagnostico" y "direccion" en español y un único "prompt"
en inglés listo para ChatGPT Images. Indicá en el prompt qué aporta cada imagen.
```

## 3. Generar, revisar y corregir

- **Antes de generar**, cotejar el texto de Claude con las capturas. Si algo cambió, devolverle
  el prompt anterior, las referencias y la discrepancia exacta. Pedirle el prompt corregido.
- **Generar** con el campo `prompt` revisado en ChatGPT Images y las referencias numeradas
  en el mismo orden. Conservar el PNG original de cada versión que se esté comparando.
- **Comparar** la captura y la ilustración lado a lado, completas y a 125 × 95 px.
  Ampliar cara, pelo, manos, articulaciones y piernas. Comprobar si se reconoce al personaje
  sin depender del traje y si se entiende el ataque en miniatura.
- **Para corregir un detalle**, enviar a Claude la imagen actual y el comentario del autor. Pedir un prompt
  que identifique la zona, el cambio y qué preservar. Usar la imagen actual como objetivo de edición
  en ChatGPT Images. Comparar también las zonas que debían quedar iguales.
- **Si falló la ascensión o el movimiento**, volver a las referencias de combate y pedir otra
  composición. Quitar la versión equivocada de las referencias para evitar repetir el error.
- **Tras la aprobación**, registrar versión, procedencia y PNG elegido sin recomprimirlo. La incorporación
  al mod se hace por separado según [el flujo de arte](WORKFLOW-FGO.md) y la
  [auditoría de fuentes](ART-AUDIT.md). La miniatura sirve para revisar legibilidad.
  Los retratos del juego usan 500 × 380 y 1000 × 760 px.

## 4. Ejemplo aprobado · Llamarada Solar v8

[U-Olga Marie](DESIGN-UOLGA.md) · `FlareBurst` · `UOLGAMARIEBEAST-FLARE_BURST` ·
ataque Buster de la **segunda ascensión**. El [análisis de fidelidad](PANEL-UOLGA-VEREDICTO-FIDELIDAD.md)
identifica la frase «フレアバースト！». La [voz de ataque 11](https://static.atlasacademy.io/JP/Audio/Servants_4000100/1_B2020.mp3)
coincidió por correlación de audio a los 5 min 33,6 s de la primera grabación.

| Imagen | Fuente | Dato usado en la v8 |
| --- | --- | --- |
| 1 | [Rostro](https://static.atlasacademy.io/JP/Servants/Commands/4000100/card_servant_2.png) | `extraAssets.commands.ascension["2"]` |
| 2 | [Cuerpo](https://static.atlasacademy.io/JP/CharaGraph/4000100/4000100a@2.png) | `extraAssets.charaGraph.ascension["2"]` |
| 3 | [Neo FGO desde 5:33](https://www.bilibili.com/video/BV1aRhgz5Ezu/?t=333) | Fotograma de 5:35,77 con la esfera formada |
| 4 | [bys Game ch desde 4:42](https://www.youtube.com/watch?v=vt33RAQp9kE&t=282s) | Fotograma de 4:44,4 con la misma pose y las ruinas |

Las rutas de las dos primeras referencias y la voz `1_B2020` se pueden recuperar de
[los datos del Servant](../assets/reference/uolga_nice_servant.json).

La v7 mostraba un láser y un anillo de espirales inventados. Al revisar las dos grabaciones,
se rehízo la escena justo antes del lanzamiento. U-Olga flota a la derecha con ambos brazos
hacia delante. A la izquierda se ve un sol rojo anaranjado casi tan alto como ella. El borde
dorado llega a la mano extendida. El pelo y la capa vuelan hacia la derecha sobre las ruinas.

Claude corrigió la descripción de los cuernos y del segundo brazo en escorzo antes de generar.
En el primer PNG faltaba un dedo en la mano del primer plano. Para el retoque se adjuntó solo
ese PNG y se pidió a Claude añadir el dedo medio entre el índice y el anular, conservando la
otra mano, el gesto, el rostro, la esfera, el fondo y el encuadre. Se volvió a revisar la imagen.

**Final aprobada el 15 de diciembre de 2026** · `Llamarada-Solar.png` · 1438 × 1094 px.
El original se conserva en la carpeta de arte `U-Olga/Finales/`, fuera del paquete.
SHA-256 del PNG aprobado `87b3ebfc33c0de0649cae01a028fb77e2dd7fd26a86114bd6d858e0f2b714557`.

## 5. Cómo se enviaron las imágenes a Claude Code

Con Claude Code autenticado, trabajar en una carpeta de producción fuera del repositorio.
Guardar el pedido de la sección 2 en `pedido.txt` y preparar los PNG en el orden indicado.
Usar una carpeta distinta por intento para conservar la consulta y la respuesta anteriores.
Este ejemplo usa cuatro archivos. Para un retoque, cambiar el pedido y pasar solo el PNG a editar.
La consulta incluye las imágenes como datos, sin dar a Claude acceso a herramientas del proyecto.

```bash
set -e
python3 - rostro.png cuerpo.png accion.png segunda-toma.png > consulta.jsonl <<'PY'
import base64, json, sys
from pathlib import Path

parts = [{"type": "text", "text": Path("pedido.txt").read_text(encoding="utf-8")}]
for filename in sys.argv[1:]:
    data = base64.b64encode(Path(filename).read_bytes()).decode("ascii")
    parts.append({"type": "image", "source": {
        "type": "base64", "media_type": "image/png", "data": data
    }})
print(json.dumps({"type": "user", "message": {"role": "user", "content": parts}}))
PY

claude -p --safe-mode --no-session-persistence --strict-mcp-config --tools "" \
  --input-format stream-json --output-format stream-json --verbose \
  < consulta.jsonl > respuesta.jsonl

python3 - <<'PY'
import json
from pathlib import Path

last = json.loads(Path("respuesta.jsonl").read_text(encoding="utf-8").splitlines()[-1])
if last["type"] != "result" or last["is_error"]:
    raise SystemExit("La consulta a Claude no terminó correctamente.")
reply = json.loads(last["result"])
for key in ("diagnostico", "direccion"):
    if key in reply:
        print(reply[key])
print(reply["prompt"])
PY
```

En los retoques se puede pedir a Claude que devuelva solo el campo `prompt`.
Revisar el texto y enviar únicamente ese campo con las imágenes a ChatGPT Images. Mantener los
archivos de sesión, las respuestas en bruto y las variantes descartadas fuera del repositorio.
