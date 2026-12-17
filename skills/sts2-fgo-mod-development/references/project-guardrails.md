# Entorno y validación

## Identificar referencias antes de compilar

- Leer `Sts2Compatibility.props`, el csproj afectado y sus imports (`Sts2PathDiscovery.props`,
  `Directory.Build.props` si existe). Identificar target, DLL resuelta, versión, SDK y exportador.
- Enumerar proyectos de gameplay desde csproj/manifiestos; contrastar con las listas de
  `tools/build_compat_matrix.ps1` y auditores. La carpeta Tiamat no se llama como su proyecto.
- `decompiled/` y `.compat/` pueden ser enlaces a otro disco o a otra versión. Verificar destino,
  legibilidad y procedencia. No asumir que `decompiled/` significa MAIN ni que `Sts2TargetBranch=main`
  garantiza una referencia MAIN si falta su fixture.
- Con DecompilerServer disponible, usar `decompiler-mcp` para identificar assemblies y contratos.
  Si no está expuesto, usar el decompilado identificado o descubrir herramientas locales. Instalar
  una skill no conecta su servidor. Falta de runtime limita la verificación, no toda investigación.
- La instalación Linux y los comandos de `ilspycmd` están en `docs/TOOLCHAIN-LINUX.md`. Las
  referencias de compilación locales viven bajo `~/.local/share/sts2-compat/`; verificar los enlaces
  del repo y `decompilation-source.json` antes de reutilizarlas. No cambiar MAIN por BETA para
  ocultar la ausencia de un fixture. Los caches opcionales de arte pueden seguir en otro disco.
- Descubrir el log del usuario: en Windows `%APPDATA%/SlayTheSpire2/logs/godot.log`; en Linux buscar
  el `user://` de la instalación real bajo el directorio de datos de Godot o el prefijo Proton.
  Registrar fecha, versión y mods del log para no atribuirle un fallo actual a un archivo viejo.

Se pueden consultar propiedades sin compilar, por ejemplo desde la raíz:

```bash
dotnet msbuild FGOCore/FGOCore.csproj -p:Sts2TargetBranch=main -getProperty:Sts2Path,Sts2DataDir,GodotPath,StagingPath,DeployDir,DeployToGame
```

La salida es evidencia de rutas resueltas; todavía hay que comprobar la versión de las DLL.
Contrastar procedencia y `release_info.json`: `FileVersion` por sí sola puede ser igual entre ramas.
Si falta MAIN, informar verificación MAIN pendiente. Un build BETA sólo demuestra ese target.

## Evidencia por tipo de cambio

| Cambio | Verificación proporcional |
|---|---|
| Documentación/skills | Referencias, consistencia, validador de skills y casos de comportamiento si cambia el flujo |
| C# de personaje | Build Release del proyecto afectado; FGOCore primero si se modificó o falta su DLL compatible |
| FGOCore interno | Build core, consumidores afectados y prueba del contrato cambiado |
| API pública de FGOCore | Core y todos los consumidores actuales en el mismo lote; sonda de enlace entre ramas |
| Localización | `pwsh -NoProfile -File tools/audit_localization_parity.ps1` y `tools/audit_simpleloc.ps1`; publish/PCK para que el juego reciba el texto |
| Imágenes/escenas | Auditor pertinente, publish Release del mod y contenido del PCK inspeccionado |
| Contexto de elecciones | `dotnet run --project tools/choice_context_audit/ChoiceContextAudit.csproj -- .` |
| VFX | `pwsh -NoProfile -File tools/audit_vfx_paths.ps1` |
| Compatibilidad transversal | `pwsh -NoProfile -File tools/build_compat_matrix.ps1`; MAIN→MAIN, MAIN→BETA, BETA→BETA según fixtures disponibles |
| Combate/cooperativo/visual | Escenario en juego y log posterior, o limitación explícita si no puede ejecutarse |

Paridad y SimpleLoc aceptan `-Roots <mod>/<mod>/localization` para acotar el análisis. Ejecutar
SimpleLoc con `pwsh -NoProfile -File tools/audit_simpleloc.ps1` y leer su contador: exit 0 no
demuestra cero ambigüedades. No reescribir traducciones ajenas para corregir una errata en un idioma.

`tools/audit_vanilla_contracts.ps1` comprueba consumidores cerrados del juego y referencias dinámicas;
la matriz lo ejecuta. Para assets en Linux usar `tools/py/audit_asset_coverage.py` y
`tools/py/audit_card_identity.py`; comprobar su cobertura al agregar personajes.

`pwsh -NoProfile -File tools/audit_pck_packages.ps1` revisa staging completo por defecto: manifiestos
internos, DLL embebidas y localización del evento de FGOCore contra fuente. Admite `-Mods` para
seleccionar los paquetes afectados y `-StagingPath` para una salida aislada. Un resultado acotado
no aprueba el resto del lote; no regenerar mods ajenos para esconder un fallo de staging.

Conservar comandos, exit codes, alcance y versión de las referencias. No filtrar el build de manera
que se pierda su exit code. Separar advertencias conocidas de errores; un export con advertencia sólo
se acepta tras comprobar que produjo un PCK nuevo con los recursos esperados.

## Staging y publicación

- `dotnet build` copia código/manifiesto a `dist/<Id>/`; `dotnet publish -c Release` además exporta
  los recursos del mod. Documentación o scripts que no forman parte del paquete no requieren publish.
- Confirmar `DeployDir` y que no esté habilitado `DeployToGame` antes de una operación de staging.
- No redistribuir BaseLib/RitsuLib dentro del mod ni copiar FGOCore.dll dentro de cada personaje.
- Instalar al juego sólo para playtest autorizado mediante `tools/install-mod.ps1`, evitando un
  ID instalado localmente y suscrito al mismo tiempo.
- No ejecutar Steam/SteamCMD/Workshop sin pedido explícito. Conservar autorizaciones existentes
  para la acción concreta; no inferirlas de un destino público ni de una sesión histórica.
