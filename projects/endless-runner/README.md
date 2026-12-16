# Neon Dash — Unity 2D Endless Runner

A side-scrolling endless-runner foundation in Unity and C#.

## Gameplay
- Jump over hazards
- Increase score while surviving
- Spawn obstacles at intervals
- End the run when the player collides with a hazard

## Unity setup
1. Create a 2D scene and copy scripts into `Assets/Scripts`.
2. Add a Player with `Rigidbody2D`, `Collider2D`, and `RunnerPlayerController`; freeze Z rotation.
3. Add a ground object with a collider and tag it `Ground`.
4. Add a hazard prefab with a collider and tag it `Hazard`.
5. Add an empty object with `RunnerGameManager` and another with `ObstacleSpawner`; assign the prefab.
6. Create a UI label and connect it to the score manager if desired.

## Controls
Space / W / Up Arrow to jump.

## Concepts
Jump physics, collision tags, procedural obstacle spawning, difficulty scaling, and score tracking.

Add your own sprites, scrolling background, animations, audio, menus, and restart UI to complete the experience.
