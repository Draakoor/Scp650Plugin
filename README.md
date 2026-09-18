# SCP-650 — 2.1.0

A stalking statue that changes pose and teleports when unobserved. It selects eligible human targets, reacts to SCP-173 blinks and can change target after a death. Defaults limit spawning to one statue.

Updated for **SCP:SL 14.2.7 / EXILED 9.14.2 / LabAPI 1.1.7 / ProjectMER 2026.7.6.1**. [Download the release](https://github.com/Draakoor/Scp650Plugin/releases/tag/v2.1.0).

## Installation

1. Back up the existing plugin and its configuration, then stop the server.
2. Install matching ProjectMER, EXILED and [AudioPlayerApi 1.1.2](https://github.com/Killers0992/AudioPlayerApi/releases/tag/1.1.2), including NVorbis and SharpCompress.
3. Extract the release ZIP: merge `EXILED/` into the EXILED configuration root, and `LabAPI/` into the SCP Secret Laboratory LabAPI root. Replace the old plugin DLL; do not keep duplicate versions under different filenames.
4. The ZIP includes a ready server preset at `EXILED/Configs/Plugins/scp650/7777.yml`. Rename `7777.yml` for another server port. Merge its keys into existing settings if you want to retain your own configuration.
5. Start the server. SCP-650 spawns when a normal round starts; its room, zone and position are logged when location logging is enabled.

For manual installation, copy `Scp650Plugin.dll` into `EXILED/Plugins/`, and `Schematics/SCP650` into `LabAPI/configs/ProjectMER/Schematics/`. Copy `Poses/global.yml` → `EXILED/Configs/SCP-650 poses/global.yml`.

The release ZIP includes the plugin, model, configuration, poses and sound effects. Framework/API dependency binaries must already be installed and are not bundled. On Linux these configuration roots are normally under `/home/container/.config/`; on Windows they are under the server account’s application-data directory.

Copy `Audio/*.ogg` to `EXILED/Configs/SCP650/Audio/`. The default path is derived from the local EXILED configuration root.

## Usage

Two quiet spatial stone-scraping cues accompany successful unobserved moves. A short horror stinger plays when the target sees the statue again within 5 metres. The stinger has a 20-second default cooldown (minimum 10 seconds). Sounds fade with distance, default maximum 12 metres. No attacks or damage were added. Set `enable_sounds: false` to disable them; volume, filenames, distance and cooldown are configurable.

Audio sources: [SOUNDS HUB — Scraping Stone](https://www.youtube.com/watch?v=kNicH8lrI_k) and [Played N Faved — Horror Stinger](https://www.youtube.com/watch?v=GMmSJ2hfCtA). The included short edits are mono 48 kHz OGG with normalized volume and fades. See `AUDIO-SOURCES.json` for source statements; those statements are not an independent verification of licensing.

The original model and pose definitions from the owner’s 1.3 release are bundled. Linux names are case-sensitive: the schematic name is `SCP650`. The pose folder defaults to the local EXILED Configs path; the example config intentionally omits a machine-specific absolute path.

The `tbsite anomalies` console helper mentioned by the Technikbudde build belongs to the optional TechnikbuddeSite plugin; this standalone plugin does not require it.

## Source and validation

[BUILD.md](BUILD.md) documents the standalone build. The C# gameplay sources are the compatible version already used on Draakoors Technikbudde. [RELEASE-NOTES.md](RELEASE-NOTES.md) records the port changes and validation limits.

## Attribution

Original SCP-650 plugin contributors and Draakoor. Model and pose assets originate from this repository’s 1.3 release. No new blanket license is asserted over the original authors’ work. Preserve the existing notices when redistributing source or assets.
