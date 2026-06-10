using System;
using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using UnboundLib.GameModes;
using UnityEngine;

namespace Warcrimes
{
    // ---------------------------------------------------------------------------
    // EXUI — self-curse: every holder gets stunned + silenced for 4s at round start.
    // ---------------------------------------------------------------------------
    public class Exui : TriggerCardBase
    {
        public override string Title => "EXUI";
        public override string Blurb => "You get stunned and silenced for 4 seconds at the start of each round. Why did you pick this?";
        public override CardThemeColor.CardThemeColorType Theme => CardThemeColor.CardThemeColorType.EvilPurple;
        public override CardInfo.Rarity Rarity => CardInfo.Rarity.Common;

        /// <summary>
        /// playerID -> number of EXUI copies held. OnAddCard/OnRemoveCard run on
        /// EVERY client and are deterministic, so updating this UNCONDITIONALLY
        /// keeps every client's registry in sync (no master gating needed; each
        /// client must know the holders to run the stun locally at round start).
        /// </summary>
        private static readonly Dictionary<int, int> holders = new Dictionary<int, int>();

        private static bool hookRegistered;

        public override void OnAddCard(Player player, Gun gun, GunAmmo gunAmmo, CharacterData data, HealthHandler health, Gravity gravity, Block block, CharacterStatModifiers statModifiers)
        {
            EnsureHook();
            if (player == null)
            {
                return;
            }
            holders.TryGetValue(player.playerID, out int count);
            holders[player.playerID] = count + 1;
        }

        public override void OnRemoveCard(Player player, Gun gun, GunAmmo gunAmmo, CharacterData data, HealthHandler health, Gravity gravity, Block block, CharacterStatModifiers statModifiers)
        {
            if (player == null)
            {
                return;
            }
            if (holders.TryGetValue(player.playerID, out int count))
            {
                if (count <= 1)
                {
                    holders.Remove(player.playerID);
                }
                else
                {
                    holders[player.playerID] = count - 1;
                }
            }
        }

        private static void EnsureHook()
        {
            if (hookRegistered)
            {
                return;
            }
            hookRegistered = true;
            GameModeManager.AddHook(GameModeHooks.HookRoundStart, OnRoundStart);
        }

        private static IEnumerator OnRoundStart(IGameModeHandler gm)
        {
            // Every client runs this for ALL holders. The stun/silence handlers are
            // plain local components, so applying them everywhere keeps all clients
            // consistent (and the input flags only matter on the owning client).
            foreach (int playerID in new List<int>(holders.Keys))
            {
                Player p = TargetUtils.GetPlayerByID(playerID);
                if (p != null && Host != null)
                {
                    Host.StartCoroutine(StunSilence(p, 4f));
                }
            }
            yield break;
        }

        private static IEnumerator StunSilence(Player p, float secs)
        {
            if (p == null || p.data == null)
            {
                yield break;
            }

            // Verified via reflection over Assembly-CSharp:
            //  - CharacterData has StunHandler stunHandler / SilenceHandler silenceHandler.
            //  - StunHandler.AddStun(float) sets CharacterData.stunTime; the handler's
            //    Update counts it down and StartStun/StopStun toggle
            //    GeneralInput.stunnedInput + CharacterData.isStunned for us.
            //  - SilenceHandler.RPCA_AddSilence(float) is, despite the name, a plain
            //    local method: it sets CharacterData.silenceTime and StartSilence
            //    toggles GeneralInput.silencedInput + CharacterData.isSilenced.
            // These are self-timed, so when both exist we fire-and-forget.
            bool handled = false;
            if (p.data.stunHandler != null)
            {
                p.data.stunHandler.AddStun(secs);
                handled = true;
            }
            if (p.data.silenceHandler != null)
            {
                p.data.silenceHandler.RPCA_AddSilence(secs);
                handled = true;
            }
            if (handled)
            {
                yield break;
            }

            // Fallback (handlers missing): hold the raw input flags ourselves.
            // GeneralInput.stunnedInput / silencedInput are verified bool fields.
            if (p.data.input == null)
            {
                yield break;
            }
            p.data.input.stunnedInput = true;
            p.data.input.silencedInput = true;
            yield return new WaitForSecondsRealtime(secs);
            if (p != null && p.data != null && p.data.input != null)
            {
                p.data.input.stunnedInput = false;
                p.data.input.silencedInput = false;
            }
        }

        protected override CardInfoStat[] GetStats()
        {
            return new[]
            {
                new CardInfoStat
                {
                    positive = false,
                    stat = "Round start",
                    amount = "4s stun + silence"
                }
            };
        }
    }

    // ---------------------------------------------------------------------------
    // Death Tax — the next player that kills you loses a random card to you.
    // ---------------------------------------------------------------------------
    public class DeathTax : TriggerCardBase
    {
        public override string Title => "Death Tax";
        public override string Blurb => "The next player that kills you loses a random card to you. One charge, rearms each time you pick this.";
        public override CardThemeColor.CardThemeColorType Theme => CardThemeColor.CardThemeColorType.DefensiveBlue;
        public override CardInfo.Rarity Rarity => CardInfo.Rarity.Uncommon;

        /// <summary>
        /// holder playerID -> remaining charges. MASTER-ONLY bookkeeping: the
        /// died-action handler is master-gated and card moves go through
        /// ModdingUtils (which syncs to all clients itself).
        /// </summary>
        private static readonly Dictionary<int, int> charges = new Dictionary<int, int>();

        private static bool hookRegistered;

        public override void OnAddCard(Player player, Gun gun, GunAmmo gunAmmo, CharacterData data, HealthHandler health, Gravity gravity, Block block, CharacterStatModifiers statModifiers)
        {
            EnsureHook();
            if (!PhotonNetwork.IsMasterClient || player == null)
            {
                return;
            }
            charges.TryGetValue(player.playerID, out int count);
            charges[player.playerID] = count + 1;
        }

        public override void OnRemoveCard(Player player, Gun gun, GunAmmo gunAmmo, CharacterData data, HealthHandler health, Gravity gravity, Block block, CharacterStatModifiers statModifiers)
        {
            if (!PhotonNetwork.IsMasterClient || player == null)
            {
                return;
            }
            if (charges.TryGetValue(player.playerID, out int count))
            {
                if (count <= 1)
                {
                    charges.Remove(player.playerID);
                }
                else
                {
                    charges[player.playerID] = count - 1;
                }
            }
        }

        private static void EnsureHook()
        {
            if (hookRegistered)
            {
                return;
            }
            hookRegistered = true;
            // Verified signature: PlayerManager.AddPlayerDiedAction(Action<Player, int>).
            PlayerManager.instance.AddPlayerDiedAction(OnPlayerDied);
        }

        private static void OnPlayerDied(Player deadPlayer, int playersAlive)
        {
            // Authoritative, once-only decision -> master client only.
            if (!PhotonNetwork.IsMasterClient || deadPlayer == null)
            {
                return;
            }
            if (!charges.TryGetValue(deadPlayer.playerID, out int count) || count <= 0)
            {
                return;
            }
            if (Host != null)
            {
                Host.StartCoroutine(StealCard(deadPlayer));
            }
        }

        private static Player FindKiller(Player deadPlayer)
        {
            // Verified via reflection: CharacterData has `Player lastSourceOfDamage`
            // (the player that last damaged this one) — use it as the killer.
            Player killer = deadPlayer.data != null ? deadPlayer.data.lastSourceOfDamage : null;
            if (killer != null && killer != deadPlayer)
            {
                return killer;
            }

            // Fallback (e.g. environmental death with no recorded damage source):
            // blame the nearest living enemy.
            Player nearest = null;
            float best = float.MaxValue;
            foreach (Player enemy in TargetUtils.AliveEnemies(deadPlayer))
            {
                if (enemy == null || enemy.transform == null || deadPlayer.transform == null)
                {
                    continue;
                }
                float dist = Vector2.Distance(enemy.transform.position, deadPlayer.transform.position);
                if (dist < best)
                {
                    best = dist;
                    nearest = enemy;
                }
            }
            return nearest;
        }

        private static IEnumerator StealCard(Player deadPlayer)
        {
            // Editing decks mid-death-resolution is risky — let the dust settle.
            yield return new WaitForSecondsRealtime(0.5f);

            if (deadPlayer == null || deadPlayer.data == null)
            {
                yield break;
            }
            // Re-check the charge (another death may have consumed it meanwhile).
            if (!charges.TryGetValue(deadPlayer.playerID, out int count) || count <= 0)
            {
                yield break;
            }

            Player killer = FindKiller(deadPlayer);
            if (killer == null || killer == deadPlayer
                || killer.data == null || killer.data.currentCards == null
                || killer.data.currentCards.Count == 0)
            {
                // No valid victim of the tax — keep the charge armed.
                yield break;
            }

            // Master-only randomness; ModdingUtils syncs the card moves to everyone.
            int idx = UnityEngine.Random.Range(0, killer.data.currentCards.Count);
            CardInfo card = ModdingUtils.Utils.Cards.instance.RemoveCardFromPlayer(killer, idx, true);
            if (card == null)
            {
                yield break;
            }
            ModdingUtils.Utils.Cards.instance.AddCardToPlayer(deadPlayer, card, true, null, 2f, 0.1f, true);

            // Consume the charge only on a successful steal.
            if (count <= 1)
            {
                charges.Remove(deadPlayer.playerID);
            }
            else
            {
                charges[deadPlayer.playerID] = count - 1;
            }
        }

        protected override CardInfoStat[] GetStats()
        {
            return new[]
            {
                new CardInfoStat
                {
                    positive = true,
                    stat = "On death",
                    amount = "Steal 1 card"
                }
            };
        }
    }

    // ---------------------------------------------------------------------------
    // Flashbang — after you block, a flashbang detonates at the block position.
    // ---------------------------------------------------------------------------
    public class FlashbangBlock : TriggerCardBase
    {
        public override string Title => "Flashbang";
        public override string Blurb => "After you block, a flashbang detonates at the block. Anyone looking at it (including you) gets flashed.";
        public override CardThemeColor.CardThemeColorType Theme => CardThemeColor.CardThemeColorType.FirepowerYellow;
        public override CardInfo.Rarity Rarity => CardInfo.Rarity.Uncommon;

        /// <summary>
        /// playerID -> subscribed BlockAction handlers (one per held copy) so
        /// OnRemoveCard can unsubscribe exactly one.
        /// </summary>
        private static readonly Dictionary<int, List<Action<BlockTrigger.BlockTriggerType>>> handlers =
            new Dictionary<int, List<Action<BlockTrigger.BlockTriggerType>>>();

        public override void OnAddCard(Player player, Gun gun, GunAmmo gunAmmo, CharacterData data, HealthHandler health, Gravity gravity, Block block, CharacterStatModifiers statModifiers)
        {
            // Block events fire on the owning client only -> strictly local gate.
            if (player == null || player.data == null || player.data.view == null
                || !player.data.view.IsMine || block == null)
            {
                return;
            }

            Action<BlockTrigger.BlockTriggerType> handler = triggerType =>
            {
                // Verified enum values: Default, None, ShieldCharge, Echo, Empower.
                // Default is the normal player-initiated block.
                if (triggerType == BlockTrigger.BlockTriggerType.Default && block != null)
                {
                    // blockedAtPos is a Vector3; NetFx.Flashbang takes a Vector2 and
                    // broadcasts to all clients (each self-evaluates aim/intensity).
                    NetFx.Flashbang((Vector2)block.blockedAtPos);
                }
            };
            block.BlockAction += handler;

            if (!handlers.TryGetValue(player.playerID, out List<Action<BlockTrigger.BlockTriggerType>> list))
            {
                list = new List<Action<BlockTrigger.BlockTriggerType>>();
                handlers[player.playerID] = list;
            }
            list.Add(handler);
        }

        public override void OnRemoveCard(Player player, Gun gun, GunAmmo gunAmmo, CharacterData data, HealthHandler health, Gravity gravity, Block block, CharacterStatModifiers statModifiers)
        {
            if (player == null || player.data == null || player.data.view == null
                || !player.data.view.IsMine || block == null)
            {
                return;
            }
            if (!handlers.TryGetValue(player.playerID, out List<Action<BlockTrigger.BlockTriggerType>> list)
                || list.Count == 0)
            {
                return;
            }
            Action<BlockTrigger.BlockTriggerType> handler = list[list.Count - 1];
            list.RemoveAt(list.Count - 1);
            block.BlockAction -= handler;
            if (list.Count == 0)
            {
                handlers.Remove(player.playerID);
            }
        }

        protected override CardInfoStat[] GetStats()
        {
            return new[]
            {
                new CardInfoStat
                {
                    positive = true,
                    stat = "On block",
                    amount = "Flashbang"
                }
            };
        }
    }
}
