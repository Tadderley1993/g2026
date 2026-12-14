# GDD writer: game plan (draft, needs Terrence's approval)
2026-12-13. Source of truth: docs/lean-gdd.md (repo copy of the Claude Doc "Gerald: Lean GDD"). No GDD edits until Terrence approves this plan and each answer below.

## Steps
1. **Gap audit (this file).** Done when: Terrence has answered or parked every Block A question below.
2. **Fold approved answers into the Lean GDD.** Keep it lean: rules and numbers-as-placeholders, no essays. Log each change in docs/gdd-changelog.md (date, what, why, version bump: Lean GDD v1.0 = 2026-12-09 copy, v1.1 = first fold-in). Done when: every first-playable mechanic is defined in the GDD.
3. **Throwables list** (I own it): name, flight behaviour, pickup rarity, store price in bananas, starting with trash can lid, coffee mug, stapler; gag ideas from the storyboard writer. Done when: Terrence approves the list and the algorithm designer can set spawn rates.
4. **Block B gaps** (after first playable is fun): revives, Endless, platforming, bosses, economy, saves. Done when: each has an approved answer in the GDD.
5. **Maintain.** Each session: read docs/handoff-log.md, docs/status-board.md, agents' plans, config/balance.json, QA report; fold in only approved changes; flag conflicts to Terrence; keep Open questions current.

Needs from others: algorithm designer (numbers that answer "how much"), storyboard writer (throwable gags, bosses, cutscenes), script writer and QA (anything built that differs from the GDD).

## Process questions for Terrence (answer first)
- **P1. Where do my edits go?** The master is the Claude Doc; docs/lean-gdd.md is a copy. Suggest: I draft exact wording here, you paste into the Claude Doc (or let me edit the Doc), then the repo copy is refreshed.
- **P2. Retire the concept doc?** All ten .claude/agents/*.md files still say "read docs/game-design.md first" (the old concept bible: Regular/Primate modes, catch-count rules, coins). My own agent file says I own game-design.md and should grow it into an 11-section GDD. Suggest: mark game-design.md "superseded, reference only" at the top and point agent files to lean-gdd.md (you or each owner edits them; I will not).

## Step 1 gap audit
### Block A: blocks the first playable (Chapter 1 neighbourhood run)
1. **What is the first playable's run?** Suggest: an endless loop of Chapter 1 neighbourhood chunks with rising speed until game over, distance on screen. No chapter end, platforming or boss yet.
2. **When does the mob "catch" Gerald?** Suggest the concept doc's speed-gap model: mob gap shrinks while Gerald is slowed and grows while running clean; catch when gap hits 0. Rates in balance.json.
3. **What happens after a button-mash escape, and if the mash fails?** Suggest: fail = game over; success = mob knocked back off-screen, 1 s invulnerability. Mash target (e.g. 12 taps in 2.5 s) in balance.json.
4. **Can the mob catch Gerald twice in a row with 1 banana left?** Lean rule: caught with 2 or 1 = game over. Confirm the obvious reading: yes, catch with fewer than 3 bananas ends the run.
5. **Invulnerability after an obstacle hit?** Suggest: 1 s flashing, no second hit; Gerald passes through the obstacle (no knock-back).
6. **Peel drop control?** "Drop control" is undefined. Suggest: a small peel button opposite the throw button, shown with peel count when peels > 0. Starting peels 0, cap 5. A slipped mob drops back a set distance (balance.json).
7. **Is peel drop in the first playable and tutorial?** Script writer's Step 3 includes it; the tutorial list doesn't. Suggest: yes in the build; add a 6th tutorial step "drop a peel" after the mob step.
8. **What do throwables hit in a run?** Nothing in the GDD says what a lid does to an obstacle ahead. Suggest: a throw knocks out the first "breakable" obstacle ahead (delivery rider, trash can); clotheslines can't be hit. Hitting one counts for "Lid Service".
9. **Trash can lid flight and holding.** Suggest: flies straight, flat frisbee arc; Gerald holds 1 throwable at a time (picking up another replaces it); picked up by running through a rolling lid (concept doc).
10. **Neighbourhood obstacles.** Lean GDD lists none; agent instructions and concept doc say trash cans (jump), delivery riders (jump, moving toward Gerald), clotheslines (slide). Suggest: confirm these three into the GDD.
11. **Slide rules.** Suggest: swipe down = fixed-length slide (time in balance.json); swipe down in the air = fast drop into a slide. Jump height fixed (no hold-to-jump-higher).
12. **Do health bananas also count as currency?** Listed as open in the Lean GDD; affects HUD and results screen. Suggest: yes, every pickup is +1 health (if below 3), +1 peel and +1 banana currency. One number, easy to read.
13. **Espresso edge cases.** Suggest: invincible to obstacles and the mob (passes through obstacles); mob is pushed off-screen during the boost; pickups still collected. Duration and dip in balance.json.
14. **Start-of-run state and game over.** Suggest: 3 bananas, 0 peels, no throwable; game over shows distance, best, bananas collected, instant retry. No revive or ad offer in the first playable.
15. **Tutorial failure.** Suggest: no game over in the tutorial; a mistake replays that step.
16. **Opening scene in the first playable?** Suggest: no; the run starts from the start screen. Office burst-out comes with the storyboard work.

### Block B: after the first playable
17. **Revives (Crazy Ape):** how many per run, where they come from (free, ad, store), and what "rewind" means (back how far?). Suggest: 2 per run, 1 free + 1 rewarded ad; rewind to the start of the current running section with 3 bananas.
18. **Revives in Endless?** Suggest: 1 per run by rewarded ad, continue in place with 3 bananas; Endless leaderboard counts it.
19. **Chapter checkpoints:** automatic and free, or a spendable item (concept doc)? Suggest: automatic, free, at each chapter start.
20. **Endless sections, mini-bosses and scoring.** How are mini-bosses fought in a runner (no boss arena)? Suggest: a mini-boss chases or blocks for 20-30 s and is beaten with throwables/peels; score = distance only for v1.
21. **Cutscene count vs sections.** Three cutscenes "split" three sections in agent instructions, but three cutscenes make four sections unless the third leads into platforming. Suggest: three sections, cutscenes 1 and 2 between them, cutscene 3 hands off to platforming.
22. **Near-miss cutscene content** (storyboard writer proposes; GDD records the rule: under ~4 s, skippable on replays, no damage).
23. **Platforming controls and rules.** Concept: joystick, A jump, B attack, free left/right, invisible wall. Do bananas, mob and throwables apply? Suggest: keep concept controls; bananas apply, mob absent; falling = lose 1 banana and respawn at last ledge.
24. **Boss fights:** how the banana throw is aimed, Gerald's health in the arena, three phases per boss, power-up duration, third Chapter 1 power-up, what a loss does. Suggest: auto-aim tap-to-throw, same 3 bananas, power-ups last 8 s, loss offers a revive at the current phase.
25. **Crazy Ape timer:** does it include cutscenes, pauses, save-and-quit gaps? Suggest: in-game play time only, cutscenes excluded.
26. **Economy:** banana payout per run and per boss, golden bananas per boss/achievement, store prices, ad-banana cap. Algorithm designer proposes numbers; GDD records them.
27. **Saves and progression:** cloud save (Game Center / Play Games), what carries over, daily seeds. Suggest: cloud save of currencies, unlocks, achievements, best scores and Crazy Ape progress; daily seeds after soft launch.
28. **"Pure" throwables leaderboard:** decide or cut. Suggest: cut for v1; revisit if store throwables skew rankings.
29. **v1 item lists:** which few vehicles, consumables and costumes ship. Suggest: 0 vehicles, espresso only, 3-4 costumes.

## Conflicts to resolve
- **Modes:** concept = Regular + opt-in Primate Mode; Lean = Endless + Crazy Ape, Primate Extreme is an after-the-fact achievement. Lean wins; old agent files (game-script-writer, ui-designer, qa-tester) still say Primate Mode.
- **Catch rules:** concept = 1st catch mash, 2nd catch game over; Lean = catch costs 2 bananas, mash only with 3.
- **Revives:** concept = max 2/run, 1 from ad, continue in place, bought in store; Lean = rewind, restores 3 bananas, count undefined, plus separate +1 ad banana.
- **Checkpoints:** concept = single-use store/ad items; Lean = "chapter checkpoints", unspecified.
- **Chapter route and bosses:** concept Ch2 Brooklyn/Gym Bro, Ch3 Construction Foreman, Ch4 bridge/Zookeeper, Ch5 woods/Hunter, 100 Men in a clearing (or "on the bridge"); Lean Ch2 ends with Zookeeper on the bridge, Ch5 at the Canadian border.
- **Boss combat:** concept = melee (B attack, stomps, weak spots); Lean = banana throwing with unlimited ammo plus power-ups.
- **Ch1-to-2 exit:** concept = Gerald rides the Broker's helicopter skid; storyboard instructions = banana umbrella glide.
- **Espresso:** concept consumable "slows time"; Lean = faster and invincible.
- **Currency names:** concept "coins" and a hidden "golden banana" easter egg; Lean "golden bananas" is the rare currency. Rename one.
- **Chunks:** concept 30-50 in total; Lean 30-50 per chapter.
- **"In a Hurry" achievement:** target running times alone sum to ~27 min (3 + 4 + 5.5 + 6.5 + 8), so Gold (under 25) and Platinum (under 20) look impossible before platforming and bosses. Suggest: rescale after timed tests (e.g. 60/50/45/40 min).
- **"Didn't Need It" / "Not Today":** need a defined "hit" in boss fights and a way to "defeat" Endless mini-bosses (items 20, 24).
- **Concept-only items not in the Lean GDD:** easter eggs (incl. "Never Coming Back" achievement), street market and downtown zones, remove-ads purchase, season pass. Suggest: park as post-v1 open questions, not deleted.
