# Art tracker

Owned by the **art-director** agent. The single running list of every art asset in Gerald.
2026-12-14: Endless scenery rows added from docs/art/endless-scenery-plan.md. Characters, costumes, bosses, mob and Crazy Ape zones still to be filled from the GDDs.

Stages, in order: (Planned →) Concept → Approved → Base model (Tripo) → Cleaned up in Blender → Textured → Rigged → Animated → Rendered to sprites → Packed into atlas → In game → QA passed. "Planned" = specced in a plan, no concept yet.

Naming: lowercase with underscores by type, such as `costume_rmv_shirt`, `boss_wall_street_broker`, `tile_neighbourhood_trashcan`. Types: `char_ costume_ boss_ mob_ tile_ bldg_ bg_ prop_ obstacle_ throwable_ consumable_ vehicle_ fx_ ui_`.
Chapter column: "Endless" = Endless mode only; "Shared" = Endless and Crazy Ape. FP = needed for the first playable.

## Characters

| Asset name | Chapter | Stage | Owner | Notes | Last updated |
|---|---|---|---|---|---|

## Costumes

| Asset name | Chapter | Stage | Owner | Notes | Last updated |
|---|---|---|---|---|---|

## Bosses

| Asset name | Chapter | Stage | Owner | Notes | Last updated |
|---|---|---|---|---|---|

## Enemies and mob

| Asset name | Chapter | Stage | Owner | Notes | Last updated |
|---|---|---|---|---|---|

## Buildings and tiles

| Asset name | Chapter | Stage | Owner | Notes | Last updated |
|---|---|---|---|---|---|
| concept_endless_mood_a / _b / _c | Endless | Planned | art-director (Higgsfield Nano Banana) | FP. Setting options A/B/C; prompts in scenery plan §8 | 2026-12-14 |
| concept_endless_time_of_day_strip | Endless | Planned | art-director (Higgsfield Nano Banana) | FP. Morning → night, same framing | 2026-12-14 |
| bg_endless_sky_morning / _noon / _afternoon / _golden / _dusk / _night | Endless | Planned | art-director | FP (morning first). Gradient 64×288 at 32 PPU, camera-locked, factor 0.0 | 2026-12-14 |
| bg_endless_sky_clouds_a | Endless | Planned | art-director / Terrence | 1024×128 cloud strip | 2026-12-14 |
| bg_endless_far_skyline_a / _b | Endless | Planned | Terrence (Blender) | FP. 32 m tiles, 2048×352 at 64 PPU, factor 0.1, baked haze | 2026-12-14 |
| bldg_endless_mid_base_{cafe,deli,laundromat,lobby,shuttered,bodega}_{3,4,6}m | Endless | Planned | Terrence (Blender; Claude blockout script) | FP: 3 bases. Ground-floor shops, 2.2 m tall, 96 PPU, factor 0.3 | 2026-12-14 |
| bldg_endless_mid_storey_{brick,stone,glass}_{3,4,6}m (+ `_lit`) | Endless | Planned | Terrence (Blender; Claude blockout script) | FP: brick + stone. 1.6 m, tintable neutral; `_lit` night overlay | 2026-12-14 |
| bldg_endless_mid_cap_{cornice,watertower,setback}_{3,4,6}m | Endless | Planned | Terrence (Blender) | FP: cornice + watertower | 2026-12-14 |
| bldg_endless_mid_gap_crossstreet_6m / _lot_4m | Endless | Planned | Terrence (Blender) | FP: cross street | 2026-12-14 |
| bldg_endless_mid_viaduct_8m | Endless | Planned | Terrence (Blender) | Elevated track deck at y 5.2-6.4; after FP | 2026-12-14 |
| bldg_endless_decal_awning_{a,b,c} | Endless | Planned | art-director / Terrence | Tintable | 2026-12-14 |
| bldg_endless_decal_sign_{cup,croissant,scissors,shirt,key,shoe,book,plant} | Endless | Planned | art-director (Nano Banana pictograms) | Pictograms only, no text or brands | 2026-12-14 |
| bldg_endless_decal_{fire_escape_a,b,c, ac_unit, window_blinds, window_plant} | Endless | Planned | Terrence (Blender) | | 2026-12-14 |
| bg_endless_near_strip_a / _b | Endless | Planned | Terrence (Blender) | FP. 8 m, 1024×109 at 128 PPU, factor 0.6 (far kerb + median) | 2026-12-14 |
| tile_endless_sidewalk_a / _b / _c | Endless | Planned | Terrence (Blender; Claude blockout script) | FP. 4 m, 512×268, plain / cracked / cellar grate, joints on edges | 2026-12-14 |
| tile_endless_kerb | Endless | Planned | Terrence (Blender) | FP. Front face strip | 2026-12-14 |
| tile_endless_underground | Endless | Planned | Terrence (Blender) | FP. Dark low-contrast fill below y -0.6 | 2026-12-14 |

## Props and obstacles

| Asset name | Chapter | Stage | Owner | Notes | Last updated |
|---|---|---|---|---|---|
| obstacle_street_trashcan_spilled | Shared | Planned | Terrence (Tripo + Blender) | FP. balance id trashCanSpilled, 1.0 × 0.8 m, 144×120 | 2026-12-14 |
| obstacle_street_trash_pile | Shared | Planned | Terrence (Tripo + Blender) | FP. trashPile, 1.3 × 1.0 m, 184×144 | 2026-12-14 |
| obstacle_street_chalkboard_sign | Shared | Planned | Terrence (Tripo + Blender) | FP. chalkboardSign, 0.6 × 1.2 m, 96×168 | 2026-12-14 |
| obstacle_street_clothesline | Shared | Planned | Terrence (Blender) | FP. clothesline, 0.8 wide, blocks 1.1-4.5 m, 112×448, two-tier laundry | 2026-12-14 |
| obstacle_street_manhole_open | Shared | Planned | Terrence (Blender) | FP. manhole, 1.4 × 0.05 m, cut-away shaft to y -0.75, 192×112 | 2026-12-14 |
| obstacle_street_delivery_rider | Shared | Planned | Terrence (Tripo + Blender), animator | FP. deliveryRider, 1.7 × 1.3 m, 232×184, 6-frame pedal loop. Height conflict: plan Q2 | 2026-12-14 |
| obstacle_street_pigeon | Shared | Planned | Terrence (Tripo + Blender), animator | FP. 0.7 × 0.45 m hitbox, 112×80, 4-frame flap | 2026-12-14 |
| prop_street_trashcan_lidded | Shared | Planned | Terrence (same Tripo model as spilled can) | FP. Lid source, 0.6 × 1.0 m, 96×144; back-sliver placement (plan Q3) | 2026-12-14 |
| prop_street_trashcan_lid_leaning | Shared | Planned | Terrence | Manhole lid leaning on back sliver (manhole dressing) | 2026-12-14 |
| prop_street_clothesline_post | Shared | Planned | Terrence (Blender) | FP. Back-sliver post, non-colliding | 2026-12-14 |
| prop_street_hydrant | Shared | Planned | Terrence (Blender) | FP. Back sliver, desaturated, no outline | 2026-12-14 |
| prop_street_{bollard, newspaper_box, tree_pit, bike_rack, planter, cellar_doors, puddle, lamp_post} | Shared | Planned | Terrence (Blender) | FP: lamp_post + newspaper_box + tree_pit. Non-colliding | 2026-12-14 |
| prop_endless_near_{tree_a, tree_b, bus_shelter, median_planter, lamp, fire_alarm_post} | Endless | Planned | Terrence (Blender) | FP: tree_a + lamp. Factor 0.6 | 2026-12-14 |
| prop_endless_fg_{railing_top, cellar_edge, overhead_wire, awning_edge} | Endless | Planned | Terrence (Blender) | Factor 1.25; only y < -0.3 or y > 5.8 | 2026-12-14 |

## Throwables

| Asset name | Chapter | Stage | Owner | Notes | Last updated |
|---|---|---|---|---|---|
| throwable_trash_can_lid | Shared | Planned | Terrence (from trash can model) | FP. 0.8 × 0.7 m, 104×96, rotated in engine + smear variant | 2026-12-14 |

## Consumables

| Asset name | Chapter | Stage | Owner | Notes | Last updated |
|---|---|---|---|---|---|
| consumable_banana | Shared | Planned | Terrence (Tripo + Blender) | FP. 0.6 m, 80×80; only banana-yellow asset family | 2026-12-14 |
| consumable_banana_peel | Shared | Planned | Terrence | FP. 64×40, dropped behind Gerald | 2026-12-14 |
| consumable_espresso | Shared | Planned | Terrence (Tripo + Blender) | FP. 0.6 m, 80×80, air pickup at 2.6 m, warm glow | 2026-12-14 |

## Vehicles

| Asset name | Chapter | Stage | Owner | Notes | Last updated |
|---|---|---|---|---|---|
| vehicle_endless_el_train | Endless | Planned | Terrence (Blender) | Mid-layer train on the viaduct; after FP | 2026-12-14 |

## Effects

| Asset name | Chapter | Stage | Owner | Notes | Last updated |
|---|---|---|---|---|---|
| fx_street_manhole_steam | Shared | Planned | vfx-artist | Optional, low alpha, must not read as a collider | 2026-12-14 |
| fx_endless_streetlamp_pool | Endless | Planned | art-director / Terrence | Baked light pool sprite, fades in at dusk | 2026-12-14 |
| fx_street_lid_glint | Shared | Planned | vfx-artist | Glint on lidded cans so they read as pickups | 2026-12-14 |

## UI art

| Asset name | Chapter | Stage | Owner | Notes | Last updated |
|---|---|---|---|---|---|
| ui_marker_rider_bell | Shared | Planned | ui-designer (layout), art-director (art) | FP. Screen-edge warning 0.5 s before rider, 96×96 | 2026-12-14 |
| ui_marker_pigeon | Shared | Planned | ui-designer (layout), art-director (art) | FP. Tracking + lock states, 96×96 | 2026-12-14 |
