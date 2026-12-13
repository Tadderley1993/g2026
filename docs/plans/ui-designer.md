# UI designer: game plan (needs Terrence's approval)
2026-12-13 · ui-designer · Sources: docs/lean-gdd.md, docs/agent-instructions.md (section 7, First playable target, Rules for all agents)

Note: my older brief mentions Primate Mode, coins, season pass, checkpoints and a joystick + A/B platforming HUD. The Lean GDD wins: Endless + Crazy Ape, bananas + golden bananas, no season pass. Those older screens stay parked until the GDD defines them.

## Tech choice
- **Recommend uGUI (Canvas) + TextMeshPro for all v1 screens.**
  - Why: the HUD needs particle and sprite effects layered with UI (VFX artist's banana-lost, pickup and unlock bursts), Animator-driven pop-ins, and Input System `OnScreenButton` for throw/peel. All are simplest and best-documented in uGUI.
  - UI Toolkit is good for data-heavy menus (settings, store grid) but mixing two systems doubles the work for one part-time UI dev. Revisit for v2 menus only.
- One Screen Space Overlay canvas per layer: HUD, Screens (start/pause/game over), Popups, Tutorial prompts. Canvas Scaler: reference 2556x1179 (iPhone 15 landscape), match height.
- HUD images are not raycast targets (only real buttons are), so tap-anywhere-to-jump and swipe-to-slide never get eaten by UI.
- UI lives in its own folder (`Assets/Gerald/UI/`) as prefabs plus an additive `UI.unity` scene, so I never touch the game script writer's scenes.

## Safe area (iPhone 15, landscape)
- Screen is 852x393 pt (2556x1179 px, 3x). In landscape iOS reports about 59 pt inset on BOTH left and right (Dynamic Island side flips with rotation) and about 21 pt at the bottom (home indicator).
- `SafeAreaFitter` component on each canvas's root panel: reads `Screen.safeArea`, sets anchors, re-applies on resolution or orientation change (landscape left and right both supported).
- Full-bleed backgrounds and dim overlays stay outside the fitter; every button, number and text sits inside it.
- Minimum touch target 44 pt (132 px); throw and peel buttons about 80 pt. Primary actions sit in the bottom corners (thumb zones); pause sits top corner, away from thumbs, so it is hard to hit by accident.
- Test with the Device Simulator (iPhone 15 profile) first, then on the phone via TestFlight.

## First-playable screens (agent-instructions section 7, Step 1)
| Screen | Contents | Flow |
|---|---|---|
| Start | Gerald bored idle, "Tap to run" prompt, settings button | Tap > run starts (or tutorial on first launch) |
| HUD | 3 bananas top-centre, distance (m) top-left, espresso meter under bananas (only while active), pause top-right, throw button bottom-right (only when holding a throwable), peel drop button bottom-left with count | Always on during a run |
| Button-mash | Big "TAP TAP TAP" prompt, escape progress bar, shake | Shown on catch with 3 bananas; hides on escape or fail |
| Pause | Resume, Restart, Music on/off, SFX on/off, Home | Pause button or app goes to background |
| Game over | Deadpan line, distance, best distance, "New best" tag, big Retry, small Home | Retry > instant restart |
| Tutorial prompts | One short cue per move (icon + 2-4 words), Skip button | Driven by the script writer's tutorial steps |
| Settings (minimal) | Music, SFX, vibration, replay tutorial | From start screen |

Each screen gets a layout and flow doc in `docs/ui/` (wireframe, element sizes, safe-area notes, copy) before I build it.

## How screens hook to the game script writer's events
- UI only listens and requests; it never changes game state itself.
- **Listens to:** RunStarted, HealthChanged(int), PeelsChanged(int), DistanceChanged(float) (or I read it each frame), EspressoStarted(duration) / EspressoEnded, ThrowableChanged(type or none), Caught(mashTarget), EscapeProgress(0-1), Escaped, GameOver(distance, best, isNewBest), Paused / Resumed, TutorialStep(id) / TutorialDone.
- **Requests:** StartRun, Pause, Resume, Restart, GoHome, SkipTutorial, MashTap. Throw and peel drop go through Input System actions via `OnScreenButton`, so the script writer's input code stays the single source.
- A `UIRouter` maps game state (Start, Running, Paused, Caught, GameOver, Tutorial) to which screen shows. Placeholder events from a debug panel let me build before the real system lands.

## Steps (in order)
1. **Layout docs** for all first-playable screens in `docs/ui/`. Done when: Terrence approves the wireframes.
2. **Foundation:** canvases, SafeAreaFitter, UIRouter, theme (colours, font sizes, spacing), greybox sprites. Done when: a test scene shows correct safe areas on the iPhone 15 simulator in both landscape directions.
3. **HUD + button-mash**, wired to the real event system (stubs until it exists). Done when: bananas, distance, espresso, throw and peel update live in a greybox run with no missed taps for jump/slide.
4. **Start, pause, game over, minimal settings.** Done when: start > run > pause > resume > game over > retry loops with no stuck states, on the iPhone.
5. **Tutorial prompts** with the game script writer. Done when: every tutorial step shows its cue and Skip works.
6. **Device pass + QA handoff:** thumb reach, 44 pt targets, readability, 60 fps with UI up. Done when: QA passes the UI items on the iPhone.
7. **After the first playable (Step 2 menus):** home, mode select (Endless / Crazy Ape), store grid + outfit-layer preview, full settings (privacy, restore purchases), trophies, leaderboards (Endless distance, Crazy Ape fastest clear, Primate Extreme), chapter-end pause (continue / save and quit, +1 banana ad offer), revive offer. Each gets a `docs/ui/` doc first.

## What I need from other agents
- **Game script writer:** event names and payloads, input action names for throw/peel, game state list, where `UI.unity` loads. Tutorial step ids.
- **Art director:** style guide, UI font, palette. I'll log UI art requests (banana icon, espresso icon, throwable icons, button frames, panel frames, app background) in `docs/art-tracker.md` under UI art; greybox until delivered.
- **Algorithm designer:** espresso duration and mob distance range from `config/balance.json` (for meters).
- **Sound designer / VFX artist:** UI event list (button tap, banana lost, new best, popup in/out) so effects and sounds fire from the same UI hooks.
- **GDD writer:** final rules for revives, ad banana cap, store prices, platforming controls before their screens.
- **QA:** UI checks added to the master test list.

## Questions for Terrence (suggested answer in brackets)
1. uGUI or UI Toolkit? [uGUI + TextMeshPro for all of v1.]
2. Peel drop: a button or a gesture (e.g. swipe back)? [Button, bottom-left, showing the peel count; throw stays bottom-right.]
3. Show a mob-distance meter on the HUD? [Yes, a slim bar at the left edge; the brief only lists bananas, distance, espresso and pause.]
4. Score: distance only for the first playable? [Yes, metres only; add score once the GDD defines Endless scoring.]
5. Button-mash input: tap anywhere or a dedicated button? [Tap anywhere, with a big pulsing prompt and a progress bar.]
6. Game over in the first playable: retry only, no revive or ad offer yet? [Yes; revive and ad offers come with Crazy Ape meta.]
7. Auto-pause when the app goes to the background or a call comes in? [Yes.]
8. Language: English only for v1? [Yes, but all text goes in a string table so localisation is cheap later.]
9. Confirm the older items (season pass, checkpoints-as-purchase, joystick + A/B platforming HUD) are parked until the GDD defines them? [Yes.]
