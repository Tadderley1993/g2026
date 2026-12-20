"""Build (or rebuild) Gerald's animation render scene.

Run with Blender 4.2 or newer (tested on 5.3.1):

    blender -b -P gerald_scene.py -- --model path/to/gerald.fbx --out gerald_anim.blend
    blender -b -P gerald_scene.py -- --standin --out gerald_anim.blend

It also runs under the `bpy` Python module (pip install bpy):

    python gerald_scene.py --standin --out gerald_anim.blend

What it sets up, from animations.json and the runner doc render plan:
- the model imported (FBX, glTF/GLB, OBJ or .blend), standing on z = 0, centred on x = 0, facing +X
  (screen right in the side view). A stand-in gorilla can be built instead to test the pipeline.
- flat comic shading (base colour x 3 hard light bands, no lights needed) and a dark outline
  (inverted hull, about 4 px at the 2x render) on every mesh. Works in Cycles and EEVEE.
- two orthographic cameras: CAM_side and CAM_back, 256 px per metre (2x of the game's 128 PPU),
  feet 16 px above the bottom of a 640 x 640 transparent canvas.
- the 9 takes as NLA strips on one timeline, a "carry" NLA track (muted, used by pass B) and
  <animation>_start / <animation>_end timeline markers for every animation.
- render settings: Cycles CPU, 24 fps, no motion blur, Standard colour, transparent RGBA PNG.

Animate each take by entering tweak mode on its strip (NLA editor, Tab), or edit the action
"take01_run" etc. directly. Keep the root in place: the game moves Gerald, not the sprite.
"""

import json
import math
import os
import sys

import bpy
from mathutils import Matrix, Vector

HERE = os.path.dirname(os.path.abspath(__file__))
CFG_PATH = os.path.join(HERE, "animations.json")

OUTLINE_PX = 4  # at the 2x render, per the scenery plan (2 px at 1x)
LIGHT_DIR = Vector((-0.45, -0.55, 0.70)).normalized()  # key light from upper left, slightly toward camera
BANDS = (0.45, 0.75, 1.0)  # shadow / mid / lit multipliers on the base colour
OUTLINE_COLOUR = (0.05, 0.04, 0.05, 1.0)


def load_cfg():
    with open(CFG_PATH, encoding="utf-8") as f:
        return json.load(f)


def parse_args():
    argv = sys.argv
    argv = argv[argv.index("--") + 1:] if "--" in argv else argv[1:]
    import argparse

    p = argparse.ArgumentParser(description="Build Gerald's animation render scene")
    p.add_argument("--model", help="FBX, GLB/glTF, OBJ or .blend file with Gerald (rigged or not)")
    p.add_argument("--standin", action="store_true", help="build a primitive stand-in gorilla instead")
    p.add_argument("--rigged", help="a .blend from rig_gerald.py + gerald_takes.py (already placed and animated)")
    p.add_argument("--front", default="-Y", choices=["-Y", "+Y", "+X", "-X"],
                   help="which way the model faces after import (Blender front is -Y)")
    p.add_argument("--height", type=float, default=0.0,
                   help="scale the model to this height in metres (0 = keep, unless it is wildly off)")
    p.add_argument("--out", default=os.path.join(HERE, "..", "gerald_anim.blend"))
    return p.parse_args(argv)


# ---------------------------------------------------------------- import

def import_model(path):
    before = set(bpy.data.objects)
    ext = os.path.splitext(path)[1].lower()
    if ext == ".fbx":
        bpy.ops.import_scene.fbx(filepath=path, automatic_bone_orientation=True)
    elif ext in (".glb", ".gltf"):
        bpy.ops.import_scene.gltf(filepath=path)
    elif ext == ".obj":
        bpy.ops.wm.obj_import(filepath=path)
    elif ext == ".blend":
        with bpy.data.libraries.load(path, link=False) as (src, dst):
            dst.objects = [n for n in src.objects]
        for ob in dst.objects:
            if ob is not None and ob.type in {"MESH", "ARMATURE", "EMPTY"}:
                bpy.context.scene.collection.objects.link(ob)
    else:
        raise SystemExit(f"Unsupported model type: {ext}")
    new = [o for o in bpy.data.objects if o not in before]
    # drop cameras and lights that came with the file
    for ob in list(new):
        if ob.type in {"CAMERA", "LIGHT"}:
            bpy.data.objects.remove(ob)
            new.remove(ob)
    return new


def top_level(objs):
    s = set(objs)
    return [o for o in objs if o.parent not in s]


def world_bounds(objs):
    dg = bpy.context.evaluated_depsgraph_get()
    lo = Vector((1e9, 1e9, 1e9))
    hi = -lo
    for ob in objs:
        if ob.type != "MESH":
            continue
        ev = ob.evaluated_get(dg)
        for c in ev.bound_box:
            w = ev.matrix_world @ Vector(c)
            lo = Vector(map(min, lo, w))
            hi = Vector(map(max, hi, w))
    return lo, hi


def place_model(objs, front, height):
    """Turn to face +X, scale if asked, feet on z = 0, centred on x = y = 0."""
    roots = top_level(objs)
    holder = bpy.data.objects.new("GERALD_root", None)
    bpy.context.scene.collection.objects.link(holder)
    for ob in roots:
        mw = ob.matrix_world.copy()
        ob.parent = holder
        ob.matrix_world = mw
    turn = {"-Y": math.pi / 2, "+Y": -math.pi / 2, "+X": 0.0, "-X": math.pi}[front]
    holder.rotation_euler = (0, 0, turn)
    bpy.context.view_layer.update()
    lo, hi = world_bounds(objs)
    h = hi.z - lo.z
    if height > 0 or not (0.8 < h < 3.0):
        target = height if height > 0 else 1.6
        print(f"[gerald] model is {h:.2f} m tall, scaling to {target:.2f} m")
        holder.scale = (target / h,) * 3
        bpy.context.view_layer.update()
        lo, hi = world_bounds(objs)
    holder.location -= Vector(((lo.x + hi.x) / 2, (lo.y + hi.y) / 2, lo.z))
    bpy.context.view_layer.update()
    return holder


# ---------------------------------------------------------------- look

def base_colour_source(mat):
    """Return (node_tree_socket_or_None, rgba) for the material's base colour."""
    if not mat or not mat.use_nodes:
        c = tuple(mat.diffuse_color) if mat else (0.5, 0.5, 0.5, 1)
        return None, c
    for n in mat.node_tree.nodes:
        if n.type == "BSDF_PRINCIPLED":
            inp = n.inputs["Base Color"]
            if inp.is_linked:
                return inp.links[0].from_socket, tuple(inp.default_value)
            return None, tuple(inp.default_value)
    return None, tuple(mat.diffuse_color)


def toonify(mat):
    """Rebuild a material as flat comic shading: base colour x hard light bands, emission only."""
    if mat.get("gerald_toon"):
        return
    src_socket, rgba = base_colour_source(mat)
    mat.use_nodes = True
    nt = mat.node_tree
    keep = set()
    if src_socket is not None:
        # keep the texture chain feeding the base colour
        stack = [src_socket.node]
        while stack:
            n = stack.pop()
            if n in keep:
                continue
            keep.add(n)
            for i in n.inputs:
                for l in i.links:
                    stack.append(l.from_node)
    for n in list(nt.nodes):
        if n not in keep:
            nt.nodes.remove(n)
    N = nt.nodes.new
    out = N("ShaderNodeOutputMaterial"); out.location = (900, 0)
    emit = N("ShaderNodeEmission"); emit.location = (700, 0)
    geo = N("ShaderNodeNewGeometry"); geo.location = (-300, 300)
    dot = N("ShaderNodeVectorMath"); dot.operation = "DOT_PRODUCT"; dot.location = (-100, 300)
    dot.inputs[1].default_value = LIGHT_DIR
    ramp = N("ShaderNodeValToRGB"); ramp.location = (100, 300)
    cr = ramp.color_ramp
    cr.interpolation = "CONSTANT"
    cr.elements[0].position = 0.0
    cr.elements[0].color = (BANDS[0],) * 3 + (1,)
    cr.elements[1].position = 0.55
    cr.elements[1].color = (BANDS[1],) * 3 + (1,)
    e = cr.elements.new(0.80)
    e.color = (BANDS[2],) * 3 + (1,)
    remap = N("ShaderNodeMapRange"); remap.location = (-100, 120)  # dot -1..1 -> 0..1
    remap.inputs["From Min"].default_value = -1.0
    mul = N("ShaderNodeMix"); mul.data_type = "RGBA"; mul.blend_type = "MULTIPLY"; mul.location = (450, 0)
    mul.inputs["Factor"].default_value = 1.0
    L = nt.links.new
    L(geo.outputs["Normal"], dot.inputs[0])
    L(dot.outputs["Value"], remap.inputs["Value"])
    L(remap.outputs["Result"], ramp.inputs["Fac"])
    if src_socket is not None:
        L(src_socket, mul.inputs["A"])
    else:
        mul.inputs["A"].default_value = rgba
    L(ramp.outputs["Color"], mul.inputs["B"])
    L(mul.outputs["Result"], emit.inputs["Color"])
    L(emit.outputs["Emission"], out.inputs["Surface"])
    mat["gerald_toon"] = True


def outline_material():
    mat = bpy.data.materials.get("M_outline")
    if mat:
        return mat
    mat = bpy.data.materials.new("M_outline")
    mat.use_nodes = True
    nt = mat.node_tree
    nt.nodes.clear()
    N = nt.nodes.new
    out = N("ShaderNodeOutputMaterial")
    geo = N("ShaderNodeNewGeometry")
    emit = N("ShaderNodeEmission"); emit.inputs["Color"].default_value = OUTLINE_COLOUR
    tr = N("ShaderNodeBsdfTransparent")
    mix = N("ShaderNodeMixShader")
    # hull normals are flipped: faces pointing away from the camera are the near side of the
    # shell and must vanish; the far side peeks out round the silhouette as the line.
    nt.links.new(geo.outputs["Backfacing"], mix.inputs["Fac"])
    nt.links.new(emit.outputs["Emission"], mix.inputs[1])
    nt.links.new(tr.outputs["BSDF"], mix.inputs[2])
    nt.links.new(mix.outputs["Shader"], out.inputs["Surface"])
    mat.use_backface_culling = True  # EEVEE: same result as the Backfacing switch
    return mat


def add_outline(ob, ppm):
    if ob.modifiers.get("Outline"):
        return
    mat = outline_material()
    if len(ob.data.materials) == 0:
        ob.data.materials.append(bpy.data.materials.new(ob.name + "_mat"))
    ob.data.materials.append(mat)
    mod = ob.modifiers.new("Outline", "SOLIDIFY")
    mod.thickness = OUTLINE_PX / ppm / max(ob.matrix_world.to_scale())
    mod.offset = 1.0
    mod.use_flip_normals = True
    mod.use_rim = False
    mod.material_offset = len(ob.data.materials) - 1
    mod.show_in_editmode = False


def apply_look(objs, ppm):
    for ob in objs:
        if ob.type != "MESH":
            continue
        if not ob.data.materials:
            ob.data.materials.append(bpy.data.materials.new(ob.name + "_mat"))
        for slot in ob.material_slots:
            if slot.material and slot.material.name != "M_outline":
                toonify(slot.material)
        add_outline(ob, ppm)


# ---------------------------------------------------------------- cameras and render

def setup_render(cfg):
    sc = bpy.context.scene
    w, h = cfg["canvas_px"]
    ppm = cfg["pixels_per_metre"]
    r = sc.render
    r.engine = "CYCLES"
    sc.cycles.device = "CPU"
    sc.cycles.samples = 16
    sc.cycles.use_denoising = False
    sc.cycles.use_adaptive_sampling = False
    sc.cycles.max_bounces = 0
    sc.cycles.transparent_max_bounces = 16
    sc.cycles.pixel_filter_type = "BLACKMAN_HARRIS"
    sc.cycles.filter_width = 1.2
    r.film_transparent = True
    r.resolution_x, r.resolution_y, r.resolution_percentage = w, h, 100
    r.fps = cfg["fps"]
    r.use_motion_blur = False
    r.image_settings.file_format = "PNG"
    r.image_settings.color_mode = "RGBA"
    r.image_settings.color_depth = "8"
    r.image_settings.compression = 15
    sc.view_settings.view_transform = "Standard"
    sc.view_settings.look = "None"
    sc.world = sc.world or bpy.data.worlds.new("World")
    sc.world.color = (0.0, 0.0, 0.0)

    view_w = w / ppm
    cz = (h / ppm) / 2 - cfg["ground_px"] / ppm
    cams = {}
    for name, loc, rot in (
        ("CAM_side", (cfg.get("side_camera_x_m", 0.0), -10.0, cz), (math.pi / 2, 0, 0)),
        ("CAM_back", (-10.0, 0.0, cz), (math.pi / 2, 0, -math.pi / 2)),
    ):
        cam = bpy.data.objects.get(name)
        if cam is None:
            cam = bpy.data.objects.new(name, bpy.data.cameras.new(name))
            sc.collection.objects.link(cam)
        cam.location, cam.rotation_euler = loc, rot
        cam.data.type = "ORTHO"
        cam.data.ortho_scale = view_w  # width, since the canvas is square or wider
        cam.data.clip_end = 50
        cams[name] = cam
    sc.camera = cams["CAM_side"]


# ---------------------------------------------------------------- timeline

def take_layout(cfg):
    """Absolute start frame of each take on the shared timeline."""
    out, f = [], 1
    for t in cfg["takes"]:
        out.append((t, f))
        f += t["length"] + cfg["gap_between_takes"]
    return out, f - cfg["gap_between_takes"] - 1


def find_armature(objs):
    arms = [o for o in objs if o.type == "ARMATURE"]
    if not arms:
        return None
    return max(arms, key=lambda a: len(a.data.bones))


def action_fcurves(act):
    """F-curves of an action, for both slotted (Blender 4.4+) and legacy actions."""
    if hasattr(act, "layers"):
        return [fc for layer in act.layers for strip in layer.strips
                for cb in strip.channelbags for fc in cb.fcurves]
    return list(act.fcurves)


def rest_key(action, arm, frame):
    """Key every pose bone's current pose at frame (so an empty take holds a pose)."""
    ad = arm.animation_data or arm.animation_data_create()
    ad.action = action
    for pb in arm.pose.bones:
        pb.keyframe_insert("location", frame=frame, group=pb.name)
        prop = "rotation_quaternion" if pb.rotation_mode == "QUATERNION" else "rotation_euler"
        pb.keyframe_insert(prop, frame=frame, group=pb.name)
    ad.action = None


def build_timeline(cfg, arm):
    sc = bpy.context.scene
    layout, last = take_layout(cfg)
    sc.frame_start, sc.frame_end = 1, last
    sc.timeline_markers.clear()
    for t, start in layout:
        sc.timeline_markers.new(f"take{t['take']:02d}_{t['name']}", frame=start)
        for a in t["animations"]:
            a0, a1 = a["frames"]
            sc.timeline_markers.new(f"{a['name']}_start", frame=start + a0 - 1)
            sc.timeline_markers.new(f"{a['name']}_end", frame=start + a1 - 1)
    sc["gerald_layout"] = json.dumps({f"take{t['take']:02d}": start for t, start in layout})
    if arm is None:
        print("[gerald] no armature found: timeline and markers are set, NLA tracks skipped")
        return
    ad = arm.animation_data or arm.animation_data_create()
    ad.action = None
    for tr in list(ad.nla_tracks):
        if tr.name in {"takes", "carry"}:
            ad.nla_tracks.remove(tr)
    takes = ad.nla_tracks.new()
    takes.name = "takes"
    carry = ad.nla_tracks.new(prev=takes)
    carry.name = "carry"
    carry_act = bpy.data.actions.get("carry_pose")
    if carry_act is None:
        carry_act = bpy.data.actions.new("carry_pose")
        carry_act.use_fake_user = True
    for t, start in layout:
        nm = f"take{t['take']:02d}_{t['name']}"
        act = bpy.data.actions.get(nm)
        if act is None:
            act = bpy.data.actions.new(nm)
            rest_key(act, arm, 1)
            rest_key(act, arm, t["length"])
        act.use_fake_user = True
        act.frame_range = (1, t["length"])
        act.use_frame_range = True
        s = takes.strips.new(nm, start, act)
        s.frame_start, s.frame_end = start, start + t["length"] - 1
        s.action_frame_start, s.action_frame_end = 1, t["length"]
        s.extrapolation = "NOTHING"
        s.blend_in = s.blend_out = 0
        if "B" in t["passes"] and action_fcurves(carry_act):
            cs = carry.strips.new(f"carry_{nm}", start, carry_act)
            cs.frame_start, cs.frame_end = start, start + t["length"] - 1
            cs.blend_type = "REPLACE"  # only the bones keyed in carry_pose are overridden
            cs.extrapolation = "NOTHING"
    carry.mute = True


def add_carry_lid(arm, ppm):
    """Placeholder trash-can lid in the left hand for pass B (swap for the real prop later)."""
    bpy.ops.mesh.primitive_cylinder_add(vertices=24, radius=0.30, depth=0.04)
    lid = bpy.context.object
    lid.name = "PROP_carry_item"
    m = bpy.data.materials.new("M_lid")
    m.diffuse_color = (0.55, 0.58, 0.62, 1)
    lid.data.materials.append(m)
    bone = arm.pose.bones["hand.L"]
    mw = arm.matrix_world @ bone.matrix
    lid.parent, lid.parent_type, lid.parent_bone = arm, "BONE", "hand.L"
    # lid face toward the camera, centred just past the fingers
    tip = arm.matrix_world @ arm.pose.bones["fingers.L"].tail
    lid.matrix_world = Matrix.Translation(tip + Vector((0, -0.05, 0))) @ Matrix.Rotation(math.pi / 2, 4, "X")
    toonify(m)
    add_outline(lid, ppm)
    lid.hide_render = True
    return lid


# ---------------------------------------------------------------- main

def main():
    args = parse_args()
    cfg = load_cfg()
    bpy.ops.wm.read_factory_settings(use_empty=True)
    if args.standin:
        sys.path.insert(0, HERE)
        import standin_gorilla
        objs = standin_gorilla.build()
        front = "+X"
    elif args.rigged:
        bpy.ops.wm.open_mainfile(filepath=os.path.abspath(args.rigged))
        objs = [o for o in bpy.data.objects if o.type in {"MESH", "ARMATURE"}]
        front = None
    elif args.model:
        objs = import_model(os.path.abspath(args.model))
        front = args.front
    else:
        raise SystemExit("Pass --model <file> or --standin")
    if front is not None:
        place_model(objs, front, args.height)
    apply_look([o for o in objs if o.name != "PROP_carry_item"], cfg["pixels_per_metre"])
    setup_render(cfg)
    arm = find_armature(objs)
    if args.standin:
        standin_gorilla.animate(arm, cfg)
    if args.rigged and "PROP_carry_item" not in bpy.data.objects:
        add_carry_lid(arm, cfg["pixels_per_metre"])
    build_timeline(cfg, arm)
    if not any(o.name == "PROP_carry_item" for o in bpy.data.objects):
        print("[gerald] tip: name the held item PROP_carry_item; pass B shows it, A and C hide it")
    out = os.path.abspath(args.out)
    os.makedirs(os.path.dirname(out), exist_ok=True)
    bpy.ops.wm.save_as_mainfile(filepath=out, compress=True)
    print(f"[gerald] saved {out}")


if __name__ == "__main__":
    main()
