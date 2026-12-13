# Art director: game plan

Status: draft, waiting on Terrence's approval. Nothing gets built until it's approved.
Sources: docs/lean-gdd.md (the source of truth), docs/agent-instructions.md section 4, docs/game-design.md Part 4.

## Goal
Get Chapter 1's neighbourhood run to final art on the iPhone 15 at 60 fps with no code changes, and prove the pipeline (Higgsfield Nano Banana -> Tripo -> Blender -> EEVEE sprites -> TexturePacker -> Unity) so the other four chapters can follow it. Greybox stays in place until each asset is ready.

## Who does what
| I write (no approval needed to draft) | Terrence does by hand |
|---|---|
| docs/art-tracker.md, filled from both GDDs and kept current | Runs Higgsfield with Nano Banana only (the connector here is read-only, so I can't generate) |
| Higgsfield prompts for each asset, ready to paste, plus a reject checklist | Picks or rejects concepts and approves each zone |
| Asset briefs: silhouette, size in px, colours, hitbox note, naming | Generates base models in Tripo from the approved concepts |
| Style guide sheet (Gerald's proportions, lighting, palette, outlines) | Blender: cleanup, retopo, textures, rig, one collection per item |
| Naming rules, sprite sizes and pixels-per-unit spec | Runs renders and TexturePacker (or runs my scripts, see Q5) |
| Parallax layer split per zone | Tests on the iPhone and signs off |
| A Blender render-setup checklist, and optionally scripts (Q5) | |

## Steps in order
1. **Fill the tracker.** Add every asset named in lean-gdd.md and game-design.md, with first-playable assets marked.
   Done when every asset the first playable needs (list below) has a row, and the rest are listed at Concept.
2. **Spec sheet.** Naming rules, PPU, sprite sizes, pivots, sorting layers and atlas limits (proposal below), agreed with the game script writer's art slots.
   Done when Terrence and the game script writer approve it.
3. **Style guide v1.** Gerald's proportions, a single key light setup (direction, colour, rim), the toon or soft shading choice, outline weight, a value range per parallax depth, and a master palette.
   Done when Terrence approves it from a single key frame.
4. **Chapter 1 zone concept.** Mood board, palette, one key frame and the parallax split for the neighbourhood (street market and downtown come later).
   Done when Terrence approves it. Zones 2 to 5 follow after first playable (see Q3).
5. **Gerald pipeline test.** Gerald concept -> Tripo -> Blender cleanup -> rig -> a 12-frame run rendered to transparent PNGs -> atlas -> Unity.
   Done when the run cycle plays in the build in place of the greybox box. This is the GDD's gate: no other final art goes in until it passes.
6. **Chapter 1 neighbourhood kit.** Modular building pieces (neutral tones for tinting), 128 px ground tiles, sign decals, parallax layers.
   Done when one chunk scrolls with final art and no seams.
7. **Mob, then items.** The mob runner, then trash can, delivery rider, clothesline, banana, peel, espresso and trash can lid.
   Done when each passes the silhouette check: a 50%-size greyscale render on the phone reads at full run speed.
8. **Swap test.** All Chapter 1 neighbourhood greybox replaced.
   Done when QA passes it at 60 fps on the iPhone with no code changes.
9. **After first playable:** zones 2 to 5, Wall Street Broker, Zookeeper, mini-bosses, costumes, then UI art.

## First-playable art order
1. Gerald base: concept, model, rig, run cycle (pipeline test)
2. Chapter 1 neighbourhood: ground tile, 2 or 3 building modules, far, mid and near background layers
3. Mob runner: one body plus 2 or 3 tint or head variants (game-design.md: reused sprites, few on screen)
4. Obstacles: obstacle_neighbourhood_trashcan, obstacle_neighbourhood_delivery_rider, obstacle_neighbourhood_clothesline
5. Pickups: consumable_banana, consumable_banana_peel, consumable_espresso, throwable_trash_can_lid
6. Default costume: costume_work_shirt_tie_lanyard (work clothes, per game-design.md)
7. UI art for the HUD banana icon, the throw button and the button-mash prompt (layouts belong to the UI designer)

## Proposed spec (for approval)
- **Naming:** `type_context_name`, all lowercase with underscores. Types: `char_`, `costume_`, `boss_`, `mob_`, `tile_`, `bldg_`, `bg_`, `obstacle_`, `throwable_`, `consumable_`, `vehicle_`, `fx_`, `ui_`. Frames: `char_gerald_run_00.png` to `_11`. Atlases: `atlas_ch1_environment`, `atlas_gerald_base`, `atlas_costume_<item>`.
- **Reference resolution:** 1920x1080 landscape, scaled to fit the iPhone 15 (2556x1179).
- **Pixels per unit:** 128, so 1 unit = 1 ground tile = 128 px. Camera ortho size about 4.2.
- **Sprite heights at 1080p:** Gerald running about 256 px (2 units, roughly a quarter of the screen); mob about 240 px; Wall Street Broker about 384 px; obstacles 128 to 256 px; pickups 96 px; throwables 64 to 96 px.
- **Render:** EEVEE, orthographic side camera, one saved light rig, transparent film. Pivot at the feet, bottom centre. Size conflict: lean-gdd says render at in-game size, game-design.md says render at 2 to 3x and scale down. I'd go with the lean GDD (see Q4).
- **Atlases:** 2048x2048 maximum, ASTC 6x6, one atlas per zone plus one per character or costume item.
- **Parallax split (neighbourhood):** sky (static, 0.0), far skyline (0.1), mid apartments (0.3), near street back wall and stoops (0.6), gameplay layer (1.0), foreground (1.3, lampposts and hanging wires, kept sparse so it never hides obstacles). Merge far and mid where they read as one, per the GDD's 3 or 4 real layers.
- **Look:** Ori-style depth with lighting and fog baked in. Distant layers are lighter, bluer and softer. The gameplay layer is the highest-contrast, most saturated layer, so obstacles and pickups pop.

## What I need from other agents
- **Game script writer:** the art slot spec (pivot, sorting layers, collider sizes per obstacle) and the animation state names. Needed before step 2.
- **Algorithm designer:** Chapter 1 obstacle dimensions (jump and slide clearances) so the art matches the hitboxes.
- **Animator:** agreement that the animator owns animation and I own the rig handoff and render settings. Its frame counts per state.
- **VFX artist:** a shared sprite-vs-particle list. I track sprite effects in the tracker's Effects table.
- **UI designer:** the list of UI art it needs, to track under UI art.
- **GDD writer and storyboard writer:** the final throwables list, mini-bosses, bosses for chapters 3 and 4, and the v1 costume list, so I can add tracker rows.

## Questions for Terrence
1. **Who runs Higgsfield and Tripo?** Suggested: you run them from my pasted prompts. The connector here is read-only, so I can't generate.
2. **Gerald's run pose: four-legged gorilla run or upright?** Suggested: four-legged knuckle run for running, upright for jump and throw. It reads as "gorilla" at small sizes.
3. **Concept all five zones now, or Chapter 1 only?** The instructions ask for all five first. Suggested: Chapter 1 now; zones 2 to 5 as lightweight mood boards after first playable.
4. **Render at in-game size (lean GDD) or at 2 to 3x then downscale (game-design.md)?** Suggested: 2x then downscale for cleaner fur edges. Since the lean GDD is the source of truth, this needs your OK.
5. **Should I write Blender Python render scripts and a TexturePacker CLI config, or only checklists?** Suggested: scripts, which cut your hand work to "open file, run".
6. **Shading: toon outlines or soft painted?** Suggested: soft shading with a thin dark outline on gameplay-layer sprites only, for readability.
7. **Default costume for v1?** Suggested: short-sleeve shirt, tie and lanyard (game-design.md), modelled as separate pieces on Gerald's rig.
8. **Pixels per unit 128 and Gerald about 256 px tall at 1080p?** Suggested: yes. Confirm before the game script writer locks the camera.
