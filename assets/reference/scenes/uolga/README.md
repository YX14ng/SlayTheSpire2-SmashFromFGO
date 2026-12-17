# U-Olga: fuentes originales de las cartas

Estos archivos son entradas del pipeline de arte; no se empaquetan en el mod.
El catálogo `../../card_scene_sources.json` identifica cada archivo por SHA-256, URL de origen,
tipo y contexto. Las recetas viven en `../../ce/mapping_uolga_pool.csv`,
`../../ce/mapping_uolga_spine.csv` y `../../ce/mapping_uolga_choices.csv`.

- Historia: assets del cliente JP de FGO conservados por Atlas Academy. Los scripts citados
  sitúan los fondos e inserts en Nahui Mictlan o U-Summer.
- Vídeo `GsXNlGUYccg`: presentación del NP en el canal oficial de Fate/Grand Order.
- Vídeo `vt33RAQp9kE`: animaciones originales del juego grabadas por **bys Game ch**.
  La grabación es de ese autor; no se atribuye su canal a la cuenta oficial de FGO.

Los PNG de vídeo son fotogramas extraídos en el tiempo registrado. El pipeline recorta y
redimensiona; las filas con `backgroundAssetId` combinan un insert oficial con un fondo oficial.
No se usan redibujado, relleno generativo, fanart ni ampliación con IA.

Ver `docs/ART-AUDIT.md` y `tools/py/README.md` desde la raíz del repositorio para reconstruir y
validar la selección. Conservar el catálogo y los originales juntos.
