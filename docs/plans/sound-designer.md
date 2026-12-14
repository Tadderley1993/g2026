# Sound designer: game plan (draft, needs Terrence's approval)
2026-12-13 · sound-designer · Source of truth: docs/lean-gdd.md (where docs/game-design.md differs, e.g. Zookeeper chapter, the Lean GDD wins)

## Steps in order
1. **Master sound list.** Build docs/audio-tracker.md from the Lean GDD and agent-instructions section 8: player moves, hits per obstacle, throwables, pickups, mob, story moments, bosses, ambience, UI, achievements. Mark each row "FP" if the first playable needs it.
   Done when: Terrence approves the list.
2. **Music list and style samples.** Menu, Endless (intensity layers), one track per chapter, boss music plus a bigger 100 Men track, story stings, and the fixed signature boss-encounter sting.
   Done when: Terrence approves the list and a 20-30 s placeholder sample of each style.
3. **Agree the event-to-sound map** with the game-script-writer and VFX artist: one shared event name per moment, so sound and effect fire together.
   Done when: the event names are fixed and every FP row in the tracker names its event.
4. **First-playable placeholder pack.** Footsteps (pavement), jump, double jump, land, slide, each Ch1 neighbourhood obstacle hit, banana lost, banana and espresso pickup, espresso end, lid pickup/throw/hit, peel drop and mob slip, mob crowd loop, catch, button-mash struggle and escape, game over, UI taps, menu and Ch1 placeholder music.
   Done when: every first-playable action has a sound, checked on the iPhone 15 via TestFlight.
5. **First mix pass.** Set levels so the mob and hit cues read over music; check with phone speaker and earbuds.
   Done when: Terrence and QA sign off the FP mix on the iPhone.
6. **Replace placeholders with final audio,** Chapter 1 first, then Endless, then Chapters 2-5 and bosses, following the art order.
   Done when: each row reaches "QA passed".

## Master sound list format (docs/audio-tracker.md)
- One table per category: Music, Ambience, Player SFX, Enemy and boss SFX, Obstacles and props, Pickups and throwables, Vehicles, UI sounds, Voice lines (plus a Stings table if needed).
- Columns: name | game event (trigger) | where it plays | FP? | stage | source and licence | notes | last updated.
- Stages: Needed → Sourced or composed → Edited → Implemented in Unity → Mixed → QA passed.
- Each object or impact gets its own sound (lid hitting a person is not Gerald hitting a trash can).

## File naming and format
- Lowercase, underscores: `<type>_<group>_<object>_<action>[_vNN]`.
  - sfx_player_jump, sfx_player_step_pavement_v01..v04, sfx_obstacle_trashcan_hit, sfx_throw_lid_hit_person, sfx_pickup_banana, sfx_mob_crowd_loop, sfx_boss_broker_briefcase
  - music_menu, music_endless, music_ch1_neighbourhood, music_boss_broker, music_boss_100men, stinger_boss_encounter, stinger_game_over
  - amb_ch1_neighbourhood, ui_tap, ui_purchase, ui_achievement_unlock, vo_gerald_sell
- Folders: Assets/Audio/{Music, Ambience, SFX/<category>, UI, Voice}. Masters (WAV 48 kHz 24-bit) kept outside the build in Git LFS.
- Unity import: SFX mono, ADPCM or Vorbis, decompress on load; music and ambience Vorbis ~q70, streaming; loops cut on zero crossings with loop points tested in-engine.
- Levels: music around -16 LUFS, SFX peaks at or below -1 dBTP; 3-4 random variations plus slight pitch shift on frequent sounds (steps, hits) so they never grate.

## How sounds hook to the game event system
- The game-script-writer owns the event system and the code. I supply a data table (ScriptableObject or JSON) mapping event name → sound cue: clips, volume, pitch range, priority, cooldown, mixer group.
- An AudioManager subscribes to events and plays cues from a pooled set of AudioSources (no allocations mid-run).
- Mixer groups: Music, Ambience, SFX, UI. Settings expose Music and SFX volume (UI designer's sliders).
- Continuous cues are driven by game values, not one-shots: mob crowd volume and layers rise with a 0-1 "mob closeness" value; Endless music layers follow difficulty section.
- Boss start event plays stinger_boss_encounter, then the boss track starts on its end.
- Sound names live only in the data table, so final files replace placeholders with no code changes.

## Sourcing and licences
- Placeholders: CC0 first (Kenney audio packs, Freesound filtered to CC0, OpenGameArt CC0), Sonniss GDC bundles (royalty-free, commercial use).
- CC-BY only with an attribution line logged in the tracker and shown in credits. Never CC-BY-NC, CC-BY-SA, ripped game/film audio, or real trademark jingles (no "King Kong" roar-alikes; ice cream truck jingle must be original).
- Final: own recordings and edits where possible, royalty-free paid libraries with a perpetual game licence, and commissioned music for the chapter and boss themes, if budget allows.
- Every file's tracker row records the source URL or creator, licence, and date; licence text saved in Assets/Audio/Licences/.

## What I need from other agents
- **Game-script-writer:** event list and names, the AudioManager and cue table hookup, a mob closeness 0-1 value, a section/difficulty value for Endless.
- **VFX artist:** same event names for matching effects.
- **UI designer:** Music and SFX sliders, button types needing distinct taps, achievement banner timing.
- **Algorithm designer:** espresso duration, button-mash length, boss phase timings (so stings fit).
- **Storyboard writer:** shot timings for the opening, near-miss cutscenes and transitions.
- **Art director:** surface tag per chunk (pavement, rooftop, bridge, grass, dirt) for footsteps.
- **QA tester:** iPhone checks that each sound fires on its event, with no clipping or seams.
- **GDD writer:** an audio direction section in the GDD once this plan is approved.

## Questions for Terrence (suggested answers)
1. Budget for final audio? *Suggested: $0 for now (CC0 placeholders); later set a small budget for a commissioned menu, Ch1 and boss theme.*
2. Voice for Gerald? *Suggested: no spoken lines in v1 beyond grunts and sighs; maybe the one deadpan "Sell." after the Broker. Text carries the jokes.*
3. Music per chapter or per zone? *Suggested: one track per chapter in v1, with zone changes done as layer swaps, not new tracks.*
4. Is AI-generated audio allowed? *Suggested: placeholders only, never final, unless the tool's licence clearly grants commercial game use and is saved.*
5. Is CC-BY attribution in a credits screen OK? *Suggested: yes, so the free library pool is bigger; the UI designer adds a credits page.*
6. Mob crowd: wordless crowd noise or comedic shouted lines? *Suggested: wordless crowd that rises as it closes in for v1; a few shouted lines later.*
7. Footsteps: Gerald runs on all fours. Soft padded knuckle-and-foot steps rather than shoe steps? *Suggested: yes, padded steps with a light shoe scuff from his work clothes.*
