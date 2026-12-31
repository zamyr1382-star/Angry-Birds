# Large Mixed-Material Fortress Redesign

This branch replaces the previous small repeated wooden arrangements with larger, stage-specific structures assembled from the game's actual block prefabs and the `BLOCKS_1` sprite atlas.

## Stage progression

| Level | Layout concept | Active structural pieces | Pigs | Birds |
|---:|---|---:|---:|---:|
| 1 | Broad four-bay training gate | 24 | 2 | 3 |
| 2 | Three watchtowers joined by elevated bridges and a taller central keep | 36 | 3 | 4 |
| 3 | Long seven-pier bridge with an elevated lookout | 35 | 3 | 4 |
| 4 | Fortified gate with two side towers and a new third-storey central keep | 38 | 4 | 4 |
| 5 | Wide stepped/pyramid fort with a reinforced central crown | 29 | 4 | 4 |
| 6 | Asymmetric citadel with separate wings and raised platforms | 40 | 5 | 4 |
| 7 | Three-tower castle with a central raised keep | 34 | 5 | 4 |
| 8 | Wide end-game mega-fortress with two wings and a three-storey center | 48 | 6 | 4 |

## Material families and limitations

The original repository contains real wood/orange, ice/blue and stone/gray block art in `Assets/Image/BLOCKS_1.png`. The stage prefabs now mix those three source families instead of using wood alone.

The project does **not** contain separate metal or concrete textures or standalone metal/concrete prefabs. To give the structures additional material roles without falsely claiming new source art, this branch uses:
- **Concrete-look:** a darker gray stone sprite tint with a heavier Rigidbody2D mass and a higher impact threshold.
- **Metal-look:** a cool silver-blue tint over a blue block sprite with the highest mass and impact threshold.

These two are gameplay/visual variants of existing sprites, not newly authored metal or concrete textures. Dedicated art assets can replace them later without changing the level layout.

| Material role | Source appearance | Rigidbody2D mass | Hurt threshold | Destruction threshold |
|---|---|---:|---:|---:|
| Wood | Orange wood | 1.0 | 4 | 11 |
| Ice | Blue ice | 0.65 | 3 | 8 |
| Stone | Gray stone | 3.5 | 10 | 23 |
| Concrete-look | Dark gray stone tint | 4.6 | 14 | 29 |
| Metal-look | Silver-blue ice tint | 6.2 | 22 | 40 |

The thresholds are the values consumed by the existing `Pig.cs` collision logic (`minSpeed` and `maxSpeed`). The existing scripts and level-loading flow remain unchanged.

## Structural layout rules

The current `woodLong` prefab has a 2.05 x 0.20 BoxCollider2D. The level layouts use its actual serialized dimensions:
- Base cubes: center approximately `Y = -0.66`, with the bottom supported by the ground plane.
- First deck: horizontal beam centers at `Y = 1.90`, supported by vertical beams centered at `Y = 0.775`.
- Second deck: horizontal beam centers at `Y = 4.05`, supported by vertical beams centered at `Y = 2.975`.
- Third deck: horizontal beam centers at `Y = 6.20`, supported by vertical beams centered at `Y = 5.125`.
- For each deck, the two end supports are positioned at the beam center `X ± 1.025`.
- Pig placements are kept clear of columns and placed on the intended deck or ground surface.

## Static validation completed

All eight `Assets/Resources/level*.prefab` files were read back from this branch and checked for:
- Expected pig and bird counts, with every `GameManager.pigs` and `GameManager.birds` reference resolving to a serialized component.
- Unique Unity YAML object IDs.
- Valid atlas Sprite PPtrs for the active material variants.
- Correct material-specific mass and collision thresholds.
- Registered Transform children under the level's `env` object.
- Upper deck endpoint supports and support posts connecting to lower decks/foundations.
- No pig-vs-block intersections in a conservative circle/box geometry check, and no severe structural overlap above the static-check tolerance.

## Runtime test still required

Unity Editor/Play Mode was not available for this repository change. Rigidbody2D contact solving, real collider interaction, collapse behavior, bird flight range, and actual in-game difficulty have **not** been runtime-tested. This branch is intentionally kept separate from `main` until the prefabs have been opened and played in Unity.
