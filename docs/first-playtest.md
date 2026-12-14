# First playtest: Endless greybox (about 30 minutes)

Hi Terrence! This is the first time the game runs inside Unity, so some things may break. That's fine: every failure you send back helps.
If something fails: **copy the red Console text** (click the error, then select and copy the text in the bottom pane) and **take a screenshot**. Send both with the step number, for example "Step 7 failed".

## A. Set up (once)
- [ ] 1. Pull branch `claude/project-thread-wybkon`. Open it in Unity Hub with **Unity 6.3** and wait for the import to finish.
  Expect: no red errors in the Console (Window > General > Console). If "Gerald setup" pops up, click **Apply**.
- [ ] 2. **Window > TextMeshPro > Import TMP Essential Resources**, then click Import.
- [ ] 3. **Gerald > Build Greybox Scene**. Expect: a Console line "[Gerald] Built Assets/_Project/Scenes/Endless.unity ... Press Play." and no red lines.
- [ ] 4. Set the Game view size (dropdown at the top of the Game tab) to **16:9**.

## B. Play in the editor with the keyboard
Keys: **Space** jump, **Down** slide, **F** throw, **P** drop peel, **C** show hitboxes. Mouse clicks work as taps.
- [ ] 5. Press **Play**. Expect: a "GERALD / Tap to run" screen, coloured boxes (not all black), and "[Balance] Loaded config ..." in the Console.
- [ ] 6. Press **Space**. Expect: the run starts, the road scrolls, the distance counts up top-right.
- [ ] 7. Space = jump; Space again in the air = a second, smaller jump (only one). Down on the ground = Gerald gets short for about half a second.
- [ ] 8. Press **C**. Expect: coloured outlines around Gerald (green), obstacles (orange) and pickups (pink). Press C again to hide them.
- [ ] 9. Run into an obstacle. Expect: one yellow banana top-left goes grey and the number next to it drops (3 / 3 → 2 / 3), Gerald flashes red, slows down, then blinks. Hitting things while blinking does nothing.
- [ ] 10. Watch the red marker on the "MOB" bar at the top: after a hit it moves right; when you run clean it drifts back left.
- [ ] 11. Run past a grey upright can. Expect: a THROW button bottom-right. Press **F**: a lid flies right and comes back.
- [ ] 12. Get hit 3 times. Expect: a "Caught." screen with distance, best and bananas, and a Retry button.
- [ ] 13. Click **Retry** 10 times in a row (play a few seconds each time). Expect: instant restarts, no red errors, no yellow "[Pool] ... ran dry" warnings.
- [ ] 14. Click the **II** pause button top-right. Expect: everything freezes. Resume continues; Restart starts a new run.
- [ ] 15. Stop Play, then Play again. Expect: the title shows your best distance from before.
- [ ] 16. Press **M** (or the **TEST CATCH** button at the bottom of the screen) to make the mob catch Gerald on the spot. With 2 or 3 bananas: a "TAP TAP TAP!" screen appears; hammer Space (or tap) 12 times in 3 seconds. Success: you keep running with 1 banana. Fail, or caught with 1 banana: "Caught." screen.

## C. Unity Remote 5 on the iPhone 15
- [ ] 17. Install **Unity Remote 5** from the App Store. On Windows, install **Apple Devices** (or iTunes) so the PC sees the phone. Plug in the cable and tap "Trust".
- [ ] 18. In Unity: **Edit > Project Settings > Editor > Unity Remote > Device = Any iOS Device**. Open the Remote app on the phone, then press Play in Unity.
  Expect: the game shows on the phone within a few seconds. If not, stop Play, re-plug the cable and try again.
- [ ] 19. Hold the phone sideways. Tap = jump (when you lift your finger). Tap again in the air = double jump. Quick swipe down = slide.
- [ ] 20. A slow drag or a sideways swipe does nothing.
- [ ] 21. Tap the THROW button or the pause button. Expect: Gerald does NOT also jump.
- [ ] 22. Expect: nothing on screen hides behind the notch or the rounded corners.
  Note: the picture on the phone may look blurry or laggy. That's normal for Unity Remote; it's only for testing touch.

## D. Tests
- [ ] 23. **Window > General > Test Runner > EditMode > Run All**. Expect: all green. If any are red, click one and copy the message at the bottom.

## What to send back
- Which numbers passed and which failed.
- For each failure: the red Console text (first lines are enough) plus a screenshot.
- Anything that felt wrong even if it "worked" (jump too floaty, swipe too hard to trigger, text too small).
