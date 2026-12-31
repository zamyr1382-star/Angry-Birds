# Final redesign — USC Angry Birds

## Overall direction

The game keeps the classic 2D slingshot loop and the original bird, pig, wood, stone, collision and score prefabs. The redesign concentrates on the parts that can be changed without replacing the working physics: stage composition, stage progression, the main menu, stage selection and the in-game interface.

The visual identity uses a deep navy, teal, warm amber and grass-green palette, with the university name shown as text. No unofficial university emblem is invented.

## The eight stages

| Stage | Theme | Design intent |
|---|---|---|
| 1 | First Bridge | Low, open wooden shelter; introduces the sling and basic collisions. |
| 2 | Watchtower | A taller vertical tower with a reinforced upper deck. |
| 3 | Stone Bridge | Stone footings and a raised wooden span. |
| 4 | Twin Towers | Two separated supports joined by a narrow bridge. |
| 5 | Reinforced Pyramid | A denser central structure with stone supports and an upper roof. |
| 6 | Fortress | Three support columns and a heavier reinforced base. |
| 7 | Upper Platform | Taller multi-level structure with elevated targets. |
| 8 | Final Castle | The tallest and most layered arrangement; final challenge. |

The eight existing stage prefabs are edited in place. Their Bird and Pig references are preserved; the original number of birds per stage is retained. Structural transforms and pig positions are changed stage by stage.

## Scene flow

`MainMenu` → `UniversityLevelSelect` → `Game`

The selected stage is stored as `nowLevel` and loaded from `Resources/level1.prefab` through `Resources/level8.prefab`. Winning records up to three stars and unlocks the next stage. The final stage returns to the main menu after completion.

## Gameplay integrity

The original `Bird` implementation and its SpringJoint2D-based drag/release path remain the source of sling and flight behaviour. The revised GameManager handles current-bird activation, result state, star recording and scene navigation. The gameplay HUD is layered above the level prefab and hides only the old Canvas; physics objects and their scripts remain active.

## Persian text

The added UI uses Unity's built-in UGUI Text components and a lightweight presentation-form shaping helper for Persian glyph ordering. Font glyph availability can vary by operating system and Unity installation; the target machine should be checked visually.

## Verification status

The GitHub source files and scene/prefab serialization have been updated. Unity Play Mode, collision tuning and a standalone build have not been executed in this environment. Those runtime checks must be completed after opening the project in Unity 2022.
