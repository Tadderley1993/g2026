# Endless background set v1 (morning)

2026-12-14 · art-director · Style reference: Terrence's pick, the time-of-day strip (Higgsfield job ae6b599c, saved as /mnt/project-files/art/concept_endless_time_of_day_v01.png). Generated with Nano Banana using that image as a style reference; cut-outs via Higgsfield background remover. **Not yet checked by eye in Claude's environment** (it can't download Higgsfield files), so Terrence reviews each one.

| # | Piece | Layer | Save as (in `Assets/_Project/Art/Sprites/Endless/...`) | Download |
|---|---|---|---|---|
| 1 | Morning sky gradient | Sky | `Sky/bg_endless_sky_morning.png` | [image](https://d8j0ntlcm91z4.cloudfront.net/user_3LTRO6eBWVqsvFWTAT7dl30hcjd/hf_20261214_014809_54f0da53-9821-4f42-9077-d737a1251ff5.png) |
| 2 | Far skyline strip (should tile left-right) | Far | `Far/bg_endless_far_skyline_a.png` | [image](https://d8j0ntlcm91z4.cloudfront.net/user_3LTRO6eBWVqsvFWTAT7dl30hcjd/hf_20261214_014810_9cea3374-7848-4e37-921c-a2a5f68bdf6d.png) |
| 3 | Building: 4-storey red brick, fire escape (cut out) | Mid | `Mid/bldg_endless_mid_brick_a.png` | [cut-out](https://d8j0ntlcm91z4.cloudfront.net/user_3LTRO6eBWVqsvFWTAT7dl30hcjd/hf_20261214_014848_34eb3317-84b1-423e-83a9-c65dc83bda0d.png) · [original](https://d8j0ntlcm91z4.cloudfront.net/user_3LTRO6eBWVqsvFWTAT7dl30hcjd/hf_20261214_014808_c5a9b4fc-5dff-41ea-8025-ed8a6ca831f0.png) |
| 4 | Building: 5-storey cream/brick corner (cut out) | Mid | `Mid/bldg_endless_mid_corner_a.png` | [cut-out](https://d8j0ntlcm91z4.cloudfront.net/user_3LTRO6eBWVqsvFWTAT7dl30hcjd/hf_20261214_014849_244dac04-6607-4838-a4ad-a2a8f056a607.png) · [original](https://d8j0ntlcm91z4.cloudfront.net/user_3LTRO6eBWVqsvFWTAT7dl30hcjd/hf_20261214_014808_ac986aac-300a-43fd-b524-b66c2439b051.png) |
| 5 | Building: narrow rowhouse + water tower (cut out) | Mid | `Mid/bldg_endless_mid_rowhouse_a.png` | [cut-out](https://d8j0ntlcm91z4.cloudfront.net/user_3LTRO6eBWVqsvFWTAT7dl30hcjd/hf_20261214_014850_a5b2714c-46a5-4aec-b667-9881e360d2b2.png) · [original](https://d8j0ntlcm91z4.cloudfront.net/user_3LTRO6eBWVqsvFWTAT7dl30hcjd/hf_20261214_014810_6fe85966-4b94-48dc-b33b-9fe6113c3408.png) |
| 6 | Elevated viaduct section (cut out, should tile) | Mid | `Mid/bldg_endless_mid_viaduct_a.png` | [cut-out](https://d8j0ntlcm91z4.cloudfront.net/user_3LTRO6eBWVqsvFWTAT7dl30hcjd/hf_20261214_014850_dd0d00ae-c257-4b54-aa3b-d6267472c318.png) · [original](https://d8j0ntlcm91z4.cloudfront.net/user_3LTRO6eBWVqsvFWTAT7dl30hcjd/hf_20261214_014807_6d32d71c-7230-4d37-b107-9aa0dba11317.png) |
| 7 | Sidewalk ground strip (should tile) | Ground | `Ground/tile_endless_sidewalk_a.png` | [image](https://d8j0ntlcm91z4.cloudfront.net/user_3LTRO6eBWVqsvFWTAT7dl30hcjd/hf_20261214_014810_90e1e823-1925-4590-95a4-3c460182850c.png) |
| 8 | Prop sheet: lamp, bench, hydrant, tree, bin, planter (cut out) | Near / Props | `Props/prop_endless_sheet_a.png` (slice in Sprite Editor) | [cut-out](https://d8j0ntlcm91z4.cloudfront.net/user_3LTRO6eBWVqsvFWTAT7dl30hcjd/hf_20261214_014851_d47766b2-1ef7-4b78-9ecb-981f8b3522b6.png) · [original](https://d8j0ntlcm91z4.cloudfront.net/user_3LTRO6eBWVqsvFWTAT7dl30hcjd/hf_20261214_014808_ba2e939d-46a2-4a53-89d8-acce7f9eacfa.png) |

## Review checklist (reject and regenerate if any fail)
- No readable text, signs or logos.
- Straight side-on, no perspective (building sides not visible).
- Matches the reference palette and soft painted look.
- Tiles (2, 6, 7): put two copies side by side; the seam shouldn't show. If it does, it gets fixed with an offset-and-heal pass.

## Unity import (once they're in the folders)
Texture Type **Sprite (2D and UI)**, Mesh Type **Full Rect** for tiles, Wrap Mode **Repeat** for tiles (2, 7), Filter **Bilinear**, Compression **Normal**. Pixels Per Unit per the scenery plan: far 64, mid 96, ground/props 128. Sprite Mode **Multiple** for the prop sheet, then Sprite Editor > Slice > Automatic.
