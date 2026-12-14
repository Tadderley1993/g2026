#!/usr/bin/env python3
"""Fairness checker for config/balance.json (stdlib only).

Usage:
    python3 -I tools/balance/fairness.py [path/to/balance.json] [--write-table]

Prints the minimum safe gap (seconds, edge to edge) between every pair of
action types across the speed range, then checks the Endless config:
  - every obstacle is clearable at every speed in [minCheckSpeed, maxCheckSpeed]
  - every obstacle is reactable at the speed and reaction time where it appears
  - every authored chunk is fair at every speed its sections can reach
  - seam gaps, pigeon clearance and post-hit speeds are safe
  - the JSON is JsonUtility-friendly (no nulls, curves sorted, ids unique)
Exits 1 if any check fails. --write-table rewrites fairness.minGapTimeTable
in the JSON from the computed values (rounded up to 0.05 s).

Formulas: docs/balance-notes.md, section "Fairness".
"""
import json
import math
import os
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
DEFAULT_PATH = os.path.normpath(os.path.join(HERE, "..", "..", "config", "balance.json"))


# ----------------------------------------------------------------- helpers
def curve(points, d):
    """Piecewise-linear curve, clamped at both ends."""
    if d <= points[0]["distance"]:
        return points[0]["value"]
    for a, b in zip(points, points[1:]):
        if d <= b["distance"]:
            t = (d - a["distance"]) / (b["distance"] - a["distance"])
            return a["value"] + t * (b["value"] - a["value"])
    return points[-1]["value"]


IMPOSSIBLE = 99.0  # stored in the table when no gap makes a pair fair


def round_up(x, step=0.05):
    if math.isinf(x):
        return IMPOSSIBLE
    return math.ceil(x / step - 1e-9) * step


class Model:
    """Jump/slide kinematics and action windows from balance.json."""

    def __init__(self, cfg):
        p = cfg["player"]
        f = cfg["fairness"]
        self.cfg = cfg
        self.g = p["gravity"]
        self.H = p["jumpHeight"]
        self.vy0 = math.sqrt(2 * self.g * self.H)
        self.t_air = 2 * self.vy0 / self.g
        self.cw = p["colliderWidth"]
        self.ch = p["colliderHeight"]
        self.slide_h = p["slideColliderHeight"]
        self.slide_dur = p["slideDuration"]
        self.slide_enter = p["slideEnterTime"]
        self.max_apex = self.H + p["doubleJumpHeight"]
        self.vbuf = f["clearanceBufferM"]
        self.hbuf = f["horizontalBufferM"]
        self.land_rec = f["landingRecoveryTime"]
        self.min_win = f["minTimingWindow"]
        self.obs = {o["id"]: o for o in cfg["obstacles"]}
        pg = cfg["pigeon"]
        # Pigeon locked at Gerald's running centre height (the common case);
        # other lock heights are checked separately in check_pigeon_heights.
        centre = self.ch / 2.0
        self.obs["pigeon"] = {
            "id": "pigeon", "action": "jump", "widthM": pg["hitboxWidth"],
            "bottomM": centre - pg["hitboxHeight"] / 2, "topM": centre + pg["hitboxHeight"] / 2,
            "ownSpeed": pg["flightSpeed"], "warningTime": 0.0,
        }

    def jump_roots(self, h):
        """Times after take-off when the feet are at height h (rising, falling)."""
        disc = self.vy0 ** 2 - 2 * self.g * h
        if disc <= 0:
            return None
        r = math.sqrt(disc)
        return (self.vy0 - r) / self.g, (self.vy0 + r) / self.g

    def closing(self, ob, v):
        return v + ob["ownSpeed"]

    def window(self, ob, v):
        """Valid action start times relative to the obstacle's front edge
        reaching Gerald's front edge at t=0. Returns (earliest, latest) or None."""
        vc = self.closing(ob, v)
        b = (ob["widthM"] + self.cw + 2 * self.hbuf) / vc  # overlap duration
        if ob["action"] == "jump":
            roots = self.jump_roots(ob["topM"] + self.vbuf)
            if roots is None:
                return None
            t_lo, t_hi = roots
            lo, hi = b - t_hi, -t_lo
        elif ob["action"] == "slide":
            if ob["bottomM"] < self.slide_h + self.vbuf:
                return None
            lo, hi = b - self.slide_dur, -self.slide_enter
        else:
            raise ValueError(ob["action"])
        return (lo, hi) if hi >= lo else None

    def busy_until(self, ob, start):
        if ob["action"] == "jump":
            return start + self.t_air + self.land_rec
        return start + self.slide_dur + self.land_rec

    def pair_slack(self, A, B, v, gap):
        """Timing slack left for B when A was cleared at its latest valid moment.
        gap = time from A's back edge to B's front edge reaching Gerald."""
        wa, wb = self.window(A, v), self.window(B, v)
        if wa is None or wb is None:
            return -1.0
        aB = A["widthM"] / self.closing(A, v) + gap
        free = self.busy_until(A, wa[1])
        return (aB + wb[1]) - max(aB + wb[0], free)

    def min_gap(self, A, B, v):
        """Smallest gap (s) with pair_slack >= minTimingWindow, or inf."""
        lo, hi = 0.0, 6.0
        if self.pair_slack(A, B, v, hi) < self.min_win:
            return math.inf
        if self.pair_slack(A, B, v, lo) >= self.min_win:
            return 0.0
        for _ in range(60):
            mid = (lo + hi) / 2
            if self.pair_slack(A, B, v, mid) >= self.min_win:
                hi = mid
            else:
                lo = mid
        return hi

    def category(self, oid):
        if oid == "pigeon":
            return "pigeon"
        return self.obs[oid]["action"]


# ----------------------------------------------------------------- checks
class Checker:
    def __init__(self, cfg):
        self.cfg = cfg
        self.m = Model(cfg)
        self.fails = []
        self.notes = []

    def fail(self, msg):
        self.fails.append(msg)

    def speeds(self, lo=None, hi=None, step=0.25):
        f = self.cfg["fairness"]
        lo = f["minCheckSpeed"] if lo is None else lo
        hi = f["maxCheckSpeed"] if hi is None else hi
        n = int(round((hi - lo) / step))
        return [lo + i * step for i in range(n + 1)]

    # Worst-case min gap per category pair at a speed.
    def category_gap(self, ca, cb, v):
        ids = list(self.m.obs.keys())
        worst = 0.0
        for a in ids:
            if self.m.category(a) != ca:
                continue
            for b in ids:
                if self.m.category(b) != cb:
                    continue
                worst = max(worst, self.m.min_gap(self.m.obs[a], self.m.obs[b], v))
        return worst

    def worst_any_gap(self, v, include_pigeon=False):
        cats = ["jump", "slide"] + (["pigeon"] if include_pigeon else [])
        return max(self.category_gap(a, b, v) for a in cats for b in cats)

    def table(self):
        cats = ["jump", "slide", "pigeon"]
        speeds = list(range(int(self.cfg["fairness"]["minCheckSpeed"]),
                            int(self.cfg["fairness"]["maxCheckSpeed"]) + 1))
        rows = []
        for a in cats:
            for b in cats:
                if a == "pigeon" and b == "pigeon":
                    continue
                # A gap entry must hold for every speed between table points,
                # so take the worst over the interval [s, s+1).
                pts = []
                for s in speeds:
                    sub = [s + k * 0.25 for k in range(4)]
                    pts.append({"speed": float(s), "value": round(round_up(max(self.category_gap(a, b, x) for x in sub)), 2)})
                rows.append({"first": a, "second": b, "points": pts})
        return rows

    def check_json_shape(self):
        def walk(node, path):
            if node is None:
                self.fail(f"json: null at {path}")
            elif isinstance(node, dict):
                for k, v in node.items():
                    if not k.replace("_", "a").isalnum() or k[0].isdigit():
                        self.fail(f"json: key '{k}' at {path} is not a plain field name")
                    walk(v, f"{path}.{k}")
            elif isinstance(node, list):
                kinds = {type(x).__name__ for x in node}
                if len(kinds) > 1:
                    self.fail(f"json: mixed array types {kinds} at {path}")
                if node and isinstance(node[0], dict) and "id" in node[0]:
                    ids = [x.get("id") for x in node]
                    if len(ids) != len(set(ids)):
                        self.fail(f"json: duplicate ids at {path}")
                for i, x in enumerate(node):
                    walk(x, f"{path}[{i}]")
        walk(self.cfg, "$")
        for name, c in self.cfg["endless"]["curves"].items():
            if name.startswith("_"):
                continue
            ds = [p["distance"] for p in c["points"]]
            if ds != sorted(ds) or len(set(ds)) != len(ds):
                self.fail(f"curve {name}: distances not strictly ascending")

    def check_obstacles(self):
        m = self.m
        for oid, ob in m.obs.items():
            if ob["action"] == "jump" and ob["topM"] + m.vbuf >= m.H:
                self.fail(f"{oid}: top {ob['topM']} + buffer not under single jump height {m.H}")
            if ob["action"] == "slide":
                if ob["bottomM"] >= m.ch:
                    self.fail(f"{oid}: bottom {ob['bottomM']} is above standing height, no slide needed")
                if ob["topM"] <= m.max_apex:
                    self.notes.append(f"{oid}: can also be double-jumped (top {ob['topM']} <= apex {m.max_apex})")
            worst = math.inf
            for v in self.speeds():
                w = m.window(ob, v)
                width = (w[1] - w[0]) if w else -1
                worst = min(worst, width)
                if width < m.min_win:
                    self.fail(f"{oid}: timing window {width:.3f}s < {m.min_win}s at {v:.2f} m/s")
                    break
            self.notes.append(f"{oid}: narrowest timing window {worst:.3f}s")

    def check_reaction(self):
        cfg, m = self.cfg, self.m
        f, e, pg = cfg["fairness"], cfg["endless"], cfg["pigeon"]
        sections = e["sections"]
        vmax_curve = max(p["value"] for p in e["curves"]["speed"]["points"])
        if vmax_curve > f["maxCheckSpeed"]:
            self.fail(f"speed curve max {vmax_curve} > fairness.maxCheckSpeed")
        worst = (math.inf, "")
        d = 0
        while d <= 15000:
            v = curve(e["curves"]["speed"]["points"], d)
            r = curve(e["curves"]["reactionTime"]["points"], d)
            sec = section_at(sections, d)
            ids = list(sec["allowedObstacles"]) + (["pigeon"] if sec["pigeonsEnabled"] else [])
            for oid in ids:
                ob = m.obs[oid]
                vc = m.closing(ob, v)
                w = m.window(ob, v)
                if w is None:
                    continue  # reported by check_obstacles
                if oid == "pigeon":
                    seen = pg["lockTime"] + (f["visibleAheadM"] + pg["spawnOffsetM"]) / vc
                else:
                    seen = f["visibleAheadM"] / vc + ob["warningTime"]
                avail = seen + w[1]
                margin = avail - r
                if margin < worst[0]:
                    worst = (margin, f"{oid} at {d} m ({v:.2f} m/s, reaction {r:.2f}s, available {avail:.3f}s)")
                if margin < 0:
                    self.fail(f"reaction: {oid} at {d} m: {avail:.3f}s available < {r:.2f}s")
            d += 50
        # Also at the absolute max check speed with the late reaction time.
        r_late = e["curves"]["reactionTime"]["points"][-1]["value"]
        for oid, ob in m.obs.items():
            v = f["maxCheckSpeed"]
            vc = m.closing(ob, v)
            w = m.window(ob, v)
            if w is None:
                continue
            seen = (pg["lockTime"] + (f["visibleAheadM"] + pg["spawnOffsetM"]) / vc) if oid == "pigeon" \
                else f["visibleAheadM"] / vc + ob["warningTime"]
            if seen + w[1] < r_late:
                self.fail(f"reaction at maxCheckSpeed: {oid} {seen + w[1]:.3f}s < {r_late}s")
        self.notes.append(f"tightest reaction margin: {worst[0]:.3f}s ({worst[1]})")

    def check_pigeon_heights(self):
        m, pg = self.m, self.cfg["pigeon"]
        h = pg["minHeight"]
        while h <= pg["maxHeight"] + 1e-9:
            bottom, top = h - pg["hitboxHeight"] / 2, h + pg["hitboxHeight"] / 2
            ok = []
            if bottom >= m.ch + m.vbuf:
                ok.append("stay")
            if bottom >= m.slide_h + m.vbuf:
                ok.append("slide")
            fake = dict(m.obs["pigeon"], bottomM=bottom, topM=top)
            if top + m.vbuf < m.H:
                if all(m.window(fake, v) and m.window(fake, v)[1] - m.window(fake, v)[0] >= m.min_win
                       for v in self.speeds()):
                    ok.append("jump")
            if not ok:
                self.fail(f"pigeon at height {h:.2f}: no dodge")
            h += 0.1

    def check_chunks_and_sections(self):
        cfg, m = self.cfg, self.m
        e, f = cfg["endless"], cfg["fairness"]
        sp = e["curves"]["speed"]["points"]
        allowed_ids = set(m.obs.keys())
        for c in cfg["chunks"]:
            for o in c["obstacles"]:
                if o["obstacleId"] not in allowed_ids:
                    self.fail(f"chunk {c['id']}: unknown obstacle {o['obstacleId']}")
        prev_end = 0
        for sec in e["sections"]:
            if sec["startM"] != prev_end:
                self.fail(f"section {sec['id']}: starts at {sec['startM']}, previous ended at {prev_end}")
            prev_end = sec["endM"]
            end_d = min(sec["endM"], 20000)
            v_hi = curve(sp, end_d)
            v_lo = f["minCheckSpeed"]
            vs = self.speeds(v_lo, max(v_hi, v_lo))
            # Seams: any obstacle can follow any other.
            worst_seam = max(self.worst_any_gap(v) for v in vs)
            if sec["seamGapMin"] < worst_seam:
                self.fail(f"section {sec['id']}: seamGapMin {sec['seamGapMin']} < worst pair gap {worst_seam:.3f}")
            if sec["seamGapMax"] < sec["seamGapMin"]:
                self.fail(f"section {sec['id']}: seamGapMax < seamGapMin")
            # Pigeon clearance.
            if sec["pigeonsEnabled"]:
                pig = max(max(self.category_gap("pigeon", c, v), self.category_gap(c, "pigeon", v))
                          for v in vs for c in ("jump", "slide"))
                if f["pigeonClearanceTime"] < pig:
                    self.fail(f"section {sec['id']}: pigeonClearanceTime {f['pigeonClearanceTime']} < {pig:.3f}")
                if sec["pigeonIntervalMin"] <= 0 or sec["pigeonIntervalMax"] < sec["pigeonIntervalMin"]:
                    self.fail(f"section {sec['id']}: bad pigeon interval")
                if sec["maxPigeonsInFlight"] > f["maxPigeonsInFlight"]:
                    self.fail(f"section {sec['id']}: maxPigeonsInFlight above global cap")
            # Chunks.
            tiers = {"easy": 0, "medium": 0, "hard": 0, "breather": 0}
            for c in cfg["chunks"]:
                if c["minDistanceM"] > sec["startM"]:
                    continue
                if any(o["obstacleId"] not in sec["allowedObstacles"] for o in c["obstacles"]):
                    continue
                tiers[c["tier"]] += 1
                obs = c["obstacles"]
                for prev, nxt in zip(obs, obs[1:]):
                    A, B = m.obs[prev["obstacleId"]], m.obs[nxt["obstacleId"]]
                    g = nxt["gapBefore"] * sec["gapScale"]
                    for v in vs:
                        if m.pair_slack(A, B, v, g) < m.min_win - 1e-9:
                            self.fail(f"chunk {c['id']} in {sec['id']}: {prev['obstacleId']}->{nxt['obstacleId']} "
                                      f"gap {g:.2f}s unfair at {v:.2f} m/s (needs {m.min_gap(A, B, v):.3f}s)")
                            break
            for t, wkey in (("easy", "weightEasy"), ("medium", "weightMedium"),
                            ("hard", "weightHard"), ("breather", "weightBreather")):
                if sec[wkey] > 0 and tiers[t] == 0:
                    self.fail(f"section {sec['id']}: weight for {t} but no eligible {t} chunk at its start")
            wsum = sec["weightEasy"] + sec["weightMedium"] + sec["weightHard"] + sec["weightBreather"]
            if abs(wsum - 1.0) > 1e-6:
                self.fail(f"section {sec['id']}: chunk weights sum to {wsum}")
            self.notes.append(f"section {sec['index']} {sec['id']:<12} v<= {v_hi:5.2f}  worst pair gap {worst_seam:.2f}s  "
                              f"chunks e/m/h/b {tiers['easy']}/{tiers['medium']}/{tiers['hard']}/{tiers['breather']}")
        if not e["sections"][-1]["openEnded"]:
            self.fail("last endless section must be openEnded")

    def check_post_hit(self):
        cfg = self.cfg
        h, e, f = cfg["hit"], cfg["endless"], cfg["fairness"]
        worst = (math.inf, 0)
        for d in range(0, 15001, 100):
            v = curve(e["curves"]["speed"]["points"], d)
            t = curve(e["curves"]["postHitInvulnTime"]["points"], d)
            frac = 1 - h["speedLossFrac"]
            if t > h["slowHoldTime"]:
                frac += h["speedLossFrac"] * min(1.0, (t - h["slowHoldTime"]) / h["speedRecoveryTime"])
            vt = v * frac
            if vt < worst[0]:
                worst = (vt, d)
            if vt < f["minCheckSpeed"]:
                self.fail(f"post-hit: speed {vt:.2f} at invuln end (d={d}) < minCheckSpeed")
            rec = curve(e["curves"]["postHitRecoveryTime"]["points"], d)
            if rec < t:
                self.notes.append(f"post-hit: recovery {rec}s shorter than invuln {t}s at {d} m")
        self.notes.append(f"slowest speed when invulnerability ends: {worst[0]:.2f} m/s (at {worst[1]} m)")
        # Espresso dip must also stay fair.
        es = cfg["espresso"]
        v0 = curve(e["curves"]["speed"]["points"], 0)
        if v0 * es["dipSpeedMult"] < f["minCheckSpeed"]:
            self.fail("espresso dip speed below minCheckSpeed")

    def check_misc(self):
        cfg = self.cfg
        f = cfg["fairness"]
        if cfg["lid"]["rangeM"] > f["visibleAheadM"]:
            self.fail("lid range longer than the visible road")
        mash = cfg["mob"]["mash"]
        taps_max = max(p["value"] for p in cfg["endless"]["curves"]["mashTapsRequired"]["points"])
        rate = taps_max / mash["timeLimit"]
        if rate > 6.0:
            self.fail(f"mash: {rate:.1f} taps/s needed, above 6/s comfort limit")
        if cfg["peels"]["maxCount"] != 5:
            self.fail("peels.maxCount should be 5 (decision A6)")
        if cfg["inventory"]["slotCount"] != 3:
            self.fail("inventory.slotCount should be 3 (decision A6)")
        tr = cfg["endless"]["curves"]["pigeonTrackingTime"]["points"]
        if abs(tr[0]["value"] - 3.0) > 1e-9 or abs(tr[-1]["value"] - 1.5) > 1e-9:
            self.fail("pigeon tracking should run 3.0 s -> 1.5 s (decision A8)")

    def check_table(self, computed):
        stored = {(r["first"], r["second"]): r["points"] for r in self.cfg["fairness"]["minGapTimeTable"]}
        for r in computed:
            key = (r["first"], r["second"])
            if key not in stored:
                self.fail(f"minGapTimeTable missing {key[0]}->{key[1]} (run with --write-table)")
                continue
            have = {p["speed"]: p["value"] for p in stored[key]}
            for p in r["points"]:
                if p["value"] >= IMPOSSIBLE:
                    self.fail(f"{key[0]}->{key[1]} impossible at {p['speed']} m/s (an obstacle cannot be cleared)")
                    continue
                if have.get(p["speed"], -1) + 1e-9 < p["value"]:
                    self.fail(f"minGapTimeTable {key[0]}->{key[1]} at {p['speed']} m/s: stored "
                              f"{have.get(p['speed'])} < needed {p['value']}")


def section_at(sections, d):
    for s in sections:
        if s["startM"] <= d < s["endM"]:
            return s
    return sections[-1]


def write_table(path, rows):
    """Splice the table into the file text so the rest keeps its hand layout."""
    with open(path, encoding="utf-8") as fh:
        text = fh.read()
    key = '"minGapTimeTable": ['
    start = text.index(key) + len(key) - 1
    depth, i = 0, start
    while True:
        ch = text[i]
        if ch == "[":
            depth += 1
        elif ch == "]":
            depth -= 1
            if depth == 0:
                break
        i += 1
    indent = " " * 6
    body = ",\n".join(
        indent + json.dumps({"first": r["first"], "second": r["second"], "points": r["points"]}, separators=(", ", ": "))
        for r in rows)
    text = text[:start] + "[\n" + body + "\n    ]" + text[i + 1:]
    json.loads(text)  # must still parse
    with open(path, "w", encoding="utf-8") as fh:
        fh.write(text)


def main(argv):
    path = DEFAULT_PATH
    write = False
    for a in argv[1:]:
        if a == "--write-table":
            write = True
        else:
            path = a
    with open(path, encoding="utf-8") as fh:
        cfg = json.load(fh)

    ck = Checker(cfg)
    m = ck.m
    print(f"balance.json: {path}")
    print(f"jump: H={m.H} m, g={m.g} m/s^2, airtime={m.t_air:.3f}s, apex time={m.t_air / 2:.3f}s, "
          f"double-jump apex {m.max_apex} m; slide {m.slide_dur}s")

    rows = ck.table()
    speeds = [p["speed"] for p in rows[0]["points"]]
    print("\nMin safe gap (s, edge to edge, rounded up to 0.05) by speed (m/s):")
    print("pair            " + " ".join(f"{s:5.0f}" for s in speeds))
    for r in rows:
        print(f"{r['first'] + '->' + r['second']:<15} " + " ".join(f"{p['value']:5.2f}" for p in r["points"]))
    print("Same gaps in metres at that speed (static obstacles):")
    for r in rows:
        if "pigeon" in (r["first"], r["second"]):
            continue
        print(f"{r['first'] + '->' + r['second']:<15} " + " ".join(f"{p['value'] * p['speed']:5.1f}" for p in r["points"]))

    if write:
        write_table(path, rows)
        with open(path, encoding="utf-8") as fh:
            cfg = json.load(fh)
        ck.cfg = cfg
        print(f"\nwrote fairness.minGapTimeTable ({len(rows)} rows) to {path}")

    ck.check_json_shape()
    ck.check_obstacles()
    ck.check_reaction()
    ck.check_pigeon_heights()
    ck.check_chunks_and_sections()
    ck.check_post_hit()
    ck.check_misc()
    ck.check_table(rows)

    print("\nNotes:")
    for n in ck.notes:
        print("  " + n)
    if ck.fails:
        print(f"\nFAIL: {len(ck.fails)} fairness violation(s):")
        for x in ck.fails:
            print("  - " + x)
        return 1
    print("\nPASS: no fairness violations.")
    return 0


if __name__ == "__main__":
    sys.exit(main(sys.argv))
