using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Warcrimes
{
    /// <summary>
    /// Player-targeting and card-identification helpers shared by all Warcrimes cards.
    ///
    /// IMPORTANT for randomness: anything random (RandomEnemy etc.) must only be
    /// decided ONCE, on the master client, and then communicated via NetFx —
    /// never roll dice on every client independently.
    /// </summary>
    public static class TargetUtils
    {
        /// <summary>All players currently in the game (may include dead ones).</summary>
        public static List<Player> AllPlayers =>
            PlayerManager.instance != null ? PlayerManager.instance.players : new List<Player>();

        /// <summary>Find a player by its playerID, or null.</summary>
        public static Player GetPlayerByID(int playerID)
        {
            return AllPlayers.FirstOrDefault(p => p != null && p.playerID == playerID);
        }

        /// <summary>The player controlled by THIS machine (data.view.IsMine), or null.</summary>
        public static Player LocalPlayer()
        {
            return AllPlayers.FirstOrDefault(p =>
                p != null && p.data != null && p.data.view != null && p.data.view.IsMine);
        }

        /// <summary>All players on a different team than <paramref name="player"/>.</summary>
        public static List<Player> Enemies(Player player)
        {
            if (player == null)
            {
                return new List<Player>();
            }
            return AllPlayers.Where(p => p != null && p.teamID != player.teamID).ToList();
        }

        /// <summary>Enemies of <paramref name="player"/> that are not currently dead.</summary>
        public static List<Player> AliveEnemies(Player player)
        {
            return Enemies(player).Where(p => p.data != null && !p.data.dead).ToList();
        }

        /// <summary>
        /// One uniformly random enemy of <paramref name="player"/> (prefers alive
        /// enemies, falls back to any enemy). Null if there are none.
        /// MASTER-CLIENT ONLY — the result must be synced via NetFx.
        /// </summary>
        public static Player RandomEnemy(Player player)
        {
            List<Player> pool = AliveEnemies(player);
            if (pool.Count == 0)
            {
                pool = Enemies(player);
            }
            if (pool.Count == 0)
            {
                return null;
            }
            return pool[Random.Range(0, pool.Count)];
        }

        /// <summary>
        /// The mod a card came from, as registered with UnboundLib (the CustomCard
        /// GetModName() value, e.g. "Warcrimes"; vanilla cards report "Vanilla").
        /// Resolved via UnboundLib.Utils.CardManager.cards[*].category, matching the
        /// CardInfo directly or through CardInfo.sourceCard (held copies of a card
        /// point back at the registered prefab via sourceCard). Returns null when
        /// the card cannot be matched — callers should treat null as "unknown mod".
        /// </summary>
        public static string GetCardModName(CardInfo card)
        {
            if (card == null)
            {
                return null;
            }
            foreach (UnboundLib.Utils.Card entry in UnboundLib.Utils.CardManager.cards.Values)
            {
                if (entry == null || entry.cardInfo == null)
                {
                    continue;
                }
                if (entry.cardInfo == card
                    || (card.sourceCard != null && entry.cardInfo == card.sourceCard)
                    || (entry.cardInfo.sourceCard != null && entry.cardInfo.sourceCard == card))
                {
                    return entry.category;
                }
            }
            return null;
        }
    }
}
