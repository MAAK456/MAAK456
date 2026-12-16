# Space Shooter — Unity 2D

A small arcade space-shooter project foundation built with Unity and C#.

## Gameplay
- Move the player horizontally and vertically
- Fire projectiles at enemies
- Spawn enemies at timed intervals
- Track score and handle player damage

## Unity setup
1. Create a 2D Unity project and copy the scripts into `Assets/Scripts`.
2. Create a Player object with a `Rigidbody2D` (Gravity Scale 0), collider, and `SpacePlayerController`.
3. Create a projectile prefab with a trigger collider and `Projectile`; assign it to the player.
4. Create an enemy prefab with a collider and `SpaceEnemy`; assign it to `EnemySpawner`.
5. Add an empty object with `EnemySpawner` and `SpaceGameManager`; assign references in the Inspector.
6. Add a UI Text (or adapt the score callback to TextMeshPro) for score display.

## Controls
WASD / arrow keys to move; Space to shoot.

## Concepts
Unity 2D physics, prefabs, Instantiate/Destroy, coroutines, collision callbacks, and game-state management.

This is a code foundation: create your own scene, sprites, audio, UI, and balance settings in Unity before calling it a finished game.
