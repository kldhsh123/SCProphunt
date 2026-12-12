using Exiled.API.Features;
using Map = Exiled.Events.Handlers.Map;
using Player = Exiled.Events.Handlers.Player;
using Server = Exiled.Events.Handlers.Server;
using System;
using System.Collections.Generic;
using MEC;
using SCProphunt.Types;
using UnityEngine;
using Exiled.API.Features.Items;
using InventorySystem.Items.Pickups;

namespace SCProphunt
{
    public class SCProphunt : Plugin<Config.Config>
    {
        public override string Name => "SCProphunt";
        public override string Author => "creepycats (Fixed by kldhsh123)";
        public override Version Version => new Version(1, 2, 0);
        public override Version RequiredExiledVersion => new Version(9, 0, 0);

        public static SCProphunt Instance { get; set; }

        // Event Handling
        public PropHuntRoundInfo PropHuntRound = null;

        // Prop Handling
        public Dictionary<string, PropItemComponent> PropDictionary { get; set; } = new Dictionary<string, PropItemComponent>();

        // Switching Teams
        public Dictionary<string, string> LastRoundTeams { get; set; } = null;

        public List<ItemPickupBase> RandomlySpawnedItems { get; set; } = new List<ItemPickupBase>();

        private readonly List<CoroutineHandle> _coroutines = new List<CoroutineHandle>();

        public override void OnEnabled()
        {
            Instance = this;
            Log.Info($"{Name} v{Version} - adapted for EXILED 9 by {Author}");
            if (Config.Debug)
                Log.Info("Registering events...");
            RegisterEvents();
            PropDictionary = new Dictionary<string, PropItemComponent>();
            RandomlySpawnedItems = new List<ItemPickupBase>();

            _coroutines.Add(Timing.RunCoroutine(Props.LockProps()));
            _coroutines.Add(Timing.RunCoroutine(Game.HandleGameUpdate()));
            _coroutines.Add(Timing.RunCoroutine(Game.HandleHints()));

            Log.Info("Plugin Enabled!");
        }
        public override void OnDisabled()
        {
            if (Config.Debug)
                Log.Info("Unregistering events...");
            UnregisterEvents();

            foreach (CoroutineHandle handle in _coroutines)
            {
                if (handle.IsRunning)
                    Timing.KillCoroutines(handle);
            }
            _coroutines.Clear();

            SoundHandler.StopAudio();
            PropDictionary = new Dictionary<string, PropItemComponent>();
            RandomlySpawnedItems = new List<ItemPickupBase>();

            Log.Info("Disabled Plugin Successfully");
        }

        // NotesToSelf
        // OBJECT.EVENT += FUNCTION > Add Function to Callback
        // OBJECT.EVENT -= FUNCTION > Remove Function from Callback

        private handlers.serverHandler ServerHandler;
        private handlers.playerHandler PlayerHandler;

        public void RegisterEvents() 
        {
            ServerHandler = new handlers.serverHandler();
            PlayerHandler = new handlers.playerHandler();

            Server.WaitingForPlayers += ServerHandler.WaitingForPlayers;
            Server.RespawningTeam += ServerHandler.RespawningTeam;

            Player.ChangingRole += PlayerHandler.ChangingRole;
            Player.SearchingPickup += PlayerHandler.SearchingPickup;
            Player.Died += PlayerHandler.Died;
            Player.TogglingNoClip += PlayerHandler.TogglingNoClip;
            Player.Shooting += PlayerHandler.Shooting;
            Player.DroppingAmmo += PlayerHandler.DroppingAmmo;
            Player.DroppingItem += PlayerHandler.DroppingItem;
            Player.Left += PlayerHandler.Left;
            Player.ChangingItem += PlayerHandler.ChangingItem;
            Player.TriggeringTesla += PlayerHandler.TriggeringTesla;
            Player.Hurting += PlayerHandler.Hurting;
            Player.InteractingDoor += PlayerHandler.InteractingDoor;
            Player.InteractingElevator += PlayerHandler.InteractingElevator;
            Player.InteractingLocker += PlayerHandler.InteractingLocker;
            Map.ExplodingGrenade += PlayerHandler.ExplodingGrenade;
        }

        public void UnregisterEvents()
        {
            Server.WaitingForPlayers -= ServerHandler.WaitingForPlayers;
            Server.RespawningTeam -= ServerHandler.RespawningTeam;

            Player.ChangingRole -= PlayerHandler.ChangingRole;
            Player.SearchingPickup -= PlayerHandler.SearchingPickup;
            Player.Died -= PlayerHandler.Died;
            Player.TogglingNoClip -= PlayerHandler.TogglingNoClip;
            Player.Shooting -= PlayerHandler.Shooting;
            Player.DroppingAmmo -= PlayerHandler.DroppingAmmo;
            Player.DroppingItem -= PlayerHandler.DroppingItem;
            Player.Left -= PlayerHandler.Left;
            Player.ChangingItem -= PlayerHandler.ChangingItem;
            Player.TriggeringTesla -= PlayerHandler.TriggeringTesla;
            Player.Hurting -= PlayerHandler.Hurting;
            Player.InteractingDoor -= PlayerHandler.InteractingDoor;
            Player.InteractingElevator -= PlayerHandler.InteractingElevator;
            Player.InteractingLocker -= PlayerHandler.InteractingLocker;
            Map.ExplodingGrenade -= PlayerHandler.ExplodingGrenade;
        }
    }
}