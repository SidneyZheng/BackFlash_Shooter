# BackFlash Shooter

**English** · [简体中文](README.zh-CN.md)

**v1.2.0** · Windows x64 · Unity 2022.3 LTS · C# · Sidney Studio

Practice aim and flash dodging in the same round. Shoot the three yellow targets, turn away when a red orb bursts, then reacquire your next target. The HUD tracks your score, shots, hits, accuracy and dodge rate as you play.

**Watch the v1.1.0 demo** · 26 seconds · 1080p · 60 FPS · Game audio

**Flash warning** — The demo and game contain brief full-screen white flashes.

https://github.com/user-attachments/assets/7b6abb04-dcbe-41c9-baba-d7e1294418c9

## Scoring

| Action | Points | How it counts |
| --- | ---: | --- |
| Hit a yellow target | +100 | Accuracy is hits divided by shots fired. |
| Dodge a flash | +200 | Dodge rate is successful dodges divided by flashes that burst. |

At the instant of the burst, look **more than 45°** away from the orb. Both percentages start at zero. Press **R** to clear the score and statistics without leaving the range.

<details>
<summary>Main menu and practice range</summary>

![Main menu](docs/images/main-menu.png)
![Practice range at the start of a session](docs/images/practice-range.png)

</details>

## Getting started

Choose a Windows build from [Releases](https://github.com/SidneyZheng/BackFlash_Shooter/releases), extract the entire archive and run **BackFlash Shooter.exe**. Select **Start Game** to enter the range.

| Input | Action |
| --- | --- |
| W / A / S / D | Move |
| Mouse | Look around |
| Left mouse button | Shoot with unlimited ammo |
| R | Reset training statistics |
| Esc | Return to the main menu as the music fades out |

Flashes launch automatically. Each orb starts behind the left or right wall and bursts high or low, giving four possible routes. After each burst, the game waits **2–5 seconds** before launching the next orb. If you are still looking toward it when it bursts, the screen briefly turns white.

## Practice settings

To get a better look at the curve, increase **Flash Speed(Time)**. This value measures flight time in seconds, so a higher value gives you more time to turn away.

![Settings showing the game profile, sensitivity, flash timing and FPS toggle](docs/images/settings.png)

| Setting | What it changes |
| --- | --- |
| Game Profile | Switch between BackFlash Shooter and VALORANT sensitivity profiles |
| Horizontal Sensitivity | Adjust horizontal mouse sensitivity separately for each profile |
| Flash Speed(Time) | Seconds from launch to burst |
| Flash Duration | Seconds for the whiteout to fade |
| Show FPS | Show or hide the frame rate |

Use the sliders or enter numbers directly for sensitivity and both flash timings.

## Run from source

Open the repository root in Unity Hub with **Unity 2022.3.58f1c1**. Open **MainMenu** and press Play. For a Windows build, include **MainMenu** first and **SampleScene** second in Build Settings.

The C# scripts use Rigidbody movement, raycast shooting and collision checks for target placement. Crosshair size is adjustable in the Inspector. The project includes automated movement speed regression tests.

[TrainingStats](Assets/Scripts/Training/TrainingStats.cs) stores the counters and calculates the score and percentages. [TrainingHUD](Assets/Scripts/UI/TrainingHUD.cs) subscribes to the C# event `OnStatsChanged` and refreshes after a shot, flash or reset.

## Changelog

### v1.2.0 · Expanded target range

- Extended the spawn area from 5 to 12 metres deep. Targets can now appear farther to either side at longer distances.
- Added a minimum angle between targets as seen from the camera to reduce visual overlap.
- Select **Shooting Targets** in the Unity Scene view to see the new trapezoidal spawn area.

### v1.1.0 · Training statistics

- Added a live score, shot and hit counts, accuracy and flash dodge rate.
- Added an in-place reset with **R** and a matching HUD prompt.
- Organized scripts by responsibility and switched the HUD to event-driven updates.

### v1.0.0 — Automatic flashes and range update

- Automated flash timing, refined the red orb and trail, and added numeric input for both flash settings.
- Switched to unlimited ammo, updated the HUD and added a muzzle flash and hit marker.
- Adjusted horizontal camera movement and added a music fade when returning to the menu.
- Updated wall materials, caps, signage and sky. Added cones and invisible boundaries to keep players outside the target area.

### v0.0.4 — Flash-Dodge Practice and Audio

- Added flash-dodge practice with a curved orb, a trail, and a fading whiteout. Each trigger chooses a left or right start and a high or low burst.
- Added settings for flash flight time and whiteout fade duration.
- Expanded the practice range with a concrete floor and cover.
- Added an optional FPS display.
- Added menu click feedback, a target-hit sound, and practice-range music.

### v0.0.3 — Game Profiles and Settings

- Added a game profile selector with BackFlash Shooter and VALORANT presets.
- Added a slider and numeric input for horizontal mouse sensitivity, with values saved per profile.
- Updated the Settings layout and checked it in Unity Game View at 1920×1080 and 1280×720.

### v0.0.2 — Shooting System

- Implemented raycast-based shooting.
- Added fire rate control.
- Implemented ammunition and reloading.
- Added adjustable crosshair size.
- Added ammunition and reload status indicators.
- Implemented random target respawning with collision detection.
- Passed the existing movement speed regression test.

### v0.0.1 — Movement Prototype

- Implemented first-person camera control.
- Implemented Rigidbody-based player movement.
- Added automated movement speed testing.
- Created the initial Windows build.

[Download v0.0.4](https://github.com/SidneyZheng/BackFlash_Shooter/releases/tag/v0.0.4) · This older build uses **F** to trigger a flash and **R** to reload.

## Roadmap

- Add local training history.
- Add sounds for shooting and target pops.
