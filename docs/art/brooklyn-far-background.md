# Brooklyn far background in Unity (2026-12-21)

Sky, stars, random clouds, skyline, bridge and rooftops, fading slowly from dawn to sunrise to morning. Prompts and art specs: https://claude.ai/artifact/Dn9cszzNTG2WTsMXzA3LqK

## See it moving
1. Pull this branch with Git LFS on (`git lfs pull` if pictures look broken) and open the project in Unity.
2. **Gerald > Build Brooklyn Background Preview**, then Play. Only the background, scrolling by itself. One level of light changes takes about 70 seconds, then it starts again.
3. **Gerald > Build Brooklyn Scene**, then Play. The same game as the greybox scene, in front of the new background. This scene goes first in Build Settings, so a Web build opens it (docs/webgl-phone-test.md). Run **Gerald > Build Greybox Scene** to go back to the old street.

## What to change where
Select `Assets/_Project/Art/BrooklynFar.asset` (made by either menu item). Rebuilding keeps your numbers.

| Setting | Start value |
| --- | --- |
| Dawn ends / sunrise full / morning full | 50 / 300 / 550 m |
| Speed of rooftops / bridge / skyline (fraction of run speed) | 0.25 / 0.14 / 0.10 |
| Speed of cloud rows, near to far | 0.06 / 0.04 / 0.03 / 0.02 |
| Bridge in the middle of the screen at | 330 m, once per run |
| Cloud size, height, gaps | per row, from the prompts doc |

## How it works
- `FarBackground` works everything out from the run's distance and seed, so a restart starts at dawn with a new sky.
- `Gerald/SpriteDayFade` blends two lightings inside the shader. Don't pack this art into a sprite atlas: the blend needs both pictures to fill their own texture.
- `FarBackgroundImporter` sets the import rules: 128 pixels per metre, ASTC 4x4 with mipmaps on iPhone, Android and Web. Skies stay uncompressed so the gradient doesn't band.
- To replace a picture, keep its file name and size, and replace all three lightings together.

## Not done yet
- The street buildings, sidewalk and props for Brooklyn. The sidewalk is still the old morning one, so it looks too bright at dawn.
- After 550 m the light stays at morning. Levels don't end yet.
