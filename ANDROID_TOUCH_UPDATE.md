# Android touch/performance update

Rebuild the Android APK to include these changes. The existing DECAY.apk predates this update.

- One Android-device-only touch canvas; old scene controls and duplicate IMGUI reload/switch/scope controls are disabled. Windows and Editor show no mobile buttons.
- Safe-area anchoring and height-based scaling keep the movement pad bottom-left and fire/jump/reload/scope/switch/inspect controls along the right edge in landscape.
- Health and ammo panels stay bottom-centre, clear of the new combat buttons. The existing supply shop and run-result buttons remain available.
- Movement supports diagonals and a dead zone. Touch movement drives walking animation.
- Swipe the right side to look, or drag FIRE while firing to aim. Separate pointer ownership supports simultaneous movement, look and firing. Pistol remains tap-fire and Fennec hold-fire.
- LOOK SPEED opens 0.5x–2x sensitivity controls. The value is saved. Swipe rotation is normalized to screen height; scoped aiming retains its existing sensitivity reduction.
- Controls hide while dead, in menus, after run completion and while the locker is open; they return on co-op revival. The canvas survives scene reloads.
- Android resolution is capped at 720 pixels high, with 65% render scale and no realtime main-light shadows. Up to four nearby lights, one additional light per object, reduced terrain detail/trees/looping particles and a 100 m far clip. Windows retains its separate PC preset.
- Enemy path updates are throttled and redundant path resets avoided. Wave sizes, damage, rewards, purchases, weapon animations and co-op rules are unchanged.

Validation: C# compilation checks and reference-layout checks passed. No APK rebuilt and no physical-device performance or touch test performed for this update, to keep this pass short.

Latest revision: movement pad replaced by four hold-to-move arrows (forward/back/left/right), with release-on-exit protection. Right-half swipe look and drag-on-fire aiming retained. Android-only low preset now caps output at 540 pixels high, removes terrain grass and looping ambient particles, disables decal projectors, uses earlier LODs, two nearby lights and an 85 m camera distance. Windows settings unchanged. Android/Windows C# checks passed; physical-phone performance is unverified. Rebuild the APK: the existing APK has not been updated.
