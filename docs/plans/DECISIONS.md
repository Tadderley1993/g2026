# Decisions needed from Terrence (round 1)

2026-12-13. All ten agents wrote their game plans (this folder). The list's rule is that nobody builds until you approve. Below are their questions, merged and de-duplicated, with the suggested answer in brackets.

**Fastest way to answer:** reply "approve all plans, take the suggestions" and list only the numbers you want different, e.g. "A3: 15 taps; C2: upright run".

## A. Blocks the first build (game script writer + algorithm designer start on these)

1. **Lean GDD wins everywhere.** The older concept doc (docs/game-design.md) and some agent briefs still say Primate Mode, "first catch = escape, second = game over", max 2 revives, coins and a season pass. [Lean GDD wins; concept doc marked "reference only"; agent briefs already point at the Lean GDD.]
2. **What is the first playable's run?** [Endless loop of Chapter 1 neighbourhood chunks, speed rising, until game over. No chapter end, platforming, boss or opening scene yet.]
3. **When does the mob catch Gerald?** [Speed-gap model: each obstacle hit slows Gerald and the gap shrinks; clean running grows it back; catch when the gap hits 0. A player who never gets hit is never caught.]
4. **Button-mash escape.** [Ch1: 12 taps in 3 s. Fail = game over. Success = mob knocked off-screen, 1 s invulnerable.]
5. **After an obstacle hit.** [1 s of flashing invulnerability; Gerald passes through the obstacle, no knock-back.]
6. **Peel drop control.** [Small peel button bottom-left with the count, shown when peels > 0; throw button bottom-right. Start with 0 peels, cap 5. In the first playable and added as a 6th tutorial step.]
7. **What a thrown lid does.** [Flies straight; knocks out the first breakable obstacle ahead (trash can, delivery rider, not clotheslines). Gerald holds one throwable at a time.]
8. **Chapter 1 neighbourhood obstacles.** [Trash cans (jump), delivery riders coming toward him (jump), clotheslines (slide).]
9. **Slide.** [Swipe down = fixed-length slide; swipe down in the air = fast drop into a slide. Jump height is fixed.]
10. **Do health bananas also count as currency?** [Yes: each pickup = +1 health (if under 3), +1 peel, +1 banana currency.]
11. **Espresso.** [Invincible to obstacles and the mob, mob pushed off-screen during it; then the slight dip and fast ramp back.]
12. **Game over in the first playable.** [Distance, best, bananas collected, instant Retry. No revive or ad offer yet.]
13. **Tutorial mistakes.** [No game over in the tutorial; a mistake replays that step.]
14. **Scale.** [1 Unity unit = 1 m; 128 pixels per unit; Gerald about 256 px tall at 1080p.]
15. **balance.json on the phone.** [config/balance.json stays the master; it's auto-copied into the build on every Play and build.]
16. **Restart.** [Reset in place with pooled objects, no scene reload, so it's instant.]
17. **UI tech.** [uGUI + TextMeshPro for all of v1. HUD gets a slim mob-distance bar on the left edge.]

## B. How we work together

1. **No Unity editor in the cloud.** Scenes and prefabs get built by menu items you run once (`Gerald > Rebuild All`). OK? [Yes.]
2. **Test results.** [You run the Test Runner and commit the results file, or paste failures.]
3. **Daily cadence at 1–2 h/day.** [One small step per day: pull, run the menu item, try the listed items on Unity Remote, reply with notes.]
4. **GDD edits.** The Lean GDD's master is your Claude Doc. [The GDD writer drafts wording here; I apply approved changes to the Claude Doc and refresh docs/lean-gdd.md.]
5. **Apple Developer account.** TestFlight and real fps/heat checks wait on it, and approval takes days. [Enrol soon. Optional: a cheap Android phone for real installs now; Android is needed for the Philippines soft launch anyway.]
6. **Art tools.** Higgsfield here is read-only. [You run Higgsfield and Tripo from prompts the art director writes; the art director and animator also write Blender Python render scripts so your part is "open file, run".]

## C. Art, animation, audio, VFX (not blocking the first build)

1. **Gerald's run pose.** [Four-legged knuckle run; upright for jump and throw.]
2. **Render size.** Lean GDD says in-game size; concept doc says 2–3x. [Try both in the pipeline test; default 2x then downscale for clean fur edges.]
3. **Zone concepts.** [Chapter 1 now; chapters 2–5 as light mood boards after the first playable.]
4. **Shading.** [Soft shading with a thin dark outline on gameplay sprites only.]
5. **Default costume.** [Short-sleeve shirt, tie and lanyard, as separate layers.]
6. **Who animates?** [You key run and jump; the animator blocks out the rest for you to polish. No mocap purchase.]
7. **Espresso run cycle.** [No separate cycle for now; play the run faster.]
8. **Audio budget and sources.** [Free CC0 placeholders now; small budget later for menu, Ch1 and boss themes. AI audio only for placeholders. CC-BY allowed with a credits screen.]
9. **Gerald's voice.** [Grunts and sighs only in v1, maybe one deadpan "Sell." after the Broker.]
10. **Glow / bloom.** [Bake glow into sprites; test real-time bloom once and keep it only if under 0.5 ms a frame.]
11. **Settings.** [One "Reduce effects" toggle that turns off screen shake and softens flashes.]
12. **Wall-break debris VFX.** [After the first playable, with the opening scene.]

## D. Story and design (after the first playable)

1. **Gerald's job.** [Accountant.]
2. **Opening scene.** [Every phone in the office buzzes as the debate goes viral; he leaves through the back wall.]
3. **Who's in the mob?** [Ordinary city types who come back as faces in the 100 Men fight.]
4. **Bosses for chapters 3 and 4.** [Follow the Lean GDD's route; Football Dad for Ch3 and the Hunter for Ch4, as a starting proposal.]
5. **Cutscenes vs sections.** [Three running sections; cutscenes 1 and 2 split them, cutscene 3 leads into platforming.]
6. **Chapter 3 target time.** [About 5.25 min so average speed rises every chapter.]
7. **Fairness reaction time.** [0.8 s in Ch1, 0.6 s from Ch3.]
8. **Economy, season pass, revive prices.** [Hold until after the first playable; placeholder keys only.]
9. **"In a Hurry" achievement.** Running alone is ~27 min, so Gold (<25) and Platinum (<20) look impossible. [Rescale after timed tests, e.g. 60/50/45/40 min.]
10. **"Pure" throwables leaderboard.** [Cut for v1.]

The GDD writer's full audit (29 gaps plus a conflict list) is in gdd-writer.md; section B of it covers revives, Endless, platforming and bosses for later.
