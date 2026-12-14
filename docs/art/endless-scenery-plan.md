# Endless scenery plan

Owner: art-director · 2026-12-14 · Status: **draft for Terrence**. Nothing goes in game before the Gerald pipeline test passes (Lean GDD gate). Concepts and Blender blockouts can run in parallel.
Inputs: decisions-log A2 (Endless gets its own environment sheet; boroughs stay Crazy Ape), DECISIONS C1/C2/C4 suggestions (soft shading, thin dark outline on gameplay sprites only, 2x render then downscale), A14 (128 PPU, 1 unit = 1 m), config/balance.json 1.1.0-endless, GreyboxSceneBuilder.cs bands.

## 1. Camera facts the art is built on
- 16:9 view: ortho half-height 4.27 m, so **8.54 m tall × 15.2 m wide**. iPhone 15 (19.5:9) is 18.5 m wide; widest supported (2.4:1) is 20.5 m.
- Ground top (Gerald's feet) at y = 0, 20% up the screen. Visible y runs **-1.71 to +6.83 m**. Gerald's centre sits 15% from the left.
- On screen that is 126 px/m at 1080p and 138 px/m on the iPhone 15, so 128 PPU is about 1:1. Gameplay art is drawn at 128 PPU. Soft background layers use a lower PPU to save atlas space.
- Gameplay occupies y 0 to 5.4 m: Gerald's head at the 3.8 m double-jump apex, pigeons up to 3.85 m, clothesline top at 4.5 m. Busy scenery must stay quiet inside that band.

## 2. Setting options (fictional NYC-style city; no real brands, logos, readable text or landmarks)
| | Option | Mood | Why it's distinct from Crazy Ape | Risk |
|---|---|---|---|---|
| **A** | **"The Long Avenue": one endless avenue, seen across its lanes, where the time of day moves with distance** | Morning sun at 0 m, golden hour around 3 km, night past 5.5 km. Warm, painterly, Ori-style haze | Crazy Ape travels through places in daylight. Endless stays in one place and lets time pass, so reaching night feels earned | A night palette could hurt readability (fixed by the gameplay brightness floor, section 6) |
| B | "Rain Check": downtown at night after rain | Wet reflective sidewalks, lit windows, steam, glowing original shop signs | Always night, which Crazy Ape never is | Dark backgrounds against dark obstacles, reflection cost, and overlap with Ch1 downtown |
| C | "Under the El": a street under an elevated train viaduct | Steel girders, light strips through the tracks, trains rumbling overhead | Industrial and rhythmic. Repeating columns sell speed | Monotone. Foreground columns hide obstacles. Gets boring in long runs |

**Recommendation: A.** It borrows C's viaduct as a mid-layer landmark (a train passes now and then) and B's lit windows for the night sections. Time of day per section: warmUp + sidewalk (0-1 km) **morning** · blockParty **noon** · pigeonSquare **afternoon** · rushHour **golden hour** · uptown **dusk** · longHaul + noMercy (5.5 km+) **night**. Each change crossfades over 150 m. The average player (1.7 km median) sees morning to afternoon. Good players (4.3 km) reach dusk.

## 3. Parallax layers (A). Factor = fraction of run speed. Repeat = metres of running before a tile pattern comes back
| Layer | Greybox band → final | Factor | Content | World y (m) | Tile / piece width | PPU | Pixels |
|---|---|---|---|---|---|---|---|
| Sky | new, locked to camera | 0.0 | Gradient for each time of day, plus a soft cloud strip | full screen | stretched | 32 | gradient 64×288, clouds 1024×128 |
| Far | Far_Skyline (index 0) | 0.1 | Hazy skyline silhouettes, water towers, a distant bridge | 1.5 to 7.0 | **32 m** tiles, variants a/b (repeat 640 m) | 64 | 2048×352 each |
| Mid | Mid_Buildings (index 1) | **0.3** (was 0.25) | Building row across the avenue (modular kit, section 4) plus the viaduct | 0.8 to 7.6 (cropped at the top) | modules 3 / 4 / 6 m, gaps 4 / 6 m | 96 | e.g. 4 m storey = 384×154 |
| Near | Near_Fence (index 2) | **0.6** (was 0.5) | Far kerb and avenue median: base strip, plus trees, lamps, a bus shelter and planters | strip 0.35 to 1.2; props up to 5.5 | strip **8 m** (repeat 13 m), props 0.5 to 3 m | 128 | strip 1024×109 |
| Ground | Ground_Stripes (-1) | 1.0 | Sidewalk front face, slab joints, kerb, and the "back sliver" of sidewalk top (0 to 0.35 m) | -1.75 to 0.35 | **4 m** tiles, variants a/b/c | 128 | 512×268 each |
| Foreground | new | 1.25 | Bottom-edge railing and cellar-door tops (y < -0.3) and overhead wire or awning edges (y > 5.8) only | edges only | sprites, sparse | 128 | 256 to 512 px wide |

Seamless rules:
- Every tile's left and right pixel columns match, so any variant can follow any other.
- Ground joints fall exactly on tile edges, at every 2 m.
- Far and mid layers are rendered with baked fog. Values get lighter and bluer with depth: far at 70-85% value, mid 50-75%, near 35-65%. The gameplay layer gets the full range and the most saturation.

**Code asks (for the game-script-writer; I don't edit their files).**
- ParallaxBand:
  - Final-art mode with sprites at native PPU (scale 1) instead of scaling by tileWidth.
  - Tile period = 1 tile instead of 2.
  - N seeded variants per band.
- New band types: a camera-locked sky, a 1.25 foreground, and a module streamer for the mid and near layers (variable-width pieces).
- A separate scenery RNG stream from the run seed, so art never changes the obstacle order.
- Per-section tint and sky crossfade.

**Balance ask (for the algorithm-designer):** `parallax.bandSpeedFactors` becomes [0.1, 0.3, 0.6], plus a new `parallax.foregroundFactor` of 1.25.

## 4. Modular building kit (mid layer, across the avenue)
Drawn at about 55% of real scale so it reads as distant in the orthographic view. A building = base + 1 to 4 storeys + cap, plus 1 to 3 decals. Base line at y 0.8 (the near strip hides it). Rooflines land between 4.6 and 8 m, so the skyline shows through.
| Piece | Variants | Size on screen (w × h, m) |
|---|---|---|
| Base (ground-floor shop) | cafe, deli, laundromat, lobby, shuttered, bodega | 3 / 4 / 6 × 2.2 |
| Storey (repeats vertically) | brick, stone, glass-and-steel | 3 / 4 / 6 × 1.6 |
| Cap | cornice, flat + water tower, setback | 3 / 4 / 6 × 0.4 to 1.6 |
| Gap | cross street (shows far layer + light shaft), vacant lot with fence | 6 / 4 × 2.0 |
| Viaduct | track deck + columns; train is a later vehicle | 8 × 1.2 deck at y 5.2 to 6.4, above the gameplay band |
| Decals | awnings (3 shapes, tintable), blank signboards + 8 pictograms (cup, croissant, scissors, shirt, key, shoe, book, plant), fire escapes (3 widths), AC units, window blinds/plants, **lit-window overlay** per storey (fades in at dusk) | fit their module |

Variation:
- Facades are authored in neutral, desaturated tones. Each instance gets a seeded tint from a curated palette: 6 bricks, 4 stones, 5 awning colours.
- Never two neighbours with the same facade and tint. The same facade + cap + tint combination never appears twice within 3 screen widths.
- Pictograms only, never words or real brands.

Fit with chunks:
- Chunks only place obstacles, timed in seconds at factor 1.0. A 0.3 layer can't line up with them, so the kit streams on its own, seeded from the run seed. Daily seeds look identical.
- Section changes switch the time-of-day tint.
- Later, a breather chunk could ask for a "set piece" (cross-street view, cafe terrace, bus stop).

## 5. Ground, props and readability rule
- **Ground tiles:**
  - `tile_endless_sidewalk_a/b/c`: plain, cracked, cellar grate.
  - `tile_endless_kerb`: front face.
  - `tile_endless_underground`: a dark, low-contrast fill below y = -0.6.
- **Readability rule: anything on the running line (y = 0) is gameplay; anything on the back sliver (base y 0.15 to 0.35, scaled 0.85, desaturated, no outline) is scenery.** Players learn this in the warm-up.
- Props (no colliders, factor 1.0, sorted between Ground and Obstacle, never within 3 m of an obstacle or pickup):
  - Ground-layer props: hydrant, bollard, newspaper box (blank), tree pit + young tree, bike rack, planter, cellar doors, puddle, lamp post (back sliver, top above 5.8 m), clothesline post.
  - Near layer (0.6): street trees, bus shelter, median planter, lamp, fire alarm post.
- **Colour reserves:**
  - Banana yellow appears on bananas and peels only.
  - Warm-white glow is for espresso only.
  - Obstacles are mid-to-dark with one saturated accent and a 2 px dark outline (4 px in the 2x render).
  - At night, gameplay sprites keep at least 85% brightness and the background takes the darkness.

## 6. Gameplay sprites. Pivot at bottom centre. Canvas = hitbox + about 8 px padding at 128 PPU
The visible top edge must match `topM` within 0.05 m, since players judge jumps by it. Horizontal overhang beyond the hitbox can be up to 10%, and only below 0.1 m.
| balance id | Asset | Hitbox (m) | Canvas px | Silhouette notes |
|---|---|---|---|---|
| trashCanSpilled | obstacle_street_trashcan_spilled | 1.0 × 0.8 | 144×120 | Galvanised can on its side with the dark open mouth facing Gerald, plus a low spill trail |
| trashPile | obstacle_street_trash_pile | 1.3 × 1.0 | 184×144 | 3-4 bags in a rounded mound. A light bag on top marks the 1.0 m edge. Rim light against dark ground |
| chalkboardSign | obstacle_street_chalkboard_sign | 0.6 × 1.2 | 96×168 | Tall A-frame: pale wood frame, dark board, chalk cup doodle. Legs splayed exactly 0.6 m |
| clothesline | obstacle_street_clothesline | 0.8 wide, blocks 1.1 to 4.5 | 112×448 | Two-tier line (4.5 m and 2.8 m) of bright sheets, jeans and shirts. Crisp hems end at 1.1 m with a hard shadow, so the gap underneath reads. Posts are back-sliver props |
| manhole | obstacle_street_manhole_open | 1.4 × 0.05 | 192×112 | Cut in the slab with the shaft and ladder shown below ground to y -0.75, plus a bright rim. The lid leans on the back sliver. Optional fx_street_manhole_steam |
| deliveryRider | obstacle_street_delivery_rider | 1.7 × 1.3, faces left | 232×184 | Rider crouched on a low cargo e-bike with the helmet top at 1.3 m (see Q2). Insulated box with a fork-and-spoon icon. 6-frame pedal loop and a headlight glint |
| pigeon | obstacle_street_pigeon | 0.7 × 0.45 | 112×80 | 4-frame flap, faces left. White wing bar and dark outline, so it reads over both sky and walls |
| lid source | prop_street_trashcan_lidded | 0.6 × 1.0 (pickups placeholders) | 96×144 | Upright can with a glinting lid. Should sit on the back sliver so it never reads as an obstacle (Q3) |
| banana / peel | consumable_banana, consumable_banana_peel | 0.6 / 0.5 × 0.3 | 80×80, 64×40 | Exaggerated size, the only banana-yellow things in the game |
| espresso | consumable_espresso | 0.6, air at 2.6 m | 80×80 | Small cup on a saucer with a steam curl and a warm glow |
| lid (thrown) | throwable_trash_can_lid | 0.8 × 0.7 | 104×96 | One sprite rotated in the engine, plus a smear variant |
| markers | ui_marker_rider_bell, ui_marker_pigeon | screen-edge | 96×96 | Layout belongs to the UI designer; tracked here |
Silhouette check (from my plan): a greyscale render at 50% size on the phone, at 16 m/s, over the night palette, must still read.

## 7. Production order (first playable)
| # | Item | Who / tool |
|---|---|---|
| 1 | Mood frames A, B and C, then the A time-of-day strip | Claude, Higgsfield **Nano Banana** (prompts below). Terrence picks |
| 2 | Palette and value sheet per layer and per time of day, from the chosen frame | Claude |
| 3 | Side-view reference sheets on white for each obstacle and pickup (Tripo input) | Claude, Nano Banana |
| 4 | Base models: trash can (one model gives spilled, lidded and lid), bag pile, A-frame, cargo bike + rider, pigeon | Terrence, Tripo |
| 5 | Render rig script (orthographic side camera, one light rig, fog per layer, 2x transparent PNG, downscale, outline) plus a seam checker | Claude writes the Blender Python. Terrence runs it |
| 6 | Obstacle and pickup cleanup, textures, renders | Terrence, Blender |
| 7 | Ground tiles and kerb, then near strip and props, then mid kit, then far skyline, then sky gradients | Claude scripts the box blockouts. Terrence textures and renders |
| 8 | TexturePacker atlases (≤ 2048, ASTC 6x6) into Unity, then swap out the greybox | Terrence runs it. Game-script-writer handles band code |
Higgsfield rules: Nano Banana only (never Pro or a credit-using model without Terrence's OK). Concepts and references only. Backgrounds still go through Blender so the lighting matches the characters.

## 8. Higgsfield prompts (ready to run; not run yet). Model: Nano Banana, 16:9
1. **Option A:** "Side-scrolling 2D game background, strictly side-on orthographic view, layered parallax depth like Ori and the Blind Forest. A long fictional New York-style avenue on a crisp spring morning: wide sidewalk in the foreground with low kerb, hydrant and bare young street tree; across the avenue a row of 4-6 storey brick and stone buildings with awnings, fire escapes and rooftop water towers; an elevated train viaduct crossing mid-distance; hazy blue skyline far behind. Soft painterly shading, baked warm sunlight from the upper left, atmospheric haze increasing with depth, foreground most saturated. A small dark gorilla silhouette running on all fours on the sidewalk for scale. No text, no letters, no logos, no brand names, no real landmarks."
2. **Option B:** the same framing and style. "...the same fictional avenue at night just after rain: wet reflective sidewalk, steam rising from a grate, warm lit windows in the buildings across the street, glowing shop signs that use only simple pictograms (coffee cup, scissors), deep blue sky with soft clouds, gorilla silhouette for scale. Keep the foreground sidewalk well lit and readable. No text, no letters, no logos, no brand names, no real landmarks."
3. **Option C:** "Side-scrolling 2D game background, side-on orthographic view, layered parallax depth. A fictional New York-style street running underneath a riveted steel elevated train viaduct: green-painted girders and columns, stripes of daylight falling through the tracks onto the sidewalk, small shops and stoops behind the columns, a train passing overhead, hazy skyline in gaps. Soft painterly shading, baked light, haze with depth, gorilla silhouette for scale. No text, no letters, no logos, no brand names, no real landmarks."
4. **A time-of-day strip:** "Five stacked horizontal panels of the exact same side-on 2D game background (the fictional avenue from option A, with the sidewalk, building row across the avenue, elevated viaduct and hazy skyline), identical composition in each panel, changing only time of day from top to bottom: morning, noon, golden hour, dusk with lit windows, night with lit windows and streetlamp pools. The sidewalk foreground stays bright and readable in every panel. Soft painterly Ori-like style. No text, no logos, no brand names."
Reject if: readable text or brands, perspective rather than side-on, foreground clutter in the 0-5.4 m band, or a low-contrast sidewalk.

## 9. Files and naming (types per my approved spec, plus `prop_`; decals live under `bldg_`)
- `Assets/_Project/Art/Sprites/Endless/{Sky,Far,Mid,Near,Ground,Foreground,Props}/`: final 1x PNGs, one sprite per file, frames numbered `_00`, `_01` and so on.
- `Assets/_Project/Art/Sprites/Gameplay/{Obstacles,Pickups}/`: `obstacle_street_*`, `consumable_*`, `throwable_*`, shared by both modes.
- `Assets/_Project/Art/Atlases/`: `atlas_endless_environment` (`_a`/`_b` if it overflows 2048) and `atlas_gameplay_street`, each with its .tpsheet.
- `art-source/endless/{concepts,refs,blender,renders_2x}/` at the repo root, which Unity doesn't import. .blend and .png files already go through LFS (.gitattributes). Concepts are named `concept_endless_<subject>_v01.png`.
- Names:
  - Sky and far: `bg_endless_sky_<time>`, `bg_endless_far_skyline_a`.
  - Mid kit: `bldg_endless_mid_<part>_<variant>_<w>m` (e.g. `bldg_endless_mid_storey_brick_4m`, `..._lit`).
  - Near: `bg_endless_near_strip_a`, `prop_endless_near_tree_a`.
  - Ground and props: `tile_endless_sidewalk_a`, `prop_street_hydrant`, `fx_street_manhole_steam`.

## 10. Questions for Terrence (suggested answer in brackets)
1. Setting? [A, The Long Avenue with time of day by distance.]
2. Delivery rider: a real cyclist is about 1.7 m tall, but the hitbox top is 1.3 m. [Keep 1.3 m and draw a crouched rider on a low cargo e-bike. The algorithm-designer tests 1.5 m only if it looks wrong.]
3. Upright (lid) cans: put them on the back sliver with a glint, so cans on the running line always mean "jump"? [Yes. The game-script-writer moves the trigger to match.]
4. Should obstacles and pickups be shared by both modes (`obstacle_street_*`), with only the environment specific to Endless? [Yes, it saves one Blender pass per obstacle.]
