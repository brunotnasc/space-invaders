# Space Invaders

A Unity and C# gameplay programming study recreating the 1978 Space Invaders arcade presentation alongside three original player abilities.

> **Project status:** Built in 2021 as a non-commercial gameplay and architecture study, updated to Unity `2022.3.2f1` LTS. Kept online as a compact gameplay code sample; no active feature development is planned.

The display emulates the original `224x256` arcade resolution mapped onto a virtual `28x32` grid of `8x8` pixel cells. All gameplay sprites are rendered in white and tinted through a single-pass custom overlay shader (`BlendOp Min`), mirroring the physical colored cellophane strips glued to the original CRT arcade cabinets.

## New Mechanics

Three abilities expand the classic loop with distinct risk-reward tradeoffs: **Guided Missile** (left), **Pulse Shield** (center), and **Omega Ray** (right).

<img alt="Guided Missile" src="https://user-images.githubusercontent.com/40273816/125726689-2ef67782-4717-4ab3-9ba8-306da127b206.gif" width="32%"> <img alt="Pulse Shield" src="https://user-images.githubusercontent.com/40273816/125150610-764a2480-e117-11eb-8720-c55718e9b7c8.gif" width="32%"> <img alt="Omega Ray" src="https://user-images.githubusercontent.com/40273816/125150585-3f740e80-e117-11eb-81a4-fb01d7600001.gif" width="32%">

- **Guided Missile:** A fire-and-forget homing missile that acquires invaders or the UFO even from behind a shelter. Missiles are replenished every 10 regular shots, travel slower than the laser cannon, and can collide with each other if spammed.
- **Pulse Shield:** A stationary energy barrier with a short duration and long cooldown that blocks incoming enemy fire and destroys nearby invaders.
- **Omega Ray:** A full-column beam that clears everything in its path, including your own shelter, while locking the player in place during its charge and firing window.

## Engineering Highlights & Code Map

- [`ColorOverlay.shader`](SpaceInvadersProject/Assets/Shaders/ColorOverlay.shader): Single-pass `BlendOp Min` shader replicating arcade cellophane tinting over white sprites.
- [`ProjectilePoolManager.cs`](SpaceInvadersProject/Assets/Scripts/Managers/ProjectilePoolManager.cs) & [`ProjectileSpawner.cs`](SpaceInvadersProject/Assets/Scripts/Managers/ProjectileSpawner.cs): Self-expanding stack pools for player and enemy projectiles with active shot limits and event-driven despawn recycling.
- [`HomingProjectileController.cs`](SpaceInvadersProject/Assets/Scripts/Controllers/HomingProjectileController.cs) & [`TargetLock.cs`](SpaceInvadersProject/Assets/Scripts/TargetLock.cs): Clean separation between homing physics/target acquisition and the UI target reticle via `TargetAcquired` / `TargetLost` events.
- [`OmegaRayController.cs`](SpaceInvadersProject/Assets/Scripts/Controllers/OmegaRayController.cs) & [`ScreenDistorter.cs`](SpaceInvadersProject/Assets/Scripts/ScreenDistorter.cs): Coroutine-driven charge/fire lifecycle tied to player lifetime events so mid-charge deaths abort cleanly without leaving chromatic aberration active ([PR #12](https://github.com/brunotnasc/space-invaders/pull/12)).
- [`CanvasGridCalculator.cs`](SpaceInvadersProject/Assets/Scripts/CanvasGridCalculator.cs) & [`WaveController.cs`](SpaceInvadersProject/Assets/Scripts/Controllers/WaveController.cs): `224x256` world/canvas grid conversion and staggered wave marching that accelerates naturally as invaders are eliminated.

## Play & Run

- **Playable build (Windows):** Download [`v0.2-alpha`](https://github.com/brunotnasc/space-invaders/releases/tag/v0.2-alpha) from GitHub Releases.
- **Unity Editor:** Open `SpaceInvadersProject/` in **Unity `2022.3.2f1`** (Built-in Render Pipeline), load `Assets/Scenes/GameScene.unity`, and enter Play Mode.

| Action              | Key         |
|---------------------|-------------|
| Move left / right   | Left / Right arrow |
| Fire Laser Cannon   | Space bar   |
| Fire Guided Missile | Left Ctrl   |
| Fire Omega Ray      | Right Ctrl  |
| Deploy Pulse Shield | Up arrow    |

## Credits & References

- **Sprites & Audio:** Classic invader sprites adapted from [this sprite sheet](https://www.deviantart.com/gooperblooper22/art/Space-Invaders-Sprite-Sheet-135338373); new mechanics and explosion sprites are original; reference audio files from [ClassicGaming.cc](https://www.classicgaming.cc/classics/space-invaders/sounds) (audio playback not wired in gameplay).
- **Arcade References:** [ClassicGaming Player Guide](https://www.classicgaming.cc/classics/space-invaders/play-guide), [Emulating the Space Invaders Look and Feel](https://tobiasvl.github.io/blog/space-invaders/), and [Wikipedia](https://en.wikipedia.org/wiki/Space_Invaders).
- **License:** Original source code is licensed under [MIT](LICENSE).
