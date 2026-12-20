"""Primitive stand-in gorilla, used only to test the render pipeline before the real model arrives.

Blocky shapes rigidly parented to a simple armature, facing +X. animate() keys a placeholder
knuckle-gallop for take 1 (run), a breathing idle for take 9 and a carry pose (left arm up with
a lid) so passes A, B and C all show something. Everything else holds the rest pose.
"""

import math

import bpy
from mathutils import Matrix, Quaternion, Vector

FUR = (0.13, 0.11, 0.10, 1.0)
SKIN = (0.42, 0.33, 0.28, 1.0)
LID = (0.55, 0.58, 0.60, 1.0)

# name: (head, tail, parent)   metres, X forward, Z up
BONES = {
    "root": ((0, 0, 0), (0, 0, 0.25), None),
    "hips": ((-0.28, 0, 0.72), (0.05, 0, 0.86), "root"),
    "chest": ((0.05, 0, 0.86), (0.30, 0, 1.08), "hips"),
    "head": ((0.33, 0, 1.12), (0.55, 0, 1.18), "chest"),
}
for side, y in (("L", 0.27), ("R", -0.27)):
    BONES[f"upperarm.{side}"] = ((0.26, y, 1.02), (0.31, y * 1.1, 0.56), "chest")
    BONES[f"forearm.{side}"] = ((0.31, y * 1.1, 0.56), (0.33, y * 1.1, 0.10), f"upperarm.{side}")
    BONES[f"thigh.{side}"] = ((-0.26, y * 0.75, 0.70), (-0.14, y * 0.8, 0.38), "hips")
    BONES[f"shin.{side}"] = ((-0.14, y * 0.8, 0.38), (-0.24, y * 0.8, 0.06), f"thigh.{side}")


def _mat(name, rgba):
    m = bpy.data.materials.get(name) or bpy.data.materials.new(name)
    m.use_nodes = True
    m.node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value = rgba
    return m


def _blob(name, a, b, radius, mat, arm, bone, squash=1.0):
    """Ellipsoid from a to b, rigidly attached to bone."""
    a, b = Vector(a), Vector(b)
    bpy.ops.mesh.primitive_uv_sphere_add(segments=16, ring_count=8, radius=1.0)
    ob = bpy.context.object
    ob.name = name
    ob.data.materials.append(mat)
    d = b - a
    length = max(d.length, 1e-3)
    rot = d.normalized().to_track_quat("Z", "Y").to_matrix().to_4x4()
    scale = Matrix.Diagonal((radius, radius * squash, length / 2 + radius * 0.3, 1))
    world = Matrix.Translation((a + b) / 2) @ rot @ scale
    for p in ob.data.polygons:
        p.use_smooth = False
    ob.parent = arm
    ob.parent_type = "BONE"
    ob.parent_bone = bone
    ob.matrix_world = world
    return ob


def build():
    bpy.ops.object.armature_add(enter_editmode=True)
    arm = bpy.context.object
    arm.name = "GERALD_rig"
    eb = arm.data.edit_bones
    eb.remove(eb[0])
    for name, (h, t, parent) in BONES.items():
        b = eb.new(name)
        b.head, b.tail = h, t
        b.roll = 0
        if parent:
            b.parent = eb[parent]
            b.use_connect = Vector(eb[parent].tail) == Vector(h)
    bpy.ops.object.mode_set(mode="OBJECT")
    for pb in arm.pose.bones:
        pb.rotation_mode = "QUATERNION"
    fur, skin, lid = _mat("M_fur", FUR), _mat("M_skin", SKIN), _mat("M_lid", LID)
    objs = [arm]
    B = BONES
    objs.append(_blob("body", (-0.30, 0, 0.74), (0.26, 0, 1.02), 0.27, fur, arm, "hips", squash=0.95))
    objs.append(_blob("chestplate", (0.10, 0, 0.82), (0.30, 0, 0.98), 0.18, skin, arm, "chest", squash=1.15))
    objs.append(_blob("head", (0.34, 0, 1.16), (0.46, 0, 1.18), 0.15, fur, arm, "head"))
    objs.append(_blob("face", (0.50, 0, 1.14), (0.55, 0, 1.13), 0.10, skin, arm, "head", squash=1.2))
    for s in "LR":
        objs.append(_blob(f"upperarm.{s}", *B[f"upperarm.{s}"][:2], 0.10, fur, arm, f"upperarm.{s}"))
        objs.append(_blob(f"forearm.{s}", *B[f"forearm.{s}"][:2], 0.085, fur, arm, f"forearm.{s}"))
        h = Vector(B[f"forearm.{s}"][1])
        objs.append(_blob(f"hand.{s}", h + Vector((0, 0, 0.02)), h + Vector((0.08, 0, 0.0)), 0.07, skin, arm, f"forearm.{s}"))
        objs.append(_blob(f"thigh.{s}", *B[f"thigh.{s}"][:2], 0.11, fur, arm, f"thigh.{s}"))
        objs.append(_blob(f"shin.{s}", *B[f"shin.{s}"][:2], 0.08, fur, arm, f"shin.{s}"))
        f = Vector(B[f"shin.{s}"][1])
        objs.append(_blob(f"foot.{s}", f + Vector((-0.02, 0, 0)), f + Vector((0.14, 0, -0.01)), 0.06, skin, arm, f"shin.{s}"))
    # held item for the carry pass: a trash-can lid in the left hand
    hl = Vector(B["forearm.L"][1])
    bpy.ops.mesh.primitive_cylinder_add(vertices=20, radius=0.24, depth=0.03)
    lidob = bpy.context.object
    lidob.name = "PROP_carry_item"
    lidob.data.materials.append(lid)
    lidob.parent, lidob.parent_type, lidob.parent_bone = arm, "BONE", "forearm.L"
    lidob.matrix_world = Matrix.Translation(hl + Vector((0.06, 0.10, 0.0))) @ Matrix.Rotation(math.pi / 2, 4, "X")
    lidob.hide_render = True
    objs.append(lidob)
    return objs


# ---------------------------------------------------------------- animation helpers

def _world_rot(arm, bone_name, axis, angle):
    """Pose quaternion that turns a bone by angle about a world axis (rest-relative)."""
    rest = arm.data.bones[bone_name].matrix_local.to_quaternion()
    q = Quaternion(axis, angle)
    return rest.inverted() @ q @ rest


def _key_rot(arm, act, bone, frame, axis, angle):
    pb = arm.pose.bones[bone]
    pb.rotation_quaternion = _world_rot(arm, bone, axis, angle)
    pb.keyframe_insert("rotation_quaternion", frame=frame, group=bone)


def _key_loc(arm, bone, frame, loc):
    pb = arm.pose.bones[bone]
    pb.location = loc
    pb.keyframe_insert("location", frame=frame, group=bone)


def _reset(arm):
    for pb in arm.pose.bones:
        pb.location = (0, 0, 0)
        pb.rotation_quaternion = (1, 0, 0, 0)


def _cyclic(act):
    for fc in _fcurves(act):
        fc.modifiers.new("CYCLES")


def _fcurves(act):
    if hasattr(act, "layers") and len(act.layers):
        out = []
        for layer in act.layers:
            for strip in layer.strips:
                for cb in strip.channelbags:
                    out.extend(cb.fcurves)
        return out
    return list(getattr(act, "fcurves", []))


def animate(arm, cfg):
    Y = Vector((0, 1, 0))  # side-to-side axis: positive angle swings a limb backward (toward -X)
    ad = arm.animation_data or arm.animation_data_create()

    # take 1: knuckle gallop, 12 frames, loops (frame 13 == frame 1)
    run = bpy.data.actions.new("take01_run")
    ad.action = run
    n = 12
    for f in range(1, n + 2):
        ph = 2 * math.pi * (f - 1) / n
        _reset(arm)
        _key_loc(arm, "root", f, (0, 0, 0.05 * abs(math.sin(ph))))  # in place, bob only
        _key_rot(arm, run, "hips", f, Y, 0.10 * math.sin(ph * 2 + 0.6))
        _key_rot(arm, run, "chest", f, Y, -0.06 * math.sin(ph * 2))
        _key_rot(arm, run, "head", f, Y, 0.08 * math.sin(ph * 2 + 1.2))
        for s, off in (("L", 0.0), ("R", 0.55)):  # gallop: arms nearly together, slight lead
            a = ph + off
            _key_rot(arm, run, f"upperarm.{s}", f, Y, 0.65 * math.sin(a))
            _key_rot(arm, run, f"forearm.{s}", f, Y, 0.35 * max(0.0, math.sin(a + 1.2)))
        for s, off in (("L", math.pi), ("R", math.pi + 0.55)):
            a = ph + off
            _key_rot(arm, run, f"thigh.{s}", f, Y, -0.55 * math.sin(a))
            _key_rot(arm, run, f"shin.{s}", f, Y, 0.45 * max(0.0, math.sin(a - 1.0)))

    # take 9: idle breathing, 16 frames, loops; then a hop into the run (17-22)
    idle = bpy.data.actions.new("take09_idle_start")
    ad.action = idle
    for f in range(1, 23):
        _reset(arm)
        if f <= 16:
            b = math.sin(2 * math.pi * (f - 1) / 16)
            _key_loc(arm, "root", f, (0, 0, 0.012 * b))
            _key_rot(arm, idle, "chest", f, Y, -0.04 * b)
            _key_rot(arm, idle, "head", f, Y, 0.05 * b)
        else:
            k = (f - 17) / 5
            _key_loc(arm, "root", f, (0, 0, 0.25 * math.sin(math.pi * k)))
            _key_rot(arm, idle, "upperarm.L", f, Y, -0.8 * math.sin(math.pi * k))
            _key_rot(arm, idle, "upperarm.R", f, Y, -0.8 * math.sin(math.pi * k))

    # carry pose: left arm held up and forward with the lid (replaces only these bones)
    carry = bpy.data.actions.new("carry_pose")
    ad.action = carry
    _reset(arm)
    _key_rot(arm, carry, "upperarm.L", 1, Y, -1.9)
    _key_rot(arm, carry, "forearm.L", 1, Y, -0.6)
    ad.action = None
    _reset(arm)
    for act in (run, idle, carry):
        act.use_fake_user = True
    _cyclic(run)
