# 🚗 Highway Rush — 2D Unity Game

A 2D endless highway racer built in Unity, inspired by Flappy Bird: dodge the traffic, every car you pass is a point, and one crash ends the run.

> 🇪🇬 Arabic version: [README_AR.md](README_AR.md)

## Features

| Requirement | How it is done |
|---|---|
| Increasing score | +1 for every car passed, +5 for every coin. Best score is saved on the device |
| Restart / Quit screen on losing | Game Over screen with Play Again, Main Menu and Quit (Enter restarts) |
| Audio | Background music, engine sound that rises with speed, crash, point, coin and button-click sounds |
| Multiplayer or single player | Both: 1 Player and 2 Players on the same keyboard |

**Extras:** speed increases over time, trucks, km/h speedometer, pause screen, explosion and camera shake on crash, moving trees and lane lines. The spawner always leaves at least one free lane.

## Run it

1. Clone the repo: `git clone https://github.com/Eng-AbdelrahmanAhmedKodous/highway-rush.git`
2. In **Unity Hub** → **Add** → **Add project from disk** → pick the cloned folder.
3. Open it with **Unity 6000.7** (other Unity 6 versions should work; Unity will offer to upgrade).
4. Open `Assets/Scenes/SampleScene` and press **Play**.

No GameObjects, sprites or sound files are needed: `GameBootstrap.cs` builds the whole game at runtime when you press Play.

> Only want the scripts? Create a new **2D** project and copy `Assets/Scripts` into its `Assets` folder.

## Controls

| | Single player | 2 players |
|---|---|---|
| Left / Right | A / D or arrow keys | Player 1: A / D — Player 2: arrow keys |
| Pause | Esc or P | Esc or P |
| Mute | M | M |
| Start / Restart | Enter | Enter |

In 2-player mode a crashed car stops while the other keeps scoring. When both crash, the game announces the winner.

## Code overview

| Area | Files | What it does |
|---|---|---|
| Player | `PlayerCar.cs`, `InputHelper.cs` | Lane movement and keyboard input |
| Traffic | `TrafficCar.cs`, `TrafficSpawner.cs`, `Coin.cs` | Cars, coins, spawning and keeping a lane open |
| Game flow | `GameManager.cs`, `UIManager.cs` | Game state, score, collisions, Menu / Pause / Game Over screens |
| Audio & visuals | `AudioManager.cs`, `SoundFactory.cs`, `RoadScroller.cs`, `SpriteFactory.cs`, `Effects.cs` | Generated sounds and sprites, scrolling road, explosion |
| Entry point | `GameBootstrap.cs` | Wires everything together |

## Tweaking the game

Most values are at the top of `GameManager.cs`:

| To change | Edit |
|---|---|
| Number of lanes | `LaneCount` |
| Game speed | `StartSpeed`, `MaxSpeed` |
| How fast it gets harder | `Acceleration` |
| Coin value | `CoinValue` |
| Player car colors | `P1Color`, `P2Color` |
| Traffic density | `1.05f, 0.4f` in `TrafficSpawner.cs` (gap between cars) |
| More trucks | `0.2f` in `Random.value < 0.2f` in `TrafficSpawner.cs` |

### Custom sounds or sprites (optional)

- **Sounds:** add `GameBootstrap` to an empty GameObject in the scene and drag audio files (mp3/wav) into its Inspector slots. Empty slots fall back to the generated sounds.
- **Sprites:** replace `SpriteFactory.Car(...)` with your own Sprite in `PlayerCar.Create` and `TrafficCar.Create`.

## Build an .exe

File → Build Settings → Windows → Build.

## Troubleshooting

- **Errors mentioning `Input` or `InputSystem`:** Edit → Project Settings → Player → Active Input Handling → **Both**.
- **Cars look black or invisible:** use `SampleScene` (it has a Global Light 2D).
- **UI text is in English:** intentional — Unity's legacy Text doesn't render Arabic correctly.

---
Course team project · Built with Unity 6 · C#
