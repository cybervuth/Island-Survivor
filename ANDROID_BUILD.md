# Android Build Guide

1. Install Unity 2022.3 LTS with **Android Build Support**, **Android SDK & NDK Tools**, and **OpenJDK**.
2. Open this project in Unity.
3. Run **Tools > Island Survivor > Create Demo Scene**.
4. Open **File > Build Settings**.
5. Select **Android** and click **Switch Platform**.
6. Add the generated scene `Assets/Scenes/IslandSurvivorDemo.unity` to **Scenes In Build**.
7. In **Player Settings**:
   - Company Name: `SereyVuth Studio`
   - Product Name: `Island Survivor`
   - Package Identifier: `com.sereyvuth.islandsurvivor`
   - Default Orientation: `Landscape Left`
   - Scripting Backend: `IL2CPP` for release
   - Target Architectures: `ARM64`
   - Set a suitable Minimum API Level for the devices you want to support.
8. Connect an Android phone with USB debugging enabled, or select Build to create an APK.
9. Test on the actual phone and profile performance before increasing quality settings.

This starter does not include a prebuilt APK. Unity must import and build the project on a computer with Android Build Support installed.
