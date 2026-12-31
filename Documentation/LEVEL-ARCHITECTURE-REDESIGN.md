# Eight-Level Structural Architecture Redesign

This change replaces the previous repeated, over-dense tower patterns in `Assets/Resources/level1.prefab` through `level8.prefab` with eight deliberately different layouts.

## Design rules

- Every level has an identifiable structural idea rather than being a scaled copy of another level.
- Foundations are centered beneath vertical supports.
- Vertical members meet horizontal girders at each deck; adjacent spans are only created when both ends have supporting columns.
- Higher tiers are carried by the supports directly below them. Unsupported upper beams are not placed as decoration.
- Pigs are positioned on the floor or on the top surface of a deck, not embedded inside a solid member.
- Material overrides change the actual sprite, mass, tint, and damage thresholds; object names are not used as a substitute for material settings.
- Existing bird instances, GameManager references, UI, pause/win/lose logic, scene loading, and level progression are preserved.

## Level plans

| Level | Layout concept | Structural pieces | Pigs | Main material use |
|---|---|---:|---:|---|
| 1 | Introductory two-bay wooden house with a simple pitched roof | 12 | 2 | Wood |
| 2 | Stone-and-concrete bridge with a raised central lookout | 19 | 3 | Concrete, stone, wood, ice |
| 3 | Three separate towers with different heights and roof profiles | 28 | 3 | Stone, wood, concrete, metal |
| 4 | Connected gate-fortress with a taller central keep and shorter wings | 24 | 4 | Stone, concrete, metal, wood |
| 5 | Two separated defensive buildings with a deliberately open gap | 20 | 4 | Wood, stone, concrete, ice |
| 6 | Asymmetric fortress: low left wing, mid-height center, tall right tower | 31 | 5 | Wood, stone, concrete, metal |
| 7 | Three independent towers with progressively stronger upper supports | 29 | 5 | Stone, metal, concrete, ice |
| 8 | Final continuous multi-bay castle with a raised central core | 38 | 6 | Stone, concrete, metal |

## Structural counts

- Level 1: 3 foundation cubes, 5 long members, and 4 roof triangles.
- Level 2: 5 foundation cubes, 12 long members, and 2 roof triangles.
- Level 3: 6 foundation cubes, 18 long members, and 4 roof triangles.
- Level 4: 5 foundation cubes, 17 long members, and 2 roof triangles.
- Level 5: 5 foundation cubes, 11 long members, and 4 roof triangles.
- Level 6: 7 foundation cubes, 22 long members, and 2 roof triangles.
- Level 7: 6 foundation cubes, 21 long members, and 2 roof triangles.
- Level 8: 7 foundation cubes, 27 long members, and 4 roof triangles.

## Material behavior

The layouts reuse the project's existing prefab assets and sprite atlas. Per-instance overrides preserve the project's current destruction system while making the material differences consistent:

| Material | Mass | Minimum impact speed | Destruction speed |
|---|---:|---:|---:|
| Ice | 0.65 | 3 | 8 |
| Wood | 1.0 | 4 | 11 |
| Stone | 3.5 | 10 | 23 |
| Concrete | 4.6 | 14 | 29 |
| Metal | 6.2 | 22 | 40 |

The values are per-instance overrides on the existing block scripts and Rigidbody2D components. They do not modify the global bird, pig, or scoring scripts.

## Static validation completed

- All eight modified level prefabs were fetched back from the redesign branch after writing.
- The intended number of new structural prefab instances was verified for each level (12, 19, 28, 24, 20, 31, 29, and 38).
- Every new structural prefab instance has a matching stripped Transform record.
- Each new structural prefab instance is parented to that level's `env` transform.
- New document IDs are unique within each level and safely within the exact-integer range used when authoring them.
- Material sprite, mass, and damage-threshold overrides are present.
- The original pig instance counts and references are preserved; their positions were updated to the new layouts.
- Bird instances, UI, and level-management scripts were not changed.

## Runtime validation still required

Unity Editor Play Mode was not available during this repository edit. Therefore this document does **not** claim that the layouts have passed live physics testing. In Unity 2022.1.22f1, each level still needs to be checked for:

1. No movement or collapse before the first shot.
2. A normal bird hit breaks the intended wood/ice pieces.
3. Stone, concrete, and metal survive impacts according to their thresholds.
4. Removing a key support causes a plausible local or cascading collapse.
5. Every pig remains reachable and the existing win/lose flow still works.

If any member settles at scene start or a tier fails to collapse after a support is removed, adjust the affected member positions or its material thresholds rather than increasing every block's strength globally.
