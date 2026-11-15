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

November 15 touch fix: gameplay cursor locking was also running on Android. Unity PointerInputModule.ProcessMove clears pointer hover while locked (releasing arrow buttons), and ProcessDrag rejects drags while locked. All gameplay entry/resume/revive/shop/co-op cursor locks now stay unlocked on mobile; desktop locking is retained. Camera drag starts without the UI drag threshold. Windows and Android-defined C# compilation passed. Rebuild APK and test arrow hold plus simultaneous right-side drag, then menu resume and co-op respawn on device. No APK built during this fix. Generic co-op avatar replacement remains deferred.

November 15 floating joystick update: Android left-side transparent touch zone replaces arrows. Joystick follows the initial touch, uses a 12% dead zone and proportional movement, clamps diagonal speed, and clears on release/disable/focus loss. Separate finger controls right-side aiming. Controls use lightweight drawn symbols with 22% opacity backgrounds. Mobile scope uses zoom/reticle without the opaque desktop mask so touch controls stay visible. Mobile render scale increased from .65 to .8 (540p output retained), and LOD bias .45 to .65; shadows/postprocessing remain disabled, 30 FPS target retained. Windows/Android C# compilation passed. Actual layout, touch response, frame rate and sustained thermal performance require testing the new APK. No APK built.


## Latest follow-up: spaced controls and circular scope (15 November 2026)
Supersedes earlier mobile values: renderScale .85, LOD bias .75, mesh grass range22m. 540px output/30FPS and no heavy shadows remain. Slightly improves rendered rock/enemy detail and nearby grass; no source texture upgrade. FIRE stays at(-95,155), size140x120. Other135x65 controls now: jump(-95,335), reload(-280,140), switch(-450,340), scope(-260,345), inspect(-450,215), relative to safe-area bottom-right in720-height reference units. Mobile scope now draws a circular ring at60% viewport height with transparent inside/outside, existing reticle/3x zoom; desktop opaque mask unchanged. No APK built or phone-tested for this follow-up. Rebuild and test simultaneous controls, scope and performance.
