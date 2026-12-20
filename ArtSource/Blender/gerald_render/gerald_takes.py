"""Gerald's 9 animation takes, keyed onto the rig from rig_gerald.py.

    python gerald_takes.py --rig ../gerald_rigged.blend --out ../gerald_anim.blend

Each take becomes an action (take01_run ... take09_idle_start) plus the carry_pose action, then
gerald_scene.build_timeline() lays them out on the timeline with markers.

Poses are written as small dicts:
    "spine": (x, y, z)                 FK rotation in degrees. +X swings forward (limbs) or leans
                                       forward (spine); knees bend with -X on the shin.
    "pelvis": {"loc": (dx, dy, dz), "rot": (x, y, z)}   world offset in metres from rest + rotation
    "ik_foot.L": {"loc": (dx, dy, dz), "rot": (x, y, z)} hand/foot targets, world offset from rest
    "ik_arm.L": 0..1                   IK influence for that arm (1 = hand planted, 0 = free FK arm)
Anything left out of a pose goes back to rest.
"""

import argparse
import json
import math
import os
import sys

import bpy
from mathutils import Euler, Matrix, Vector

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)

R = math.radians
SIDES = ("L", "R")


# ---------------------------------------------------------------- pose helpers

class Rig:
    def __init__(self, arm):
        self.arm = arm
        self.P = arm.pose.bones
        self.rest = {b.name: b.matrix_local.copy() for b in arm.data.bones}
        # pose offsets below are written for a 1.9 m model; scale them to this rig
        self.s = self.rest["head"].translation.z / (0.83 * 1.9)

    def reset(self):
        for pb in self.P:
            pb.location = (0, 0, 0)
            pb.rotation_euler = (0, 0, 0)
            pb.scale = (1, 1, 1)
        for s in SIDES:
            self.P[f"forearm.{s}"].constraints["IK"].influence = 0.0
            self.P[f"hand.{s}"].constraints["IK_rot"].influence = 0.0

    def world_offset(self, name, d):
        """Pose-space location that moves a bone's head by world vector d (unrotated parent)."""
        rest = self.rest[name]
        parent = self.arm.data.bones[name].parent
        if parent is not None:
            # bone location is in the bone's rest frame relative to the parent's posed frame;
            # control bones and pelvis hang off root, which never rotates, so the rest frame is enough
            pass
        return rest.to_3x3().inverted() @ Vector(d)

    def apply(self, pose):
        self.reset()
        for k, v in pose.items():
            if k.startswith("ik_arm."):
                s = k[-1]
                self.P[f"forearm.{s}"].constraints["IK"].influence = v
                self.P[f"hand.{s}"].constraints["IK_rot"].influence = v
                continue
            pb = self.P[k]
            if isinstance(v, dict):
                if "loc" in v:
                    pb.location = self.world_offset(k, [c * self.s for c in v["loc"]])
                if "rot" in v:
                    pb.rotation_euler = Euler([R(a) for a in v["rot"]])
            else:
                if k.startswith("fingers."):
                    # poses give the curl as X (negative = into a fist); the palms face the body, so the
                    # real curl axis is the bone's Z, mirrored between sides
                    v = (0, v[1], v[0] if k.endswith("R") else -v[0])
                pb.rotation_euler = Euler([R(a) for a in v])

    def key(self, frame):
        for pb in self.P:
            pb.keyframe_insert("location", frame=frame, group=pb.name)
            pb.keyframe_insert("rotation_euler", frame=frame, group=pb.name)
        for s in SIDES:
            self.P[f"forearm.{s}"].constraints["IK"].keyframe_insert("influence", frame=frame)
            self.P[f"hand.{s}"].constraints["IK_rot"].keyframe_insert("influence", frame=frame)


def lerp(a, b, t):
    return a + (b - a) * t


def smooth(t):
    return t * t * (3 - 2 * t)


def mix_pose(a, b, t):
    """Blend two pose dicts (missing entries count as rest)."""
    out = {}
    for k in set(a) | set(b):
        va, vb = a.get(k), b.get(k)
        if k.startswith("ik_arm."):
            out[k] = lerp(va or 0.0, vb or 0.0, t)
        elif isinstance(va, dict) or isinstance(vb, dict):
            va, vb = va or {}, vb or {}
            d = {}
            for kk in ("loc", "rot"):
                x, y = va.get(kk, (0, 0, 0)), vb.get(kk, (0, 0, 0))
                d[kk] = tuple(lerp(p, q, t) for p, q in zip(x, y))
            out[k] = d
        else:
            x, y = va or (0, 0, 0), vb or (0, 0, 0)
            out[k] = tuple(lerp(p, q, t) for p, q in zip(x, y))
    return out


def over(base, **changes):
    """Copy of base with some entries replaced. Use bone names with _ for . (thigh_L)."""
    out = dict(base)
    for k, v in changes.items():
        out[k.replace("_L", ".L").replace("_R", ".R")] = v
    return out


def new_action(rig, name):
    ad = rig.arm.animation_data or rig.arm.animation_data_create()
    old = bpy.data.actions.get(name)
    if old:
        bpy.data.actions.remove(old)
    act = bpy.data.actions.new(name)
    act.use_fake_user = True
    ad.action = act
    return act


def key_poses(rig, name, keys, length, cyclic=False):
    """keys: list of (frame, pose). Linear in-betweens are left to Blender's Bezier curves."""
    act = new_action(rig, name)
    for f, pose in keys:
        rig.apply(pose)
        rig.key(f)
    rig.arm.animation_data.action = None
    act.frame_range = (1, length)
    return act


# ---------------------------------------------------------------- shared poses

# Knuckle-gallop stance: hips lowered and pitched, torso low, head up looking ahead, hands planted.
STANCE = {
    "pelvis": {"loc": (0.0, 0, -0.25), "rot": (50, 0, 0)},
    "spine": (15, 0, 0),
    "chest": (5, 0, 0),
    "neck": (-40, 0, 0),
    "head": (-32, 0, 0),
    "fingers.L": (-95, 0, 0),
    "fingers.R": (-95, 0, 0),
    "toes.L": (0, 0, 0),
    "toes.R": (0, 0, 0),
    "ik_arm.L": 1.0,
    "ik_arm.R": 1.0,
    "ik_hand.L": {"loc": (0.69, -0.15, -0.52)},
    "ik_hand.R": {"loc": (0.69, 0.15, -0.52)},
    "ik_foot.L": {"loc": (0.0, 0, 0)},
    "ik_foot.R": {"loc": (0.0, 0, 0)},
}

# Upright-ish standing pose used for idle (arms hang, slight forward lean, knuckles near ground).
STAND = {
    "pelvis": {"loc": (0, 0, -0.06), "rot": (18, 0, 0)},
    "spine": (10, 0, 0),
    "chest": (6, 0, 0),
    "neck": (-18, 0, 0),
    "head": (-14, 0, 0),
    "upper_arm.L": (14, 0, 6),
    "upper_arm.R": (14, 0, -6),
    "forearm.L": (16, 0, 0),
    "forearm.R": (16, 0, 0),
    "fingers.L": (-60, 0, 0),
    "fingers.R": (-60, 0, 0),
    "thigh.L": (14, 0, 0),
    "thigh.R": (14, 0, 0),
    "shin.L": (-22, 0, 0),
    "shin.R": (-22, 0, 0),
    "foot.L": (8, 0, 0),
    "foot.R": (8, 0, 0),
}


def limb_path(phase, contact, stride, lift):
    """Treadmill path of a hand or foot: on the ground it slides back, in the air it arcs forward."""
    phase %= 1.0
    if phase < contact:
        return stride / 2 - stride * (phase / contact), 0.0
    u = (phase - contact) / (1 - contact)
    return -stride / 2 + stride * smooth(u), lift * math.sin(math.pi * u)


def path_at(points, u):
    """Piecewise-linear point on [(u, x, z), ...] (u ascending from 0 to 1)."""
    for (u0, x0, z0), (u1, x1, z1) in zip(points, points[1:]):
        if u <= u1:
            k = 0 if u1 == u0 else (u - u0) / (u1 - u0)
            k = smooth(k)
            return lerp(x0, x1, k), lerp(z0, z1, k)
    return points[-1][1], points[-1][2]


# Run v2 (2026-12-20), matched to Terrence's reference clip: a steady knuckle-run where diagonal
# limbs move together (left arm with right leg). The reference cycle is 16 frames at 24 fps; it is
# resampled to the 12-frame loop. Key reads from the clip: back nearly level with the shoulders a
# little higher than the hips, head low and forward, long straight arm reaches onto the knuckles,
# and the free leg kicking up high behind before it swings forward under the belly.
# Paths are (cycle position, x, z) offsets in metres (1.9 m units) from the IK target's rest spot.
LEG_PATH = [(0.00, 0.10, 0.0), (0.45, -0.32, 0.0),            # planted, body passes over it
            (0.60, -0.44, 0.40), (0.80, -0.16, 0.28), (1.00, 0.10, 0.0)]  # kick up behind, swing through
ARM_PATH = [(0.00, 0.28, 0.0), (0.50, -0.24, 0.0),            # knuckles down, pushing back
            (0.68, -0.16, 0.20), (0.86, 0.22, 0.14), (1.00, 0.28, 0.0)]   # lift with a bent elbow, reach
ARM_CENTRE = (0.73, -0.52)  # hand target offset (x, z) for the stride centre
PHASE = {"arm.L": 0.0, "leg.R": 0.04, "arm.R": 0.5, "leg.L": 0.54}


def run_pose(t, carry=False):
    """Knuckle-run pose at cycle position t in [0, 1)."""
    p = dict(STANCE)
    stride = 4 * math.pi * t  # two strides (one per side) per cycle
    bob = 0.025 * math.cos(stride)
    p["pelvis"] = {"loc": (0.0, 0, -0.10 + bob), "rot": (68 + 2 * math.sin(stride), 0, 4 * math.sin(2 * math.pi * t))}
    p["spine"] = (16, 0, 0)
    p["chest"] = (6 - 2 * math.sin(stride), 7 * math.sin(2 * math.pi * t), 0)  # shoulders swing with the arms
    p["neck"] = (-35, -4 * math.sin(2 * math.pi * t), 0)
    p["head"] = (-40 + 2 * math.sin(stride), 0, 0)
    for s in SIDES:
        u = (t + PHASE[f"leg.{s}"]) % 1.0
        x, z = path_at(LEG_PATH, u)
        lift = math.sin(math.pi * (u - 0.45) / 0.55) if u > 0.45 else 0.0
        p[f"ik_foot.{s}"] = {"loc": (x, 0, z), "rot": (70 * lift, 0, 0)}  # sole turns up behind in the kick
        u = (t + PHASE[f"arm.{s}"]) % 1.0
        x, z = path_at(ARM_PATH, u)
        side = -0.15 if s == "L" else 0.15
        p[f"ik_hand.{s}"] = {"loc": (ARM_CENTRE[0] + x, side, ARM_CENTRE[1] + z)}
    if carry:
        p.update(CARRY_ARM)
    return p


# Carry layer: left arm held up and forward with the item (only these bones are keyed in carry_pose)
CARRY_ARM = {
    "ik_arm.L": 0.0,
    "shoulder.L": (0, 0, 10),
    "upper_arm.L": (165, 0, 10),
    "forearm.L": (25, 0, 0),
    "hand.L": (0, 0, 0),
    "fingers.L": (-50, 0, 0),
}


def take01_run(rig, length):
    keys = [(f, run_pose((f - 1) / length)) for f in range(1, length + 2)]
    return key_poses(rig, "take01_run", keys, length, cyclic=True)


# ---------------------------------------------------------------- airborne and slide bases
# The game moves Gerald up and down, so in the air the body stays near its run height and the
# feet tuck up towards it instead of the body leaving the ground.

def air(pitch=25, tuck=0.30, arms=None, **extra):
    p = {
        "pelvis": {"loc": (0, 0, -0.18), "rot": (pitch, 0, 0)},
        "spine": (10, 0, 0), "chest": (5, 0, 0),
        "neck": (-0.6 * pitch - 6, 0, 0), "head": (-0.4 * pitch - 6, 0, 0),
        "ik_foot.L": {"loc": (0.05, 0, tuck), "rot": (-20, 0, 0)},
        "ik_foot.R": {"loc": (-0.03, 0, tuck - 0.04), "rot": (-20, 0, 0)},
        "fingers.L": (-60, 0, 0), "fingers.R": (-60, 0, 0),
    }
    p.update(arms or ARMS_TUCK)
    for k, v in extra.items():
        p[k.replace("_L", ".L").replace("_R", ".R")] = v
    return p


ARMS_TUCK = {"upper_arm.L": (35, 0, 12), "upper_arm.R": (35, 0, -12),
             "forearm.L": (80, 0, 0), "forearm.R": (80, 0, 0)}
ARMS_OUT = {"upper_arm.L": (40, 0, 70), "upper_arm.R": (40, 0, -70),
            "forearm.L": (25, 0, 0), "forearm.R": (25, 0, 0), "fingers.L": (-20, 0, 0), "fingers.R": (-20, 0, 0)}
ARMS_UP = {"upper_arm.L": (150, 0, 25), "upper_arm.R": (150, 0, -25),
           "forearm.L": (20, 0, 0), "forearm.R": (20, 0, 0), "fingers.L": (-15, 0, 0), "fingers.R": (-15, 0, 0)}
ARMS_DOWN = {"upper_arm.L": (-10, 0, 5), "upper_arm.R": (-10, 0, -5),
             "forearm.L": (0, 0, 0), "forearm.R": (0, 0, 0), "fingers.L": (-100, 0, 0), "fingers.R": (-100, 0, 0)}


def slide(t=0.0, arms=None, **extra):
    """Belly slide on the chest, legs trailing; t in [0,1) adds a small wriggle for the loop."""
    w = math.sin(2 * math.pi * t)
    p = {
        "pelvis": {"loc": (0.10, 0, -0.50 + 0.01 * w), "rot": (84, 0, 0)},
        "spine": (4, 0, 0), "chest": (0, 0, 0),
        "neck": (-55, 0, 0), "head": (-30 + 2 * w, 0, 0),
        "ik_foot.L": {"loc": (-0.62, 0, -0.02 + 0.02 * w), "rot": (70, 0, 0)},
        "ik_foot.R": {"loc": (-0.58, 0, 0.02 - 0.02 * w), "rot": (70, 0, 0)},
        "fingers.L": (-30, 0, 0), "fingers.R": (-30, 0, 0),
    }
    p.update(arms or {"upper_arm.L": (150, 0, 15), "upper_arm.R": (150, 0, -15),
                      "forearm.L": (10 + 4 * w, 0, 0), "forearm.R": (10 - 4 * w, 0, 0)})
    for k, v in extra.items():
        p[k.replace("_L", ".L").replace("_R", ".R")] = v
    return p


def somersault(base, angle):
    """Rotate the whole rig forward by angle degrees about the body centre (root pitch + offset)."""
    p = dict(base)
    c = Vector((0, 0, 0.75))  # body centre in 1.9 m units
    rot = Matrix.Rotation(R(angle), 3, "Y")  # forward roll: head goes +X then down
    off = c - rot @ c
    p["root"] = {"loc": tuple(off), "rot": (angle, 0, 0)}
    return p


def take02_jump(rig, length):
    crouch = run_pose(0.0)
    push = over(air(pitch=35, tuck=0.0), ik_foot_L={"loc": (-0.30, 0, -0.02), "rot": (60, 0, 0)},
                ik_foot_R={"loc": (-0.26, 0, 0.02), "rot": (60, 0, 0)},
                **{"upper_arm.L": (110, 0, 10), "upper_arm.R": (100, 0, -10)})
    rise = air(pitch=20, tuck=0.30)
    apex = over(air(pitch=12, tuck=0.26), head=(-14, -25, 0), neck=(-8, -15, 0))  # deadpan glance
    ball = air(pitch=45, tuck=0.42, arms={"upper_arm.L": (80, 0, 10), "upper_arm.R": (80, 0, -10),
                                          "forearm.L": (110, 0, 0), "forearm.R": (110, 0, 0)})
    fall = air(pitch=15, tuck=0.12, arms=ARMS_OUT)
    reach = air(pitch=30, tuck=0.02, arms={"upper_arm.L": (70, 0, 12), "upper_arm.R": (70, 0, -12),
                                           "forearm.L": (10, 0, 0), "forearm.R": (10, 0, 0)})
    land = over(run_pose(0.0), pelvis={"loc": (0, 0, -0.32), "rot": (54, 0, 0)})
    keys = [
        (1, crouch), (3, push),
        (4, mix_pose(push, rise, 0.5)), (7, rise),
        (8, apex), (9, apex),
        (10, somersault(ball, 0)), (11, somersault(ball, 72)), (12, somersault(ball, 144)),
        (13, somersault(ball, 216)), (14, somersault(ball, 288)), (15, somersault(rise, 360)),
        (16, mix_pose(rise, fall, 0.5)), (17, fall), (19, reach),
        (20, mix_pose(reach, land, 0.6)), (21, land), (22, run_pose(1 / 12)),
    ]
    return key_poses(rig, "take02_jump", keys, length)


def take03_drop_slide(rig, length):
    drop = air(pitch=5, tuck=-0.05, arms=ARMS_DOWN, neck=(-5, 0, 0), head=(-5, 0, 0))
    slam = over(slide(0.0), pelvis={"loc": (0.05, 0, -0.42), "rot": (70, 0, 0)},
                **{"upper_arm.L": (125, 0, 25), "upper_arm.R": (125, 0, -25),
                   "forearm.L": (30, 0, 0), "forearm.R": (30, 0, 0)})
    keys = [(1, drop), (3, over(drop, pelvis={"loc": (0, 0, -0.22), "rot": (8, 0, 0)})),
            (4, mix_pose(drop, slam, 0.5)), (5, slam), (7, slide(0.0))]
    for i, f in enumerate(range(8, 14)):
        keys.append((f, slide(i / 6)))
    keys += [(14, mix_pose(slide(0.0), run_pose(0.0), 0.35)), (15, mix_pose(slide(0.0), run_pose(0.0), 0.75)),
             (16, run_pose(0.0))]
    return key_poses(rig, "take03_drop_slide", keys, length)


def arm_fk(side, upper, fore, hand=(0, 0, 0), fingers=(-40, 0, 0)):
    return {f"ik_arm.{side}": 0.0, f"upper_arm.{side}": upper, f"forearm.{side}": fore,
            f"hand.{side}": hand, f"fingers.{side}": fingers}


def run_with(t, *arm_dicts, **extra):
    p = run_pose(t)
    for d in arm_dicts:
        p.update(d)
    for k, v in extra.items():
        p[k.replace("_L", ".L").replace("_R", ".R")] = v
    return p


def take04_ground_items(rig, length):
    T = lambda f: ((f - 1) % 12) / 12  # noqa: E731  legs keep galloping under the arm actions
    keys = [
        # grab: right arm scoops low and comes back up
        (1, run_with(T(1), arm_fk("R", (60, 0, -10), (10, 0, 0)))),
        (2, run_with(T(2), arm_fk("R", (85, 0, -10), (5, 0, 0), fingers=(-10, 0, 0)))),
        (3, run_with(T(3), arm_fk("R", (70, 0, -10), (60, 0, 0), fingers=(-90, 0, 0)))),
        (4, run_with(T(4), arm_fk("R", (40, 0, -10), (110, 0, 0), fingers=(-90, 0, 0)))),
        (6, run_pose(T(6))),
        # grab lid: left arm reaches back, yanks the lid up
        (7, run_with(T(7), arm_fk("L", (-60, 0, 25), (10, 0, 0), fingers=(-10, 0, 0)), head=(-32, 25, 0))),
        (9, run_with(T(9), arm_fk("L", (-75, 0, 30), (20, 0, 0), fingers=(-90, 0, 0)), head=(-32, 25, 0))),
        (11, run_with(T(11), arm_fk("L", (60, 0, 20), (100, 0, 0), fingers=(-90, 0, 0)))),
        # throw forward: side-arm frisbee flick, release on 14
        (12, run_with(T(12), arm_fk("L", (20, 0, 60), (120, 0, 0), (0, 40, 0), (-90, 0, 0)), chest=(5, 25, 0))),
        (13, run_with(T(13), arm_fk("L", (50, 0, 70), (90, 0, 0), (0, 20, 0), (-90, 0, 0)), chest=(5, 10, 0))),
        (14, run_with(T(14), arm_fk("L", (90, 0, 40), (10, 0, 0), (0, -20, 0), (-10, 0, 0)), chest=(5, -15, 0))),
        (16, run_with(T(16), arm_fk("L", (80, 0, 10), (20, 0, 0)), chest=(5, -5, 0))),
        # drop peel: right hand flicks back over the shoulder without looking
        (17, run_with(T(17), arm_fk("R", (110, 0, -15), (120, 0, 0), fingers=(-80, 0, 0)))),
        (18, run_with(T(18), arm_fk("R", (160, 0, -10), (60, 0, 0), fingers=(-80, 0, 0)))),
        (19, run_with(T(19), arm_fk("R", (170, 0, -10), (10, 0, 0), fingers=(0, 0, 0)))),
        (20, run_pose(T(20))),
        # espresso: snatch, gulp with the head thrown back, eyes wide, then go
        (21, run_with(T(21), arm_fk("R", (90, 0, -10), (10, 0, 0), fingers=(-10, 0, 0)))),
        (22, run_with(T(22), arm_fk("R", (70, 0, -10), (70, 0, 0), fingers=(-80, 0, 0)))),
        (24, run_with(T(24), arm_fk("R", (60, 0, -20), (140, 0, 0), fingers=(-80, 0, 0)),
                      neck=(-55, 0, 0), head=(-45, 0, 0), jaw=(-20, 0, 0))),
        (26, run_with(T(26), arm_fk("R", (70, 0, -25), (150, 0, 0), fingers=(-80, 0, 0)),
                      neck=(-60, 0, 0), head=(-50, 0, 0), jaw=(-25, 0, 0))),
        (27, run_with(T(27), arm_fk("R", (40, 0, -10), (60, 0, 0)), neck=(-35, 0, 0), head=(-20, 0, 0))),
        (28, run_pose(T(28))),
    ]
    return key_poses(rig, "take04_ground_items", keys, length)


def take05_air_slide_items(rig, length):
    a = air(pitch=20, tuck=0.28)
    keys = [
        (1, over(a, **arm_fk("R", (100, 0, -10), (30, 0, 0), fingers=(-10, 0, 0)))),
        (2, over(a, **arm_fk("R", (160, 0, -10), (10, 0, 0), fingers=(-10, 0, 0)))),
        (3, over(a, **arm_fk("R", (140, 0, -10), (70, 0, 0), fingers=(-90, 0, 0)))),
        (4, over(a, **arm_fk("L", (170, 0, 20), (110, 0, 0), fingers=(-90, 0, 0)), chest=(5, 20, 0))),
        (5, over(a, **arm_fk("L", (180, 0, 10), (60, 0, 0), fingers=(-90, 0, 0)), chest=(10, 5, 0))),
        (6, over(a, **arm_fk("L", (120, 0, 10), (5, 0, 0), fingers=(-5, 0, 0)), chest=(15, -15, 0))),
        (7, over(a, **arm_fk("L", (70, 0, 10), (30, 0, 0)), chest=(10, -5, 0))),
        (8, over(a, **arm_fk("R", (20, 0, -30), (40, 0, 0), fingers=(-80, 0, 0)))),
        (9, over(a, **arm_fk("R", (-20, 0, -30), (10, 0, 0), fingers=(0, 0, 0)))),
        (10, over(a, **arm_fk("R", (-10, 0, -20), (20, 0, 0), fingers=(-30, 0, 0)))),
        (11, slide(0.0, arms={"upper_arm.L": (120, 0, 15), "forearm.L": (120, 0, 0), "fingers.L": (-90, 0, 0),
                              "upper_arm.R": (150, 0, -15), "forearm.R": (10, 0, 0)}, head=(-30, 0, 0))),
        (12, slide(0.0, arms={"upper_arm.L": (150, 0, 25), "forearm.L": (90, 0, 0), "fingers.L": (-90, 0, 0),
                              "upper_arm.R": (150, 0, -15), "forearm.R": (10, 0, 0)}, head=(-30, 0, 0))),
        (13, slide(0.0, arms={"upper_arm.L": (175, 0, 10), "forearm.L": (5, 0, 0), "fingers.L": (0, 0, 0),
                              "upper_arm.R": (150, 0, -15), "forearm.R": (10, 0, 0)}, head=(-30, 0, 0))),
        (14, slide(0.0)),
    ]
    return key_poses(rig, "take05_air_slide_items", keys, length)


def take06_hits(rig, length):
    trip = over(run_pose(0.25), pelvis={"loc": (0.05, 0, -0.30), "rot": (68, 0, 0)},
                neck=(-10, 0, 0), head=(-5, 0, 0),
                ik_foot_L={"loc": (-0.45, 0, 0.30), "rot": (70, 0, 0)},
                **arm_fk("L", (30, 0, 60), (30, 0, 0), fingers=(-10, 0, 0)))
    catch = over(run_pose(0.55), pelvis={"loc": (0.08, 0, -0.33), "rot": (60, 0, 0)},
                 **{"ik_hand.L": {"loc": (0.86, -0.15, -0.52)}, "ik_hand.R": {"loc": (0.80, 0.15, -0.52)}})
    bonk = over(run_pose(0.5), neck=(-15, 0, 0), head=(5, 0, 18), pelvis={"loc": (-0.03, 0, -0.22), "rot": (42, 0, 0)},
                **arm_fk("R", (130, 0, -40), (120, 0, 0), fingers=(-30, 0, 0)))
    keys = [(1, run_pose(0.0)), (2, mix_pose(run_pose(0.08), trip, 0.6)), (3, trip),
            (4, mix_pose(trip, catch, 0.5)), (5, catch), (6, run_pose(0.5)),
            (8, run_pose(0.66)),
            (9, over(run_pose(0.75), neck=(-60, 0, 0), head=(-40, 0, 0))), (10, bonk), (11, bonk),
            (12, run_pose(0.0))]
    return key_poses(rig, "take06_hits", keys, length)


def take07_mob(rig, length):
    look = run_with(0.0, neck=(-30, -40, 0), head=(-15, -70, 0))
    grabbed = over(air(pitch=-10, tuck=0.05, arms=ARMS_UP), pelvis={"loc": (-0.10, 0, -0.12), "rot": (-10, 0, 0)},
                   neck=(10, 0, 0), head=(10, 0, 0))
    def struggle(t):
        w = math.sin(2 * math.pi * t)
        return over(grabbed, spine=(5, 0, 18 * w), chest=(0, 15 * w, 10 * w), head=(5, -20 * w, 0),
                    **{"upper_arm.L": (140 + 30 * w, 0, 40), "upper_arm.R": (140 - 30 * w, 0, -40),
                       "forearm.L": (40 - 30 * w, 0, 0), "forearm.R": (40 + 30 * w, 0, 0),
                       "ik_foot.L": {"loc": (0.1 + 0.15 * w, 0, 0.15 + 0.1 * w)},
                       "ik_foot.R": {"loc": (0.1 - 0.15 * w, 0, 0.15 - 0.1 * w)}})
    fling = over(grabbed, pelvis={"loc": (0, 0, -0.18), "rot": (-5, 0, 0)}, chest=(-15, 0, 0), neck=(-10, 0, 0),
                 **{**ARMS_OUT, "upper_arm.L": (10, 0, 95), "upper_arm.R": (10, 0, -95),
                    "forearm.L": (0, 0, 0), "forearm.R": (0, 0, 0)})
    prone = slide(0.0, arms={"upper_arm.L": (150, 0, 40), "forearm.L": (15, 0, 0),
                             "upper_arm.R": (150, 0, -40), "forearm.R": (15, 0, 0)},
                  pelvis={"loc": (0.10, 0, -0.53), "rot": (88, 0, 0)}, neck=(-25, 0, 0), head=(-10, -15, 0))
    # lying face down, "up" is behind the torso: one arm sticks straight up out of the pile
    arm_up = over(prone, **{"upper_arm.R": (-85, 0, -10), "forearm.R": (0, 0, 0), "fingers.R": (0, 0, 0)})
    wave = over(prone, **{"upper_arm.R": (-75, 0, -25), "forearm.R": (25, 0, 0), "fingers.R": (-20, 0, 0)})
    burst = over(air(pitch=-5, tuck=0.0, arms=ARMS_UP), pelvis={"loc": (0, 0, -0.05), "rot": (-5, 0, 0)},
                 chest=(-15, 0, 0), neck=(-15, 0, 0), head=(-15, 0, 0), jaw=(-20, 0, 0))
    keys = [(1, run_pose(0.0)), (2, mix_pose(run_pose(0.08), look, 0.6)), (3, look), (4, look),
            (5, mix_pose(look, grabbed, 0.5)), (6, grabbed), (8, struggle(0.0))]
    for i, f in enumerate(range(9, 15)):
        keys.append((f, struggle(i / 6)))
    keys += [(15, struggle(0.0)), (16, mix_pose(struggle(0.0), fling, 0.6)), (17, fling), (18, fling),
             (19, mix_pose(fling, run_pose(0.0), 0.5)), (20, run_pose(0.0)),
             (21, mix_pose(grabbed, prone, 0.5)), (22, prone), (23, arm_up), (25, wave), (27, arm_up), (28, arm_up),
             (29, arm_up), (30, mix_pose(arm_up, burst, 0.5)), (31, burst), (33, burst),
             (34, mix_pose(burst, run_pose(0.0), 0.5)), (35, run_pose(0.0)), (36, run_pose(1 / 12))]
    return key_poses(rig, "take07_mob", keys, length)


def turn(base, yaw):
    p = dict(base)
    p["root"] = {"loc": (0, 0, 0), "rot": (0, 0, yaw)}  # root's local Z is world up: +yaw turns left, away from the camera
    return p


def take08_gates(rig, length):
    skid = over(run_pose(0.0), pelvis={"loc": (-0.05, 0, -0.20), "rot": (25, 0, 0)},
                neck=(-20, 0, 0), head=(-20, 0, 0), jaw=(-15, 0, 0),
                ik_foot_L={"loc": (0.25, 0, 0), "rot": (-25, 0, 0)}, ik_foot_R={"loc": (0.20, 0, 0), "rot": (-25, 0, 0)},
                **{"ik_hand.L": {"loc": (0.55, -0.15, -0.50)}, "ik_hand.R": {"loc": (0.50, 0.15, -0.50)}})
    crouch = over(run_pose(0.0), pelvis={"loc": (-0.03, 0, -0.34), "rot": (58, 0, 0)}, neck=(-50, 0, 0))
    burst = over(run_pose(0.4), pelvis={"loc": (0.05, 0, -0.16), "rot": (62, 0, 0)},
                 ik_foot_L={"loc": (-0.45, 0, 0.05), "rot": (60, 0, 0)}, ik_foot_R={"loc": (-0.40, 0, 0.12), "rot": (60, 0, 0)},
                 **{"ik_arm.L": 0.0, "ik_arm.R": 0.0, "upper_arm.L": (120, 0, 10), "upper_arm.R": (120, 0, -10)})
    tackled = over(air(pitch=55, tuck=0.20, arms=ARMS_UP), neck=(-40, 0, 0), head=(-20, 0, 0), jaw=(-25, 0, 0))
    keys = [(1, run_pose(0.0)), (2, mix_pose(run_pose(0.0), skid, 0.6)), (3, skid), (4, skid)]
    for i, f in enumerate(range(5, 13)):
        u = smooth(i / 7)
        keys.append((f, turn(run_pose(((f - 5) % 12) / 12), 90 * u)))
    keys += [(13, run_pose(0.0)), (14, crouch), (15, crouch), (16, mix_pose(crouch, burst, 0.6)), (17, burst),
             (18, run_pose(0.5)), (19, run_pose(0.0)), (20, mix_pose(run_pose(0.08), tackled, 0.5)), (21, tackled),
             (23, over(tackled, pelvis={"loc": (0.05, 0, -0.45), "rot": (80, 0, 0)})),
             (24, over(tackled, pelvis={"loc": (0.05, 0, -0.55), "rot": (86, 0, 0)}))]
    return key_poses(rig, "take08_gates", keys, length)


def take09_idle_start(rig, length):
    def idle(t):
        b = math.sin(2 * math.pi * t)
        p = over(STAND, chest=(6 - 2 * b, 0, 0), pelvis={"loc": (0, 0, -0.06 + 0.008 * b), "rot": (18, 0, 0)},
                 head=(-14 + 2 * b, 0, 0))
        return p
    scratch = over(idle(0.5), head=(-10, 10, -10),
                   **arm_fk("R", (150, 0, -40), (130, 0, 0), fingers=(-40, 0, 0)))
    scratch2 = over(scratch, **{"fingers.R": (-80, 0, 0), "hand.R": (20, 0, 0)})
    keys = [(1, idle(0.0)), (3, idle(0.125)), (5, idle(0.25)), (7, mix_pose(idle(0.375), scratch, 0.6)),
            (8, scratch), (9, scratch2), (10, scratch), (11, scratch2), (12, mix_pose(scratch, idle(0.75), 0.6)),
            (14, idle(0.875)), (16, idle(1.0)),
            (17, over(STAND, pelvis={"loc": (0, 0, -0.08), "rot": (30, 0, 0)}, neck=(-25, 0, 0), head=(-20, 0, 0),
                      **{"upper_arm.L": (30, 0, 8), "upper_arm.R": (30, 0, -8)})),
            (18, over(STAND, pelvis={"loc": (0, 0, -0.14), "rot": (45, 0, 0)}, spine=(14, 0, 0), neck=(-30, 0, 0),
                      head=(-30, 0, 0), **{"upper_arm.L": (45, 0, 8), "upper_arm.R": (45, 0, -8),
                                           "forearm.L": (5, 0, 0), "forearm.R": (5, 0, 0)})),
            (19, mix_pose(run_pose(0.0), over(STAND, pelvis={"loc": (0, 0, -0.18), "rot": (52, 0, 0)}), 0.4)),
            (20, run_pose(0.80)),
            (21, run_pose(0.90)), (22, run_pose(0.0))]
    return key_poses(rig, "take09_idle_start", keys, length)


def carry_action(rig):
    """carry_pose: only the left arm bones and the IK switch are keyed, so the NLA carry track
    (REPLACE) overrides just the arm on top of takes 1 to 3."""
    act = new_action(rig, "carry_pose")
    rig.apply(CARRY_ARM)
    P = rig.P
    for b in ("shoulder.L", "upper_arm.L", "forearm.L", "hand.L", "fingers.L"):
        P[b].keyframe_insert("rotation_euler", frame=1, group=b)
    P["forearm.L"].constraints["IK"].keyframe_insert("influence", frame=1)
    P["hand.L"].constraints["IK_rot"].keyframe_insert("influence", frame=1)
    rig.arm.animation_data.action = None
    return act


TAKES = {1: take01_run, 2: take02_jump, 3: take03_drop_slide, 4: take04_ground_items,
         5: take05_air_slide_items, 6: take06_hits, 7: take07_mob, 8: take08_gates, 9: take09_idle_start}


def main():
    argv = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else sys.argv[1:]
    ap = argparse.ArgumentParser()
    ap.add_argument("--rig", required=True)
    ap.add_argument("--out", required=True)
    ap.add_argument("--only", default="")
    a = ap.parse_args(argv)
    bpy.ops.wm.open_mainfile(filepath=os.path.abspath(a.rig))
    with open(os.path.join(HERE, "animations.json"), encoding="utf-8") as f:
        cfg = json.load(f)
    rig = Rig(bpy.data.objects["GERALD_rig"])
    only = {int(x) for x in a.only.split(",") if x}
    for t in cfg["takes"]:
        fn = TAKES.get(t["take"])
        if fn and (not only or t["take"] in only):
            fn(rig, t["length"])
            print(f"[takes] keyed take {t['take']} {t['name']}")
    carry_action(rig)
    rig.reset()
    bpy.ops.wm.save_as_mainfile(filepath=os.path.abspath(a.out), compress=True)


if __name__ == "__main__":
    main()
