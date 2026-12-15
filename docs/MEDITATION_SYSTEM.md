# Hybrid meditation system

## Design goal

Meditation is the primary repeatable cultivation activity. Combat creates opportunities and provides materials, but generic enemy kills do not directly grant cultivation levels. Pills assist with specific bottlenecks or resource needs; they do not replace time, refinement, comprehension or breakthrough preparation.

The system combines a calm, mostly automatic mode with optional active flow control.

## Player session

1. Find a meditation location.
2. Start meditation; the character enters a stationary meditation state.
3. Ambient spiritual energy is absorbed into the Qi resource.
4. Qi is spent gradually to refine cultivation progress.
5. The player can actively adjust the flow with Q and E.
6. If the player does not touch the controls, flow gently returns toward the location's preferred balance.
7. Escape ends the session. A highly unstable flow can also interrupt it.

The current prototype does not yet include a sitting animation, in-world clock acceleration, UI, interaction prompt, pill use, or breakthrough trial. Those are follow-up tasks, not implied to be complete.

## Location quality

Each MeditationSite exposes:
- Qi absorption per second
- spiritual energy quality
- stability
- preferred flow balance

This makes a safe sect chamber, a remote mountain, and a turbulent ruin meaningfully different. These values are currently configured on a component in the Unity Inspector. Later they can be authored through ScriptableObjects and influenced by formations, weather, ownership and local events.

## Hybrid control

- Passive mode: no key input is required. Flow slowly returns toward the site's preferred balance and gives a modest baseline quality.
- Active mode: hold Q or E to adjust the flow balance. Keeping it near the site's preferred value improves refinement quality.
- Poor control increases instability. Reaching the threshold ends the session.
- The prototype uses a simple one-dimensional flow model for testing. A later iteration can add meridian paths, stages, timing windows, internal circulation visuals and different cultivation methods.

## Resource model

- Qi is a spendable resource with a maximum capacity.
- Meditation absorbs ambient Qi, then spends Qi to produce cultivation progress.
- Cultivation progress is separate from Qi.
- Progress is capped at the current breakthrough threshold.
- The current realm enum and prototype breakthrough transition are placeholders, not a definitive canon progression table.

## Prototype controls

- Call MeditationController.BeginMeditation(site) from an interaction system.
- Hold Q/E to adjust flow.
- Press Escape to stop meditating.
- Inspector references can be assigned manually; the controller also tries to find required components on the same player GameObject.

## Unity setup

1. Add CharacterController to the player root.
2. Add ThirdPersonMotor, QiResource, CultivationProgression, and MeditationController to that same root.
3. Create an empty GameObject in a test scene and add MeditationSite.
4. Tune the site's absorption, quality, stability and preferred flow in the Inspector.
5. Add a temporary interaction script or call BeginMeditation from a test button to start the session.
6. Enter Play mode, start meditation, and inspect the controller's public values in the Inspector.

The current movement script uses the legacy Input Manager, so the project must have Active Input Handling set to Input Manager (Old) or Both until input is migrated to the Input System.

## Next implementation steps

1. Add an interaction interface and proximity prompt to start meditation at a site.
2. Add a meditation HUD showing realm, Qi, cultivation progress, flow quality and instability.
3. Add a proper sitting/idle animation and camera framing.
4. Add a game-time service so meditation can advance world time safely.
5. Add pills as bounded consumables with explicit effects and drawbacks.
6. Replace placeholder realm progression with a canon-checked data table.
7. Add breakthrough preparation, trials and failure consequences.
