# ISLAND SURVIVOR — Android Battle Royale Prototype

**Founder: SereyVuth**

An original, stylized 3D island-survival prototype for Android, inspired by the broad battle-royale genre. It is not a copy of Rules of Survival and contains no ROS branding, maps, characters, or proprietary assets.

## What this ZIP is
This is a Unity project starter with scripts and an Editor setup wizard. It creates a playable prototype scene using original placeholder geometry. It is **not a compiled APK** and is not yet a finished commercial game.

## Prototype features
- Third-person player movement and follow camera
- Mobile on-screen movement pad and action buttons
- Fictional, non-realistic energy-tag projectiles
- Simple roaming bot opponents
- Health/score loop with non-graphic effects
- Collectible supply pickups
- Shrinking safe zone
- Main menu-style HUD with **Founder: SereyVuth**
- Android build configuration notes

## Requirements
- Unity Hub
- Unity 2022.3 LTS (recommended)
- Android Build Support, Android SDK & NDK Tools, and OpenJDK installed through Unity Hub

## Open and create the scene
1. Extract this ZIP.
2. In Unity Hub, choose **Add > Add project from disk** and select this folder.
3. Open with Unity 2022.3 LTS.
4. In Unity, choose **Tools > Island Survivor > Create Demo Scene**.
5. Press Play in the Editor to test with keyboard/mouse.
6. For Android, follow `Docs/ANDROID_BUILD.md`.

## Controls
### Editor
- WASD: move
- Mouse: look
- Space: jump
- Left mouse: launch a fictional energy tag
- Esc: unlock cursor

### Android
The generated scene includes a basic on-screen joystick pad, jump button, and TAG button. Touch controls are intentionally simple starter controls; refine their layout and sensitivity after testing on your phone.

## High graphics / performance
The scene uses a lightweight stylized island base so it runs on a wide range of Android devices. For a high-end visual pass, add licensed optimized environment/character assets, animation, foliage, skybox, baked lighting, and URP post-processing. Start with shadows and effects at medium quality, then profile on the target phone. "High graphics" depends on the phone's GPU and memory; the project cannot guarantee high frame rates on every Android device.

## Founder credit
The title HUD and scene setup include **Founder: SereyVuth**.

## Project status
Prototype starter, not production-ready. It currently uses simple capsules and primitives as placeholders. Multiplayer networking, matchmaking, account systems, anti-cheat, vehicles, parachute landing, voice chat, store/payment systems, and production-grade assets are not included.
