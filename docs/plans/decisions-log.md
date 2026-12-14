# Decisions log

Terrence's answers to docs/plans/DECISIONS.md, in his words where it matters. These override the Lean GDD until the GDD writer folds them in. "Reading" lines mark where we picked an interpretation; Terrence can correct them.

## Section A (answered 2026-12-13)

**A1. Lean GDD wins, with these rules:**
- A mob catch costs 2 bananas. Whether Gerald can escape depends on his bananas at the moment of the catch: 3 → button-mash escape (keeps 1); 2 or 1 → game over.
- Revives exist only in Crazy Ape mode ("Primeape mode"). A revive restarts from the beginning of the current chapter instead of the whole run.
- Endless mode has no revives. Instead Gerald can get a **second chance** three ways: watch an ad (max 1 per run); buy one in the store with either currency, or use one already in the inventory; or grab one as a power-up during the run (which consumable does this: later).

**A2. First playable = Endless mode, not Crazy Ape Chapter 1.**
- Endless gets its own environment sprite sheet made for that mode.
- The neighbourhoods and boroughs stay specific to Crazy Ape mode.
- Reading: greybox now; the Endless environment look is an art-director task.

**A3. Mob uses the speed-gap model (as suggested), plus:**
- A UI at the top of the screen shows how far the mob is behind Gerald.
- The longer the run goes, the slower Gerald pulls away from the mob after a hit, so mistakes cost more late in a run.
- Recovery time after a hit also grows over the run, to balance it.
- Reading: "how quickly you escape" = the rate the gap regrows while running clean. Both curves are distance-based and live in balance.json.

**A4. Button mash:** suggestion kept (Ch1: 12 taps in 3 s; fail = game over; success = mob knocked off-screen, 1 s invulnerable).

**A5. Post-hit invulnerability:** 1 s and pass-through to start, adjusted as the run progresses (curve in balance.json).

**A6. Inventory: 3 slots** for consumables, throwables and weapons.
- Picking up an item with an empty slot puts it in that slot with its count.
- If the item is already in a slot, it stacks (+1).
- If all slots are full with other items, Gerald still collects it for added run-end score, but it doesn't go into the inventory.
- Players can bring items into a run in their slots.
- Peel drop button (suggested) kept.

**A7. Trash cans and lids:**
- Upright trash cans give a lid (auto pick-up). Spilled trash cans are obstacles to jump over.
- An equipped lid is thrown like a boomerang, up to 3 throws, then it's destroyed.
- It flies straight and clears everything in front of it, including flying projectiles, so the player has to jump and time the throw.
- Because pick-up is automatic, players can drop/discard the lid.

**A8. Obstacles** (in addition to spilled trash cans, delivery riders and clotheslines):
- Piles of trash, manholes, standing coffee-shop chalkboard signs.
- Pigeons fly by at different heights, working like Jetpack Joyride's missiles: a warning appears first, the pigeon tracks Gerald's height, then flies straight through.
- Tracking time goes from 3 s early in a run down to 1.5 s later.
- Reading: the warning is an edge-of-screen marker that follows Gerald's height while tracking and locks when the pigeon commits. Our own art and sounds; mechanic only.

**A9–A17:** suggestions kept as written in DECISIONS.md.

## Section B (in progress)

**B6. Art tools:** approved. Tripo and Blender stay manual for Terrence; the art director and animator write Blender Python render scripts. Higgsfield: Claude can run the art director's prompts itself once Terrence adds Higgsfield's full (generating) connector; until then he runs them.

## Section C (answered 2026-12-13)

- **C3. Zone concepts:** Crazy Ape ("Primeape") mode is still at concept stage. Start with the Endless runner's environment.
- **C5. First test model:** Gerald's bare model, no clothes, to get animations and blending right first. Costumes come later.
- **C6. Animation:** agents block out animation using Python (Blender scripts) or any other method; Terrence polishes.
- **C7. Espresso gag:** on an espresso pickup the game pauses for about a second, Gerald stands up and beats his chest, then runs upright on two feet. He starts on two feet still running like an ape, and after a few frames runs very human-like. This is the espresso run animation, so the espresso run is a separate cycle (replaces the C7 suggestion).
- **C8. Gerald's lines:** keep the dry, Ryan Reynolds-style humour (tone only, not his voice or likeness). Plan a list of responses for: end of boss fights, end of chapter, distance milestones, after using consumables, hitting obstacles, the mob getting close, and obstacles getting close. Owners: storyboard writer (lines), sound designer (delivery), UI designer (how they show).
- **C1, C2, C4, C9–C12:** no answer yet; working from the suggestions.

## Section D (answered 2026-12-13)

- **D2. Opening scene:** side-on view from outside the building. Gerald sits in his office, the mob bursts in the door, Gerald runs out through the back wall, and the run begins.
  - Alternate intros, tied to special events (holidays) and to costumes: e.g. sitting in a coffee shop, the mob appears, he runs out the back room (no wall break); in the "Gym Bro" costume he starts in the gym and runs out the back.
- **D3. The mob:** ordinary city types who come back as faces in the 100 Men fight. Yes.
- **D4. Bosses for chapters 3 and 4:** plan later.
- **D1, D5–D10:** no answer yet; working from the suggestions.

## Section B (still open)

- **B1–B5:** no answer yet; working from the suggestions.

## Mob catch escape (answered 2026-12-13)

Terrence: "if a player has three bananas [and] hits a trash pile they now have [2]; at the time of catch Gerald has 2, which allows the escape animation; upon successful escape Gerald starts with one and must gain more."
- Rule: a catch with 2 or more bananas at the moment of the catch → button-mash escape; success leaves Gerald with 1 banana. A catch with 1 banana → game over. (Same outcome as judging the escape on the count before the hit.)

## Revamp: only the mob costs bananas (2026-12-14)

Terrence: "instead of hits with obstacles costing bananas they only slow you down. the mob is the only thing that costs bananas. make bananas more sparing as the level goes on."
- Obstacle and pigeon hits cost 0 bananas: they slow Gerald, let the mob surge, and start the invulnerability/recovery windows.
- Catch rule unchanged: caught with 2+ bananas → button-mash, success leaves 1; caught with 1 or failed mash → game over. Every run now ends with the mob.
- Banana pickups thin out by distance: 6 per km at the start down to 1.5 per km past 5.5 km (balance.json endless.sections[].bananaPerKm).
- Supersedes A1's "obstacle hit costs 1 banana" and "losing the last banana to an obstacle is game over".

## Mash escape gets harder (2026-12-14)

Terrence: "the further you make it make it require more taps and you have to tap faster. make some threshold where if you tap too slow you lose and the mob catches you ... harder to escape the further you are and also how many times you already escaped in that run."
- Taps: 12 at the start → 16 at 10 km (endless.curves.mashTapsRequired), +2 per earlier escape this run.
- Time limit: 3.0 s → 2.3 s by 10 km (endless.curves.mashTimeLimit), ×0.92 per earlier escape, never under 1.8 s.
- Too slow: a gap of more than 0.5 s between taps (0.33 s by 10 km, ×0.92 per escape, never under 0.25 s) fails the mash and the mob catches him. 0.75 s grace before the first tap.
