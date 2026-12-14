# Storyboard writer: game plan

Status: draft, waiting for Terrence's approval. No storyboards are written until this plan is approved.
Sources: docs/lean-gdd.md (wins on conflicts), docs/agent-instructions.md section 6, story parts of docs/game-design.md.

## What I deliver
- `docs/storyboards/opening.md`: the office opening, flowing straight into the first run
- `docs/storyboards/transitions.md`: Chapter 1 to 2, 2 to 3, 3 to 4, 4 to 5, and the ending
- `docs/storyboards/near-misses.md`: three near-miss cutscenes per chapter (15 total)
- `docs/chapters/chapter-1.md` to `chapter-5.md`: plot beat, zones, platforming style, boss phases, easter eggs, intermission beats
- `docs/storyboards/bosses-and-powerups.md`: a boss and three power-ups per chapter, plus throwable gag ideas for the GDD writer

## Steps, in order
1. **Opening scene** (the first playable starts here). Gerald at his desk, the mob arrives, he bursts through the back wall, the run starts with no break.
   Done when: Terrence approves the shot list, and the game script writer confirms the handoff to gameplay matches how the run starts.
2. **Chapter 1 near-misses** (3). Short, deadpan, under ~3 s, skippable, straight back into the run.
   Done when: Terrence approves all three.
3. **Chapter 1 file.** Turn the concept doc's Downtown detail into the template chapter, updated to the Lean GDD (bananas, throwables, the umbrella exit).
   Done when: Terrence approves it as the template for the others.
4. **Chapter transitions.** Storyboard 1 to 2 (umbrella glide, already set), then propose 2 to 3, 3 to 4, 4 to 5 and the ending in the same style, two or three options each.
   Done when: Terrence approves every transition.
5. **Bosses and power-ups.** Propose Chapter 3 and 4 bosses and three power-ups per chapter (Ch 1 third slot, Ch 2 to 5 all three), plus throwable gag pitches.
   Done when: Terrence approves a boss and three power-ups for every chapter; handed to the GDD writer, art director and animator.
6. **Chapters 2 to 5 files and their near-misses**, one decision at a time with Terrence.
   Done when: each chapter file and its three near-misses are approved.
7. **Intermission story beats**, one short deadpan beat per chapter-end pause.
   Done when: Terrence approves all five.

## Storyboard format (every cutscene)
One header block, then a shot table. Each shot is a sketch-level frame description, not finished art.

```
## OPEN-01 Office (total ~8 s, skippable on replay: yes)
Ends in: gameplay, Gerald running left-to-right at run speed
| Shot | Time | Frame (what we see) | Camera | Gerald | Sound/VFX cue | Text/line |
| 01 | 0.0-1.5 s | Gerald at desk, stamping forms | Static wide, side-on | Idle, bored | Office hum | - |
```

- Shot IDs: `OPEN-nn`, `T12-nn` (transition 1 to 2), `NM1a-nn` (Chapter 1, near-miss a), `BOSS1-nn`
- Every shot lists the animation it needs, so the animator can build a list straight from it
- Sound/VFX cues use the event names from the game script writer's event system where they exist
- Last shot always says how it hands back to gameplay (camera position, Gerald's pose, speed)
- Each file ends with a "New assets" list (characters, props, effects) for the art tracker

## What I need from other agents
- **Game script writer:** how a cutscene starts and ends in code (camera hold, run start pose), event names for cues, max length the engine handles cleanly
- **Algorithm designer:** rough distances where near-misses fire, so each fits its section's scenery
- **Art director:** zone concepts and the style guide, so shots match the look; they own docs/art-tracker.md, so I send them my "New assets" lists rather than editing it myself
- **Animator:** confirm the run start pose and which shots can reuse existing states (idle, run, caught)
- **GDD writer:** route approved bosses, power-ups and throwable ideas into the Lean GDD
- **Sound designer and VFX artist:** I send them the cue list from each approved storyboard

## Questions for Terrence (suggested answer in brackets)
1. **Gerald's job: RMV clerk or accountant?** [Accountant. Desk, spreadsheets and a "Back in 5 minutes" sign still work, and it sets up tax-evasion jokes for the Broker. The RMV desk can become an easter egg.]
2. **Opening trigger: does the debate going viral happen on screen?** [Yes, in one beat: his coworkers' phones all buzz at once, they slowly turn to look at him, then the mob comes in. Keeps the opening around 8 to 10 s.]
3. **How does Gerald leave the office: back wall or back door?** [Back wall, after he calmly saves his spreadsheet. The wall-break is already planned for sound and VFX, and it reads better as a first image.]
4. **Who is in the mob?** [Ordinary city types in work and street clothes: joggers, office workers, a podcast bro with a mic. Reused sprites, a few faces that come back as cameos in the 100 Men fight.]
5. **Chapter route conflict.** The concept doc has Brooklyn/Gym Bro in Ch 2 and the Zookeeper in Ch 4; the Lean GDD has the Zookeeper on the bridge in Ch 2. [Follow the Lean GDD. Ch 3 suburbs and highway, Ch 4 upstate woods and mountains. Gym Bro and Construction Foreman move to the Endless mini-boss pool.]
6. **Chapter 3 and 4 bosses.** [Ch 3: the Football Dad, at a suburban cul-de-sac or highway rest stop. Ch 4: the Hunter in the woods.]
7. **Chapter 1 to 2 finish:** the concept doc has a helicopter skid, the Lean GDD has a banana umbrella. [Umbrella, per the Lean GDD. The Broker's helicopter flies away without him as a gag.]
8. **Near-miss length.** [2 to 3 s each, max 4 s, and skipped automatically after the first time you see each one.]
9. **Dialogue.** [Gerald speaks one dry line per cutscene at most, as a text caption (no voice acting in v1).]
10. **City name.** [Leave it until after the opening is approved; the opening can use a fictional, unnamed city.]

## Out of scope for this plan
- I don't edit the GDD, art tracker, code or any other agent's files
- No final art; storyboards are text frames (with simple sketches later if Terrence wants them)
