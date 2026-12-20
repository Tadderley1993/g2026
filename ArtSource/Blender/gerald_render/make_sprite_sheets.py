"""Cut Gerald's rendered frames into one sprite sheet per animation.

    python make_sprite_sheets.py --renders ../../Renders/gerald --out ../../../Assets/_Project/Art/Sprites/Gerald

Plain Python 3 with Pillow (pip install pillow); it does not need Blender.

For every animation in animations.json and every pass it was rendered in, it:
- takes the frames between the <name>_start and <name>_end markers (same layout as gerald_scene.py),
- crops all of them to one shared box (the union of their visible pixels plus padding), so the
  pivot stays put from frame to frame,
- packs them left to right, top to bottom, at most 4096 px wide,
- writes gerald_<name><suffix>.png and a line in gerald_sprites.json with the cell size, frame
  count, fps, loop flag, events and pivot (Gerald's feet centre, 0-1 from the bottom-left of a cell).

Import the sheets in Unity at 256 pixels per unit (the renders are 2x of the 128 PPU game art).
"""

import argparse
import json
import os

from PIL import Image

HERE = os.path.dirname(os.path.abspath(__file__))
PAD = 4
MAX_W = 4096


def layout(cfg):
    out, f = {}, 1
    for t in cfg["takes"]:
        out[t["take"]] = f
        f += t["length"] + cfg["gap_between_takes"]
    return out


def main():
    p = argparse.ArgumentParser()
    p.add_argument("--renders", default=os.path.join(HERE, "..", "..", "Renders", "gerald"))
    p.add_argument("--out", default=os.path.join(HERE, "..", "..", "..", "Assets", "_Project", "Art", "Sprites", "Gerald"))
    args = p.parse_args()
    with open(os.path.join(HERE, "animations.json"), encoding="utf-8") as f:
        cfg = json.load(f)
    starts = layout(cfg)
    cw_full, ch_full = cfg["canvas_px"]
    ground_row = ch_full - cfg["ground_px"]  # image row of Gerald's feet
    side_off = cfg.get("side_camera_x_m", 0.0) * cfg["pixels_per_metre"]
    os.makedirs(args.out, exist_ok=True)
    index = {"pixels_per_unit": cfg["pixels_per_metre"], "animations": []}

    for pid, pcfg in cfg["passes"].items():
        folder = os.path.join(args.renders, pcfg["label"])
        origin_col = cw_full / 2 - (side_off if pcfg["camera"] == "CAM_side" else 0)  # image column of x = 0
        if not os.path.isdir(folder):
            continue
        for t in cfg["takes"]:
            if pid not in t["passes"]:
                continue
            for a in t["animations"]:
                f0, f1 = a["frames"]
                frames = [starts[t["take"]] + i - 1 for i in range(f0, f1 + 1)]
                paths = [os.path.join(folder, f"{fr:04d}.png") for fr in frames]
                if not all(os.path.exists(pth) for pth in paths):
                    continue
                imgs = [Image.open(pth).convert("RGBA") for pth in paths]
                box = None
                for im in imgs:
                    b = im.getchannel("A").getbbox()
                    if b:
                        box = b if box is None else (min(box[0], b[0]), min(box[1], b[1]),
                                                     max(box[2], b[2]), max(box[3], b[3]))
                if box is None:
                    print(f"skip {a['name']} pass {pid}: empty frames")
                    continue
                x0 = max(0, box[0] - PAD)
                y0 = max(0, box[1] - PAD)
                x1 = min(cw_full, box[2] + PAD)
                y1 = min(ch_full, max(box[3] + PAD, ground_row + 1))
                cw, ch = x1 - x0, y1 - y0
                n = len(imgs)
                cols = max(1, min(n, MAX_W // cw))
                rows = -(-n // cols)
                sheet = Image.new("RGBA", (cols * cw, rows * ch), (0, 0, 0, 0))
                for i, im in enumerate(imgs):
                    sheet.paste(im.crop((x0, y0, x1, y1)), ((i % cols) * cw, (i // cols) * ch))
                name = a["name"] + pcfg.get("suffix", "")
                fn = f"gerald_{name}.png"
                sheet.save(os.path.join(args.out, fn))
                entry = {
                    "name": name, "file": fn, "pass": pid, "take": t["take"],
                    "frames": n, "columns": cols, "rows": rows,
                    "cell": [cw, ch], "fps": cfg["fps"], "loop": a["loop"],
                    "pivot": [round((origin_col - x0) / cw, 4), round((y1 - ground_row) / ch, 4)],
                    "source_frames": [frames[0], frames[-1]],
                }
                if "events" in a:
                    entry["events"] = {k: v - f0 for k, v in a["events"].items()}  # 0-based frame in the clip
                index["animations"].append(entry)
                print(f"{fn}: {n} frames, cell {cw}x{ch}, sheet {sheet.width}x{sheet.height}")
    with open(os.path.join(args.out, "gerald_sprites.json"), "w", encoding="utf-8") as f:
        json.dump(index, f, indent=2)


if __name__ == "__main__":
    main()
