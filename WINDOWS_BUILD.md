# Windows build settings

The project has a separate PC preset selected automatically in a Windows build. Android continues to use Mobile.

1. Open File > Build Profiles and select Windows (not Dedicated Server).
2. Click Switch Profile and let Unity finish importing.
3. Confirm Windows x86-64, Player, Development Build OFF, Script Debugging OFF, Autoconnect Profiler OFF, Create Visual Studio Solution OFF, and LZ4HC compression.
4. Include only Assets/Hopital_main_map.unity in the scene list; the sample scene stays disabled.
5. Build to Builds/Windows/DECAY.exe. Share the entire output folder, including the matching Data folder, UnityPlayer.dll and other generated files.

Current Windows settings (reviewed November 15): native-resolution fullscreen window, Direct3D11, PC quality, 100% render scale, 2x MSAA, HDR, VSync, 1024-pixel main shadows with two cascades and 35 m distance, soft shadows, two additional lights per object, and 512 MB texture streaming. MobileGraphics no longer changes Windows cameras, terrain, lights, particles or frame rate. Existing texture import sizes remain as authored in the project; this is not a wholesale asset rollback.

The previous Windows Player.log showed missing ScreenSpaceAmbientOcclusion resources, repeated render-pipeline initialization exceptions, and a native graphics crash. PC_Renderer's existing ambient-occlusion feature is now enabled so URP includes its required resources. Windows explicitly uses Direct3D11. The final executable must still be tested after rebuilding.

Use DECAY > Prepare Windows Build Settings to reapply desktop settings after switching platforms. This command does not build. Restart Unity before the next build to clear the existing DX12/shadow-array editor state, then build into a fresh empty folder (for example Builds/WindowsFresh). Do not mix files from old and new builds.

Validation: Windows gameplay C# compilation and Unity editor compilation passed. Windows x64 Player, PC quality, native fullscreen, graphics API and enabled hospital scene were verified through the Unity API. No executable was built during this preparation.

# Implemented across the DECAY work in this chat

- Five-wave survival progression, wave HUD, final boss, victory/defeat screens and briefing rules.
- Solo and co-op gameplay; dead co-op players revive after surviving teammates clear a wave, while a full team wipe ends the run.
- Four-player session limit, visible coloured teammate bodies and separated arrival positions.
- Spawn on the hospital entrance approach, facing the building and fence; zombie spawns prefer routes to living players.
- Medium-difficulty weapon/enemy health, ammunition allowances, rewards, upgrade limits and co-op health scaling.
- Normal walkers slowed to 1.4 m/s; Runner and Brute variants with distinct stats and appearances.
- Between-wave security locker, personal credits, ammo purchases and damage upgrades. Fennec costs 300; first break grants 300 per player, making it affordable before wave 2.
- Scoped Fennec integration, weapon switching, 3x scope, automatic fire, downloaded draw/fire/reload/inspect clips, and ammunition/reload timing.
- Crosshair-centred hit feedback, shared ammo/health UI and desktop/touch controls.
- Pistol view adjustments; latest forward/smaller adjustment was reverted to the preceding position at the user's request.
- Android graphics and texture reduction, single input backend with matching menu/touch event module, ARM64/API 26+ setup, and a signed test APK built successfully.
- Separate optimized Windows preset and Windows Player build profile.

Actual phone performance and a real two-device co-op run remain unverified. The new Windows preset has not been benchmarked on hardware.

November 15 environment pass: ambient looping dust/leaves disabled, vegetation wind stopped, PC grass/trees limited visually to 35/120 m. Android uses tighter 18/60 m vegetation ranges. Hospital geometry, collision and navigation stay active. Android texture preparation now writes platform overrides without shrinking shared Windows texture defaults. The two-gun locker footer was given additional panel space.

Release regression (November 15): accelerated Editor-only solo run completed all five waves and 89 kills, including the 1200 HP Poison boss, then reached victory with no captured errors/exceptions. Vegetation culling was active (1614 renderers culled at the test position). Test helpers were moved out of Assets; normal serialized wave timings are unchanged. Windows C# compilation passed. This does not replace testing the built executable, remote co-op, or an Android device. No build was produced.
