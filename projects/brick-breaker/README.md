# Brick Breaker — Unity 2D

A classic paddle-and-ball arcade game foundation written in C# for Unity.

## Gameplay
- Move a paddle horizontally
- Launch and bounce a ball
- Destroy bricks and track remaining targets
- Lose a life when the ball falls below the play area

## Unity setup
1. Create a 2D scene and copy scripts into `Assets/Scripts`.
2. Add a Paddle with a `BoxCollider2D` and `PaddleController`.
3. Add a Ball with a `Rigidbody2D` (Gravity Scale 0), `CircleCollider2D`, and `BreakerBall`.
4. Add a wall collider around the play area.
5. Add brick objects with `BoxCollider2D` and `BreakableBrick`.
6. Assign the ball reference to the paddle and configure the ball launch point.
7. Add a UI label or adapt the manager's score/lives values for your HUD.

## Controls
A/D or Left/Right to move; Space to launch.

## Concepts
2D collision response, Rigidbody2D velocity, prefab setup, object lifecycle, and arcade game state.
