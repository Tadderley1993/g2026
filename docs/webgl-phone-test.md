# Play Gerald on your iPhone in Safari (WebGL)

For when Unity Remote can't be used (e.g. a managed iPhone). You build the game for the browser on your PC, upload it to a private itch.io page, and open that page in Safari on the phone. Real touch, no Apple account, nothing installed on the phone.

## One-time setup (about 20 minutes, mostly downloads)
1. **Unity Hub > Installs > gear on 6.3 > Add modules > Web Build Support.** Install it.
2. In Unity: **File > Build Profiles > Web > Switch Platform**.
3. Still in Build Profiles, open **Player Settings > Web > Publishing Settings** and set **Compression Format = Disabled**. (itch.io can't serve Unity's compressed files without extra setup; the build is a bit bigger, which is fine for testing.)
4. Make a free account at itch.io.

## Each time you want to test on the phone
1. Pull the latest branch, open Unity, run **Gerald > Build Greybox Scene**.
2. **File > Build Profiles > Web > Build**. Pick an empty folder such as `C:\dev\gerald-web`. Wait for it to finish (first time is slow).
3. Zip the **contents** of that folder (select everything inside it, right-click > Send to > Compressed (zipped) folder). `index.html` must be at the top level of the zip.
4. itch.io: **Upload new project** (first time) or **Edit game** (after):
   - Kind of project: **HTML**
   - Upload the zip, tick **This file will be played in the browser**
   - Viewport: 1280 x 720, tick **Mobile friendly**, orientation **Landscape**, tick **Fullscreen button**
   - Visibility: **Restricted** (set a password) or keep it as **Draft**, so only you can open it
   - Save. On a later upload, delete the old zip first.
5. On the iPhone: open the page in **Safari**, hold the phone sideways, tap the fullscreen button. Tip: Share > **Add to Home Screen** gives a bigger, cleaner view.

## What to expect
- Touch, jump/slide gestures, buttons and the HUD behave like the real game.
- Frame rate in Safari is lower than a native app, so judge controls and fun, not performance.
- The notch/safe-area check doesn't apply in the browser; use **Window > General > Device Simulator** (iPhone 15) in Unity for that.
- If the page shows a black screen or an error, send a screenshot. On the PC you can also open the same page in Chrome and press F12 > Console to copy the error text.
