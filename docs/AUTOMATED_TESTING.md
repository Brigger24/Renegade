# Renegade automated testing

## Implemented runner
Create an empty GameObject in a dedicated test scene, attach RenegadeSmokeTests, enable Run On Start and enter Play Mode. Alternatively use its component context menu in Play Mode. Report: Application.persistentDataPath/RenegadeSmokeTests.txt. The runner is opt-in and does not intentionally modify PlayerPrefs. Use a disposable test scene/profile. Eight checks are implemented; none has been executed in Unity yet.

## Required future integration scenarios
- Meditation: focus decay, stream delivery, ambient reserve conservation, interrupted meditation, long seclusion.
- Cultivation: all 15 minor levels, each major trial, failure, injury, regression, save/load.
- Domains: all catalog effects, faction filtering, overlap, territory, collapse, recovery, interpretation advantages.
- Restrictions: material/Qi costs, concealment, novice analysis, memorization, takeover, safe passage, aging, scene reload without duplicates.
- Combat: all delivery modes, cooldown, insufficient Qi, dead targets, terrain obstruction, friendly fire.
- Pouches: capacity, seal, theft, unauthorized use, recovery, conservation of items, persistence.
- NPCs: independent progress, retreat, rivalry, navigation, death and persistence.
- Sects: recruitment, rank, mentor, missions, treasury, departure and succession.
- Memories: recording, playback, deduction, anti-farming, injury distortion and recovery.
- World: years, births, deaths, wars, settlement transitions, unloaded regions.
- Alchemy, beasts, flight, companions, artifacts, quests and character creation.
- Performance: profile CPU, GPU, memory and allocations on target hardware; repeat scenes and long sessions.

## Integration prerequisites
A complete Unity project with compatible Packages and ProjectSettings, configured assets, prefabs and scenes. Install Unity Test Framework via Package Manager and create EditMode and PlayMode test assemblies after runtime assembly boundaries are established. The smoke runner is not an NUnit test assembly and does not claim full coverage. Do not treat a passing smoke report as proof that the game is complete. Automated visual and input-driven playtesting requires additional local tooling.
