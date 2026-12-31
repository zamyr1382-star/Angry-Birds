# USC Angry Birds — University Edition

A university-oriented, Persian-language redesign of the original Unity Angry Birds project.

## What is included

- Eight redesigned stages with distinct wood/stone layouts and repositioned pigs.
- The original bird prefabs, sling interaction, SpringJoint2D behaviour, collision system and score effects are retained.
- A Persian main menu and an eight-card stage-selection scene.
- A Persian in-game HUD, pause panel, win/loss panels, replay and stage progression.
- Persistent star scores and automatic unlocking of the next stage.
- Build scenes: `MainMenu`, `UniversityLevelSelect`, and `Game`.

## Open in Unity

The upstream project was authored with Unity 2018.4.13c1. This repository is now configured for **Unity 2022.1.22f1**. Open the project with that exact editor version, allow Unity to upgrade and reimport the project, then open `Assets/Scenes/MainMenu.unity`. The original gameplay physics and assets are retained; please verify the Console and test slingshot, bird abilities, collisions, pause, progression and all eight stages on the target machine.

## Compatibility and first launch

The project uses the legacy Input Manager and UGUI. The legacy Input Manager remains enabled in Project Settings so the original mouse-drag slingshot and the generated UI continue to work. Unity regenerates the `Library`, IDE project and cache files locally; they are not part of the deliverable source.

## Credits and licensing

This project retains and adapts third-party source code and assets from [lonely-clownn/Unity_AngryBirds](https://github.com/lonely-clownn/Unity_AngryBirds). See [Documentation/UPSTREAM-ATTRIBUTION.md](Documentation/UPSTREAM-ATTRIBUTION.md) and the upstream repository's licence for attribution and reuse terms. The university UI and level-layout changes are added on top of that base; this is not a claim that every original asset or source file was created from scratch.
