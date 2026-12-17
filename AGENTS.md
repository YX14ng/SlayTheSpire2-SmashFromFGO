# AGENTS.md

Guidance for Codex (and other agents) working in this repository.

> **Reviewing code / hunting bugs?** Read **[docs/CODEX-REVIEW.md](docs/CODEX-REVIEW.md)** first —
> it's the self-contained bug-hunt brief (architecture, build, the recurring bug-classes, hotspots,
> method, output format).
>
> For the full project guide see **[CLAUDE.md](CLAUDE.md)** and the high-density docs in `docs/`
> (read `docs/STATUS.md` → `docs/DECISIONS.md` → `docs/FINDINGS.md` first).

## Project

A **multi-mod monorepo** of Fate/Grand Order character mods for **Slay the Spire 2** (Early Access,
Godot 4 / C#): one shared mechanics library **`FGOCore/`** + **13 character mods** (Mash, Morgan,
Artoria Caster, Mordred, Gilgamesh, Okita, Oberon, Siegfried, Tiamat, Kagetora/Kenshin, Shuten,
Astolfo and U-Olga).
("Smash" in the repo name is a pun on Mash, the first character — no FGO Servant is named Smash.)
Each top-level folder with a `*.csproj` is an independent mod. All gameplay mods depend on BaseLib
+ RitsuLib; characters additionally depend on FGOCore.

- Targets **MAIN v0.111.1 and BETA v0.115.0**, requiring **BaseLib 3.4.10+** and
  **RitsuLib 0.6.23+**. `Sts2Compatibility.props` pins the versions and reference paths for
  each branch. `docs/STATUS.md` records verification and Workshop releases.
- `decompiled/` contains game source for checking hooks/VFX/base classes; verify its version and
  symlink target first. Use the branch-specific decompilation under `.compat/` for comparisons.
- The user communicates in Spanish — **respond in Spanish**. Card/mechanic names are authored in
  Spanish with English, Simplified-Chinese, Korean and Russian localization.

See [docs/MODDING.md](docs/MODDING.md) (toolchain, mod format, BaseLib API),
[docs/WORKFLOW-FGO.md](docs/WORKFLOW-FGO.md) (the playbook + gotcha table), and
`docs/DESIGN-<NAME>.md` (per-character mechanics).

Project-specific agent workflows live in
[`skills/sts2-fgo-mod-development/`](skills/sts2-fgo-mod-development/) and
[`skills/sts2-deckbuilder-design/`](skills/sts2-deckbuilder-design/). Use the first for code,
assets, debugging and validation; use the second before creating or rebalancing a character pool.
The repo copies are canonical; `python tools/sync_fgo_skills.py` checks installed copies and
`--apply` synchronizes them. Use `docs/WORKFLOW-FGO.md` §8 for coordination and recovery. Preserve
user decisions; reviews provide evidence, not authority to redesign. Include new files and staged/
unstaged changes when reviewing uncommitted work. Keep session/evaluation artifacts outside the repo.

## Key facts

- StS2 runs on **MegaDot** (Mega Crit's Godot 4 fork). A gameplay mod = `<Id>.json` (manifest) +
  `<Id>.dll` + `<Id>.pck`; a DLL-only companion can declare `has_pck: false`. Framework = **BaseLib** (`CustomCharacterModel`/`CustomCardModel`/
  `CustomRelicModel`, custom keywords, localization, automatic ID prefixing —
  https://alchyr.github.io/BaseLib-Wiki/).
- Discover the current game install and resolved references from project imports/properties;
  historical Windows paths may not apply on this machine. BaseLib + ModConfig use Workshop.
- A manifest **`id` never changes** once chosen — it determines loaded filenames and the model-id
  prefix. Model/power IDs must never be renamed while saves are active.

## Build & deploy

- Requires **.NET 9 SDK** and a **MegaDot 4.5.1** export binary. Machine-local paths live in each
  project's `Directory.Build.props` (gitignored); `Sts2PathDiscovery.props` autodetects. No `.sln`.
- **Build/publish go to the repo staging `dist/<Id>/`, never the game folder.** `dotnet build`
  copies dll/json; `dotnet publish -c Release` also runs MegaDot `--export-pack` for the `.pck`
  (required for any non-code change in mods with assets). Build `FGOCore` first.
- **Publish-all-together**: an FGOCore API change requires rebuilding every character dll in the same
  batch, or the game throws `MissingMethodException`/`ReflectionTypeLoadException` and silently skips
  the mod.
- Real deploy = **Steam Workshop** (`tools/workshop_upload.ps1`). Install locally only for playtest
  (`tools/install-mod.ps1`); never have the same id installed locally AND subscribed (duplicate id →
  crash). All FGO items target **public visibility**, but visibility is not permission to upload:
  never invoke Steam/SteamCMD unless the user explicitly requests it. Diagnose a non-loading mod
  from the current game log; see the skill's environment reference for Windows/Linux discovery.
