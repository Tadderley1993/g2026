# VFX artist: game plan
2026-12-13 · vfx-artist · Status: **waiting for Terrence's approval** (nothing gets built until it's approved)

Sources: Lean GDD (source of truth), agent-instructions section 9, the "First playable target" and "Rules for all agents" sections, and game-design.md for Chapter 1 and Broker detail.
My files: `docs/vfx-tracker.md`, `Assets/VFX/**` on branch `vfx`. I don't edit other agents' files or scenes.

## Steps in order
| # | Step | Done when |
|---|------|-----------|
| 1 | Write the master VFX list in `docs/vfx-tracker.md`, covering every effect the GDD and section 9 imply (format below) | Terrence approves the list |
| 2 | Go through the list with the art director and mark each effect as sprite or particle, with an owner (process below) | Every first-playable row has a type and an owner |
| 3 | Agree event names and payloads with the game script writer and sound designer | Every trigger in the tracker matches an event in their event list |
| 4 | Build the VFX foundation: router, pools, one shared VFX atlas and material, debug counter | A placeholder puff fires on `PlayerJump` in the greybox build at 60 fps on the iPhone |
| 5 | Build the first-playable effects: run dust, jump puff, land dust, slide skid, hit flash and spark, stumble dust, speed wind, espresso boost and fade, banana and espresso sparkle, HUD banana lost and restored, lid spin trail and impact, mob dust, catch grab, button-mash shake | Each one fires from its event on the iPhone, and QA can mark it as passed |
| 6 | Profile the busiest first-playable moment on the iPhone (espresso, a hit and the mob catch all at once) | Steady 60 fps, with VFX inside the budget below |
| 7 | After the first playable: Chapter 1 environment (manhole steam, falling-object warning shadows, bounce dust), wall-break debris, umbrella glide, Broker effects (cash rain, briefcase impacts, red ticker, explosions), UI effects, then chapters 2 to 5 | Each row in the tracker reaches QA passed |

I update the status board and send Terrence a daily summary at every step.

## Master VFX list format (`docs/vfx-tracker.md`)
One table per category: Player, Enemies and mob, Bosses, Obstacles and environment, Pickups and throwables, Vehicles, UI.

| Name | Trigger (event) | Stage | Type / owner | Notes | Last updated |
|------|-----------------|-------|--------------|-------|--------------|
| vfx_player_land_dust | `PlayerLand` | Needed | Particle / vfx | FP; scales with fall speed | 2026-12-13 |

- Stages: Needed → Designed → Built (sprite sheet or Unity particle system) → Implemented → QA passed.
- Names are `vfx_<category>_<subject>_<action>`, for example `vfx_hit_spark` or `vfx_boss_broker_cash_rain`. The same name is used for the prefab, sprite sheet and tracker row.
- Notes say **FP** (first playable), **v1** or **later**, and the paired sound name from the sound designer's list.

## How effects hook into the game event system
- The game script writer owns the event bus. I only subscribe to it and never fire events.
- `VfxRouter` (mine, in `Assets/VFX/`) listens to the bus. A `VfxEventMap` ScriptableObject maps each event to an effect name, an attach mode (world position, follow Gerald, or HUD slot) and an optional shake profile.
- Payload I need from each event: event type, world position, a source tag (for example obstacle type `trash_can`) and an intensity value (fall speed or hit strength). One event fires both the sound and the effect, so they stay in sync.
- I can retune effects without touching gameplay code. A new effect only needs a new map entry.
- Screen shake: I send a shake request with a profile name, and the camera owner applies it. A settings toggle turns shake off.

## Performance budget (iPhone 15, 60 fps = 16.6 ms a frame)
- VFX total: at most **1.5 ms** a frame in a run and **2.5 ms** in a boss fight, measured on the device with the Profiler.
- Live particles: at most **150** on screen in a run and **300** in a boss fight. One system stays at or under **40**, and the cash rain at or under **80**.
- Draw calls: every effect shares one VFX atlas (2048 px, 1024 px if it fits) and one or two materials (alpha and additive), so effects batch. The target is 4 or fewer draw calls for VFX.
- Overdraw: no full-screen transparent layers except brief flashes (0.1 s or less). Keep big soft sprites small and few.
- No runtime cost spikes: every effect is pooled and pre-warmed at run start. No Instantiate or Destroy mid-run, no collision or trigger modules, no per-effect 2D lights, no custom shaders without a profile.
- Ori glow: glow is baked into soft sprites with additive blend, and there is no real-time bloom by default (see Q1).
- Readability: effects stay off the lane in front of Gerald or sit below 40% opacity there, and never hide an obstacle.

## Sprite vs particle split (with the art director)
1. I mark a proposed type on every row using these rules:
   - **Sprite animation:** shaped or one-off "hero" moments, such as the hit spark, pickup sparkle, umbrella, menu pops and explosion core.
   - **Particle:** generic effects that appear many times or change with speed, such as dust, wind, debris, steam, leaves and cash rain. These use small textures from the shared atlas.
2. We review in batches (first playable first) and the art director confirms or flips each row. The type and owner go into the tracker, which serves as the shared ownership list.
3. Sprite effects follow the art director's style guide and naming rules. Each is 6 to 12 frames, rendered at in-game size in cells of 256 px or smaller, and packed into the VFX atlas. Particle effects use the zone colour palettes.
4. We check in whenever a new effect, obstacle or asset is added. Anyone who finds a new effect need adds a row as Needed.

## Questions for Terrence (suggested answer in **bold**)
1. Ori-style glow: real-time bloom post-processing, or glow baked into sprites? **Baked sprites only. Try bloom once on the iPhone, and keep it only if it costs less than 0.5 ms.**
2. Screen shake setting: shake toggle only, or a wider "reduce effects" toggle (shake plus flashes)? **One "Reduce effects" toggle that turns off shake and softens flashes. Ask the UI designer to add it to settings.**
3. game-design.md has effects the Lean GDD doesn't (manhole steam, coffee splash, cash rain, falling-object shadows). List them now? **Yes, list them all but tag them "later" until the GDD writer confirms they're in v1.**
4. The wall-break debris is on my first-playable list, but the opening scene isn't part of the first-playable target. **Build it after the first playable, unless the opening scene makes it into that build.**
5. HUD banana lost and restored effects: should I build them, or the UI designer? **I build them as UI-canvas sprite effects, and the UI designer places them in the HUD layout.**
6. A short hit-stop (2 to 3 frame freeze) on obstacle hits for punch? **Yes, as a tunable value in balance.json (0 = off). It changes game feel, so it goes to the GDD writer first.**
