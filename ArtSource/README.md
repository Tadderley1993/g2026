# ArtSource

Working files that Unity should **not** import live here, outside `Assets/`.

| Folder | What goes in it |
|---|---|
| `Blender/` | `.blend` scenes and rigs (Tripo meshes cleaned up in Blender) |
| `Concepts/` | Higgsfield / Nano Banana concept images and reference sheets |
| `Renders/` | Raw sprite renders out of Blender before they're cut and packed |

Gerald's animation render scripts (scene setup, 3 render passes, sprite sheet cutter) are in `Blender/gerald_render/`; see its README.

Finished, game-ready sprites go into `Assets/_Project/Art/Sprites/`.

All images, `.blend`, `.fbx` and audio files are stored with Git LFS automatically (see `.gitattributes`). Blender backup files (`.blend1`) are ignored.
