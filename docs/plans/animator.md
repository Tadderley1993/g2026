# Animator game plan (first playable)

Status: draft, needs Terrence's approval before building. Owner: animator. 2026-12-13.
Goal: final animation for Chapter 1's neighbourhood run on the iPhone 15, dropping in over greybox with no code changes.
Reality check: Gerald is at concept art, no model or rig. Everything in Blender waits on the rig; prep work below starts now.

## Steps in order
1. **Animation tracker.** Create `docs/animation-tracker.md` (Gerald, costume layers, mob; later bosses, obstacles, pickups).
   Done when: every first-playable row below is listed at "Needed".
2. **Timing sheets.** Per animation: frame count, playback fps, key poses, and event frames (throw release, footfalls, land contact), matched to the game script writer's jump arc, slide length and hitboxes.
   Done when: game script writer confirms the timings match the code, and Terrence okays the poses.
3. **Reference and gait source.** Collect slow-motion gorilla gallop clips (private reference only), set them up as a background image sequence behind the side camera in Blender, and pull key poses for the run. Compare with gorilla mocap (Reallusion gorilla motion study) as a backup.
   Done when: a reference .blend opens with the clip lined up and the run's key poses marked.
4. **Batch render script (on a stand-in rig).** Python for Blender: locked orthographic side camera, fixed lighting, EEVEE, transparent film, in-game size; loops every action x every view layer (body, each costume piece, with holdouts) into `Renders/<anim>/<layer>/frame_###.png`. Built and tested on a simple proxy quadruped so it's ready the day the rig lands.
   Done when: one command renders a test action on 2+ view layers and the layers line up pixel for pixel.
5. **Pack and Unity setup (with placeholder frames).** TexturePacker CLI script (one sheet per animation per layer, consistent pivot), Unity import settings, and an Animator controller for Gerald plus a layer-sync component so costume sprites play the same frame as the body. Use numbered placeholder cards until real renders exist.
   Done when: the placeholder controller drives every state in the greybox build with the game script writer's parameters.
6. **Pipeline test (needs rig).** Run cycle only: Terrence animates, I render, pack and drop in.
   Done when: the run plays in game on the iPhone at full speed and looks right (this is the GDD's pipeline test).
7. **Core moves (needs rig).** Jump, fall, double jump, land, slide.
   Done when: all drop into the game in place of greybox and line up with hitboxes on the iPhone.
8. **Rest of first playable (needs rig, mob model).** Hit, throw, caught/struggle/escape, game over, espresso run, idle, mob run.
   Done when: every state the game script writer built has final animation, and QA passes it on the iPhone.

## First playable animation list
Playback suggestion: 24 fps sprite timing (game runs at 60), run speed scales playback.

| Name | Frames | Type | Notes |
|---|---|---|---|
| anim_gerald_run | 12 | loop | Four-legged gallop, hand-keyed from gorilla reference |
| anim_gerald_run_espresso | 10 | loop | Longer stride, lean forward; or reuse run sped up (see Q3) |
| anim_gerald_jump | 6 | one-shot | Takeoff + rise, holds last frame |
| anim_gerald_fall | 4 | loop | Plays from apex until land |
| anim_gerald_double_jump | 6 | one-shot | Mid-air tuck/flail, then back to fall |
| anim_gerald_land | 4 | one-shot | Recovery so he doesn't snap into the run |
| anim_gerald_slide_enter | 3 | one-shot | Drops low |
| anim_gerald_slide | 4 | loop | Belly or knuckle slide, held for slide duration |
| anim_gerald_slide_exit | 3 | one-shot | Back into run |
| anim_gerald_hit | 6 | one-shot | Stumble, loses a banana |
| anim_gerald_throw | 6 | one-shot | Trash can lid toss while running; release event frame |
| anim_gerald_caught | 6 | one-shot | Mob grabs him |
| anim_gerald_struggle | 6 | loop | Button-mash escape loop |
| anim_gerald_escape | 6 | one-shot | Breaks free, back into run |
| anim_gerald_gameover | 10 | one-shot | Deadpan defeat pose, holds last frame |
| anim_gerald_idle | 12 | loop | Bored upright stand for the start screen |
| anim_mob_runner_run | 8 | loop | 1 to 2 runner variants, tinted for variety |
| anim_mob_runner_grab | 6 | one-shot | Pairs with anim_gerald_caught |

Total Gerald: 104 frames per costume layer. Later (not first playable): peel drop, climb, victory, boss attacks and phases, delivery riders, carts, bouncing briefcases.

## Blocked on the rig vs can start now
- **Start now:** steps 1 to 5 (tracker, timing sheets, reference setup, render script on a proxy, TexturePacker and Unity controller with placeholders).
- **Blocked on Gerald rig (art director):** all Blender animation and real renders, steps 6 to 8.
- **Blocked on mob model and rig:** mob run and grab.

## Who does what
- **Terrence, by hand in Blender:** key poses and final animation for every Gerald move (per GDD), approving blockouts.
- **I write and run:** timing sheets, reference scene setup, mocap retarget setup if used, batch render script, TexturePacker script, Unity import, Animator controllers, layer sync, the tracker. I can also do rough blockouts for Terrence to polish if he wants.
- **Mixamo:** only for upright humanoid moves (idle, game over, maybe throw), retargeted and then cleaned up; never for the gorilla gait.

## What I need from other agents
- **Art director:** rig with costume collections and view layers, style guide, fixed sprite size in pixels, file naming, locked camera and lights, mob model.
- **Game script writer:** state list and Animator parameter names, jump height and airtime, double jump timing, slide duration, throw release timing, hitbox sizes, which animation events it listens for.
- **Sound designer and VFX artist:** which event frames they need (footfalls, land, hit, throw).
- **QA tester:** check list for frame alignment across layers and state transitions on the iPhone.

## Questions for Terrence
1. **Who animates?** GDD says you animate by hand. Suggested: you key the run and jump; I block out the rest from timing sheets for you to polish.
2. **Render size:** Lean GDD says render at in-game size; the full design doc says 2 to 3x then scale down. Suggested: in-game size as the Lean GDD says, and compare a 2x render once in the pipeline test.
3. **Espresso run:** separate 10-frame cycle or the normal run played faster? Suggested: play the run faster for first playable, separate cycle later.
4. **Gait source:** hand-key from footage or buy gorilla mocap? Suggested: hand-key from free slow-motion footage; only buy mocap if the run looks wrong after one pass.
5. **Throw pose:** upright toss (stops gallop) or one-arm toss on the run? Suggested: one-arm toss on the run so the game never pauses.
6. **Playback rate:** 24 fps sprite timing scaled by run speed? Suggested: yes.
