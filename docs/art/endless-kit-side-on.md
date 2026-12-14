# Endless kit: side-on comic + cartoon (v2)

Replaces the painted set in `endless-asset-set-v1.md`. Style: thick ink outlines, halftone shading,
wobbly cartoon shapes, cheerful colours. Every piece is **flat side-on (no vanishing point)** so it
tiles cleanly while Gerald runs left to right. Three times of day, mixing concept frames 1, 2 and 3:
morning (frame 1), golden hour (frame 2), night (frame 3).

Sprites: `Assets/_Project/Art/Sprites/Endless/<Morning|Golden|Night>/`
Raw Higgsfield outputs: `art-source/endless/kit/<time>/`

## Layers (back to front)

| Layer | Piece | Parallax | Notes |
|---|---|---|---|
| 0 Sky | bg_endless_sky | 0.05 | Full-frame gradient + clouds, tiles horizontally |
| 1 Skyline | bg_endless_skyline | 0.15 | Crop white strip at bottom before import |
| 2 Mid buildings | bldg_endless_mid_* (brick, ochre, rowhouse, cornershop) | 0.5 | Cutouts, random order, gaps filled by alley/crossing |
| 2 Mid set pieces | bg_endless_alley, bg_endless_crossing, bldg_endless_mid_viaduct, bg_endless_underpass | 0.5 | Spawn as their own chunks, see below |
| 3 Ground | fg_endless_sidewalk | 1.0 | Runs under Gerald |
| 4 Props | prop_endless_sheet_a | 1.0 | Slice into hydrant, bins, signs etc. |

## Street features

- **Alley:** a gap between two buildings showing a narrow lane with fire escapes. Cheap breather
  section; good spot for a lid or banana.
- **Crossing:** a road break with zebra stripes and a traffic light. Every ~400 m. Taxi and bus
  obstacles live here.
- **Viaduct / elevated station:** overhead structure Gerald runs under. Used as a **scene
  transition** (the screen goes into shade for a beat, and time of day can step forward on the far side).
- **Underpass:** the same job as the viaduct, more enclosed. Alternate with it.

## Transitions between times of day

Time of day steps morning -> golden hour -> night by distance (see `endless-scenery-plan.md`).
The swap happens while Gerald is under a viaduct or underpass, so the change is hidden in shade.
The sky layer crossfades over ~1.5 s at the same moment.

## In Unity (2026-12-14)

1. Pull the branch and open the project. Let the import finish.
2. Run **Gerald > Build Greybox Scene**. It builds `Assets/_Project/Art/EndlessKit.asset` from these
   folders by file name (also on its own menu: **Gerald > Build Endless Kit**) and uses the art for the
   sky, skyline, building row and sidewalk. If the art is missing, it falls back to the grey bands.
3. Press Play.
4. To see golden hour or night quickly, set `debug.startDistanceM` in `config/balance.json` to 2900 or
   5400 and run past the next station or viaduct. Set it back to 0 afterwards.

How it works:
- `StreetSequencer` (pure C#, tested) picks the row order from the run seed: buildings with no twins
  side by side, an alley now and then (`scenery.alleyChance`), a crossing about every
  `scenery.crossingEveryM`, an extra station or viaduct about every `scenery.landmarkEveryM`, and a
  station or viaduct wherever the time of day changes (`scenery.timeOfDayStartsM`).
- `StreetRow` scrolls the row at 0.5x run speed and pools the pieces. When Gerald passes a station or
  viaduct that changes the time, the sky, skyline and sidewalk (`SpriteLoopBand`) crossfade over
  `scenery.crossfadeSeconds`. Pieces already on screen keep their old time; new ones use the new time.
- Sizes live on the EndlessKit asset (buildings 5 m, Gerald 1.6 m). Change them there, no code.
- The import rules (`EndlessArtImporter`) give every file here a bottom-centre pivot.

Cleanup done: the alley, crossing, skyline and station pieces had their sky swapped for magenta in
Higgsfield and keyed out; cutouts are trimmed; the sidewalk is cropped to the pavement strip and the
night one is darkened.

## Known issues

- Done 2026-12-14: alley/crossing/skyline/station skies cut out, sidewalk seam trimmed.
- The morning and golden crossings keep a faint skyline in the gap, so it doubles with the skyline layer.
- The sidewalk top recedes slightly. Fine for now; regenerate flatter if it bothers us in-game.

- Night underpass came back with black side bars; cropped to 1176 px wide.
- Night sidewalk still has a warm lamp pool in the middle; in the mock it reads too orange. Regenerate
  darker or tint it in Unity.
- Higgsfield source jobs: golden refs frame 474da868, night refs frame 02b3dd1f; every piece used its
  morning job as the first reference so shapes match across times of day.

## Mocks

- `art-source/endless/kit/morning/mock_composite_morning.jpg`: morning only.
- `art-source/endless/kit/mock_composite_3times.jpg`: morning / golden hour / night stacked, same layout.
These are quick stitched layouts, not in-game.
