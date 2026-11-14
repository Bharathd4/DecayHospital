# Android low graphics preparation

The last pistol framing change has been reverted: scale 0.85, forward clearance 0.60 m, vertical offset -0.08 m.

The Mobile preset is now the default preview and Android preset. It uses 75% render scale, a 20 m main-light shadow distance, one cascade, no additional-light shadows, no HDR or camera post-processing, and at most two additional lights per object. The runtime budget enables up to eight nearby non-directional lights, reduces looping particles, and lowers terrain details and tree distance. Android targets 30 FPS; desktop preview targets 60 FPS. These are targets, not measured phone performance.

439 used texture imports were prepared. Environment maps are capped at 512 pixels and weapon/UI maps at 1024. Android uses ETC2 compression with alpha where needed. Mipmapped textures support streaming with a 128 MB budget. Original source image files are retained; unrelated unused assets were not deleted.

Android settings: ARM64, IL2CPP, OpenGL ES 3, Android 8/API 26 minimum, landscape, optimized frame pacing, APK rather than AAB. Existing application identifier is retained. The build uses the hospital scene.

Editor commands: DECAY > Prepare Android graphics; DECAY > Build Android test APK. Output: Builds/Android/DECAY.apk. Build and preview results are recorded in AndroidPreparation.txt.

Real-device testing is still required for touch controls, memory, thermal behaviour, sustained frame rate and two-device co-op.

The input configuration now uses the single legacy backend used by gameplay, with StandaloneInputModule for menu and touch UI. The unsupported Both setting has been removed.

Final APK build succeeded with zero errors. File: Builds/Android/DECAY.apk (137,543,286 bytes, approximately 138 MB). APK signature verification passed. Manifest confirms ARM64, minimum API 26, target API 36 and internet permission. No physical-phone test has been performed.
