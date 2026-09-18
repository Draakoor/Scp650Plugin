using System;
using System.Collections.Generic;
using System.IO;
using Exiled.API.Features;
using UnityEngine;

namespace Scp650Plugin
{
    internal static class StatueAudio
    {
        private static readonly List<AudioPlayer> Players = new List<AudioPlayer>();
        private static readonly HashSet<string> Missing = new HashSet<string>();
        public static void Play(string filename, Vector3 position, float volume)
        {
            var config = Scp650Plugin.Instance?.Config;
            if (config == null || !config.EnableSounds || string.IsNullOrWhiteSpace(filename)) return;
            try
            {
                string path = Path.Combine(config.AudioDirectory, Path.GetFileName(filename));
                if (!File.Exists(path))
                {
                    if (Missing.Add(filename)) Log.Warn("SCP-650 sound missing: " + Path.GetFileName(filename));
                    return;
                }
                string clip = "technikbudde.650." + Path.GetFileName(filename);
                if (!AudioClipStorage.AudioClips.ContainsKey(clip) && !AudioClipStorage.LoadClip(path, clip)) return;
                Players.RemoveAll(p => p == null);
                var sound = AudioPlayer.Create("SCP650-" + Guid.NewGuid().ToString("N"), destroyWhenAllClipsPlayed: true);
                sound.AddSpeaker("Statue", position, volume: Mathf.Clamp01(volume), isSpatial: true,
                    minDistance: 1.2f, maxDistance: Mathf.Clamp(config.SoundDistance, 3, 25));
                sound.AddClip(clip, loop: false);
                Players.Add(sound);
            }
            catch (Exception ex) { Log.Warn("SCP-650 audio: " + ex.Message); }
        }
        public static void Stop()
        {
            foreach (var sound in Players) if (sound != null) sound.Destroy();
            Players.Clear(); Missing.Clear();
        }
    }
}
