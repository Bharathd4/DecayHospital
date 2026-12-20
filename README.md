# DECAY Hospital

A first-person zombie survival shooter built with **Unity and C#**. Fight through five waves in the hospital and its grounds, alone or in online co-op with up to four players.

**Play V6.0** &nbsp; [Windows x64 (ZIP)](https://github.com/Bharathd4/DecayHospital/releases/download/v6.0/DECAY-Windows-V6.0.zip) · [Android (APK)](https://github.com/Bharathd4/DecayHospital/releases/download/v6.0/DECAY-Android-V6.0.apk) · [Release notes](https://github.com/Bharathd4/DecayHospital/releases/tag/v6.0)

![The hospital boss charges across the courtyard in wave five as the player faces it with one round left](docs/screenshots/boss.jpeg)

## Start a run

- **Windows** — Extract the entire ZIP, then launch `DecayHospital.exe` from the extracted folder.
- **Android** — Open the APK on your device and follow the installation prompts. Use the on-screen controls to move, aim and fire.

Choose **Solo** to play on your own. For **Co-op**, select **Create Room** and share the room code with your teammates. They can enter it under **Join Room**. Online play requires an internet connection.

## Inside the hospital

Start with a pistol. Each kill earns credits, and quick kills stack into a single reward. Between waves, decide whether to spend your credits on the scoped Fennec, reserve ammunition or a damage upgrade. The locker closes when the next wave starts.

| Co-op outside the hospital | Close combat in the corridors |
| --- | --- |
| ![A teammate and approaching enemies outside the hospital](docs/screenshots/co-op.jpeg) | ![A skeleton advances down a hospital corridor](docs/screenshots/hospital.jpeg) |
| **Triple-kill rewards** | **Weapon locker between waves** |
| ![A triple kill awards credits and ammunition during a reload](docs/screenshots/triple-kill.jpeg) | ![Weapon locker with Fennec, ammunition and damage upgrade prices](docs/screenshots/weapon-locker.jpeg) |
| **Scoped Fennec** | **Android touch controls** |
| ![Aiming through the Fennec scope at enemies outdoors](docs/screenshots/fennec.jpeg) | ![Mobile view with touch controls and two enemies at close range](docs/screenshots/android.jpeg) |

## Developer guide

The [V6.0 downloads](https://github.com/Bharathd4/DecayHospital/releases/tag/v6.0) run without Unity. To explore the source or make changes, follow the setup instructions below.

### Open the project on another computer

1. Install Git, Git LFS and Unity Hub.
2. Through Unity Hub, install **Unity 6000.6.7f1** (the exact version in `ProjectSettings/ProjectVersion.txt`). For Android work, also install Android Build Support, SDK/NDK Tools and OpenJDK for this Editor.
3. Clone using a terminal. GitHub access is required if the repository is private:

```sh
git lfs install
git clone https://github.com/Bharathd4/DecayHospital.git
cd DecayHospital
git lfs pull
git switch -c friend/my-change
```

4. In Unity Hub, choose Add / Add project from disk and select the cloned `DecayHospital` folder, which contains `Assets`, `Packages` and `ProjectSettings`.
5. Open with Unity 6000.6.7f1. Allow the first asset import and package restore to finish. Unity regenerates Library locally; the first import can take a while.
6. Open **Assets/Hopital_main_map.unity** (the spelling is intentional). Press Play, click the intro, read the briefing, then select Solo or Co-op.

Prefer Git clone over Download ZIP: models and other LFS assets require their actual files, not LFS pointer text. If assets are missing, close Unity, run `git lfs pull`, and reopen.

### Sending edits back

Ask the repository owner to add your GitHub account as a collaborator if you need push access. Accept the invitation and authenticate Git using your own account; do not share passwords or tokens.

Save the scene/assets in Unity, then:

```sh
git status
git add Assets Packages ProjectSettings
git commit -m "Describe your change"
git push -u origin friend/my-change
```

Open a pull request from your branch to `main`. Coordinate before editing the same `.unity` scene or prefab; these files can be difficult to merge. Always commit `.meta` files alongside assets. Never commit Library, Temp, Builds, UserSettings or `.utmp`.

To get new changes after saving/committing your work:

```sh
git switch main
git pull --ff-only origin main
git lfs pull
git switch friend/my-change
git merge main
```

### Build and co-op notes

- Windows: select the Windows x64 Player profile, use `DECAY > Prepare Windows Build Settings`, and leave Development Build off. See [WINDOWS_BUILD.md](WINDOWS_BUILD.md). Build into a new folder and share all generated files together.
- Android: see [ANDROID_READINESS.md](ANDROID_READINESS.md) and [ANDROID_TOUCH_UPDATE.md](ANDROID_TOUCH_UPDATE.md). Android performance/HUD work is still being iterated on.
- Online co-op uses Unity services. If service configuration or permissions need editing, the project owner must grant the collaborator access to the corresponding Unity Cloud project. Do not replace the linked project ID merely to open the project. Test hosting/joining on separate devices before a release.
- Current rules and balance: [GAMEPLAY_FEATURES.md](GAMEPLAY_FEATURES.md). Waves contain 8 / 12 / 18 / 23 / 28 enemies. The first break grants enough credits for a Fennec before wave 2.
- Retain third-party asset attribution and license files, including the Fennec attribution under `Assets/Art/Weapons/Fennec`.
