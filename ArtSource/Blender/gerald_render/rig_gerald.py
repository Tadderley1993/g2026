"""Rig Gerald: fit a gorilla skeleton to the model and skin it with automatic weights.

    python rig_gerald.py --model gerald_uv_v2.glb --front=-X --out ../gerald_rigged.blend

The skeleton is defined in proportions of the model's height (JOINTS below, measured on the
Tripo v1 model in an A-pose, facing +X). A new model with similar proportions reuses the same
skeleton, so the take actions keep working: re-run this with the new model, then gerald_scene.py.
Bone names follow Blender's .L/.R convention so poses can be mirrored.
"""
import argparse
import math
import os
import sys

import bpy
import bmesh  # after bpy
from mathutils import Matrix, Vector

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
import gerald_scene as gs  # noqa: E402

STAND_HEIGHT = 2.35  # metres standing upright; the crouched knuckle-gallop then tops out near the 1.6 m collider

# (head, tail, parent) in units of model height; X forward, Y left, Z up. .L bones are +Y.
JOINTS = {
    "root":   ((0.0, 0, 0.0), (-0.12, 0, 0.0), None),
    "pelvis": ((-0.01, 0, 0.42), (-0.01, 0, 0.52), "root"),
    "spine":  ((-0.01, 0, 0.52), (-0.02, 0, 0.64), "pelvis"),
    "chest":  ((-0.02, 0, 0.64), (-0.02, 0, 0.76), "spine"),
    "neck":   ((-0.02, 0, 0.76), (0.0, 0, 0.83), "chest"),
    "head":   ((0.0, 0, 0.83), (0.02, 0, 1.0), "neck"),
    "jaw":    ((0.02, 0, 0.86), (0.12, 0, 0.80), "head"),
}
SIDE = {
    "shoulder":  ((-0.02, 0.05, 0.73), (-0.02, 0.17, 0.73), "chest"),
    "upper_arm": ((-0.02, 0.19, 0.72), (-0.04, 0.26, 0.52), "shoulder"),
    "forearm":   ((-0.04, 0.26, 0.52), (-0.01, 0.30, 0.34), "upper_arm"),
    "hand":      ((-0.01, 0.30, 0.34), (0.0, 0.315, 0.29), "forearm"),
    "fingers":   ((0.0, 0.315, 0.29), (0.01, 0.32, 0.23), "hand"),
    "thigh":     ((-0.01, 0.08, 0.41), (0.0, 0.10, 0.22), "pelvis"),
    "shin":      ((0.0, 0.10, 0.22), (-0.03, 0.10, 0.07), "thigh"),
    "foot":      ((-0.03, 0.10, 0.07), (0.06, 0.11, 0.02), "shin"),
    "toes":      ((0.06, 0.11, 0.02), (0.12, 0.11, 0.01), "foot"),
}
for name, (h, t, p) in SIDE.items():
    for s, sign in (("L", 1), ("R", -1)):
        JOINTS[f"{name}.{s}"] = ((h[0], h[1] * sign, h[2]), (t[0], t[1] * sign, t[2]),
                                 f"{p}.{s}" if p in SIDE else p)


def prepare_mesh(objs, front):
    """Merge into one mesh, weld split vertices, face +X, feet on z=0, scale to STAND_HEIGHT, apply."""
    meshes = [o for o in objs if o.type == "MESH"]
    holder = gs.place_model(objs, front, STAND_HEIGHT)
    for ob in meshes:
        mw = ob.matrix_world.copy()
        ob.parent = None
        ob.matrix_world = mw
    for ob in objs:
        if ob.type not in {"MESH"}:
            bpy.data.objects.remove(ob)
    bpy.data.objects.remove(holder)
    bpy.ops.object.select_all(action="DESELECT")
    for ob in meshes:
        ob.select_set(True)
    bpy.context.view_layer.objects.active = meshes[0]
    if len(meshes) > 1:
        bpy.ops.object.join()
    ob = bpy.context.view_layer.objects.active
    bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
    bm = bmesh.new()
    bm.from_mesh(ob.data)
    bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=1e-5 * STAND_HEIGHT)
    bm.to_mesh(ob.data)
    bm.free()
    ob.name = "GERALD_body"
    return ob


def build_armature(height):
    bpy.ops.object.armature_add(enter_editmode=True)
    arm = bpy.context.object
    arm.name = "GERALD_rig"
    arm.data.name = "GERALD_rig"
    eb = arm.data.edit_bones
    eb.remove(eb[0])
    for name, (h, t, p) in JOINTS.items():
        b = eb.new(name)
        b.head = Vector(h) * height
        b.tail = Vector(t) * height
        b.roll = 0.0
    for name, (h, t, p) in JOINTS.items():
        if p:
            eb[name].parent = eb[p]
            eb[name].use_connect = (Vector(JOINTS[p][1]) - Vector(h)).length < 1e-6
    # roll so local X points sideways on every limb and spine bone: rotating about X then swings
    # forward/back in the side view, which is almost all of Gerald's animation.
    for b in eb:
        d = b.vector.normalized()
        b.align_roll(Vector((0, 0, 1)) if abs(d.x) > 0.7 or abs(d.y) > 0.7 else Vector((1, 0, 0)))
    eb["root"].use_deform = False
    add_controls(eb, height)
    bpy.ops.object.mode_set(mode="OBJECT")
    add_constraints(arm)
    for pb in arm.pose.bones:
        pb.rotation_mode = "XYZ"
    arm.data.display_type = "STICK"
    arm.show_in_front = True
    return arm


CONTROL_PREFIXES = ("ik_", "pole_")


def add_controls(eb, height):
    """IK targets for hands and feet (so contacts stay planted) and pole targets, parented to root."""
    for s in "LR":
        for limb, lower, end, pole_dir in (("foot", "shin", "foot", 1), ("hand", "forearm", "hand", -1)):
            src = eb[f"{end}.{s}"]
            ik = eb.new(f"ik_{limb}.{s}")
            ik.head, ik.tail, ik.roll = src.head.copy(), src.tail.copy(), src.roll
            ik.parent = eb["root"]
            ik.use_deform = False
            joint = eb[f"{lower}.{s}"].head
            pole = eb.new(f"pole_{'knee' if limb == 'foot' else 'elbow'}.{s}")
            pole.head = joint + Vector((0.35 * height * pole_dir, 0, 0))
            pole.tail = pole.head + Vector((0, 0, 0.05 * height))
            pole.parent = eb["root"]
            pole.use_deform = False


def add_constraints(arm):
    for s in "LR":
        for lower, end, limb, pole in (("shin", "foot", "foot", "knee"), ("forearm", "hand", "hand", "elbow")):
            pb = arm.pose.bones[f"{lower}.{s}"]
            c = pb.constraints.new("IK")
            c.name = "IK"
            c.target, c.subtarget = arm, f"ik_{limb}.{s}"
            c.pole_target, c.pole_subtarget = arm, f"pole_{pole}.{s}"
            c.chain_count = 2
            c.pole_angle = math.pi / 2 if lower == "shin" else -math.pi / 2
            r = arm.pose.bones[f"{end}.{s}"].constraints.new("COPY_ROTATION")
            r.name = "IK_rot"
            r.target, r.subtarget = arm, f"ik_{limb}.{s}"
        # arms start in FK (influence 0): takes switch them on where the hands touch the ground
        arm.pose.bones[f"forearm.{s}"].constraints["IK"].influence = 0.0
        arm.pose.bones[f"hand.{s}"].constraints["IK_rot"].influence = 0.0


def fix_finger_weights(body, arm):
    """Automatic weights leave the fingers on the hand bone, so they cannot curl into a fist.
    Hand everything past the knuckles to the fingers bone, with a short blend at the knuckles."""
    mw = body.matrix_world
    groups = {g.name: g for g in body.vertex_groups}
    for s in SIDES_LR:
        fb = arm.data.bones[f"fingers.{s}"]
        k = arm.matrix_world @ fb.head_local
        t = arm.matrix_world @ fb.tail_local
        axis = (t - k).normalized()
        length = (t - k).length
        reach = 0.09 * STAND_HEIGHT
        keep = {f"fingers.{s}", f"hand.{s}"}
        for v in body.data.vertices:
            co = mw @ v.co
            d = (co - k).dot(axis)
            if d < -0.015 * STAND_HEIGHT or d > length * 1.6:
                continue
            closest = k + axis * max(0.0, min(d, length))
            if (co - closest).length > reach:
                continue
            # only vertices already owned by this hand
            names = {body.vertex_groups[g.group].name: g.weight for g in v.groups}
            if names.get(f"hand.{s}", 0) + names.get(f"fingers.{s}", 0) < 0.3:
                continue
            w = max(0.0, min(1.0, (d + 0.015 * STAND_HEIGHT) / (0.03 * STAND_HEIGHT)))
            for name in list(names):
                if name not in keep:
                    groups[name].remove([v.index])
            groups[f"fingers.{s}"].add([v.index], w, "REPLACE")
            groups[f"hand.{s}"].add([v.index], 1 - w, "REPLACE")


SIDES_LR = ("L", "R")


def skin(body, arm):
    bpy.ops.object.select_all(action="DESELECT")
    body.select_set(True)
    arm.select_set(True)
    bpy.context.view_layer.objects.active = arm
    ctrl = [b for b in arm.data.bones if b.name.startswith(CONTROL_PREFIXES)]
    bpy.ops.object.parent_set(type="ARMATURE_AUTO")
    fix_finger_weights(body, arm)
    missing = [v.index for v in body.data.vertices if not v.groups]
    print(f"[rig] vertices with no weights: {len(missing)}")
    return missing


def main():
    argv = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else sys.argv[1:]
    p = argparse.ArgumentParser()
    p.add_argument("--model", required=True)
    p.add_argument("--front", default="-Y")
    p.add_argument("--out", default=os.path.join(HERE, "..", "gerald_rigged.blend"))
    p.add_argument("--no-skin", action="store_true")
    a = p.parse_args(argv)
    bpy.ops.wm.read_factory_settings(use_empty=True)
    objs = gs.import_model(os.path.abspath(a.model))
    body = prepare_mesh(objs, a.front)
    arm = build_armature(STAND_HEIGHT)
    if not a.no_skin:
        skin(body, arm)
    bpy.ops.wm.save_as_mainfile(filepath=os.path.abspath(a.out), compress=True)
    print(f"[rig] saved {a.out}")


if __name__ == "__main__":
    main()
