#!/usr/bin/env python3
"""Endless-mode bot simulation (stdlib only).

Usage:
    python3 -I tools/balance/endless_sim.py [path/to/balance.json] [--runs N] [--seed S]

Rules (2026-12-14 revamp): obstacle and pigeon hits cost health.obstacleDamage
bananas (0 now) and only slow Gerald and make the mob surge. The mob is the only
thing that ends a run: caught with >= health.mashEscapeMinBananasAtCatch bananas
-> button-mash (success leaves health.bananasAfterEscape); caught with fewer, or
a failed mash -> game over.

Plays N seeded Endless runs per skill level with a simple probabilistic bot
and prints run length, cause of death and mob statistics. Used to tune the
speed curve, mob gap model, pickup rates and mash difficulty. The bot model
(hit chances, peel and lid use) is an assumption, documented in
docs/balance-notes.md, and gets replaced by real run logs once they exist.
"""
import json
import math
import os
import random
import statistics
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
from fairness import curve, section_at, DEFAULT_PATH  # noqa: E402

# Bot skill levels. baseHit = chance to hit an easy obstacle at 9 m/s.
SKILLS = [
    {"id": "good",    "baseHit": 0.020, "pickup": 0.95, "mash": 0.97, "peelUse": 1.0, "lidUse": 0.9},
    {"id": "average", "baseHit": 0.055, "pickup": 0.80, "mash": 0.88, "peelUse": 0.7, "lidUse": 0.6},
    {"id": "weak",    "baseHit": 0.120, "pickup": 0.60, "mash": 0.65, "peelUse": 0.3, "lidUse": 0.3},
]
TIER_MULT = {"easy": 1.0, "medium": 1.25, "hard": 1.6}
PIGEON_MULT = 1.3
DT = 0.02
MAX_TIME = 1800.0


def hit_chance(skill, v, tier, tracking=None):
    speed_mult = 1.0 + 1.1 * max(0.0, v - 9.0) / 7.0
    p = skill["baseHit"] * speed_mult * TIER_MULT.get(tier, 1.0)
    if tracking is not None:
        p *= PIGEON_MULT * (1.0 + 0.3 * (3.0 - tracking) / 1.5)
    return min(0.9, p)


class Run:
    def __init__(self, cfg, skill, rng):
        self.cfg, self.skill, self.rng = cfg, skill, rng
        e = cfg["endless"]
        self.curves = e["curves"]
        self.sections = e["sections"]
        self.chunks = cfg["chunks"]
        self.d = 0.0
        self.t = 0.0
        self.bananas = cfg["health"]["startBananas"]
        self.peels = cfg["peels"]["startCount"]
        self.lid_throws = 0
        self.gap = cfg["mob"]["startGap"]
        self.invuln_until = 0.0
        self.no_spawn_until = 0.0
        self.hit_time = -99.0
        self.esp_end = -99.0
        self.esp_dip_end = -99.0
        self.peel_ready = 0.0
        self.queue = []            # (arrival time, tier, kind)
        self.next_spawn_t = 1.5
        self.next_pigeon_t = None
        self.last_tiers = []
        self.recent = []
        self.stats = {"hits": 0, "catches": 0, "mash": 0, "escapes": 0, "espressos": 0, "first_hit_d": None,
                      "min_gap": self.gap, "cause": "timeout", "bananas": 0,
                      "escape_d": []}

    def target_speed(self):
        return curve(self.curves["speed"]["points"], self.d)

    def speed_factor(self):
        cfg = self.cfg
        t = self.t
        if t < self.esp_end:
            return cfg["espresso"]["speedMult"]
        es = cfg["espresso"]
        if t < self.esp_dip_end + es["fastRecoveryTime"] and self.esp_end > 0:
            if t < self.esp_dip_end:
                return es["dipSpeedMult"]
            k = (t - self.esp_dip_end) / es["fastRecoveryTime"]
            return es["dipSpeedMult"] + (1 - es["dipSpeedMult"]) * k
        h = cfg["hit"]
        dt = t - self.hit_time
        if dt < h["slowHoldTime"]:
            return 1 - h["speedLossFrac"]
        if dt < h["slowHoldTime"] + h["speedRecoveryTime"]:
            k = (dt - h["slowHoldTime"]) / h["speedRecoveryTime"]
            return 1 - h["speedLossFrac"] * (1 - k)
        return 1.0

    def pick_chunk(self, sec):
        w = [("easy", sec["weightEasy"]), ("medium", sec["weightMedium"]),
             ("hard", sec["weightHard"]), ("breather", sec["weightBreather"])]
        if self.last_tiers and self.last_tiers[-1] == "hard" and self.cfg["spawn"]["breatherAfterHard"]:
            w = [("easy", 0.5), ("breather", 0.5)]
        tot = sum(x for _, x in w)
        r = self.rng.random() * tot
        for tier, x in w:
            r -= x
            if r <= 0:
                break
        pool = [c for c in self.chunks if c["tier"] == tier and c["minDistanceM"] <= self.d
                and all(o["obstacleId"] in sec["allowedObstacles"] for o in c["obstacles"])
                and c["id"] not in self.recent]
        if not pool:
            pool = [c for c in self.chunks if c["tier"] == "easy" and c["minDistanceM"] <= self.d
                    and all(o["obstacleId"] in sec["allowedObstacles"] for o in c["obstacles"])]
        c = self.rng.choice(pool)
        self.recent = (self.recent + [c["id"]])[-self.cfg["spawn"]["noRepeatWindow"]:]
        self.last_tiers = (self.last_tiers + [c["tier"]])[-3:]
        return c

    def schedule_chunk(self):
        sec = section_at(self.sections, self.d)
        c = self.pick_chunk(sec)
        t = max(self.next_spawn_t, self.no_spawn_until)
        if c["tier"] == "breather":
            self.next_spawn_t = t + self.cfg["endless"]["breatherChunkLengthTime"]
            return
        for i, o in enumerate(c["obstacles"]):
            if i:
                t += o["gapBefore"] * sec["gapScale"] + 0.1
            self.queue.append((t, c["tier"], o["obstacleId"]))
        seam = self.rng.uniform(sec["seamGapMin"], sec["seamGapMax"])
        self.next_spawn_t = t + seam + 0.1

    def take_hit(self, kind):
        st = self.stats
        st["hits"] += 1
        if st["first_hit_d"] is None:
            st["first_hit_d"] = self.d
        dmg = next((o.get("damage", 0) for o in self.cfg["obstacles"] if o["id"] == kind), None) \
            if kind != "pigeon" else self.cfg["pigeon"].get("damage", 0)
        if not dmg or dmg <= 0:
            dmg = self.cfg["health"]["obstacleDamage"]
        self.bananas -= max(0, dmg)
        if self.bananas <= 0:
            st["cause"] = "obstacle"
            return False
        self.hit_time = self.t
        self.invuln_until = self.t + curve(self.curves["postHitInvulnTime"]["points"], self.d)
        rec = curve(self.curves["postHitRecoveryTime"]["points"], self.d)
        self.no_spawn_until = self.t + rec
        # Already-queued obstacles inside the invulnerable window are passed through.
        return True

    def step(self):
        cfg, rng, sk = self.cfg, self.rng, self.skill
        sec = section_at(self.sections, self.d)
        vt = self.target_speed()
        f = self.speed_factor()
        v = vt * f
        # Mob gap.
        clean = f >= 1.0 and self.t >= self.esp_end
        regrow = curve(self.curves["mobRegrowRate"]["points"], self.d) if clean else 0.0
        if self.t < self.esp_end:
            self.gap = cfg["espresso"]["mobGapOnStart"]
        else:
            mob_v = vt
            if self.t - self.hit_time < cfg["mob"]["hitSurgeTime"]:
                mob_v = vt * (1 + cfg["mob"]["hitSurgeFrac"])
            self.gap += ((v - mob_v) + regrow) * DT
        self.gap = min(self.gap, cfg["mob"]["maxGap"])
        # Peel.
        if (self.gap < cfg["mob"]["closeWarningGap"] and self.peels > 0 and self.t >= self.peel_ready
                and rng.random() < sk["peelUse"] * 0.2):
            self.peels -= 1
            self.gap += cfg["peels"]["mobSlipGapGain"]
            self.peel_ready = self.t + 2.0
        self.stats["min_gap"] = min(self.stats["min_gap"], self.gap)
        if self.gap <= cfg["mob"]["catchGap"] and self.t >= self.invuln_until:
            self.stats["catches"] += 1
            if self.bananas >= cfg["health"]["mashEscapeMinBananasAtCatch"]:
                self.stats["mash"] += 1
                taps = math.ceil(curve(self.curves["mashTapsRequired"]["points"], self.d))
                p = sk["mash"] - 0.04 * (taps - 12)
                if rng.random() < p:
                    self.stats["escapes"] += 1
                    self.stats["escape_d"].append(self.d)
                    self.bananas = cfg["health"]["bananasAfterEscape"]
                    self.gap = cfg["mob"]["escapeGap"]
                    self.invuln_until = self.t + cfg["mob"]["mash"]["successInvulnTime"]
                    self.t += cfg["mob"]["mash"]["timeLimit"] * 0.7  # world paused while mashing
                    return True
                self.stats["cause"] = "mashFail"
                return False
            self.stats["cause"] = "caught%d" % self.bananas
            return False
        # Spawning.
        if self.t >= self.next_spawn_t - 0.5:
            self.schedule_chunk()
        if sec["pigeonsEnabled"]:
            if self.next_pigeon_t is None:
                self.next_pigeon_t = self.t + rng.uniform(sec["pigeonIntervalMin"], sec["pigeonIntervalMax"])
            if self.t >= self.next_pigeon_t:
                self.queue.append((self.t + 1.0, "pigeon", "pigeon"))
                self.next_pigeon_t = self.t + rng.uniform(sec["pigeonIntervalMin"], sec["pigeonIntervalMax"])
        # Arrivals.
        keep = []
        for item in self.queue:
            at, tier, kind = item
            if at > self.t:
                keep.append(item)
                continue
            if self.t < self.invuln_until or self.t < self.esp_end:
                continue
            tracking = curve(self.curves["pigeonTrackingTime"]["points"], self.d) if kind == "pigeon" else None
            p = hit_chance(sk, v, tier, tracking)
            if self.lid_throws > 0 and (tier in ("hard", "pigeon")) and rng.random() < sk["lidUse"]:
                lid_ok = kind == "pigeon" or next(o for o in cfg["obstacles"] if o["id"] == kind)["lidClears"]
                if lid_ok:
                    self.lid_throws -= 1
                    p = 0.0
            if rng.random() < p:
                if not self.take_hit(kind):
                    return False
        self.queue = keep
        # Pickups (Poisson per metre travelled).
        dd = v * DT
        if rng.random() < sec["bananaPerKm"] / 1000 * dd and rng.random() < sk["pickup"]:
            self.stats["bananas"] += 1
            self.bananas = min(cfg["health"]["maxBananas"], self.bananas + 1)
            self.peels = min(cfg["peels"]["maxCount"], self.peels + 1)
        if rng.random() < sec["espressoPerKm"] / 1000 * dd and rng.random() < sk["pickup"]:
            self.stats["espressos"] += 1
            self.t += cfg["espresso"]["pauseTime"]
            self.esp_end = self.t + cfg["espresso"]["duration"]
            self.esp_dip_end = self.esp_end + cfg["espresso"]["dipHoldTime"]
            self.no_spawn_until = max(self.no_spawn_until, self.esp_dip_end + cfg["espresso"]["postEspressoGraceTime"])
            self.queue = []
        if rng.random() < sec["lidCanPerKm"] / 1000 * dd:
            self.lid_throws = min(self.lid_throws + cfg["lid"]["throwsPerLid"],
                                  cfg["lid"]["throwsPerLid"] * next(i for i in cfg["inventory"]["items"]
                                                                    if i["id"] == "trashLid")["maxStack"])
        self.d += dd
        self.t += DT
        return self.t < MAX_TIME


def run_many(cfg, skill, n, seed):
    out = []
    for i in range(n):
        r = Run(cfg, skill, random.Random(seed * 100003 + i))
        while r.step():
            pass
        out.append((r.d, r.t, r.stats))
    return out


def pct(xs, q):
    xs = sorted(xs)
    return xs[min(len(xs) - 1, int(q * len(xs)))]


def main(argv):
    path, n, seed = DEFAULT_PATH, 400, 1
    args = argv[1:]
    i = 0
    while i < len(args):
        if args[i] == "--runs":
            n = int(args[i + 1]); i += 2
        elif args[i] == "--seed":
            seed = int(args[i + 1]); i += 2
        else:
            path = args[i]; i += 1
    with open(path, encoding="utf-8") as fh:
        cfg = json.load(fh)
    pts = cfg["endless"]["curves"]["speed"]["points"]
    # Time to reach distance milestones at full target speed (no hits).
    t, d, marks = 0.0, 0.0, {}
    for m in (400, 1000, 2000, 3000, 5000, 10000, 25000):
        while d < m:
            d += curve(pts, d) * 0.05
            t += 0.05
        marks[m] = t
    print("Clean-run time to reach: " + ", ".join(f"{m} m {marks[m] / 60:.1f} min" for m in marks))
    print(f"\n{n} runs per skill (seed {seed}):")
    print(f"{'skill':<8} {'p25 m':>7} {'median m':>9} {'p75 m':>7} {'med min':>8} {'>=1k':>5} {'>=2k':>5} "
          f"{'>=5k':>5} {'>=10k':>6} {'caught1':>7} {'mashFail':>8} {'other':>5} {'esc/run':>7} {'0 esc':>5} "
          f"{'mash ok':>7} {'hits/km':>7} {'bananas':>7}")
    for sk in SKILLS:
        res = run_many(cfg, sk, n, seed)
        summarize(sk["id"], res, n)
    return 0


def summarize(name, res, n):
    ds = [r[0] for r in res]
    ts = [r[1] for r in res]
    c1 = sum(1 for r in res if r[2]["cause"].startswith("caught")) / n
    mf = sum(1 for r in res if r[2]["cause"] == "mashFail") / n
    esc = sum(r[2]["escapes"] for r in res)
    mash = sum(r[2]["mash"] for r in res)
    noesc = sum(1 for r in res if r[2]["escapes"] == 0) / n
    hpk = sum(r[2]["hits"] for r in res) / (sum(ds) / 1000)
    ban = sum(r[2]["bananas"] for r in res) / n
    print(f"{name:<8} {pct(ds, .25):7.0f} {statistics.median(ds):9.0f} {pct(ds, .75):7.0f} "
          f"{statistics.median(ts) / 60:8.1f} {sum(x >= 1000 for x in ds) / n:5.0%} "
          f"{sum(x >= 2000 for x in ds) / n:5.0%} {sum(x >= 5000 for x in ds) / n:5.0%} "
          f"{sum(x >= 10000 for x in ds) / n:6.0%} {c1:7.0%} {mf:8.0%} {max(0.0, 1 - c1 - mf):5.0%} {esc / n:7.2f} "
          f"{noesc:5.0%} {esc / max(1, mash):7.0%} {hpk:7.2f} {ban:7.1f}")


if __name__ == "__main__":
    sys.exit(main(sys.argv))
