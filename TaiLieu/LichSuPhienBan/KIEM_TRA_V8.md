# V8 Pre-pack Static Validation

These are project/file-level checks only; Unity Play Mode was not available in this environment.

- [PASS] **Asset .meta coverage** — 0 file metas missing; 0 folder metas missing
- [PASS] **Unique asset GUIDs** — 136 metadata GUIDs; duplicates=0
- [PASS] **Critical sprite import metadata** — 7 resource sprites checked; dimensions and names match PNGs
- [PASS] **Script Resources.Load paths** — 14 literal load paths found; missing=[]
- [PASS] **Both scenes enabled in Build Settings** — Map 1 and Map 2 scene paths present
- [PASS] **Chest-to-Map-2 route retained** — chest still waits for all 3 math challenges; target scene retained
- [PASS] **Required Map 1 prefabs are in scene** — 11 named prefab overrides checked; missing=[]
- [PASS] **Walkable collider normalization** — named floor/bridge colliders reasserted as solid
- [PASS] **Quiz visual collision cleanup** — decorative station colliders disabled
- [PASS] **Station centering** — stage positions derived from actual floor collider centers
- [PASS] **Banner / question baseline** — banner aligned to top of paired beacons
- [PASS] **NPC dialogue trigger** — NPC remains active and scripted
- [PASS] **Chest visual alignment** — chest bottom aligns to final platform
- [PASS] **C# lexical delimiter check** — 20 C# files scanned; failures=[]
- [PASS] **Pause actions available** — resume, sound toggle, restart present

Unity Editor follow-up: open `Assets/Scenes/Level01_PirateIsland.unity`, wait for import/compilation, run Play Mode, exercise all three quiz stations and the chest-to-Map-2 flow, and confirm Console has no errors.
