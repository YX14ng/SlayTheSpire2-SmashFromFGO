# Coordinación y recuperación

## Cuándo repartir trabajo

Resolver localmente cambios pequeños. Para un pool completo o un cierre transversal, este flujo
solicita subagentes de lectura independientes cuando haya herramientas y capacidad; la escritura
se reparte sólo en archivos o checkouts separados. Si no se dispone de colaboración, hacer las
pasadas secuencialmente y declarar que no hubo revisión independiente.

Usar el modelo y esfuerzo elegidos por el usuario. Describir roles por tarea, sin fijar nombres
históricos de modelos. Cambiar modelos sólo por instrucción o configuración aplicable. Ajustar la
cantidad de trabajos al límite expuesto por la sesión, contando al coordinador; no fijar un número
universal de agentes ni encadenar delegaciones recursivas.

## Contrato por tarea

Dar a cada trabajador: objetivo, raíz del repo, archivos permitidos, entrada/diseño vigente,
criterio de finalización y formato de resultado. El revisor recibe el diff y evidencia primaria;
el informe del autor puede ayudar en la re-verificación, pero no reemplaza inspeccionar el código.

- Lectores: no editan, compilan ni publican salvo encargo específico.
- Escritores: archivos exclusivos; el integrador posee archivos compartidos, localización final,
  compilación y staging. Definir contratos compartidos antes de escribir consumidores.
- Reservar un único escritor para `STATUS`, manifiestos y archivos de estado. No correr builds
  simultáneos que compartan `obj`, `bin` o staging.
- No pedir decisiones rutinarias al usuario cuando ya existe criterio aprobado.

## Usar el host disponible

En Codex con herramientas de colaboración: `spawn_agent` inicia tareas acotadas; `send_message`
comunica correcciones; `followup_task` retoma un agente existente; `wait_agent` espera novedades;
`interrupt_agent` detiene una tarea. Usar sólo las interfaces realmente expuestas y sus schemas.
El coordinador sigue con trabajo independiente mientras espera y comunica avances.

Los JavaScript bajo `.claude/workflows/` y los scripts guardados en sesiones antiguas necesitan el
host Workflow de Claude. Son referencias históricas de roles/escenarios, no ejecutables de Codex.
No simular `agent`, `parallel`, `phase` ni `resumeFromRunId` ni asumir una caché de resultados común.

## Resultados y checkpoints

Cada resultado contiene: `estado` (completo/incompleto/falló), alcance cubierto, archivos
producidos, hallazgos/decisiones, comandos y resultados, referencias del motor y pendientes.
Un resultado nulo, una excepción o un agente terminado por cuota no equivalen a éxito.

Antes de integrar, comprobar que llegaron todos los trabajos necesarios y leer sus resultados.
Si falta uno, continuar lo independiente y completar/reasignar esa parte; no aprobar cobertura
parcial como revisión completa. Un rechazo de hallazgo lleva evidencia y motivo.

Tras una interrupción, inventariar archivos y cambios existentes, identificar el último checkpoint
y comparar sus entradas con el árbol actual. Registrar base Git, paths nuevos y una huella de los
archivos relevantes cuando haga falta detectar modificaciones sin commit. Invalidar resultados
cuyos inputs hayan cambiado; recuperar sólo el trabajo que siga siendo válido.

Guardar estado técnico duradero en los docs habituales del proyecto. Logs de ejecución, prompts,
backups y resultados de pruebas de skills van fuera del repo. El cierre distingue implementación,
review, build, paquete y runtime; cada pendiente identifica la siguiente acción concreta.
