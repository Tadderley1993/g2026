"""Render Gerald's takes for passes A (side), B (side, carrying) and C (back).

    blender -b ../gerald_anim.blend -P render_passes.py -- --out ../../Renders/gerald
    python render_passes.py --blend ../gerald_anim.blend --out ../../Renders/gerald --passes A --takes 1

Frames are saved by their absolute timeline number, e.g. Renders/gerald/side/0001.png, so
make_sprite_sheets.py can cut them with the same layout gerald_scene.py used for the markers.
Only frames inside takes are rendered; the gaps between takes are skipped.
"""

import json
import os
import sys
import time

import bpy

HERE = os.path.dirname(os.path.abspath(__file__))


def parse_args():
    argv = sys.argv
    argv = argv[argv.index("--") + 1:] if "--" in argv else argv[1:]
    import argparse

    p = argparse.ArgumentParser()
    p.add_argument("--blend", help="scene to open (skip when Blender already opened it)")
    p.add_argument("--out", default=os.path.join(HERE, "..", "..", "Renders", "gerald"))
    p.add_argument("--passes", default="A,B,C")
    p.add_argument("--takes", default="", help="comma list of take numbers, empty = all")
    p.add_argument("--samples", type=int, default=0, help="override Cycles samples (0 = scene value)")
    return p.parse_args(argv)


def main():
    args = parse_args()
    if args.blend:
        bpy.ops.wm.open_mainfile(filepath=os.path.abspath(args.blend))
    with open(os.path.join(HERE, "animations.json"), encoding="utf-8") as f:
        cfg = json.load(f)
    sc = bpy.context.scene
    if args.samples:
        sc.cycles.samples = args.samples
    layout = json.loads(sc["gerald_layout"])
    want_takes = {int(x) for x in args.takes.split(",") if x.strip()}
    arm = next((o for o in sc.objects if o.type == "ARMATURE" and o.animation_data
                and o.animation_data.nla_tracks.get("takes")), None)
    prop = sc.objects.get("PROP_carry_item")
    out_root = os.path.abspath(args.out)
    manifest = {"layout": layout, "passes": {}}
    t0 = time.time()
    for pid in [p.strip() for p in args.passes.split(",") if p.strip()]:
        pcfg = cfg["passes"][pid]
        sc.camera = sc.objects[pcfg["camera"]]
        if arm:
            arm.animation_data.nla_tracks["carry"].mute = not pcfg["carry"]
        if prop:
            prop.hide_render = not pcfg["carry"]
        folder = os.path.join(out_root, pcfg["label"])
        os.makedirs(folder, exist_ok=True)
        done = []
        for t in cfg["takes"]:
            if pid not in t["passes"] or (want_takes and t["take"] not in want_takes):
                continue
            start = layout[f"take{t['take']:02d}"]
            sc.frame_start, sc.frame_end = start, start + t["length"] - 1
            sc.render.filepath = os.path.join(folder, "")
            print(f"[gerald] pass {pid} ({pcfg['label']}) take {t['take']} frames {sc.frame_start}-{sc.frame_end}")
            bpy.ops.render.render(animation=True)
            done.append(t["take"])
        manifest["passes"][pid] = {"label": pcfg["label"], "takes": done}
    with open(os.path.join(out_root, "render_manifest.json"), "w", encoding="utf-8") as f:
        json.dump(manifest, f, indent=2)
    print(f"[gerald] rendered in {time.time() - t0:.0f} s to {out_root}")


if __name__ == "__main__":
    main()
