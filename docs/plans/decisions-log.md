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
