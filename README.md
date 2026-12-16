# BackFlash Shooter

**English** · [简体中文](README.zh-CN.md)

**v1.0.0** · Windows · Unity · Sidney Studio

A single-player FPS trainer that pairs aiming with flash evasion. Three yellow targets stay in play. Hit one and it reappears somewhere else. When a red orb curves around a wall, turn away before it bursts, then turn back and find your next target.

## Gameplay demo

**Flash warning** — The video and game contain brief full-screen white flashes.

https://github.com/user-attachments/assets/52ed1a09-8047-4126-a968-7a9e5521dcd9

[Watch or download the demo](docs/videos/backflash-gameplay.mp4?raw=true) · 47 seconds · 1080p · 60 FPS · Game audio

## Getting started

Choose a Windows build from [Releases](https://github.com/SidneyZheng/BackFlash_Shooter/releases), extract the entire archive and run **BackFlash Shooter.exe**. Select **Start Game** to enter the range.

| Input | v1.0.0 action |
| --- | --- |
| W / A / S / D | Move |
| Mouse | Look around |
| Left mouse button | Shoot with unlimited ammo |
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

## Changelog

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

- Track score, accuracy and flash evasion rate.
- Improve target placement and menu interactions.
- Add sounds for shooting and target pops.
