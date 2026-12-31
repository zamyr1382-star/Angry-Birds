# Physics Startup Stability Fix

## Why this change was made

The active structure prefabs used dynamic Rigidbody2D bodies with `m_SleepingMode: 1` (Start Awake). This caused every structural piece and pig to enter the gravity/contact simulation as soon as the level prefab was instantiated, before the player made the first shot. In a multi-tier structure, simultaneous settling can propagate through neighboring bodies and start unintended movement.

## Changes

- Changed the initial sleeping mode to `2` (Start Asleep) for the shared wood, ice/stone block prefabs and the pig prefab. The bodies remain dynamic. An awake collision, such as a bird hitting a block, wakes the contacted body and its connected physics island so normal destruction and collapse can happen during play.
- Increased Physics 2D position solver iterations from 3 to 8 and velocity solver iterations from 8 to 12 to improve contact resolution for stacked structures.

## Scope

The eight level prefabs do not override `m_SleepingMode` on their structural instances, so they inherit the shared prefab setting. Material-specific mass and impact thresholds are unchanged. No level layout, bird count, pig placement, or progression logic was changed.

## Validation status

The serialized prefab values and all eight level prefabs were inspected after the change. Unity Play Mode was not available in this repository session, so actual scene-entry stability and post-impact destruction still require a Play Mode check in Unity 2022.1.22f1.
