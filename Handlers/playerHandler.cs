using Exiled.API.Features;
using Exiled.Events.EventArgs.Map;
using Exiled.Events.EventArgs.Player;
using System.Collections.Generic;
using SCProphunt.Types;
using Mirror;
using PlayerRoles;
using System;
using System.Linq;
using PlayerRoles.FirstPersonControl;
using MEC;
using UnityEngine;
using Exiled.API.Features.Items;
using InventorySystem.Items.Pickups;
using Exiled.API.Features.DamageHandlers;
using Exiled.API.Enums;

namespace SCProphunt.handlers
{
    public class playerHandler
    {
        private static bool IsInFreeCam(Player player)
        {
            if (SCProphunt.Instance.PropHuntRound == null || player == null || player.UserId == null || player.IsNPC)
                return false;

            return SCProphunt.Instance.PropDictionary.TryGetValue(player.UserId, out PropItemComponent propItem)
                && propItem != null
                && propItem.isFreeCam;
        }

        public void ChangingRole(ChangingRoleEventArgs args)
        {
            if (SCProphunt.Instance.PropHuntRound == null) return;
            if (args.Player.UserId == null) return;
            if (args.Player.IsNPC) return;
            if (args.Reason == Exiled.API.Enums.SpawnReason.Died) return;

            try
            {
                if (Props.ShouldRemovePropItem(args.NewRole))
                {
                    // Remove from game
                    if (SCProphunt.Instance.PropHuntRound.PropHuntTeam.ContainsKey(args.Player.UserId))
                    {
                        SCProphunt.Instance.PropHuntRound.PropHuntTeam.Remove(args.Player.UserId);
                    }

                    if (SCProphunt.Instance.PropDictionary.TryGetValue(args.Player.UserId, out PropItemComponent _foundProp))
                    {
                        if (_foundProp.isFreeCam)
                        {
                            args.Player.IsNoclipEnabled = false;
                            args.Player.IsNoclipPermitted = false;
                        }
                        if (args.Player.Role is Exiled.API.Features.Roles.FpcRole fpcRole)
                        {
                            fpcRole.IsInvisible = false;
                        }
                        SCProphunt.Instance.PropDictionary.Remove(args.Player.UserId);
                        NetworkServer.Destroy(_foundProp.item.gameObject);
                    }
                }
            }
            catch (Exception err)
            {
                if (SCProphunt.Instance.Config.Debug) Log.Error(err);
            }
        }

        public void Died(DiedEventArgs args)
        {
            if (SCProphunt.Instance.PropHuntRound == null) return;
            if (args.Player.UserId == null) return;
            if (args.Player.IsNPC) return;

            try
            {
                // Remove from game
                if (SCProphunt.Instance.PropHuntRound.PropHuntTeam.ContainsKey(args.Player.UserId))
                {
                    if (!SCProphunt.Instance.PropHuntRound.KilledPlayers.Contains(args.Player.UserId))
                    {
                        long CurrentTime = (long)DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1)).TotalMilliseconds;
                        if (args.Attacker != null)
                        {
                            if (args.Attacker.Id == args.Player.Id)
                            {
                                SCProphunt.Instance.PropHuntRound.KillFeed.Add(Game.ProcessTranslationKillfeed(SCProphunt.Instance.Config.PluginTranslations.killfeed_explosion_self, args.Player), CurrentTime);
                            }
                            else {
                                SCProphunt.Instance.PropHuntRound.KillFeed.Add(Game.ProcessTranslationKillfeed(SCProphunt.Instance.Config.PluginTranslations.killfeed_found_player, args.Player, args.Attacker), CurrentTime);
                            }
                        } else
                        {
                            SCProphunt.Instance.PropHuntRound.KillFeed.Add(Game.ProcessTranslationKillfeed(SCProphunt.Instance.Config.PluginTranslations.killfeed_death, args.Player), CurrentTime);
                        }
                        SCProphunt.Instance.PropHuntRound.KilledPlayers.Add(args.Player.UserId);
                    }
                    SCProphunt.Instance.PropHuntRound.PropHuntTeam.Remove(args.Player.UserId);
                }

                // Remove any props
                if (SCProphunt.Instance.PropDictionary.TryGetValue(args.Player.UserId, out PropItemComponent _foundProp))
                {
                    if (_foundProp.isFreeCam)
                    {
                        args.Player.IsNoclipEnabled = false;
                        args.Player.IsNoclipPermitted = false;
                    }
                    if (args.Player.Role is Exiled.API.Features.Roles.FpcRole fpcRole)
                    {
                        fpcRole.IsInvisible = false;
                    }
                    SCProphunt.Instance.PropDictionary.Remove(args.Player.UserId);
                    NetworkServer.Destroy(_foundProp.item.gameObject);
                }
            }
            catch (Exception err)
            {
                if (SCProphunt.Instance.Config.Debug) Log.Error(err);
            }
        }

        // Prop Switching Mechanic
        public void SearchingPickup(SearchingPickupEventArgs args)
        {
            if (SCProphunt.Instance.PropHuntRound == null) return;
            if (args.Player.UserId == null) return;
            if (args.Player.IsNPC) return;

            args.IsAllowed = false;
            if (IsInFreeCam(args.Player)) return;
            if (SCProphunt.Instance.PropHuntRound.PropHuntTeam.ContainsKey(args.Player.UserId))
            {
                if (SCProphunt.Instance.PropHuntRound.PropHuntTeam[args.Player.UserId] == "prop")
                {
                    if (SCProphunt.Instance.Config.ProhibitedPropTypes.Contains(args.Pickup.Type) || args.Pickup.Type == ItemType.Coin)
                    {
                        long CurrentTime = (long)DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1)).TotalMilliseconds;
                        if (!SCProphunt.Instance.PropHuntRound.DeniedPropPlayers.ContainsKey(args.Player.UserId))
                        {
                            SCProphunt.Instance.PropHuntRound.DeniedPropPlayers.Add(args.Player.UserId, CurrentTime);
                        }
                    } else
                    {
                        Props.SwitchToProp(args.Player, args.Pickup.Type);
                    }
                }
            }
        }

        // Prevent Hunters from dropping items and Props from dropping Special Keybinds
        public void DroppingAmmo(DroppingAmmoEventArgs args)
        {
            if (SCProphunt.Instance.PropHuntRound == null) return;
            if (args.Player.UserId == null) return;
            if (args.Player.IsNPC) return;
            args.IsAllowed = false;
        }
        public void DroppingItem(DroppingItemEventArgs args)
        {
            if (SCProphunt.Instance.PropHuntRound == null) return;
            if (args.Player.UserId == null) return;
            if (args.Player.IsNPC) return;
            args.IsAllowed = false;
        }

        // Rotation lock for props
        public void TogglingNoClip(TogglingNoClipEventArgs args)
        {
            if (SCProphunt.Instance.PropHuntRound == null) return;
            if (args.Player.UserId == null) return;
            if (args.Player.IsNPC) return;

            if (IsInFreeCam(args.Player)) return;

            if (SCProphunt.Instance.PropHuntRound.PropHuntTeam.ContainsKey(args.Player.UserId))
            {
                if (SCProphunt.Instance.PropHuntRound.PropHuntTeam[args.Player.UserId] == "prop" && SCProphunt.Instance.PropDictionary.TryGetValue(args.Player.UserId, out PropItemComponent propItem))
                {
                    propItem.rotationLock = !propItem.rotationLock;
                }
            }
        }

        // Calculating hits for props
        public void Shooting(ShootingEventArgs args)
        {
            if (SCProphunt.Instance.PropHuntRound == null) return;
            if (SCProphunt.Instance.PropHuntRound.StillInLobby) return;
            if (args.Player.UserId == null) return;
            if (args.Player.IsNPC) return;

            // Check what's the player shooting at with a raycast
            Physics.Raycast(args.Player.CameraTransform.position, args.Player.CameraTransform.forward, out RaycastHit raycastHit, 70f, ~(1 << 13 | 1 << 16));

            // Return if the raycast doesn't hit anything (If the collider is null)
            if (raycastHit.collider is null)
                return;

            // Get the GameObject associated to the raycast
            ItemPickupBase itemPickup = raycastHit.transform.gameObject.GetComponentInParent<ItemPickupBase>();
            if (itemPickup != null)
            {
                long CurrentTime = (long)DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1)).TotalMilliseconds;
                Item hitItem = Item.Get(itemPickup.NetworkInfo.Serial);
                if (raycastHit.transform.gameObject.TryGetComponent<PropItemComponent>(out PropItemComponent propItemComponent))
                {
                    Player hitPlayer = Player.Get(propItemComponent.ownerUserId);
                    if (hitPlayer == null) return;
                    args.Player.ShowHitMarker(1f);
                    if (!hitPlayer.IsGodModeEnabled) hitPlayer.Health -= 5; // Base Damage for any gun
                    if (hitPlayer.Health < 1) {
                        propItemComponent.isFreeCam = false;
                        hitPlayer.IsNoclipEnabled = false;
                        hitPlayer.IsNoclipPermitted = false;
                        if (hitPlayer.Role is Exiled.API.Features.Roles.FpcRole hitFpcRole)
                            hitFpcRole.IsInvisible = false;
                        if (!SCProphunt.Instance.PropHuntRound.KilledPlayers.Contains(hitPlayer.UserId))
                            SCProphunt.Instance.PropHuntRound.KilledPlayers.Add(hitPlayer.UserId);
                        args.Player.Health += SCProphunt.Instance.Config.PropKillHP;
                        string killMsg = Game.ProcessTranslationKillfeed(SCProphunt.Instance.Config.PluginTranslations.killfeed_found_player, hitPlayer, args.Player);
                        SCProphunt.Instance.PropHuntRound.KillFeed[killMsg] = CurrentTime;
                        hitPlayer.Kill(killMsg);
                    }
                } else
                {
                    if (!args.Player.IsGodModeEnabled) args.Player.Health -= 5; // Base Damage for Missing
                    if (args.Player.Health < 1) {
                        if (!SCProphunt.Instance.PropHuntRound.KilledPlayers.Contains(args.Player.UserId))
                            SCProphunt.Instance.PropHuntRound.KilledPlayers.Add(args.Player.UserId);
                        string missMsg = Game.ProcessTranslationKillfeed(SCProphunt.Instance.Config.PluginTranslations.killfeed_cant_find, args.Player);
                        SCProphunt.Instance.PropHuntRound.KillFeed[missMsg] = CurrentTime;
                        args.Player.Kill(missMsg);
                    }
                }
            }
        }

        // Replace the grenade with a coin when hunter throws it
        public void Left(LeftEventArgs args)
        {
            if (SCProphunt.Instance.PropHuntRound == null) return;
            if (args.Player.UserId == null) return;
            if (args.Player.IsNPC) return;

            try
            {
                // Remove from game
                if (SCProphunt.Instance.PropHuntRound.PropHuntTeam.ContainsKey(args.Player.UserId))
                {
                    long CurrentTime = (long)DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1)).TotalMilliseconds;
                    SCProphunt.Instance.PropHuntRound.KillFeed.Add(Game.ProcessTranslationKillfeed(SCProphunt.Instance.Config.PluginTranslations.killfeed_disconnect, args.Player), CurrentTime);
                    SCProphunt.Instance.PropHuntRound.PropHuntTeam.Remove(args.Player.UserId);
                }

                // Remove any props
                if (SCProphunt.Instance.PropDictionary.TryGetValue(args.Player.UserId, out PropItemComponent _foundProp))
                {
                    if (_foundProp.isFreeCam)
                    {
                        args.Player.IsNoclipEnabled = false;
                        args.Player.IsNoclipPermitted = false;
                    }
                    if (args.Player.Role is Exiled.API.Features.Roles.FpcRole fpcRole)
                    {
                        fpcRole.IsInvisible = false;
                    }
                    SCProphunt.Instance.PropDictionary.Remove(args.Player.UserId);
                    NetworkServer.Destroy(_foundProp.item.gameObject);
                }
            }
            catch (Exception err)
            {
                if (SCProphunt.Instance.Config.Debug) Log.Error(err);
            }
        }

        // Prevent players from holding coins during the event + Handle Prop Taunting
        public void ChangingItem(ChangingItemEventArgs args)
        {
            if (SCProphunt.Instance.PropHuntRound == null) return;
            if (args.Player.UserId == null) return;
            if (args.Player.IsNPC) return;
            if (args.Item == null) return;

            try
            {
                if (SCProphunt.Instance.PropHuntRound.StillInLobby) {
                    long CurrentTime = (long)DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1)).TotalMilliseconds;
                    if (CurrentTime < SCProphunt.Instance.PropHuntRound.VotingTimeFinish)
                    {
                        // Voting
                        if (args.Item.Type == ItemType.KeycardScientist)
                        {
                            // Light Containment
                            if (!SCProphunt.Instance.PropHuntRound.MapChoice.Keys.Contains(args.Player.UserId))
                            {
                                SCProphunt.Instance.PropHuntRound.MapChoice.Add(args.Player.UserId, ZoneType.LightContainment);
                            } else
                            {
                                SCProphunt.Instance.PropHuntRound.MapChoice[args.Player.UserId] = ZoneType.LightContainment;
                            }
                        }
                        if (args.Item.Type == ItemType.KeycardResearchCoordinator)
                        {
                            // Entrance Zone
                            if (!SCProphunt.Instance.PropHuntRound.MapChoice.Keys.Contains(args.Player.UserId))
                            {
                                SCProphunt.Instance.PropHuntRound.MapChoice.Add(args.Player.UserId, ZoneType.Entrance);
                            }
                            else
                            {
                                SCProphunt.Instance.PropHuntRound.MapChoice[args.Player.UserId] = ZoneType.Entrance;
                            }
                        }
                    }
                } else
                {
                    // Prevent Coins from being held
                    if (args.Item.Type == ItemType.Coin)
                    {
                        args.IsAllowed = false;
                    }
                    else
                    {
                        if (SCProphunt.Instance.PropHuntRound.PropHuntTeam.TryGetValue(args.Player.UserId, out string playerTeam))
                        {
                            if (playerTeam == "prop")
                            {
                                // PROPS CANNOT HOLD ITEMS
                                args.IsAllowed = false;

                                // Props can only use skills after Hunters are released
                                if (SCProphunt.Instance.PropHuntRound.HuntersReleased)
                                {
                                    // Taunt - PROP ONLY
                                    if (args.Item.Type == ItemType.GrenadeFlash)
                                    {
                                        Props.Taunt(args.Player);
                                    }
                                    // Free Cam - PROP ONLY
                                    else if (args.Item.Type == ItemType.GrenadeHE)
                                    {
                                        Props.ToggleFreeCam(args.Player);
                                    }
                                }
                            }
                            if (playerTeam == "hunter")
                            {
                                // PREVENTS PLAYERS FROM BLOWING THEMSELVES UP PRE-GAME
                                if (!SCProphunt.Instance.PropHuntRound.HuntersReleased)
                                {
                                    args.IsAllowed = false;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception err)
            {
                if (SCProphunt.Instance.Config.Debug) Log.Error(err);
            }
        }


        // Props wont trigger Teslas in Heavy
        public void TriggeringTesla(TriggeringTeslaEventArgs args)
        {
            if (SCProphunt.Instance.PropHuntRound == null) return;
            if (args.Player.IsNPC || args.Player.UserId == null) {
                args.IsAllowed = false;
                return;
            }

            if (SCProphunt.Instance.PropHuntRound.PropHuntTeam.Keys.Contains(args.Player.UserId))
            {
                if (SCProphunt.Instance.PropHuntRound.PropHuntTeam[args.Player.UserId] == "prop")
                {
                    args.IsAllowed = false;
                }
            }
        }

        // Ghost player is invincible during Free Cam (damage only comes from hits on the locked prop)
        public void Hurting(HurtingEventArgs args)
        {
            if (IsInFreeCam(args.Player))
            {
                args.IsAllowed = false;
            }
        }

        // Ghost player cannot interact with doors, elevators, or lockers during Free Cam
        public void InteractingDoor(InteractingDoorEventArgs args)
        {
            if (IsInFreeCam(args.Player))
            {
                args.CanInteract = false;
                args.IsAllowed = false;
                return;
            }

            if (SCProphunt.Instance.PropHuntRound != null
                && !SCProphunt.Instance.PropHuntRound.StillInLobby
                && !SCProphunt.Instance.PropHuntRound.HuntersReleased
                && args.Player != null
                && args.Player.UserId != null
                && SCProphunt.Instance.PropHuntRound.PropHuntTeam.TryGetValue(args.Player.UserId, out string team)
                && team == "hunter")
            {
                args.CanInteract = false;
                args.IsAllowed = false;
            }
        }

        public void InteractingElevator(InteractingElevatorEventArgs args)
        {
            if (IsInFreeCam(args.Player))
            {
                args.IsAllowed = false;
            }
        }

        public void InteractingLocker(InteractingLockerEventArgs args)
        {
            if (IsInFreeCam(args.Player))
            {
                args.IsAllowed = false;
            }
        }

        // Allow HE grenades to damage locked props while their owner is in Free Cam
        public void ExplodingGrenade(ExplodingGrenadeEventArgs args)
        {
            if (SCProphunt.Instance.PropHuntRound == null) return;
            if (args.ExplosionType != ExplosionType.Grenade) return;

            const float maxRadius = 7f;
            long currentTime = (long)DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1)).TotalMilliseconds;

            foreach (PropItemComponent propItem in SCProphunt.Instance.PropDictionary.Values.ToList())
            {
                if (propItem == null || !propItem.isFreeCam || propItem.item == null) continue;

                float dist = Vector3.Distance(args.Position, propItem.lockedPropPos);
                if (dist > maxRadius) continue;

                Player hitPlayer = Player.Get(propItem.ownerUserId);
                if (hitPlayer == null || hitPlayer.IsGodModeEnabled) continue;

                float damage = Mathf.Lerp(150f, 15f, dist / maxRadius);
                args.Player?.ShowHitMarker(1f);
                hitPlayer.Health -= damage;

                if (hitPlayer.Health < 1f)
                {
                    propItem.isFreeCam = false;
                    hitPlayer.IsNoclipEnabled = false;
                    hitPlayer.IsNoclipPermitted = false;
                    if (hitPlayer.Role is Exiled.API.Features.Roles.FpcRole hitFpcRole)
                        hitFpcRole.IsInvisible = false;
                    SCProphunt.Instance.PropHuntRound.KilledPlayers.Add(hitPlayer.UserId);
                    if (args.Player != null)
                    {
                        args.Player.Health += SCProphunt.Instance.Config.PropKillHP;
                    }
                    string killMessage = args.Player != null
                        ? Game.ProcessTranslationKillfeed(SCProphunt.Instance.Config.PluginTranslations.killfeed_found_player, hitPlayer, args.Player)
                        : Game.ProcessTranslationKillfeed(SCProphunt.Instance.Config.PluginTranslations.killfeed_death, hitPlayer);
                    SCProphunt.Instance.PropHuntRound.KillFeed.Add(killMessage, currentTime);
                    hitPlayer.Kill(killMessage);
                }
            }
        }
    }
}
