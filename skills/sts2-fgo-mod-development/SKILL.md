---
name: sts2-fgo-mod-development
description: Implementar, depurar, revisar y empaquetar los mods FGO de este monorepo de Slay the Spire 2. Usar para C#, FGOCore, assets, escenas, localización y compatibilidad MAIN/BETA. Para cambiar la identidad o el balance del personaje, usar sts2-deckbuilder-design.
---

# Desarrollo de mods StS2 FGO

Implementar el comportamiento pedido contra el contrato real del juego, preservando IDs, saves,
determinismo cooperativo y compatibilidad de los artefactos afectados.

## Retomar y delimitar

1. Leer `AGENTS.md`, la entrada reciente de `docs/STATUS.md`, las decisiones aplicables de
   `docs/DECISIONS.md` y los hallazgos relevantes de `docs/FINDINGS.md`. Ampliar la lectura cuando
   el cambio lo requiera; un registro histórico no demuestra el estado del árbol actual.
2. Identificar el mod, los archivos y el comportamiento esperado en `docs/DESIGN-<PERSONAJE>.md`.
   Revisar `git status --short`, cambios staged/unstaged y archivos nuevos antes de escribir.
3. Las instrucciones del usuario y las decisiones aprobadas delimitan el trabajo. El diseño
   vigente define el comportamiento esperado; el código y los assemblies identificados prueban
   hechos técnicos. Señalar contradicciones; un informe de revisión no revoca una decisión.
4. Resolver elecciones rutinarias dentro del alcance autorizado. Preguntar sólo por información
   o decisiones que cambien el resultado y no puedan deducirse. No volver a pedir autorización
   por una acción ya autorizada ni reabrir un diseño cerrado para corregir un bug.

## Elegir el procedimiento

| Trabajo | Referencia que leer |
|---|---|
| Compilar, empaquetar o verificar compatibilidad | [Entorno y validación](references/project-guardrails.md) |
| Bug, review o corrección de hallazgos | [Review y diagnóstico](references/review-and-debugging.md) y `docs/CODEX-REVIEW.md` |
| Arte, escenas o animaciones | [Arte y producción](references/art-workflow.md) y las secciones pertinentes de `docs/WORKFLOW-FGO.md` |
| Trabajo grande, colaboración o sesión interrumpida | [Coordinación y recuperación](references/collaboration.md) |
| Cambio de reglas, pool o balance | Skill `sts2-deckbuilder-design`; conservar decisiones ya aceptadas |

Las rutas `docs/` y `tools/` se resuelven desde la raíz del monorepo. Estas skills se mantienen en
`skills/` del repo; las instalaciones son copias completas, no fuentes independientes. Tras editarlas,
comprobar/sincronizar con `python tools/sync_fgo_skills.py` (por defecto sólo comprueba; `--apply` copia).

## Contratos que preservar

- No renombrar IDs persistentes de mods, cartas, poderes o reliquias con saves activos.
- Comprobar si cada hook devuelve un delta o un valor absoluto. Los hooks de preview `Modify*`
  calculan sin consumir recursos ni mutar estado; confirmar consumo en el hook de resolución.
- Usar el RNG sincronizado para simulación compartida; `PlayerRng.Rewards` sólo en decisiones
  locales donde el contrato lo admita. Propagar el `PlayerChoiceContext` disponible.
- Usar `FgoCombatState`, powers apropiados o `[SavedProperty]` según el ciclo de vida del dato.
  Verificar cuándo se escribe, lee y limpia; no aplicar un reset genérico a todos los contadores.
- Cargar recursos pesados mediante `FormVisuals`: forma visible por personaje, alternativas bajo
  demanda, caches acotadas y limpieza al salir del combate.
- `PowerVar<T>` lleva nombre explícito; cartas manifestadas/no drafteables usan `CardRarity.Event`.
  Verificar rutas VFX y escribir `.tscn`/`.tres` en UTF-8 sin BOM.
- Una modificación de API pública de FGOCore exige preparar FGOCore y todos sus consumidores
  en el mismo lote. Descubrirlos en los proyectos/manifiestos actuales, sin cantidades fijas.

## Localización y cierre

Mantener archivos, claves y variables en `eng`, `esp`, `zhs`, `kor` y `rus`. `esp` es español
latino. Preservar traducciones existentes; usar fallback inglés sólo donde esté documentado para
ese mod, indicando qué queda sin traducir. Los powers requieren `description` y `smartDescription`.
Usar los auditores reales de SimpleLoc y paridad del repo.

Verificar según el cambio y declarar exactamente qué demuestra cada resultado. Un build no
confirma combate, cooperativo ni apariencia. Reutilizar evidencia del mismo estado; repetir checks
cuando nuevos cambios, fallos o dudas la invaliden. Actualizar el estado con pendientes concretos.

Build/publish local van a staging. Steam, SteamCMD y Workshop requieren pedido explícito del
usuario; visibilidad pública no autoriza un upload. Ver [entorno y validación](references/project-guardrails.md).
