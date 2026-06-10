using System;
using System.Collections.Generic;
using System.Linq;
using UnboundLib;
using UnboundLib.Networking;
using UnityEngine;

namespace Warcrimes
{
    // ------------------------------------------------------------------------
    // Embargo — bans a random card mod (category) for everyone except the picker.
    // ------------------------------------------------------------------------

    public class ModBan : TriggerCardBase
    {
        public override string Title => "Embargo";
        public override string Blurb => "Picks a random card mod. Your opponents can never draw cards from it again.";
        public override CardThemeColor.CardThemeColorType Theme => CardThemeColor.CardThemeColorType.TechWhite;
        public override CardInfo.Rarity Rarity => CardInfo.Rarity.Rare;

        /// <summary>Active bans: (banned mod category, teamID of the picker who is exempt).</summary>
        private static readonly List<(string category, int pickerTeamID)> bans = new List<(string, int)>();

        private static bool validatorRegistered;

        public override void OnAddCard(Player player, Gun gun, GunAmmo gunAmmo, CharacterData data, HealthHandler health, Gravity gravity, Block block, CharacterStatModifiers statModifiers)
        {
            // Master-only: the random roll must happen exactly once, then be synced.
            if (!Photon.Pun.PhotonNetwork.IsMasterClient)
            {
                return;
            }

            // Distinct mod names from UnboundLib's card registry ("Vanilla" included —
            // banning the base game is hilarious and allowed).
            List<string> categories = UnboundLib.Utils.CardManager.cards.Values
                .Where(c => c != null && !string.IsNullOrEmpty(c.category))
                .Select(c => c.category)
                .Distinct()
                .ToList();
            if (categories.Count == 0 || player == null)
            {
                return;
            }

            string bannedCategory = categories[UnityEngine.Random.Range(0, categories.Count)];
            NetworkingManager.RPC(typeof(ModBan), nameof(RPCA_Ban), bannedCategory, player.teamID);
        }

        [UnboundRPC]
        public static void RPCA_Ban(string category, int pickerTeamID)
        {
            bans.Add((category, pickerTeamID));
            Debug.Log($"[Warcrimes] Embargo: mod '{category}' is now banned for everyone except team {pickerTeamID}.");

            if (!validatorRegistered)
            {
                validatorRegistered = true;
                ModdingUtils.Utils.Cards.instance.AddCardValidationFunction((p, c) =>
                {
                    foreach (var b in bans)
                    {
                        if (p != null && p.teamID != b.Item2 && TargetUtils.GetCardModName(c) == b.Item1)
                        {
                            return false;
                        }
                    }
                    return true;
                });
            }
        }

        public override void OnRemoveCard(Player player, Gun gun, GunAmmo gunAmmo, CharacterData data, HealthHandler health, Gravity gravity, Block block, CharacterStatModifiers statModifiers)
        {
            // Permanent — the embargo outlives the card.
        }
    }

    // ------------------------------------------------------------------------
    // Fatal Attraction — opponents of any picker are permanently pulled toward
    // each other.
    // ------------------------------------------------------------------------

    public class FatalAttraction : TriggerCardBase
    {
        public override string Title => "Fatal Attraction";
        public override string Blurb => "Your opponents permanently attract each other. You are unaffected.";
        public override CardThemeColor.CardThemeColorType Theme => CardThemeColor.CardThemeColorType.MagicPink;
        public override CardInfo.Rarity Rarity => CardInfo.Rarity.Rare;

        /// <summary>teamIDs of everyone who picked this card (their teams are exempt).</summary>
        internal static readonly HashSet<int> attractorPickers = new HashSet<int>();

        private static bool driverAttached;

        public override void OnAddCard(Player player, Gun gun, GunAmmo gunAmmo, CharacterData data, HealthHandler health, Gravity gravity, Block block, CharacterStatModifiers statModifiers)
        {
            // Deterministic — runs unconditionally on every client, all clients end up
            // with the same picker set, and physics authority is gated per-player in
            // the driver (data.view.IsMine), so no RPC is needed.
            if (player == null)
            {
                return;
            }
            attractorPickers.Add(player.teamID);

            if (!driverAttached && Host != null)
            {
                Host.gameObject.AddComponent<AttractionDriver>();
                driverAttached = true;
            }
        }

        public override void OnRemoveCard(Player player, Gun gun, GunAmmo gunAmmo, CharacterData data, HealthHandler health, Gravity gravity, Block block, CharacterStatModifiers statModifiers)
        {
            // Permanent — "permanently attract".
        }
    }

    /// <summary>
    /// Single driver attached to FxHost. Every FixedUpdate it pulls each player
    /// whose team is NOT among the FatalAttraction pickers toward the nearest
    /// other such player. Force is only applied by the client that owns the
    /// player (data.view.IsMine — the physics authority), so each machine moves
    /// only its own characters and the network stays consistent.
    /// </summary>
    public class AttractionDriver : MonoBehaviour
    {
        // Tunable pull strength. PlayerVelocity.AddForce (default ForceMode2D.Force)
        // divides by mass (~100) and scales by fixedDeltaTime, so 2000f gives a
        // visible but survivable ~20 u/s² acceleration — strong enough to drag
        // opponents together, weak enough to fight against.
        private const float PullForce = 2000f;

        private void FixedUpdate()
        {
            if (FatalAttraction.attractorPickers.Count == 0)
            {
                return;
            }

            // Opponent set: every player whose team has NOT picked the card.
            List<Player> opponents = TargetUtils.AllPlayers
                .Where(p => p != null && p.data != null
                            && !FatalAttraction.attractorPickers.Contains(p.teamID))
                .ToList();
            if (opponents.Count < 2)
            {
                return;
            }

            foreach (Player p in opponents)
            {
                // Only the owning client applies force, and only to living players.
                if (p.data.view == null || !p.data.view.IsMine || p.data.dead || p.data.playerVel == null)
                {
                    continue;
                }

                // Nearest other (living) member of the opponent set.
                Player nearest = null;
                float nearestSqr = float.MaxValue;
                foreach (Player other in opponents)
                {
                    if (other == p || other.data.dead)
                    {
                        continue;
                    }
                    float sqr = (other.transform.position - p.transform.position).sqrMagnitude;
                    if (sqr < nearestSqr)
                    {
                        nearestSqr = sqr;
                        nearest = other;
                    }
                }
                if (nearest == null)
                {
                    continue;
                }

                Vector2 dir = (nearest.transform.position - p.transform.position).normalized;
                p.data.playerVel.AddForce(dir * PullForce);
            }
        }
    }

    // ------------------------------------------------------------------------
    // Bullet Tax — steal 5 max ammo from every opponent.
    // ------------------------------------------------------------------------

    public class BulletTax : TriggerCardBase
    {
        public override string Title => "Bullet Tax";
        public override string Blurb => "Steal 5 max ammo from every opponent.";
        public override CardThemeColor.CardThemeColorType Theme => CardThemeColor.CardThemeColorType.DestructiveRed;
        public override CardInfo.Rarity Rarity => CardInfo.Rarity.Uncommon;

        private const int StealPerEnemy = 5;

        private class StealRecord
        {
            public int pickerPlayerID;
            public List<(int victimPlayerID, int taken)> takes = new List<(int, int)>();
        }

        /// <summary>One record per card application so OnRemoveCard can revert exactly.</summary>
        private static readonly List<StealRecord> records = new List<StealRecord>();

        protected override CardInfoStat[] GetStats()
        {
            return new[]
            {
                new CardInfoStat
                {
                    positive = true,
                    stat = "Max ammo",
                    amount = "+5 per enemy"
                }
            };
        }

        public override void OnAddCard(Player player, Gun gun, GunAmmo gunAmmo, CharacterData data, HealthHandler health, Gravity gravity, Block block, CharacterStatModifiers statModifiers)
        {
            // Pure deterministic stat change — runs unconditionally on EVERY client;
            // each client applies the same math, which is how ROUNDS stats stay in sync.
            if (player == null || gunAmmo == null)
            {
                return;
            }

            var record = new StealRecord { pickerPlayerID = player.playerID };
            int totalStolen = 0;

            foreach (Player enemy in TargetUtils.Enemies(player))
            {
                if (enemy == null || enemy.data == null || enemy.data.weaponHandler == null
                    || enemy.data.weaponHandler.gun == null)
                {
                    continue;
                }
                GunAmmo theirAmmo = enemy.data.weaponHandler.gun.GetComponentInChildren<GunAmmo>(true);
                if (theirAmmo == null)
                {
                    continue;
                }

                int take = Math.Min(StealPerEnemy, theirAmmo.maxAmmo - 1); // never below 1
                if (take <= 0)
                {
                    continue;
                }
                theirAmmo.maxAmmo -= take;
                totalStolen += take;
                record.takes.Add((enemy.playerID, take));
            }

            gunAmmo.maxAmmo += totalStolen;
            records.Add(record);
        }

        public override void OnRemoveCard(Player player, Gun gun, GunAmmo gunAmmo, CharacterData data, HealthHandler health, Gravity gravity, Block block, CharacterStatModifiers statModifiers)
        {
            // Same deterministic logic on every client: revert the most recent
            // application by this picker (LIFO).
            if (player == null)
            {
                return;
            }
            StealRecord record = null;
            for (int i = records.Count - 1; i >= 0; i--)
            {
                if (records[i].pickerPlayerID == player.playerID)
                {
                    record = records[i];
                    records.RemoveAt(i);
                    break;
                }
            }
            if (record == null)
            {
                return;
            }

            int totalReturned = 0;
            foreach (var (victimPlayerID, taken) in record.takes)
            {
                Player victim = TargetUtils.GetPlayerByID(victimPlayerID);
                if (victim == null || victim.data == null || victim.data.weaponHandler == null
                    || victim.data.weaponHandler.gun == null)
                {
                    continue;
                }
                GunAmmo theirAmmo = victim.data.weaponHandler.gun.GetComponentInChildren<GunAmmo>(true);
                if (theirAmmo == null)
                {
                    continue;
                }
                theirAmmo.maxAmmo += taken;
                totalReturned += taken;
            }

            // Take the returned ammo back from the picker, clamped so they keep >= 1
            // even if their max ammo changed in the meantime.
            if (gunAmmo != null)
            {
                gunAmmo.maxAmmo = Math.Max(1, gunAmmo.maxAmmo - totalReturned);
            }
        }
    }
}
