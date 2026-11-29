# Demo Scene Setup

In Unity, use **Tools > Island Survivor > Create Demo Scene**. The editor wizard creates:
- Ground plane and simple hills
- Player capsule with CharacterController
- Camera follow rig
- A few bot capsules
- Supply pickups
- Safe-zone controller
- HUD and touch controls
- Founder credit

If the menu item does not appear, confirm scripts are under `Assets/Scripts` and the editor script is under `Assets/Editor`, then let Unity finish compiling.

## Input note
The player script uses Unity's legacy Input Manager for Editor keyboard/mouse testing. If the project is set to the new Input System only, set **Active Input Handling** to **Both** in Project Settings > Player.
