# Review y diagnóstico de StS2 FGO

## Fijar qué se revisa

Deducir del pedido si se revisa un commit, una rama o trabajo sin commit. Preguntar sólo si hay
varios alcances plausibles que cambien sustancialmente la revisión.

- **Trabajo sin commit:** `git status --short`, `git diff HEAD` para el resultado neto tracked,
  `git diff --cached` y `git diff` para distinguir capas; `git ls-files --others --exclude-standard`
  y lectura explícita de los archivos nuevos. Un diff entre commits no cubre este caso.
- **Rama contra base:** resolver la base y su merge-base, comparar hasta HEAD; incluir WIP sólo
  cuando el alcance sea el árbol actual. Registrar por separado los archivos nuevos incluidos.
- **Commit concreto:** comparar contra su padre; en un merge especificar qué comparación responde
  al pedido. No mezclar silenciosamente cambios posteriores.

Leer `docs/CODEX-REVIEW.md`, las decisiones aplicables y el diseño del personaje. No hace falta
un issue tracker para usar `DESIGN-*.md` como especificación.

## Investigar y corregir

1. Para un fallo observado, leer el log actual y definir el escenario: carta, estado, turno,
   objetivo, jugadores y resultado esperado/observado. Para review estático, construir el escenario
   desde el diff y las llamadas reales.
2. Seguir el contrato en la versión correcta del motor y compararlo con un precedente funcional.
   Comprobar preview/resolución, orden y remoción de poderes, reentrancia, guardado y RNG.
3. Buscar la prueba más directa que distinga las hipótesis plausibles: repro en juego, cálculo
   aislado, probe, log o trazado de código. Probar una variable a la vez.
4. Si no hay runtime, continuar el análisis verificable. Separar defecto demostrado por código,
   hipótesis y prueba pendiente. No inventar un test de comportamiento que sólo repita el parche.
5. Corregir lo confirmado con un diff acotado dentro de lo autorizado. Agregar una regresión
   cuando exista una interfaz que reproduzca el defecto real; reutilizar auditores apropiados.
6. Si varios intentos fallan, revisar hipótesis y contrato antes de acumular parches. Pedir ayuda
   sólo por el dato externo que impide avanzar, continuando lo independiente.

## Resultado y revisión independiente

Entregar defectos accionables con archivo/línea, escenario, evidencia, impacto y confianza.
Distinguir desvíos de implementación de decisiones de balance intencionales. No imponer cambios
cosméticos, refactors ni una cantidad mínima de hallazgos.

Para un cierre amplio, usar [coordinación](collaboration.md): lectores de hooks/estado,
cooperativo/guardado y conformidad con diseño, con alcance explícito y revisión en solo lectura.
El integrador valida cada hallazgo antes de corregir. Re-verificar los cambios y sus interacciones;
si una lente no terminó, marcar cobertura incompleta en vez de cero hallazgos.

La evidencia de un agente se contrasta con el árbol final. Registrar también lo no revisado y las
pruebas que no pudieron ejecutarse. Un build verde no cierra por sí solo un bug de runtime.
