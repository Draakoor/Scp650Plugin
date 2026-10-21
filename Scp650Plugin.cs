using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Threading.Tasks;
using Exiled.API.Interfaces;
using Exiled.API.Features;
using ProjectMER.Events.Handlers;
using ProjectMER.Events.Arguments;
using Interactables;
using Interactables.Interobjects;
using Interactables.Interobjects.DoorUtils;
using UnityEngine;
using Exiled.Events.EventArgs.Player;
using Exiled.Events.EventArgs.Scp173;

namespace Scp650Plugin
{
    public class Scp650Plugin : Plugin<Config>
    {
        public override string Name => "Scp650Plugin";
        public override string Prefix => "scp650";
        public override Version Version => new Version(2, 2, 0);
        public override Version RequiredExiledVersion => new Version(9, 15, 2);
        public override string Author => "Draakoor / original SCP-650 contributors";
        public static Scp650Plugin Instance;

        public static List<Scp650ai> scp650s = new List<Scp650ai> { };

        private EventHandler eventHandler;

        public override void OnEnabled()
        {
            Instance = this;
            Config.LoadPoses();
            RegisterEvents();
            base.OnEnabled();
        }

        public override void OnDisabled()
        {
            UnRegisterEvents();
            foreach (var ai in scp650s.ToArray()) if (ai != null) UnityEngine.Object.Destroy(ai.gameObject);
            scp650s.Clear();
            StatueAudio.Stop();
            Instance = null;
            base.OnDisabled();
        }

        void RegisterEvents()
        {
            eventHandler = new EventHandler();

            Schematic.SchematicSpawned += eventHandler.OnSpawn;
            Schematic.SchematicDestroyed += eventHandler.OnDespawn;
            Exiled.Events.Handlers.Server.RoundStarted += OnRoundStart;
            Exiled.Events.Handlers.Server.RestartingRound += StatueAudio.Stop;
            Exiled.Events.Handlers.Scp173.Blinking += eventHandler.OnBlinking;
            Exiled.Events.Handlers.Player.EnteringPocketDimension += eventHandler.OnPocketed;
            Exiled.Events.Handlers.Player.Died += eventHandler.OnPlayerDead;
        }

        void UnRegisterEvents()
        {
            Schematic.SchematicSpawned -= eventHandler.OnSpawn;
            Schematic.SchematicDestroyed -= eventHandler.OnDespawn;
            Exiled.Events.Handlers.Server.RoundStarted -= OnRoundStart;
            Exiled.Events.Handlers.Server.RestartingRound -= StatueAudio.Stop;
            Exiled.Events.Handlers.Scp173.Blinking -= eventHandler.OnBlinking;
            Exiled.Events.Handlers.Player.EnteringPocketDimension -= eventHandler.OnPocketed;
            Exiled.Events.Handlers.Player.Died -= eventHandler.OnPlayerDead;

            eventHandler = null;
        }

        void OnRoundStart()
        {
            for (int i = 0; i < Config.MaximumSpawnNumber; i++)
            {
                List<DoorVariant> possibleDoors = new List<DoorVariant> { };
                foreach (DoorVariant variant in DoorVariant.AllDoors)
                {
                    if (variant.Rooms == null || variant.Rooms.Length == 0) continue;
                    if (variant is BreakableDoor && Config.SpawnableZone.Contains(variant.Rooms[0].Zone) && variant.Rooms.Length > 1)
                    {
                        possibleDoors.Add(variant);
                    }
                }
                if (possibleDoors.Count == 0)
                {
                    continue;
                }
                Transform transform = possibleDoors.RandomItem().transform;
                Vector3 pos = transform.position + 0.75f * (UnityEngine.Random.Range(0, 2) * 2f - 1f) * transform.forward;
                if (ProjectMER.Features.ObjectSpawner.TrySpawnSchematic(Config.SchematicName, pos, Quaternion.Euler(new Vector3(0f, UnityEngine.Random.Range(0f, 360f), 0f)), out var spawned) && Config.LogsItslocation)
                {
                    var room = Room.Get(spawned.Position);
                    Log.Info($"SCP-650 spawned: room={room?.Type}, zone={room?.Zone}, position={spawned.Position}. Use tbsite anomalies for the current location.");
                }
            }
        }
    }

    public class EventHandler
    {
        public void OnSpawn(SchematicSpawnedEventArgs ev)
        {
            if (ev.Name.Equals(Scp650Plugin.Instance.Config.SchematicName, StringComparison.InvariantCultureIgnoreCase))
            {
                foreach (var toy in ev.Schematic.AdminToyBases) { toy.IsStatic = false; toy.MovementSmoothing = 0; }
                Scp650Plugin.scp650s.Add(ev.Schematic.gameObject.AddComponent<Scp650ai>());
            }
        }

        public void OnDespawn(SchematicDestroyedEventArgs ev)
        {
            if (ev.Name.Equals(Scp650Plugin.Instance.Config.SchematicName, StringComparison.InvariantCultureIgnoreCase) && ev.Schematic.gameObject.TryGetComponent<Scp650ai>(out Scp650ai ai))
            {
                Scp650Plugin.scp650s.Remove(ai);
            }
        }

        public void OnPlayerDead(DiedEventArgs ev)
        {
            foreach (Scp650ai ai in Scp650Plugin.scp650s)
            {
                if (ai.Target == ev.Player.ReferenceHub)
                {
                    ai.TargetKilled(ev.Attacker?.ReferenceHub);
                }
            }
        }

        public void OnBlinking(BlinkingEventArgs ev)
        {
            foreach (Scp650ai ai in Scp650Plugin.scp650s)
            {
                if (ev.Targets.Contains(Player.Get(ai.Target)))
                {
                    ai.TryTeleport(ev.Targets.ToList());
                }
            }
        }

        public void OnPocketed(EnteringPocketDimensionEventArgs ev)
        {
            if (Scp650Plugin.Instance.Config.FollowTargetToPocketDimension) return;
            foreach (Scp650ai ai in Scp650Plugin.scp650s)
            {
                if (ai.Target == ev.Player.ReferenceHub)
                {
                    ai.Target = null;
                }
            }
        }
    }
}
