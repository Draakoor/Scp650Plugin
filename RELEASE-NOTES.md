# SCP-650 2.0.0

Compatibility release for SCP:SL 14.2.7, EXILED 9.14.2, LabAPI 1.1.7 and ProjectMER 2026.7.6.1.

Replaces legacy MapEditorReborn types with ProjectMER, updates the event API and dynamic toy handling, and adds target/pose null guards and plugin cleanup. Retains the original statue and pose library. Spawn-room logging is enabled in the supplied preset.

Source and build project are now directly maintained in `Draakoor/Scp650Plugin`. Build dependencies are provided through `SLReferences`; no game DLLs, server secrets or machine-specific project paths are shipped.

Validation: standalone net48 Release build completed. This gameplay source previously loaded and spawned SCP-650 on the live server, with its location logged. Full client visuals and multiplayer playtesting remain separate checks.

Download `Scp650Plugin.dll` for an existing configured installation, or `SCP650-2.0.0.zip` for the plugin, model, poses, configuration and documentation. Dependencies must already be installed; see README.md.
