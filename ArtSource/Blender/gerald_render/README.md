# Gerald animation render pipeline

Blender scripts that turn Gerald's rigged model into game-ready sprite sheets, following the
render plan in the runner doc: 9 takes on one timeline, rendered in 3 passes.

| Pass | Camera | What it renders | Sheet suffix |
|---|---|---|---|
| A | side | all 9 takes | none (`gerald_run.png`) |
| B | side, carrying | takes 1 to 3 with the `carry` NLA track on and `PROP_carry_item` shown | `_carry` |
| C | back | take 1 | `_back` |

## Files

| File | What it does |
|---|---|
| `animations.json` | The take and frame table from the runner doc. The single source for markers, rendering and cutting |
| `gerald_scene.py` | Imports the model (or builds a stand-in), applies the comic look, cameras, render settings, NLA takes and markers, saves `ArtSource/Blender/gerald_anim.blend` |
| `rig_gerald.py` | Fits the gorilla skeleton (25 deform bones, IK hand/foot targets, knee and elbow poles) to a model and skins it with automatic weights |
| `gerald_takes.py` | Keys the 9 takes and the carry pose on that rig as pose dictionaries (easy to tweak by number) |
| `standin_gorilla.py` | Blocky test gorilla with a placeholder run, idle and carry pose |
| `render_passes.py` | Renders passes A, B and C to `ArtSource/Renders/gerald/<side, side_carry, back>/####.png` |
| `uv_audit.py` | Checks a model's unwrap: islands, flipped faces, overlaps, stretch and texel density, with checker, density heatmap and texture renders (front, side, back, head, hands) plus a UV layout image |
| `make_sprite_sheets.py` | Cuts the frames into one sheet per animation plus `gerald_sprites.json` (cell size, fps, loop, pivot, events). Needs Pillow, not Blender |

## Look and size

- Flat comic shading: base colour times 3 hard light bands from a fixed upper-left light, no lights
  or shadows in the scene, so every take is lit the same. Dark outline about 4 px at the 2x render.
- No motion blur. Standard colour transform so colours match the textures.
- 256 px per metre (2x of the game's 128 PPU), 640 x 640 transparent canvas, feet 16 px above the
  bottom, Gerald centred on x = 0 and facing right. Import sheets in Unity at **256 PPU**; the pivot
  for each animation is in `gerald_sprites.json`.
- Root stays in place. The game moves Gerald.

## Full rebuild from a model

```
python rig_gerald.py --model models/gerald_uv_v2.glb --front=-X --out ../gerald_rigged.blend
python gerald_takes.py --rig ../gerald_rigged.blend --out ../gerald_takes.blend
python gerald_scene.py --rigged ../gerald_takes.blend --out ../gerald_anim.blend
python render_passes.py --blend ../gerald_anim.blend
python make_sprite_sheets.py
```

To swap in a new model later, re-run the first line with the new file: the skeleton is placed by
proportions of the model's height, so the same takes apply. If the new model's proportions differ a lot,
adjust `JOINTS` in rig_gerald.py.

## Commands

Blender 4.2 or newer (tested with 5.3.1). From this folder:

```
blender -b -P gerald_scene.py -- --model C:\path\to\gerald.glb
blender -b ..\gerald_anim.blend -P render_passes.py
python make_sprite_sheets.py
```

Useful flags: `--front=-X` (use the = form; -Y, +Y, +X or -X) (which way the model faces, Blender's front is -Y),
`--height 1.6` (scale to a height in metres), `--standin` (test gorilla instead of a model),
`render_passes.py --passes A --takes 1,9` (render only some of it).

Claude can also run all of this in its cloud session (`pip install bpy==5.3.1` on Python 3.13,
plus Pillow), so nothing has to be installed on the PC unless you want to open the .blend.

## Model handover

Either is fine:

- **Rigged** (Tripo, Mixamo, AccuRig or hand-made): FBX or GLB with the armature and skin weights.
  Any bone names work. Existing animations on it are kept but not used.
- **Not rigged**: a GLB or FBX of the mesh alone. Claude adds a gorilla skeleton (long arms, short
  legs, knuckle-walk friendly) and automatic skin weights.

Either way: one mesh if possible, about 2 to 3k polygons, textures embedded (GLB) or packed, scale
applied, standing on the ground in a neutral pose. Clothes come later as separate meshes skinned to
the same armature, so they render with the same animation.

## Animating

Open `gerald_anim.blend`, select the rig, open the NLA editor and press Tab on a take's strip to
edit it (or edit the `take01_run` ... `take09_idle_start` actions directly). Each take starts at
frame 1 of its own action. Markers `<animation>_start` and `<animation>_end` show the cut points.
Start and end loops on the same pose, and leave the 2 blend frames listed in the table.
