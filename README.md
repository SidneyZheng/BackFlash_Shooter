# BackFlash Shooter

A Unity-based FPS trainer focused on aiming and flashbang evasion.

**Developed by Sidney Studio**

## Current Version

`v0.0.3` — Early Development

## Screenshots

### Practice Range

![BackFlash Shooter practice range with three targets and the ammunition HUD](docs/images/practice-range.png)

### Settings

![Settings screen with the VALORANT profile selected and horizontal sensitivity set to 0.400](docs/images/settings.png)

## Features

- First-person movement and camera control
- Rigidbody-based player movement
- Raycast-based shooting system
- Ammunition management and manual reloading
- Adjustable crosshair size in the Unity Inspector
- Real-time ammunition and reload status HUD
- Random target respawning
- Collision-aware target placement
- Automated movement speed testing
- Main menu and settings screen
- Adjustable horizontal mouse sensitivity with BackFlash Shooter and VALORANT profiles

## Controls

| Input | Action |
|---|---|
| W / A / S / D | Move |
| Mouse | Look around |
| Left Mouse Button | Shoot |
| R | Reload |
| F | Trigger a practice flash |

## Development Environment

- Engine: Unity 2022.3.58f1c1
- Language: C#
- Platform: Windows
- Version Control: Git & GitHub

## Changelog

### Unreleased

- Added flash-dodge practice with a curved orb, a trail, and a fading whiteout.
- Added settings for flash flight time and whiteout fade duration.
- Expanded the practice range with a concrete floor and cover.
- Added an optional FPS display.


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
- [x] Ammunition and reloading
- [x] Random target respawning
- [x] Main menu
- [x] Horizontal sensitivity settings
- [ ] Sound effects and background music
- [ ] Flashbang mechanics
- [ ] In-game settings
- [ ] Moving targets
- [ ] Weapon animations

## Project Status

This project is currently under active development as an independent game development and learning project.
