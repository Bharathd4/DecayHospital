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
