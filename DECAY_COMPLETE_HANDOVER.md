# DECAY — complete project handover

Updated **15 November 2026**. Companion: **DECAY_FILE_INDEX.md** contains exact paths, source declarations and resource/asset inventories. Read these before scanning the project.

## 1. Project and immediate status

- Owner: Bharath. Real project: **C:\Unity\DecayHospital**.
- Unity **6000.6.7f1** (b22767f04f04), Universal Render Pipeline.
- Main scene: **Assets/Hopital_main_map.unity**. Preserve the spelling “Hopital”. SampleScene is not the intended build scene.
- User builds manually. Do not build Windows/APK, push Git or add features without a new request.
- User has approximately 7% usage left at handover. Keep investigation targeted.
- Windows build previously made by user. Current priority: Android testing/finalization.
- Latest changes: floating left joystick, translucent symbol buttons, visible controls in scope, modest mobile graphics improvement, supplied D icon.
- Latest gameplay changes passed Windows/Android-defined C# compilation, **not a new phone test**. Icon data was assigned but has not been verified in an installed APK. Never call the final APK tested from compilation alone.
- Generic visible co-op teammate model is known and intentionally deferred for later replacement.
- Preserve the many existing uncommitted changes. Do not reset/clean the repository.
- Latest decisions supersede historical notes: shotgun removed, arrows replaced by floating joystick, bright enemy colors and procedural death fall rejected.

## 2. Game overview and exact rules

DECAY is a first-person hospital zombie survival game for solo or up to four-player co-op. Explore the hospital and grounds, survive five waves, earn personal credits, purchase Fennec/ammo/upgrades between waves, and defeat the outdoor Poison boss. Do not advertise a campaign, save progression or host migration.

### Waves, enemies and economy

Source of balance constants: **Assets/Scripts/Gameplay/SurvivalBalance.cs**. Wave counts/timings are also serialized in the scene.

- Waves: **8 / 12 / 18 / 23 / 28**, total **89 enemies**. Special variants replace normal spawns, not additional enemies.
- Spawn interval **1.5s**, supply break **25s**. The final scheduled enemy of wave five is the boss.
- Player normally has100 HP. Wave clears heal survivors. Dead co-op players revive next wave if a teammate survives. Solo death or full-team wipe ends the run.
- Maximum4 players. Ordinary enemy HP increases25% per extra player; boss75% per extra player, based on wave participant count.
- Walker100 HP,1.4m/s,40 credits, attack10. Runner from wave2:75 HP,3.6m/s,50 credits, attack8. Brute from wave3:240 HP,1.3m/s,90 credits, attack20. Boss1200 solo HP,1.4m/s,400 credits, attack25.
- Scheduling: boss when final wave and remaining==1; otherwise brute when wave>=3 and remaining%5==0; otherwise runner when wave>=2 and remaining%3==0; otherwise walker.
- Kills award4 healing and1 pistol reserve round within caps. Credits are personal; score is a separate display/shared in co-op.
- First supply break grants300 credits per player, later breaks100. Fennec is affordable before wave2.
- Purchases last the run. Two damage upgrades cost500 then800, each adds10% base damage (maximum20%).
- Pistol wave ammo support is calculated from enemy HP,65% target accuracy and player count, subtracting expected kill ammo returns. Once-per-wave emergency6 rounds when both weapons are empty.

### Exactly two weapons

| Item | Pistol | Fennec |
|---|---|---|
| Base damage |25|30|
| Magazine |12|20|
| Initial reserve |36|20 on purchase|
| Reserve cap |120|80|
| Purchase |Starting weapon|300 credits|
| Ammo shop |Wave/kill support|30 rounds for180|
| Fire |Semi-auto|Automatic, interval.20s|
| Scope |Normal crosshair|3x|
| Fennec reload |—|4.05s normal /4.42s empty|

Fennec uses imported draw/fire/reload/inspect clips. Pistol rebuilt from downloaded source, original hands restored. Last recorded pistol mount(.065,-.04,.08), camera near clip.01; Fennec shifted+.035 X to sit slightly right. Inspect actual prefab/runtime values before further placement edits. Avoid broad bone offsets; test reload poses as well as idle.

**Shotgun removed** from runtime, network state, purchase rows, overview/manual and cycling. Slot3 rejected. Assets moved to **RemovedAssets/Shotgun**, outside Assets. Do not restore it from historical test notes.

## 3. Feature-to-file map

All paths relative to project root. Generated index gives exact declarations/line numbers and resource paths.

| File | Responsibility |
|---|---|
| Assets/Scripts/Gameplay/SurvivalBalance.cs | Prices, damage, enemy HP/scaling, rewards, wave ammo calculation |
| Assets/Scripts/Gameplay/WaveManager.cs | Solo/co-op wave loops, spawning, supply, victory/defeat, revive and menu return |
| Assets/Scripts/Gameplay/ZombieSpawnSampler.cs | Random navigable indoor/outdoor locations, clearance/path/player-distance checks, outdoor boss |
| Assets/Scripts/Gameplay/ZombieAI.cs | Chase/attack, combat variants, guarding, offset approach paths |
| Assets/Scripts/Gameplay/ZombieHealth.cs | Solo damage/death/rewards |
| Assets/Scripts/CoOpZombieHealth.cs | Network health, synchronized appearance, death/rewards; directly under Scripts |
| Assets/Scripts/Gameplay/ZombieAppearance.cs | Model selection, animation aliases, subtle tints, death visuals |
| Assets/Scripts/Gameplay/ZombieGrounding.cs | Visual feet-to-ground correction, scaled BakeMesh |
| Assets/Scripts/Gameplay/PlayerHealth.cs | Health, local player lookup, death/revive, action availability |
| Assets/Scripts/Gameplay/PlayerHealthUI.cs | Health/ammo HUD, damage/hit feedback, text-only kill combo rewards |
| Assets/Scripts/Gameplay/FPSMovement.cs | CharacterController movement/grounding, camera look and sensitivity |
| Assets/Scripts/Gameplay/PlayerArrival.cs | Solo/co-op arrival position/orientation and separated offsets |
| Assets/Scripts/Gameplay/PistolRaycast.cs | Solo pistol shots/ammo/reload/view behavior |
| Assets/Scripts/Gameplay/CoOpPistolRaycast.cs | Co-op pistol; keep parity with solo |
| Assets/Scripts/Gameplay/PlayerLoadout.cs | Personal credits, Fennec, scope, switch, ammo, purchase/fire authority, shop UI |
| Assets/Scripts/Gameplay/UpgradeShop.cs | Disabled legacy shim; actual shop is PlayerLoadout |
| Assets/Scripts/UI/MenuController.cs | Intro/overview/mode selection/solo start, suppress old mobile UI |
| Assets/Scripts/Gameplay/GameOverlay.cs | In-game rules, settings, safe exit, pause/input blocking |
| Assets/Scripts/Networking/SessionManager.cs | Unity multiplayer sessions, create/join/leave, player cap |
| Assets/Scripts/Networking/MultiplayerMenuController.cs | Host/join UI flow and co-op transition |
| Assets/Scripts/Player/NetworkPlayerSetup.cs | Ownership, local camera/movement/weapons, remote body setup |
| Assets/Scripts/Player/TeammateBody.cs | Generic visible remote teammate; future avatar replacement starts here |
| Assets/Scripts/Gameplay/AndroidControls.cs | Android-only Canvas/safe area, positions, buttons, joystick/look zones, sensitivity popup |
| Assets/Scripts/Gameplay/FloatingJoystick.cs | New floating analog joystick, finger ownership/dead zone/release cleanup |
| Assets/Scripts/Gameplay/TouchControlIcon.cs | New lightweight vector symbols, no font glyph/texture dependency |
| Assets/Scripts/Gameplay/MobileLookAreaTouch.cs | Right-side drag, screen-height normalization and touch multiplier |
| Assets/Scripts/Player/MobileInput.cs | Analog joystick/directional input and jump queue |
| Assets/Scripts/MobileFireButton.cs | Touch pistol tap, automatic Fennec hold, drag-to-aim |
| Assets/Scripts/Player/MobileDPadButton.cs | Previous individual arrows, no longer current Android layout |
| Assets/Scripts/DPadTouch.cs | Old fixed D-pad; not current joystick |
| Assets/Scripts/MobileJumpButton.cs | Legacy jump component; generated UI calls MobileInput.PressJump |
| Assets/Scripts/Gameplay/MobileGraphics.cs | Android-only graphics runtime settings |
| Assets/Scripts/Gameplay/EnvironmentBudget.cs | Shared visual-only vegetation distance limits, PC terrain budget |
| Assets/Editor/WindowsReadiness.cs | DECAY menu Windows preparation; no build |
| Assets/Editor/AndroidPreparation.cs | Android graphics/input preparation; contains separate build command—do not invoke unasked |

Door.cs is inside imported environment assets; exact path is in the generated index.

## 4. Scene and asset layout

- Prefabs: **Assets/Prefabs/FPS_Player.prefab**, **Zombie_Test.prefab**, **CoOp_Zombie.prefab**. Historical names do not imply original visual models: appearance swaps at runtime.
- Scene roots include Terrain, Canvas, Lights, Interior, Exterior, Vegetation, Decals, VFX, Modules, Global Volume, FPS_Player, Zombie_Test, NavMesh Surface, ZombieSpawnPoints, IndoorZombieSpawnPoints, WaveManager, SessionManager, NetworkManager, EventSystem and entrance navigation link.
- Enemy art: **Assets/Art/Enemies/{Melty,Hazmat,Skeleton,Poison}**.
- Enemy runtime models/clips: **Assets/Resources/Enemies**. Resource strings omit Assets/Resources and extension; exact aliases in ZombieAppearance.
- Fennec art: **Assets/Art/Weapons/Fennec**. Runtime **Assets/Resources/Weapons/ScopedFennec.prefab**, **Fennec_*.anim**.
- Pistol art: **Assets/Art/Weapons/PistolRebuilt**. Runtime **Assets/Resources/Weapons/PistolRebuilt/Pistol.prefab**, **Pistol.controller**, materials.
- Environment: **Assets/Art/Environment/Abandoned_Psychiatric_Hospitals**. Five vegetation materials had wind stopped.
- Render assets: **Assets/Settings/PC_RPAsset.asset**, **PC_Renderer.asset**, **Mobile_RPAsset.asset**, **Mobile_Renderer.asset**, **UniversalRenderPipelineGlobalSettings.asset**, **SampleSceneProfile.asset**, **DefaultVolumeProfile.asset**.
- Build profiles: **Assets/Settings/Build Profiles/Windows.asset**, **Android™.asset**.
- Icon: **Assets/Art/UI/DecayAppIcon.png**, byte-identical copy of supplied artwork. GUID assigned in **ProjectSettings/ProjectSettings.asset** as default plus six Android legacy sizes. Adaptive entries left unassigned; fallback intended. Verify installed launcher appearance/crop. Default icon can affect other platforms without overrides.

### Enemies and exploration

Regular appearance randomly chooses Melty (animation-zombie-2), Hazmat or Skeleton. Appearance is separate from Walker/Runner/Brute stats. Server synchronizes appearance in co-op. Final boss is Poison, outside only. Model sizes approximately1.85m regular/2.7m boss.

Subtle tint: walker original white; runner(1,.94,.88); brute(.88,.92,.90). User rejected bright colors. Melty uses supplied death clip. Hazmat/Skeleton have no suitable imported death clips and disappear immediately. Poison reference/ragdoll pose is not a full physical ragdoll simulation. User rejected procedural falling corpses; ZombieDeathFall was removed.

Imported animation aliases are assigned explicitly. Hazmat/Skeleton use idle/walk/attack/damage source clips, with unwanted root X/Z motion stripped where needed. Source clips are retained, but not all clips necessarily have gameplay actions.

Sampler creates random NavMesh candidates indoors/outdoors, verifies clearance and complete path, prefers hidden points at least10m from players and within45m of one. Boss uses roof exclusion. Approximately65% of indoor nonboss enemies guard until approached within8m with line of sight, damaged, or120s elapsed. Chasing enemies use 2–4m offset approach targets before closing within6m to reduce straight-line streams.

### Movement/door fixes to preserve

- Shared arrival near(27.94291,.18,-.733), yaw270, co-op separated.
- Door startsOpen recognizes authored Y90/Y270 open leaves; prevents opening function rotating them closed again.
- Oversized redundant Door_LOD0 collider disabled, thin door leaf colliders retained.
- **Board_Windows_01 (3)** under Corridor disabled: blocked left entrance threshold near(.31,1.91,-1.47).
- CharacterController slopeLimit75, stepOffset.4, minMoveDistance0; ground spherecast/slope projection, grounded gravity. Do not disable all collision to fix snagging.

## 5. UI and current controls

Desktop: WASD move, mouse look, Space jump, left click fire, R reload,1/2 orQ switch, right click/V Fennec scope, I inspect, B shop, F1/Escape info/settings/exit.

HUD: wave/enemy count, score/kills, health, gun/reserve, hitmarker at center shooting dot. Shop shows personal credits/prices/owned state/purchase notice; panel height550 allows footer space.

GameOverlay includes weapon/enemy/wave/shop/reward/control sections. Solo pauses while open; co-op continues. Input blocked while open and briefly after closing. Local PlayerPrefs: volume, mouse/touch sensitivity, reduced flashes/motion, kill feedback. Settings do not alter teammates.

Host exit warns and ends session for everyone; client exit leaves only that player. Session/network shutdown returns to menu, including unexpected disconnection fallback. No host migration.

Kill reward popup is text only with shadow/pop/drift/fade, no large black panel. ELIMINATED, DOUBLE KILL, TRIPLE KILL, RELENTLESS, RAMPAGE, UNSTOPPABLE, HOSPITAL REAPER; boss NIGHTMARE ENDED. Chains aggregate within2.4s and show actual rewards. Reduced-effects option suppresses motion.

### Latest Android controls — device test still needed

- AndroidControls is created only on Android, not Windows.
- Floating joystick appears at initial touch anywhere in left gameplay half; UI/menu controls take precedence. Radius64 UI units,12% dead zone, analog speed and normalized diagonals. Release/disable/focus loss clears movement.
- Separate finger on right half rotates camera; fire button also accepts drag. Test move+look+fire simultaneously.
- Symbols: target with dot=fire; up arrow=jump; circular arrow=reload; opposing arrows=switch; crosshair=scope; magnifier=inspect; sliders=look speed. Background22% opacity, icon80%; settings popup stays readable.
- Scope on Android retains zoom/reticle and removes opaque desktop mask, keeping touch controls/surrounding view visible.
- **Root cause of prior broken arrows/look:** desktop cursor locking ran on Android. Unity PointerInputModule.ProcessMove clears hovered target while locked (releases arrows), and ProcessDrag rejects locked cursor drags. All gameplay/resume/revive/shop/co-op cursor assignments now remain None on mobile, Locked on desktop. Do not reintroduce unconditional locking.
- Look pointer sentinel fixed, drag threshold disabled. Delta normalized to720px reference height. FPSMovement base touch sensitivity.12, aiming multiplier.4, user multiplier in TouchLookSensitivity.

## 6. Graphics and build configuration

### Windows

Windows64 Player, DX11, native Fullscreen Window, PC quality, renderScale1,2xMSAA,HDR,VSync1, main shadows1024/distance35m/two cascades/soft shadows, two additional lights/object, LODbias1, texture streaming512MB.

Keep SSAO feature enabled: historical Windows Player.log reported missing SSAO resources, render initialization errors/native graphics failure when disabled. This is a preserved workaround, not a claim that all future graphics failures are solved.

Environment visual limits: grass/weed/fern35m, other vegetation120m, checked every.5s. Terrain tree120m/detail35m/density.35. Ambient dust/leaf loops and wind stopped. Building geometry remains; no building animation was found in audit. Weapon/enemy animations and collision/navigation remain active.

Build manually: Windows profile, Intel64 Player, Development/Debugging/Profiler OFF; only hospital scene. DECAY > Prepare Windows Build Settings reapplies settings without building. Build to fresh directory; distribute entire output including Data folder/UnityPlayer.dll. Restart Unity if stale graphics/shadow-array state occurs. Do not mix old/new output files.

### Android

Preparation utility sets ARM64 IL2CPP,minSDK26,landscape,GLES3,APK. Gameplay uses legacy UnityEngine.Input. DECAY > Configure Android input selects legacy backend and matching StandaloneInputModule; backend change may require editor restart. Do not casually switch global input backend during Windows work.

Runtime30FPS,VSyncoff, output capped540px height preserving aspect. **Latest Mobile renderScale.8 (was.65), LODbias.65 (was.45)**. At540 output effective render height about432 instead351. This modest clarity improvement costs GPU work and needs phone verification.

HDR/postprocessing/shadows off, nearest two realtime local lights, camera farclip85m, terrain details off/trees50m, decals/ambient loops off. EnvironmentBudget mesh grass18m/other vegetation60m.

Android ETC2 texture overrides: environment512, weapon/UI1024. Enemy textures included but generally512. Android prep no longer reduces shared default maxTextureSize, avoiding Windows regression. Render scale and texture caps are separate controls.

Manual APK process: switch Android profile, finish imports, confirm scene/input/controls, build fresh APK, install and test before calling final. No APK built during latest changes.

## 7. Verification and limits

- Gameplay compilation passed for Windows and Android defines after joystick/scope/symbol implementation. Icon assignment is data, not runtime code.
- Prior Unity scene audit: zero missing scripts. Four enemy resource models loaded; no null/unsupported material detected in audit.
- Latest accelerated solo Editor regression: all5 waves,89 kills,1200HP Poison model, victory, no captured errors. Normal serialized timings remained1.5/25. Vegetation culling active (1614 at test position).
- Entrance probes at offsets -1,-.6,0,.6,1 passed without jumping after board fix.
- Earlier tests: new enemy grounding, indoor guarding/damage alert/spread paths, localhost networking/appearances, solo menu pause, co-op nonpause, host exit/menu return.
- Localhost is NOT two-device verification. Latest Android controls/scope/icon/FPS/thermal behavior still require phone tests.
- Historical shotgun test reports are obsolete. They do not mean shotgun remains.
- Temporary helpers removed/moved outside Assets. **Library/ReleaseCheckSources** retains last helper sources; don't reimport auto-running helpers accidentally.
- Evidence if retained: Library/FinalReleaseCheck.txt, ReleaseAudit.txt, ApplyReleaseBudget.txt, WindowsReadiness.txt, OverlayCheck.txt, EnemyCheck.txt, FeatureCheck.txt, NetFeature.txt. Library is disposable; missing reports are not game failures.

## 8. Pending work and safest next steps

1. Obtain latest APK test results, phone model/RAM and build timestamp; don't debug an old installation.
2. Check joystick diagonal/hold/release, move+look+fire, scope/reload, menu resume, background/resume, co-op respawn.
3. Check HUD/shop/info/safe-area layout and symbol clarity on actual phone aspect ratio.
4. Check outside/inside/many-enemy FPS. If needed lower only Mobile renderScale/LOD; don't undo PC configuration.
5. Test remote co-op join, teammate visibility, credits/purchases, death/revive, host/client exit separately.
6. Verify installed D launcher icon and crop; dedicated adaptive layers may be a future adjustment if fallback looks poor.
7. Generic teammate replacement deferred; no shotgun/new tech/large feature work now.
8. Keep overview and GameOverlay rules synchronized with actual behavior.

## 9. Source downloads and licenses

Under C:\Users\Bharath Kumar\Downloads:
- mw-2019-fennec-vipers-gmod-mw-base (1)
- weapons\pistol-43-tactical-fps-animations
- animation-zombie-2
- poison-zombie-half-life-2
- zombie-hazmat
- skeleton-low-tier-enemy
- shotgun-animation-set (removed from game)
- Misty Mountain Wilderness D silhouette.png (icon)

User links: Fennec https://skfb.ly/pO8CN ; enemy candidates https://skfb.ly/pDHyH and https://skfb.ly/pNwKs ; boss https://skfb.ly/oTD9I . Verify downloaded attribution/license files before public redistribution; don't assume same license for every model. User screenshot showed animation zombie2 by MUD under CC Attribution. Preserve attribution files (listed in companion index).

## 10. Efficient continuation and tooling

- Start with this report and exact file index, then only relevant source. Avoid dumping whole scene/Library.
- Scene/prefab serialized values override defaults. Resources load dynamically without hierarchy refs.
- Other docs: WINDOWS_BUILD.md, ANDROID_READINESS.md, ANDROID_TOUCH_UPDATE.md, GAMEPLAY_FEATURES.md, README.md. Historical notes may conflict; current code/latest decisions win.
- Codex work folder: C:\Users\Bharath Kumar\Documents\Codex\2026-11-13\dont-modify-anything-now-just-say.
- work/compile_project.py, work/check_windows_compile.py and Android rsp/output compile gameplay with Roslyn against Unity references. They don't prove import/IL2CPP/device behavior. Machine-specific paths may need updating.
- Unity MCP previously had no reachable Pipeline; temporary Editor helpers plus Library request markers were used for checks, then removed. Never leave test auto-play hooks in Assets.
- Don't expose credentials from logs. Read only relevant recent project Logs/Editor.log lines.
- Mixed text encodings exist, especially GameOverlay. Preserve text/GUIDs; avoid accidental punctuation corruption.
- GitHub remote/push state is not asserted. User discussed collaborator access, but verify actual repository state before claiming a friend can fetch current work.

## 11. Paste this into the next assistant

Continue DECAY at C:\Unity\DecayHospital, Unity6000.6.7f1. First read DECAY_COMPLETE_HANDOVER.md and DECAY_FILE_INDEX.md. Preserve existing changes. User builds manually: do not build or push. Only pistol/Fennec; shotgun removed. Latest Android floating joystick, translucent symbol controls, scope visibility, modest graphics upgrade and D icon need phone testing. Generic co-op avatar replacement is deferred. Inspect only files relevant to my next request; distinguish implemented from device-verified. My next task/results are: [insert here].


## Latest follow-up: spaced controls and circular scope (15 November 2026)
Supersedes earlier mobile values: renderScale .85, LOD bias .75, mesh grass range22m. 540px output/30FPS and no heavy shadows remain. Slightly improves rendered rock/enemy detail and nearby grass; no source texture upgrade. FIRE stays at(-95,155), size140x120. Other135x65 controls now: jump(-95,335), reload(-280,140), switch(-450,340), scope(-260,345), inspect(-450,215), relative to safe-area bottom-right in720-height reference units. Mobile scope now draws a circular ring at60% viewport height with transparent inside/outside, existing reticle/3x zoom; desktop opaque mask unchanged. No APK built or phone-tested for this follow-up. Rebuild and test simultaneous controls, scope and performance.


### Android branding correction
Product name changed to Decay. Adaptive icon slots explicitly populated as well as legacy/default icons; earlier fallback-only assignment was insufficient on the user phone. Assets/Editor/DecayAndroidBranding.cs uses Unity supported icon API on Android editor load and before Android builds, with DECAY > Apply Android Name and Icon menu. It writes Library/DecayAndroidBranding.txt and fails Android build preparation if artwork/slots are missing. No build launched. Installed launcher icon/name still require checking after rebuilding.
