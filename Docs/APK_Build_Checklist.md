# Royal Boss OpenWorld 3D — Project & .APK Setup Checklist

## 1. GitHub Repository Check (Code & Configs)
- Core scripts (`EconomyManager`, `PlayerController3D`, `GameSceneBootstrap`, `CashHUDController`, `MobileInputBridge`) are inside `Assets/_Project/Scripts/Core/`[cite: 6, 7].
- Smartphone & Camera scripts (`PhoneUIController`, `CameraModeController`) are inside `Assets/_Project/Scripts/Smartphone/`.
- Vehicle & Aircraft scripts (`VehicleSpawnController`, `VehicleSeatController`, `AircraftFlightController`) are inside `Assets/_Project/Scripts/Vehicles/`.
- Mansion & Wardrobe scripts (`WardrobeController`, `MansionLuxuryController`) are inside `Assets/_Project/Scripts/Mansion/`.
- AI, Traffic & Police scripts (`PoliceWantedSystem`, `BodyguardController`, `TrafficWaypointMover`) are inside `Assets/_Project/Scripts/PoliceAndAI/`.
- Weapon & Environment scripts (`WeaponColorController`, `WeaponFireController`, `EnvironmentCycleController`, `WorldMapConfig`) are inside `Assets/_Project/Scripts/Weapons/` and `Assets/_Project/Scripts/Environment/`[cite: 5].
- Ads toggle is set to disabled (`enableAds = false`) in `Assets/_Project/Scripts/Monetization/AdMobPlaceholderController.cs`[cite: 4].

## 2. Unity Editor Scene Setup (`MainWorld`)
1. Open Unity Hub -> install free **Unity Personal** + **Android Build Support** (with Android SDK/NDK/OpenJDK).
2. Open the project in Unity Editor and create/open scene `Assets/_Project/Scenes/MainWorld.unity`.
3. Create `@GameSystems` empty object and attach:
   - `EconomyManager`
   - `PhoneUIController`
   - `CameraModeController`
   - `VehicleSpawnController`
   - `PoliceWantedSystem`
   - `EnvironmentCycleController`
   - `WorldMapConfig`
   - `GameSceneBootstrap`
   - `AdMobPlaceholderController` (`Enable Ads` unchecked)[cite: 4]
4. Create `Player` object with `CharacterController`, `PlayerController3D`, and `WardrobeController`[cite: 7].
5. Add `VehicleSpawnAnchor`, `NormalCameraMount`, and `SelfieCameraMount` transforms and wire them in the Inspector.
6. Set up Mansion gate/money rain (`MansionLuxuryController`), Bodyguards (`BodyguardController`), Traffic (`TrafficWaypointMover`), and `MainWorld` controller.
7. Save the scene (`Ctrl + S`).

## 3. Custom Name, Icon, Package & .APK Build
1. Go to **File -> Build Settings -> Player Settings**.
2. Set **Company Name**, **Product Name** (new game name), and **Default Icon** (custom icon).
3. Under **Android -> Other Settings**, set a unique **Package Name** (e.g., `com.sohilagariya.royalbosssandbox`).
4. In **Build Settings**, click **Add Open Scenes** to include `MainWorld`.
5. Switch platform to **Android** and click **Build** to generate the `.apk` file for testing on your device.
