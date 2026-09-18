# SCP-650 2.1.0

Feature update for SCP:SL 14.2.7, EXILED 9.14.2, LabAPI 1.1.7 and ProjectMER 2026.7.6.1.

Replaces legacy MapEditorReborn types with ProjectMER, updates the event API and dynamic toy handling, and adds target/pose null guards and plugin cleanup. Retains the original statue and pose library. Spawn-room logging is enabled in the supplied preset.

Two quiet spatial stone-scraping cues accompany successful unobserved moves. A short horror stinger plays when the target sees the statue again within 5 metres. The stinger has a 20-second default cooldown (minimum 10 seconds). Sounds fade with distance, default maximum 12 metres. No attacks or damage were added. Set `enable_sounds: false` to disable them; volume, filenames, distance and cooldown are configurable.

Audio sources: [SOUNDS HUB — Scraping Stone](https://www.youtube.com/watch?v=kNicH8lrI_k) and [Played N Faved — Horror Stinger](https://www.youtube.com/watch?v=GMmSJ2hfCtA). The included short edits are mono 48 kHz OGG with normalized volume and fades. See `AUDIO-SOURCES.json` for source statements; those statements are not an independent verification of licensing.

Source and build project are now directly maintained in `Draakoor/Scp650Plugin`. Build dependencies are provided through `SLReferences`; no game DLLs, server secrets or machine-specific project paths are shipped.

Validation: standalone net48 Release build completed. This gameplay source previously loaded and spawned SCP-650 on the live server, with its location logged. Full client visuals and multiplayer playtesting remain separate checks.

Download `Scp650Plugin.dll` for an existing configured installation, or `SCP650-2.1.0.zip` for the plugin, model, poses, configuration, documentation and new audio assets. Dependencies must already be installed; see README.md.
