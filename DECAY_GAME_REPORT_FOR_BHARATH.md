# DECAY — Your Complete Game Report

**Prepared for Bharath · 15 November 2026**

This report explains the game you have built in ordinary language. It describes the current implementation, including the latest Android changes. Implemented does not always mean tested on a phone: the final testing section makes that distinction clear.

## 1. What is DECAY?

**DECAY is a first-person zombie survival game set in an abandoned hospital and its surrounding grounds.** You can play alone or work with friends in a co-op session of up to four players.

Your objective is to survive five waves, manage ammunition, earn credits, improve your weapons, and defeat the final Poison boss. The hospital is a playable environment: enemies can appear inside and outside, and some wait inside until you approach them.

The game combines shooting, exploration, resource management and teamwork. It is a focused survival experience rather than a long story campaign.

The project folder is named **DecayHospital**, but the app's display name has now been changed to **Decay**. Your mountain-and-forest **D artwork** is assigned as its launcher icon. The installed name and icon still need checking in the newly rebuilt APK.

## 2. A complete match, from opening to finishing

1. **Open the game.** The introduction and overview explain the objective and rules.
2. **Choose Solo or Co-op.** Solo starts your own run; co-op lets a host create a session and friends join with its code.
3. **Arrive outside the hospital.** The starting position gives a view of the hospital and fence, with space to approach the entrance.
4. **Start with the pistol.** You have limited ammunition, a health display, a crosshair and a wave counter.
5. **Clear the current wave.** Find and eliminate all enemies, including those inside the hospital.
6. **Use the supply break.** Between waves, the locker offers the Fennec, Fennec ammunition and weapon damage upgrades.
7. **Face stronger combinations.** Runners appear from wave two, Brutes from wave three, and the Poison boss appears in the final wave.
8. **Win or lose the run.** Clear all five waves to reach victory. In solo, death ends the run; in co-op, the run ends if the whole team is defeated.

Purchases and progress belong to the current run. The game does not currently provide saved campaign progress or permanently purchased weapons.

## 3. Waves and difficulty

| Wave | Total enemies | What changes |
|---|---:|---|
| 1 | 8 | Opening wave; learn movement, shooting and the map |
| 2 | 12 | Runners join the enemy mix; Fennec is affordable before this wave |
| 3 | 18 | Brutes join the mix |
| 4 | 23 | More enemies and mixed threats |
| 5 | 28 | Final mixed wave, including the Poison boss |
| **Total** | **89** | Includes the boss |

Special enemies replace ordinary enemy slots; they are not added on top of these totals. The boss is the last enemy scheduled to spawn in wave five, which does not necessarily make it the last enemy you kill.

Normal spawning is spaced approximately **1.5 seconds** apart. Supply breaks last **25 seconds**. Difficulty was tuned toward medium difficulty, but how it feels still depends on aim, movement, ammunition decisions and the device's performance.

## 4. Your weapons

There are **two weapons in the current game: the pistol and the scoped Fennec**. The shotgun was experimented with and then deliberately removed, including its shop and game-information references.

| Property | Pistol | Scoped Fennec |
|---|---|---|
| Availability | Starting weapon | Purchase for 300 credits |
| Base damage | 25 per hit | 30 per hit |
| Magazine | 12 rounds | 20 rounds |
| Starting reserve | 36 rounds | 20 reserve rounds on purchase |
| Maximum reserve | 120 rounds | 80 rounds |
| Firing | Semi-automatic | Automatic |
| Scope | Standard crosshair aiming | 3× scope |
| Ammunition support | Wave allowances and kill rewards | Shop packs of 30 rounds |

The Fennec fires at a **0.20-second interval**, or five shots per second before reloads and other interruptions. Its reload lasts about **4.05 seconds**, or **4.42 seconds** when empty. That reload time creates a reason to reposition or switch weapons instead of firing continuously without a cost.

Both weapons have first-person presentation and animation work. The pistol was rebuilt from the downloaded asset to address poor positioning and reload clipping. Its hands were restored after the handless version felt inconsistent with the Fennec. Fennec draw, fire, reload and inspection animations were integrated from its asset.

### Damage upgrades

You can buy two upgrades that affect both weapons:

| Upgrade state | Pistol damage | Fennec damage |
|---|---:|---:|
| No upgrades | 25 | 30 |
| First upgrade: +10% | 27.5 | 33 |
| Second upgrade: +20% total | 30 | 36 |

The second upgrade adds another 10% of base damage. It does not multiply the first upgrade by another 10%.

For perspective, an ordinary 100-HP Walker takes four base-damage hits from either weapon. The 1,200-HP solo boss takes 48 base pistol hits or 40 base Fennec hits, assuming every shot hits and nothing else damages it. These are damage calculations, not promised real-world kill times.

## 5. Enemy types versus enemy appearances

These are two separate systems:

- **Type** determines health, movement, damage and reward.
- **Appearance** determines which character model you see.

An enemy wearing a Hazmat suit is not automatically a Brute. Regular character models are randomized separately from their combat type.

### Combat types

| Type | Solo health | Movement speed | Attack damage | Kill credits |
|---|---:|---:|---:|---:|
| Walker | 100 | 1.4 m/s | 10 | 40 |
| Runner | 75 | 3.6 m/s | 8 | 50 |
| Brute | 240 | 1.3 m/s | 20 | 90 |
| Poison boss | 1,200 | 1.4 m/s | 25 | 400 |

Walkers provide steady pressure. Runners close distance quickly. Brutes take more ammunition. The boss requires sustained damage and appears outdoors.

### Character models

Regular enemies randomly use:

- **Melty**, from the animation-zombie-2 asset.
- **Hazmat**, from the zombie-hazmat asset.
- **Skeleton**, from the skeleton-low-tier-enemy asset.

The final boss uses **Poison Zombie**, from the poison-zombie-half-life-2 asset. It is larger than regular enemies.

Color differences are intentionally subtle: normal appearance for Walkers, a slightly warmer tint for Runners and a muted cooler tint for Brutes. Strong bright colors were removed to preserve the atmosphere.

### Animation and death presentation

Movement and attack animations use the supplied assets where suitable. Melty has a supplied death animation. Hazmat and Skeleton currently disappear when killed because suitable death clips were not available in their implemented animation sets. Poison does not have a complete physical ragdoll simulation.

An earlier artificial falling-death effect was removed because it looked unnatural and could produce floating bodies. Feet-to-ground positioning was also corrected. This is an area for possible future polish, not a feature to claim is perfect for every model.

## 6. Hospital exploration and enemy behavior

Enemies can spawn both inside and outside the hospital. Spawn selection checks navigable positions, clearance and a route toward a player rather than simply choosing arbitrary coordinates.

Spawns prefer locations away from players, ideally out of sight. The boss uses outdoor spawn selection. Some indoor enemies remain as guards so you have a reason to enter rooms instead of waiting outside for every enemy to arrive.

Approximately **65% of eligible indoor enemies** may begin guarding. They become active when damaged, when they see a player nearby within about eight metres, or when their approximately two-minute guard timeout expires. The timeout helps avoid an indefinitely hidden inactive enemy preventing the wave from ending.

Enemies use offset approach destinations while farther away to reduce the straight-line procession out of the hospital. They close directly for attacks when near a player. This is improved navigation behavior, not an advanced tactical squad system.

Hospital entrance fixes included open-door handling, removal of an oversized extra collider and disabling a board that obstructed one side of the doorway. Movement grounding and slope handling were adjusted so small terrain ridges would be less likely to stop the player.

## 7. Credits, rewards and the supply locker

**Credits are your spending money. Score is a separate performance display.** Spending credits should not be confused with losing your kill score.

| Purchase | Price | Result |
|---|---:|---|
| Scoped Fennec | 300 | Unlocks it with 20 loaded and 20 reserve rounds |
| Fennec ammunition | 180 | Adds up to 30 reserve rounds, subject to the reserve cap |
| First damage upgrade | 500 | Both weapons gain 10% base damage |
| Second damage upgrade | 800 | Both weapons reach 20% above base damage |

The first supply break grants **300 credits**, making the Fennec affordable before wave two even without relying on all first-wave kills. Later breaks grant **100 credits**.

The locker displays available credits, prices, item availability and purchase feedback. Credits are deducted when a purchase succeeds. The locker closes when the next wave starts.

Each kill also returns **four health and one pistol reserve round**, without exceeding the relevant caps. Pistol ammunition support for waves is calculated around the enemies' health and a target accuracy of about65%; it is not unlimited ammunition. A small six-round emergency allowance is available once per wave when both guns are empty.

## 8. Co-op: how teamwork works

Co-op supports **up to four players**. One player creates the online session and shares its join code. Other players join using that code. The game uses Unity's multiplayer services and networking components rather than a separate custom account system.

Players can see one another through remote character representations. Those models are currently generic; you have explicitly left replacing them for later.

To balance additional players, enemy health scales with the number of players counted for the wave:

| Players | Walker health | Boss health |
|---|---:|---:|
| 1 | 100 | 1,200 |
| 2 | 125 | 2,100 |
| 3 | 150 | 3,000 |
| 4 | 175 | 3,900 |

Regular enemies gain25% base health per additional player; the boss gains75%. Credits and purchases belong to individual players. Important gameplay changes, such as purchases and enemy damage, are controlled by the host so the players share a consistent run.

If you die but teammates clear the wave, you return for the next wave. If everyone is defeated, the run ends. Opening your information/settings menu does not pause your teammates' match.

**Leaving matters:** a client can leave without intentionally ending the host's run. If the host leaves, the session ends for everyone. The game warns about that. There is no host migration to another player.

Local host tests were performed, but a complete final two-device test is still needed. Do not present remote co-op as fully verified on all devices merely because it works in a local host test.

## 9. Controls

### Windows

| Action | Control |
|---|---|
| Move | W, A, S, D |
| Look/aim | Mouse |
| Jump | Space |
| Fire | Left mouse button |
| Reload | R |
| Select pistol/Fennec | 1 / 2 |
| Cycle weapons | Q |
| Fennec scope | Right mouse button or V |
| Inspect Fennec | I |
| Supply locker during break | B |
| In-game information/settings/exit | F1 / Escape |

### Android — latest version

- Touch and drag in the **left gameplay half** to create a floating joystick. Small movement gives slower movement; dragging farther gives full movement. Releasing stops movement.
- Drag in the **right half** to turn and aim.
- Use separate fingers to move and aim together. The Fire button also supports dragging to aim.
- The larger **Fire** button remains on the right; the other buttons are spaced farther apart. Scope has been raised.
- Buttons use symbols with translucent backgrounds so less of the game is covered.

| Symbol | Action |
|---|---|
| Target with central dot | Fire |
| Up arrow | Jump |
| Circular arrow | Reload |
| Opposing arrows | Switch weapon |
| Crosshair | Fennec scope |
| Magnifier | Inspect |
| Sliders | Look sensitivity |

Scope now has a **circular border, reticle and 3× zoom** while keeping its surroundings transparent. This restores a round optic appearance without the previous black mask covering touch controls.

The old APK's non-working arrows and camera drag were traced to desktop cursor locking running on Android. That locking was corrected across gameplay, menus, respawns and co-op transitions. Arrows were subsequently replaced by the floating joystick at your request.

## 10. Interface, feedback and personal settings

The HUD shows your wave, remaining enemies, score, kills, health, selected weapon and ammunition. Hit feedback is centered on the shooting point.

An in-game information menu lets players read the rules even if they skipped the opening overview. It separates weapons, enemies, waves/exploration, shop/upgrades, rewards/co-op and controls/survival.

Personal settings include audio volume, mouse sensitivity, touch sensitivity, reduced flashes/motion and kill feedback. These are stored on the player's device and do not change teammates' preferences.

Kill feedback uses short text effects instead of a large black panel. Consecutive kills can show **DOUBLE KILL, TRIPLE KILL, RELENTLESS, RAMPAGE, UNSTOPPABLE** and **HOSPITAL REAPER**. Boss feedback uses **NIGHTMARE ENDED**. Actual earned credits and other rewards appear with the feedback; the dramatic words are presentation, not an additional hidden reward multiplier.

## 11. Graphics: why Windows and Android differ

The same survival rules are used on both platforms, but Android needs a lighter rendering workload.

### Windows

Windows uses native-resolution fullscreen, Direct3D11 and the PC graphics preset. It keeps HDR, anti-aliasing and shadows, with reduced shadow distances and environmental detail compared with the heavier earlier configuration.

Trees, grass and other vegetation have distance limits. Ambient dust/leaves and wind animation were reduced or stopped. Hospital structure, movement collision, enemy animation and weapon effects remain important parts of the experience.

### Android

Android targets **30 FPS** and uses lower resolution, lighter lighting, no heavy postprocessing and reduced vegetation distances. The latest small upgrade raises render scale to **0.85**, model-detail preference to **0.75**, and nearby mesh-grass range to **22 metres**. Output is still capped at about540 pixels in height with the correct screen aspect ratio.

In plain language: the game is drawing a somewhat sharper image and retaining a little more nearby detail, while avoiding the expensive effects that caused earlier lag. This improves the rendering of rocks and enemies as well as other visible objects; it does not replace their original textures with new high-resolution artwork.

Actual phone performance depends on its GPU, memory, temperature and the number of visible enemies. No setting can honestly guarantee smooth play on every Android phone. Test the newest APK before increasing graphics again.

## 12. What was intentionally removed or postponed

- **Shotgun:** removed; two guns are the final current loadout.
- **Bright enemy colors:** replaced with subtle differences.
- **Artificial death falling:** removed after it looked unnatural.
- **Movement arrows:** replaced by the floating joystick.
- **Large black kill-feedback panel:** replaced by text effects.
- **Opaque Android scope mask:** replaced by a transparent circular border.
- **Detailed co-op player character:** postponed; generic remote body remains.
- **New technology/features:** postponed so testing and finishing take priority.

These decisions keep the game's scope manageable. A finished, reliable small game is more useful for your presentation than a longer feature list with broken systems.

## 13. What has been checked—and what has not

### Checks completed during development

- Windows and Android-defined gameplay compilation checks.
- Scene audit found no missing scripts at the time of the audit.
- All four runtime enemy models loaded during checks.
- Accelerated solo test completed all five waves,89 kills, the1,200-HP Poison boss and victory without captured errors.
- Normal wave timings were restored/preserved after tests.
- Entrance movement checked at multiple positions after the obstruction fix.
- Enemy grounding, guarding and spread-out approach checks.
- Local host networking and enemy appearance checks.
- Solo menu pause, co-op nonpause and host exit checks.
- Latest action-button rectangles checked for overlap.
- Android name/icon preparation code compiled.

### Still needed before calling the latest APK final

1. Install the newly rebuilt APK and confirm the name **Decay** and your **D icon**.
2. Test moving, turning and firing at the same time.
3. Test joystick release, diagonal movement, scope, reload and weapon switching.
4. Open/close menus and background/resume the app; controls must keep working.
5. Enter the hospital without jumping over an invisible obstruction.
6. Test outside, inside and during a busy wave for lag or heat-related slowdown.
7. Test a real two-device co-op match, including client exit and host exit.
8. Confirm the shop, information screens and HUD fit your phone.

Compilation and automated checks reduce risk, but do not prove that the installed game is bug-free. The latest APK was not built or phone-tested by the assistant.

## 14. Building, sharing and keeping the project safe

**Windows:** choose the Windows Player profile, Intel64, with Development Build off. Include the hospital scene. Build into a fresh folder and share the entire generated folder, not only the EXE.

**Android:** choose the Android profile, wait for imports, build the APK and install it. The Android preparation uses ARM64 and a minimum Android API level26. A branding helper reapplies the Decay name and supported icon assignments before Android packaging.

Keep Windows and Android outputs in separate folders. Keep a backup of the Unity project before larger changes. Preserve Assets, Packages, ProjectSettings and their version-control history; Unity .meta files are essential for retaining references.

Online co-op uses connected Unity services, so service availability and connectivity matter. Imported models/textures also have their own licenses: preserve credit files and check permissions before public distribution. Do not assume every downloaded model has the same license.

## 15. How to explain your project in a presentation

You can say:

> “DECAY is a first-person hospital zombie survival game I developed in Unity. It supports solo play and co-op sessions of up to four players. Players survive five waves, explore indoor and outdoor areas, earn credits, buy a scoped weapon and upgrades, and fight a final boss. I integrated character and weapon assets, implemented gameplay and networking systems, refined the interface, and adapted controls and graphics for Windows and Android.”

Be clear about imported artwork and assistance. You built and integrated the game experience; that is different from claiming to have personally modeled every character, animated every weapon or created the Unity engine. Describe features as implemented, and explain separately which devices and multiplayer scenarios you have actually tested.

If asked why a feature is absent, a truthful answer is:

> “The current scope is a complete five-wave survival run with two weapons and co-op. I removed or postponed extra features to focus on controls, performance and a stable playable experience.”

## 16. Your project documents

All are in **C:\Unity\DecayHospital**:

- **DECAY_GAME_REPORT_FOR_BHARATH.md** — this report: what you built and how it works.
- **DECAY_COMPLETE_HANDOVER.md** — technical continuation guide, decisions, limitations and next steps.
- **DECAY_FILE_INDEX.md** — exact scripts, function locations, models, resources and dependencies.
- **WINDOWS_BUILD.md** — Windows preparation and historical build notes.
- **ANDROID_TOUCH_UPDATE.md** — Android input changes and follow-ups.
- **ANDROID_READINESS.md**, **GAMEPLAY_FEATURES.md**, **README.md** — supporting documents; some sections describe earlier stages.

The current code and latest follow-up notes take priority when older documents disagree. Your technical handover is the best starting point for another developer; this report is the best starting point for understanding and presenting the game yourself.

## 17. What you have accomplished

You have assembled more than a scene with a gun. DECAY now has a complete survival loop, a five-wave progression, an economy, two weapons, several enemy appearances and combat types, indoor exploration, a boss, co-op session handling, player feedback, information/settings menus and two platform-specific control/graphics setups.

The remaining job is to validate the latest build on the devices you intend to use and fix any specific problems found there. That is the normal final stage of making a game—not a reason to overlook the work already completed.
