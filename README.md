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

The upstream project was authored with Unity 2018.4.13c1. Open the project with Unity 2022 using the normal project-upgrade flow, allow the asset import to finish, then open `Assets/Scenes/MainMenu.unity` and press Play. The project has not been executed in the Unity Editor as part of this repository update, so check the Console after Unity completes its first import.

## Credits and licensing

This project retains and adapts third-party source code and assets from [lonely-clownn/Unity_AngryBirds](https://github.com/lonely-clownn/Unity_AngryBirds). See [Documentation/UPSTREAM-ATTRIBUTION.md](Documentation/UPSTREAM-ATTRIBUTION.md) and the upstream repository's licence for attribution and reuse terms. The university UI and level-layout changes are added on top of that base; this is not a claim that every original asset or source file was created from scratch.
