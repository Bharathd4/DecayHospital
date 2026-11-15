# DECAY medium survival balance

Shared rules are implemented for Solo and co-op in `SurvivalBalance.cs`.

## Weapons and supplies

| Setting | Pistol | Scoped Fennec |
| --- | ---: | ---: |
| Base damage | 25 | 30 |
| Fully upgraded damage | 30 | 36 |
| Magazine | 12 | 20 |
| Initial reserve | 36 | 20 on purchase |
| Reserve cap | 120 | 80 |

Fennec fires five rounds per second. Tactical reload takes 4.05 seconds; empty reload takes 4.42 seconds. Draw, fire, reload and inspect animations are retained. Controls: 1/2 or Q switch, R reload, I inspect, right mouse or V scope. Touch controls remain available.

Pistol wave top-ups budget approximately 65% accuracy, subtract expected kill ammunition returns, and respect the reserve cap. Existing ammunition is counted toward the allowance, rather than adding a complete allowance each wave. The final wave requires purchased Fennec ammunition and careful shooting. When both weapons are empty, firing the pistol grants six emergency rounds once per wave.

## Enemy health and rewards

| Enemy | Solo health | Credits/team score | Base Fennec hits | Fully upgraded Fennec hits |
| --- | ---: | ---: | ---: | ---: |
| Normal | 100 | 40 | 4 | 3 |
| Runner | 75 | 50 | 3 | 3 |
| Brute | 240 | 90 | 8 | 7 |
| Boss | 1,200 | 400 | 40 | 34 |

Hit counts assume a full-health enemy and every bullet hits. Each kill also restores up to four health and one pistol reserve round to its killer. Health and ammunition caps still apply.

Co-op snapshots the connected player count at each wave start. Ordinary enemy health increases by 25% per additional player; boss health increases by 75%. Sessions allow at most four players, including the host. Two-player boss health is 2,100; four-player boss health is 3,900. Rewards do not multiply with health. Personal credits go to the killer, while score is shared.

## Five-wave economy

| Wave | Normal | Runner | Brute | Boss | Total kill credits |
| --- | ---: | ---: | ---: | ---: | ---: |
| 1 | 8 | 0 | 0 | 0 | 320 |
| 2 | 8 | 4 | 0 | 0 | 520 |
| 3 | 10 | 5 | 3 | 0 | 920 |
| 4 | 13 | 6 | 4 | 0 | 1180 |
| 5 | 14 | 8 | 5 | 1 | 1810 |

Total: 89 enemies and 4,750 kill credits. The first supply break grants 300 personal credits to every player; later breaks grant 100. The Fennec costs 300, so every player can buy it before wave 2, even without a kill. Solo cumulative income before spending at the four breaks is 620 / 1,240 / 2,260 / 3,540.

## Security locker

The locker opens for 25 seconds after waves 1–4. B toggles it during that interval. Movement and firing pause while the locker is open. Purchases last for the run and do not deduct team score.

| Purchase | Cost | Effect |
| --- | ---: | --- |
| Scoped Fennec | 300 | 20 loaded plus 20 reserve rounds |
| Fennec ammo | 180 | Up to 30 reserve rounds, capped at 80 |
| First damage upgrade | 500 | +10% of base damage to both guns |
| Second damage upgrade | 800 | Another +10%; two upgrades maximum |

Survivors heal at wave completion. Dead co-op players revive if a teammate clears the wave; a full team wipe ends the run.

## Validation

The updated gameplay scripts compile. Executable checks of the shared balance code verify all wave compositions, total rewards, starting ammo allowance, upgrade cap, and boss scaling for 1, 2, 4 players. This is a calculated medium-difficulty starting point; a complete run and a second connected client still need playtesting with these new values.

The Fennec source attribution remains in `Assets/Art/Weapons/Fennec/ATTRIBUTION.txt`.

## Presentation and player setup

Normal walkers move at 1.4 m/s, with a slower walk animation. Runners and Brutes retain their separate speeds. Solo and co-op start on the approach 22 metres east of the former spawn, on the entrance approach, facing the hospital. Co-op players have separated arrival positions and visible, coloured third-person teammate bodies. The owner sees only their first-person weapon. The latest pistol adjustment was reverted at the user's request: view scale 0.85, forward clearance 0.60 m and vertical offset -0.08 m. See ANDROID_READINESS.md for the low graphics preset.

Latest Play Mode checks: all eight normal walkers had 100 HP, 40-credit rewards and 1.4 m/s speed; the first locker granted 620 Solo credits and the Fennec purchase succeeded with 320 left. A local host test spawned a non-owner network player and confirmed its body exists, its camera is disabled, and the local player has no visible third-person body. This simulated remote owner does not replace a two-device Relay test. Zombie spawn selection prefers complete paths to living players, avoiding disconnected floor islands when the team is outside.

Indoor spawn update: six additional ground-floor points were checked for body clearance and complete NavMesh routes to the arrival area. The front door leaves are open and a bidirectional entrance link connects the indoor and outdoor navigation. Shared Solo/co-op selection aims for a 50/50 indoor/outdoor mix when both groups are suitable, prefers concealed locations, and keeps spawns at least 10 metres from living players. If no safe reachable point exists, spawning retries without dropping an enemy from the wave.

## Enemy appearances and spawning (November 15 update)

Regular enemies randomly use the existing zombie or the imported Melty zombie, with an approximately equal chance. Co-op model selection is chosen by the host and replicated. The final enemy of wave five uses the 2.7-metre Poison Zombie model, with an enlarged matching hitbox. Existing health, damage and rewards remain unchanged.

All 16 Melty and 14 Poison animation clips are preserved in Assets/Resources/Enemies and assigned to their visual prefabs. Runtime playback uses idle, walk/run, melee and hit reactions; supplied non-combat clips remain available. The Poison ragdoll clip is a reference pose, not a full physics ragdoll system. This update does not add thrown headcrabs or poison projectile attacks.

Regular spawn locations are sampled across the baked walkable map, both indoors and outdoors. Candidates must have body clearance, a complete navigation path to a living player, and be at least 10 metres from every living player and within 45 metres of one. Concealed positions are preferred. The final boss uses outdoor positions only. Unreachable or blocked floors are excluded. Wave enemies continue pursuing players beyond their original 20-metre detection radius.

Player movement now follows walkable ground normals, supports the courtyard's steep terrain ridges, and uses a 0.4-metre step height. The shared movement script applies to Windows and Android, Solo and co-op.

Model source credits are in Assets/Art/Enemies/CREDITS.md.

## Rebuilt pistol view model

The shared FPS_Player now uses a clean rig imported from the supplied pistol-43-tactical-fps-animations folder. The previous model overrides and runtime camera-clearance mount were removed. A fixed parent mount controls framing, while the untouched skeletal animation controls the gun and hands. Fresh materials and a dedicated Animator controller provide idle, walking, repeat fire and reload; the reload animation is timed to the existing 1.5-second reload. The muzzle-flash settings are retained and attached to the new barrel endpoint. Solo and co-op shooting references use the same rebuilt Animator.

Validation: 539 sampled poses across idle, walk, fire and both supplied reload clips showed no visible gun triangles intersecting the camera near plane. An in-game test confirmed firing, reload playback, magazine refill and return to idle. Comparison renders were checked against the Fennec's screen framing. Separate-device co-op and Android-device visual checks have not been repeated for this change.

## Entrance, pistol alignment and original zombie death

The entrance leaves retain their authored open rotations when Solo or co-op starts. The oversized duplicate door collider is disabled; the correctly sized leaf colliders remain. A CharacterController walkthrough passed the entrance in both wave 1 and wave 5.

The rebuilt pistol mount is shifted 4.5 cm left for closer alignment with the Fennec. Its validated scale and forward clearance are unchanged.

The original zombie now uses a short procedural articulated death fall because its source includes only a walking clip. The detached cosmetic corpse remains briefly, then is removed; its colliders are disabled. The existing shared death presentation path invokes it for Solo and co-op.

The in-game overview now describes the current five-wave counts, random indoor/outdoor enemies, outdoor Poison boss, four-player limit, revival rules, rewards, ammunition, emergency rounds and locker prices. Both briefing columns were checked for text overflow.

Visual grounding correction: the pistol's oversized BF3 arm renderer is hidden. Living zombie models follow the physical ground without moving their authoritative navigation roots; the original humanoid additionally tracks the lower foot through its walk cycle. Original zombie corpses straighten their limbs and settle using the deformed mesh surface rather than bone-pivot bounds.


User-requested rollback: removed the custom original-zombie death fall; the original zombie disappears on death as before. Restored the pistol BF3 hand renderer and its previous right-side mount (x=0.065). Living zombie ground alignment remains enabled. Imported enemy death clips are unchanged.

## Random enemies, indoor guards and shotgun

Regular enemies randomly use Melty (animation-zombie-2), Hazmat or Skeleton. Appearance is chosen by the host and replicated in co-op. Gameplay types remain Walker, Runner and Brute, with subtle warm/cool tints over the source materials; the outdoor final boss remains Poison Zombie. Hazmat and Skeleton use their supplied idle, movement and attack clips; neither supplied asset contains a dedicated death clip, so they disappear when killed. Original source animation files remain available.

About 65% of indoor non-boss spawns guard their location until a player comes within 8 metres with line of sight or damages them. Guards pursue automatically after 120 seconds to avoid indefinitely stalled waves. Pursuers receive distinct 2–4 metre approach offsets, using reachable NavMesh points, and converge for melee at close range. Narrow doorways still physically limit how many can pass together.

The shotgun unlocks in the supply break after wave 2 (for wave 3), costs 500 personal credits and includes 6 loaded shells plus 12 reserve. Shell packs add up to 12 for 160 credits, capped at 36 reserve. A shot uses one shell and fires eight pellets with 14 base damage each, range falloff and a 0.9-second interval. Reload takes 3.25 seconds. Damage upgrades apply to all three weapons. Keys 1/2/3 select pistol/Fennec/shotgun; Q and Android SWITCH cycle owned weapons. Emergency pistol ammo now checks ammunition in both purchased weapons.

The shotgun source includes animated hands but no texture files. Its hands reuse the pistol hand materials; the gun uses a new subdued gunmetal material. Its supplied equip, fire and reload animations are connected. The expanded locker shows ownership, unlock timing, separate ammunition, prices and remaining credit balance.

Validation for this update: Windows C# compilation passed. Unity Play Mode checks passed shotgun wave-3 gating, credit deductions, independent shell purchases, shooting and reload refill; both new enemy models and shotgun framing were visually inspected. Locker and overview layout checks passed. An indoor guard remained stationary and woke after damage; pursuers had distinct approach offsets. Local co-op host checks passed shotgun purchase/equip/fire and all three network-selected regular enemy appearances. Separate-device co-op and physical Android-device playtests were not run. No executable or APK was built.

## In-game field manual, personal settings and kill feedback

INFO / MENU, F1 or Escape opens the survivor field manual during a run. Six panels explain weapons, enemies, waves/exploration, shop/upgrades, rewards/co-op and controls. Solo pauses while the menu is open; co-op remains live. Local movement, shooting and touch combat controls are blocked while reading, with a brief input guard after closing to prevent click-through shots.

Personal preferences are saved locally: master volume, mouse sensitivity, touch sensitivity, reduced flashes/popup movement and kill-reward visibility. They do not change teammates' settings or session difficulty.

Leaving returns to the main menu after confirmation. Clients leave only their connection. Hosts are explicitly warned that leaving ends the session for everyone; connected clients receive an exit notification before shutdown. Unexpected client disconnects also use the persistent return-to-menu flow. No host migration or run saving is claimed.

Kills display an animated elimination card with actual personal credits, healing and pistol ammunition gained. Quick successive kills are grouped; a boss kill uses a distinct badge. Reduced-effects and popup visibility preferences are respected. The presentation uses the existing dark panels, amber accents and mint reward colour.
Validation: Unity Play Mode confirmed Solo pause/resume, blocked pistol input beneath the menu, Solo return to menu, live co-op menu time and local-host network shutdown/return to menu. Manual, settings, kill feedback and host confirmation screenshots were inspected. Windows compilation passed. Separate-device client exit and Android touch interaction have not been tested for this update.
Entrance follow-up: removed the boarding prop overlapping the left side of the front doorway. CharacterController walking probes at five lateral offsets now pass from outside to inside without jumping. Shotgun view scale reduced from 0.8 to 0.65 and raised slightly; animated hands are retained.
Current loadout update: shotgun removed from gameplay, purchasing, ammunition, weapon switching, overview and in-game manual. Only pistol and scoped Fennec remain. Upgrades affect both guns. Removed shotgun assets are archived outside Assets and are excluded from Unity builds.
