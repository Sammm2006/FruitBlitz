# FruitBlitz

A 2D arcade survival game made in Unity. Fruit, rotten fruit, rocks and bombs fall from the sky: eat what helps, dodge what hurts, and shoot the bombs before they land on you or where you stand.

## How to play

* **Move** - A/D or arrow keys
* **Jump** - Space (hold for a higher jump)
* **Shoot** - right mouse button (fires a rock upward)
* On mobile there are on-screen buttons for all of these and tap the screen to shoot.

Your health drains slowly over time, so you have to keep eating apples to stay alive.

| Falling item | Effect |
|---|---|
| Fruit | +2 health and +1 score |
| Rotten fruit | -3 health |
| Bomb | -5 health (shoot it to blow it up first) |
| Rock | +1 ammo (max 10) |
| Medkit | +10 health (rare) |

Items fall faster every two minutes. Your high score is saved.

## What's here

* `Assets/CScripts/` - all the game code (player, spawning, shooting, UI)
* `Assets/Scenes/` - `MainMenu` and `GameScene`
* `Assets/Prefabs/`, `Sprites/`, `Animation/`, `Particles/`, `music/` - game assets

Open the folder in **Unity 6 (6000.3.0f1)** and start from `Assets/Scenes/MainMenu.unity`.

## Status: done

The game is complete and playable.
