# BackFlash Shooter

[简体中文](README.zh-CN.md)

A Unity-based FPS trainer focused on aiming and flashbang evasion.

**Developed by Sidney Studio**

## Current Version

Latest release: [v0.0.4](https://github.com/S1dneyJust1n/BackFlash_Shooter/releases/tag/v0.0.4). The features and controls below describe the development build on `main`.

On `main`, aim at the three yellow targets and look away before a flash bursts. After each burst, the next flash starts automatically after a random 2–5 second delay.

## Gameplay Demo · v0.0.4

https://github.com/user-attachments/assets/5e0da9eb-5100-414e-8b59-7f312515d9a3

[Gameplay video file](docs/videos/backflash-gameplay.mp4) · 32 seconds

## Screenshots

These screenshots and the video above show the earlier range and ammunition display from the v0.0.4 development cycle.

### Practice Range

![BackFlash Shooter practice range with three targets and the ammunition HUD](docs/images/practice-range.png)

### Settings

![Settings screen showing the VALORANT profile, flash flight and fade times, and the FPS toggle](docs/images/settings.png)

## Features

- First-person movement and camera control
- Rigidbody-based player movement
- Raycast-based shooting system
- Unlimited ammunition for uninterrupted practice
- Adjustable crosshair size in the Unity Inspector
- Random target respawning
- Collision-aware target placement
- Automated movement speed testing
- Main menu and settings screen
- Adjustable horizontal mouse sensitivity with BackFlash Shooter and VALORANT profiles
- Automatic flashes with four routes combining left or right cover with a high or low burst
- Sliders and numeric input for flash flight time and whiteout fade time, plus an optional FPS display
- Menu click feedback, a target-hit sound, and practice-range music

## Controls

| Input | Action |
|---|---|
| W / A / S / D | Move |
| Mouse | Look around |
| Left Mouse Button | Shoot |
| Esc | Return to the main menu |

In the v0.0.4 download, use **F** to trigger a flash and **R** to reload.

## Development Environment

- Engine: Unity 2022.3.58f1c1
- Language: C#
- Platform: Windows
- Version Control: Git & GitHub

## Changelog

### Unreleased

- Added automatic flash timing, refreshed the orb and trail, and enabled numeric input for both flash settings.
- Switched to unlimited ammunition and updated the HUD.
- Adjusted horizontal camera rotation and added a music fade when returning to the menu.
- Connected the side walls and added range markings, weathered plaster, and an afternoon sky.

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

## Roadmap

- [x] First-person movement
- [x] Shooting system
- [x] Unlimited ammunition
- [x] Random target respawning
- [x] Main menu
- [x] Horizontal sensitivity settings
- [x] Basic sound effects and practice-range music
- [x] Automatic flash-dodge practice with four routes
- [ ] In-game settings
- [ ] Keep players outside the target area and hide the flash start points from view
- [ ] Weapon animations

## Project Status

This project is currently under active development as an independent game development and learning project.
