"""Check a model's UV unwrap before texturing.

    python uv_audit.py --model gerald.glb --out uv_report/
    blender -b -P uv_audit.py -- --model gerald.glb --out uv_report/

Writes to --out:
- report.json / report.txt: per mesh, UV islands, flipped faces, overlapping UV area, UVs outside
  0-1, and texel density spread (how evenly texture pixels are shared out over the surface).
- uv_layout.png: the UV map, islands in random colours, overlaps in red, flipped faces hatched dark.
- checker_*.png: the model with a numbered checker on it, from the front, side, back, 3/4 and a
  close-up of the head. Stretched or squashed squares show stretch; jumps show seams.
- density_*.png: faces coloured by texel density. Blue = too few texture pixels (blurry),
  red = too many (wasted space), green = on target.
- texture_*.png: the model with its own texture, for comparison.
"""

import json
import math
import os
import random
import sys

import bpy
import bmesh
import numpy as np
from mathutils import Vector

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
import gerald_scene as gs  # noqa: E402


def parse_args():
    argv = sys.argv
    argv = argv[argv.index("--") + 1:] if "--" in argv else argv[1:]
    import argparse

    p = argparse.ArgumentParser()
    p.add_argument("--model", required=True)
    p.add_argument("--front", default="-Y", choices=["-Y", "+Y", "+X", "-X"])
    p.add_argument("--out", default="uv_report")
    p.add_argument("--res", type=int, default=1024)
    return p.parse_args(argv)


# ---------------------------------------------------------------- measurements

def tri_area_2d(a, b, c):
    return 0.5 * ((b[0] - a[0]) * (c[1] - a[1]) - (c[0] - a[0]) * (b[1] - a[1]))


def analyse(ob, grid=1024):
    me = ob.data
    bm = bmesh.new()
    bm.from_mesh(me)
    bm.transform(ob.matrix_world)
    uvl = bm.loops.layers.uv.active
    res = {"object": ob.name, "faces": len(bm.faces), "verts": len(bm.verts),
           "uv_layers": [l.name for l in me.uv_layers]}
    if uvl is None:
        res["error"] = "no UV map"
        bm.free()
        return res, None
    # islands: faces joined through shared UV coordinates on shared edges
    parent = list(range(len(bm.faces)))

    def find(i):
        while parent[i] != i:
            parent[i] = parent[parent[i]]
            i = parent[i]
        return i

    # Keyed on rounded 3D position + UV so it also works when the importer split vertices
    # (glTF splits at every UV seam and hard edge).
    def key(loop):
        co, uv = loop.vert.co, loop[uvl].uv
        return (round(co.x, 5), round(co.y, 5), round(co.z, 5), round(uv.x, 5), round(uv.y, 5))

    owner = {}
    for f in bm.faces:
        for l in f.loops:
            ek = frozenset((key(l), key(l.link_loop_next)))
            if ek in owner:
                ra, rb = find(f.index), find(owner[ek])
                if ra != rb:
                    parent[ra] = rb
            else:
                owner[ek] = f.index
    island = [find(i) for i in range(len(bm.faces))]
    ids = {r: n for n, r in enumerate(sorted(set(island)))}
    island = [ids[r] for r in island]
    res["islands"] = len(ids)

    flipped, outside = 0, 0
    densities, areas3d = [], []
    cover = np.zeros((grid, grid), np.uint16)
    tris_uv = []
    for f in bm.faces:
        uvs = [l[uvl].uv.copy() for l in f.loops]
        a2 = 0.0
        for i in range(1, len(uvs) - 1):
            a2 += tri_area_2d(uvs[0], uvs[i], uvs[i + 1])
            tris_uv.append((f.index, uvs[0], uvs[i], uvs[i + 1]))
        if a2 < 0:
            flipped += 1
        if any(not (-1e-4 <= u.x <= 1 + 1e-4 and -1e-4 <= u.y <= 1 + 1e-4) for u in uvs):
            outside += 1
        a3 = f.calc_area()
        areas3d.append(a3)
        densities.append(math.sqrt(abs(a2) / a3) if a3 > 1e-12 else 0.0)
    # rasterise UV triangles to count overlaps (coarse but reliable)
    ys, xs = np.mgrid[0:grid, 0:grid]
    px = (xs + 0.5) / grid
    py = (ys + 0.5) / grid
    for _, a, b, c in tris_uv:
        x0, x1 = max(0, int(min(a.x, b.x, c.x) * grid)), min(grid, int(max(a.x, b.x, c.x) * grid) + 1)
        y0, y1 = max(0, int(min(a.y, b.y, c.y) * grid)), min(grid, int(max(a.y, b.y, c.y) * grid) + 1)
        if x1 <= x0 or y1 <= y0:
            continue
        X, Y = px[y0:y1, x0:x1], py[y0:y1, x0:x1]
        d = (b.y - c.y) * (a.x - c.x) + (c.x - b.x) * (a.y - c.y)
        if abs(d) < 1e-14:
            continue
        w1 = ((b.y - c.y) * (X - c.x) + (c.x - b.x) * (Y - c.y)) / d
        w2 = ((c.y - a.y) * (X - c.x) + (a.x - c.x) * (Y - c.y)) / d
        inside = (w1 >= 0) & (w2 >= 0) & (w1 + w2 <= 1)
        cover[y0:y1, x0:x1] += inside.astype(np.uint16)
    used = (cover > 0).sum()
    over = (cover > 1).sum()
    dens = np.array(densities)
    w = np.array(areas3d)
    med = float(np.median(dens[dens > 0])) if (dens > 0).any() else 0.0
    rel = dens / med if med else dens
    res.update({
        "flipped_faces": flipped,
        "faces_outside_0_1": outside,
        "uv_space_used_pct": round(100 * used / grid ** 2, 1),
        "overlap_pct_of_used": round(100 * over / max(used, 1), 2),
        "texel_density_median_uv_per_m": round(med, 4),
        "surface_pct_under_half_density": round(100 * w[rel < 0.5].sum() / w.sum(), 1),
        "surface_pct_over_double_density": round(100 * w[rel > 2.0].sum() / w.sum(), 1),
    })
    faces = {"island": island, "rel_density": rel.tolist(), "tris": tris_uv, "cover": cover}
    bm.free()
    return res, faces


def draw_layout(path, all_faces, size=2048):
    from PIL import Image, ImageDraw

    img = Image.new("RGB", (size, size), (24, 24, 28))
    d = ImageDraw.Draw(img, "RGBA")
    for x in range(0, size, size // 8):
        d.line([(x, 0), (x, size)], fill=(60, 60, 66))
        d.line([(0, x), (size, x)], fill=(60, 60, 66))
    rnd = random.Random(1)
    for faces in all_faces:
        cols = {}
        for fi, a, b, c in faces["tris"]:
            isl = faces["island"][fi]
            if isl not in cols:
                cols[isl] = (rnd.randint(60, 230), rnd.randint(60, 230), rnd.randint(60, 230), 150)
            pts = [(u.x * size, (1 - u.y) * size) for u in (a, b, c)]
            flipped = tri_area_2d(a, b, c) < 0
            d.polygon(pts, fill=(40, 40, 40, 220) if flipped else cols[isl], outline=(255, 255, 255, 40))
        cover = faces["cover"]
        ov = np.flipud(cover > 1)
        if ov.any():
            red = Image.new("RGBA", (cover.shape[1], cover.shape[0]), (255, 0, 0, 0))
            arr = np.array(red)
            arr[ov] = (255, 30, 30, 200)
            img.paste(Image.fromarray(arr).resize((size, size), Image.NEAREST), (0, 0),
                      Image.fromarray(arr).resize((size, size), Image.NEAREST))
    img.save(path)


# ---------------------------------------------------------------- renders

def checker_material():
    m = bpy.data.materials.new("M_uv_checker")
    nt = m.node_tree
    nt.nodes.clear()
    N = nt.nodes.new
    out = N("ShaderNodeOutputMaterial")
    emit = N("ShaderNodeEmission")
    tc = N("ShaderNodeTexCoord")
    ch = N("ShaderNodeTexChecker"); ch.inputs["Scale"].default_value = 32
    ch.inputs["Color1"].default_value = (0.95, 0.95, 0.95, 1)
    ch.inputs["Color2"].default_value = (0.08, 0.08, 0.1, 1)
    grad = N("ShaderNodeSeparateXYZ")  # tint by UV position so seams and mirrored islands show
    comb = N("ShaderNodeCombineXYZ")
    mix = N("ShaderNodeMix"); mix.data_type = "RGBA"; mix.blend_type = "MULTIPLY"
    mix.inputs["Factor"].default_value = 0.6
    L = nt.links.new
    L(tc.outputs["UV"], ch.inputs["Vector"])
    L(tc.outputs["UV"], grad.inputs["Vector"])
    L(grad.outputs["X"], comb.inputs["X"])
    L(grad.outputs["Y"], comb.inputs["Y"])
    comb.inputs["Z"].default_value = 0.6
    L(ch.outputs["Color"], mix.inputs["A"])
    L(comb.outputs["Vector"], mix.inputs["B"])
    L(mix.outputs["Result"], emit.inputs["Color"])
    L(emit.outputs["Emission"], out.inputs["Surface"])
    return m


def density_material():
    m = bpy.data.materials.new("M_uv_density")
    nt = m.node_tree
    nt.nodes.clear()
    out = nt.nodes.new("ShaderNodeOutputMaterial")
    emit = nt.nodes.new("ShaderNodeEmission")
    attr = nt.nodes.new("ShaderNodeAttribute"); attr.attribute_name = "uv_density"
    nt.links.new(attr.outputs["Color"], emit.inputs["Color"])
    nt.links.new(emit.outputs["Emission"], out.inputs["Surface"])
    return m


def density_colour(r):
    # log scale: 0.5x blue, 1x green, 2x red
    t = max(-1.0, min(1.0, math.log2(max(r, 1e-6))))
    if t < 0:
        return (0.1, 0.3 + 0.6 * (1 + t), 1.0 * -t + 0.1, 1)
    return (t, 0.9 * (1 - t) + 0.1, 0.1, 1)


def render_views(meshes, out, prefix, res, lo, hi):
    sc = bpy.context.scene
    sc.render.engine = "CYCLES"
    sc.cycles.samples = 16
    sc.cycles.use_denoising = False
    sc.cycles.max_bounces = 0
    sc.render.film_transparent = False
    sc.world = sc.world or bpy.data.worlds.new("W")
    sc.world.color = (0.35, 0.35, 0.38)
    sc.view_settings.view_transform = "Standard"
    sc.render.resolution_x = sc.render.resolution_y = res
    centre = (lo + hi) / 2
    size = max(hi - lo)
    head_c = Vector((hi.x - 0.18 * (hi.x - lo.x), centre.y, hi.z - 0.18 * (hi.z - lo.z)))
    views = {
        "front": (Vector((1, 0, 0)), centre, size * 1.15),
        "side": (Vector((0, -1, 0)), centre, size * 1.15),
        "back": (Vector((-1, 0, 0)), centre, size * 1.15),
        "top_back": (Vector((-0.6, 0.0, 0.8)), centre, size * 1.15),
        "three_quarter": (Vector((0.7, -0.7, 0.25)), centre, size * 1.15),
        "head_front": (Vector((1, 0, 0.05)), head_c, size * 0.45),
        "head_side": (Vector((0.35, -1, 0.05)), head_c, size * 0.45),
        "hands": (Vector((0.4, -0.9, -0.3)), Vector((hi.x - 0.1 * size, centre.y, lo.z + 0.15 * size)), size * 0.5),
    }
    cam = bpy.data.objects.new("CAM_audit", bpy.data.cameras.new("CAM_audit"))
    sc.collection.objects.link(cam)
    cam.data.type = "ORTHO"
    sc.camera = cam
    for name, (direction, target, scale) in views.items():
        direction = direction.normalized()
        cam.location = target + direction * 10
        cam.rotation_euler = (-direction).to_track_quat("-Z", "Y").to_euler()
        cam.data.ortho_scale = scale
        sc.render.filepath = os.path.join(out, f"{prefix}_{name}.png")
        bpy.ops.render.render(write_still=True)


def main():
    args = parse_args()
    out = os.path.abspath(args.out)
    os.makedirs(out, exist_ok=True)
    bpy.ops.wm.read_factory_settings(use_empty=True)
    objs = gs.import_model(os.path.abspath(args.model))
    gs.place_model(objs, args.front, 0)
    meshes = [o for o in objs if o.type == "MESH"]
    report, all_faces = [], []
    for ob in meshes:
        r, faces = analyse(ob)
        report.append(r)
        if faces:
            all_faces.append(faces)
            # store density colours as a face-corner colour attribute for the heatmap
            me = ob.data
            attr = me.color_attributes.new("uv_density", "FLOAT_COLOR", "CORNER")
            for poly in me.polygons:
                c = density_colour(faces["rel_density"][poly.index])
                for li in poly.loop_indices:
                    attr.data[li].color = c
    with open(os.path.join(out, "report.json"), "w") as f:
        json.dump(report, f, indent=2)
    with open(os.path.join(out, "report.txt"), "w") as f:
        for r in report:
            f.write("\n".join(f"{k}: {v}" for k, v in r.items()) + "\n\n")
    print(open(os.path.join(out, "report.txt")).read())
    if all_faces:
        draw_layout(os.path.join(out, "uv_layout.png"), all_faces)
    lo, hi = gs.world_bounds(meshes)
    # own texture (flat, so the texture itself is what you see)
    for ob in meshes:
        for s in ob.material_slots:
            if s.material:
                gs.toonify(s.material)
    render_views(meshes, out, "texture", args.res, lo, hi)
    for prefix, mat in (("checker", checker_material()), ("density", density_material())):
        for ob in meshes:
            ob.data.materials.clear()
            ob.data.materials.append(mat)
        render_views(meshes, out, prefix, args.res, lo, hi)
    print(f"[uv] wrote {out}")


if __name__ == "__main__":
    main()
