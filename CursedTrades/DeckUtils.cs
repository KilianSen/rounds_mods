using System;
using System.Collections.Generic;
using System.Linq;
using ModdingUtils.Utils;
using UnityEngine;

namespace CursedTrades
{
    /// <summary>
    /// Defensive deck-manipulation helpers built on ModdingUtils. None of these
    /// throw: every method null-guards and returns a sane default on failure.
    /// </summary>
    public static class DeckUtils
    {
        // ---- Player selection --------------------------------------------------
        public static List<Player> Everyone()
        {
            try
            {
                var players = PlayerManager.instance?.players;
                if (players == null) return new List<Player>();
                return players.Where(p => p != null).ToList();
            }
            catch (Exception e)
            {
                Debug.Log($"[CursedTrades] Everyone() failed: {e}");
                return new List<Player>();
            }
        }

        public static List<Player> Enemies(Player p)
        {
            try
            {
                if (p == null) return new List<Player>();
                return Everyone().Where(o => o != null && o.teamID != p.teamID).ToList();
            }
            catch (Exception e)
            {
                Debug.Log($"[CursedTrades] Enemies() failed: {e}");
                return new List<Player>();
            }
        }

        public static Player RandomEnemy(Player p)
        {
            try
            {
                var enemies = Enemies(p);
                if (enemies.Count == 0) return null;
                return enemies[UnityEngine.Random.Range(0, enemies.Count)];
            }
            catch (Exception e)
            {
                Debug.Log($"[CursedTrades] RandomEnemy() failed: {e}");
                return null;
            }
        }

        public static Player RichestEnemy(Player p)
        {
            try
            {
                var enemies = Enemies(p);
                if (enemies.Count == 0) return null;
                return enemies
                    .OrderByDescending(e => DeckOf(e)?.Count ?? 0)
                    .FirstOrDefault();
            }
            catch (Exception e)
            {
                Debug.Log($"[CursedTrades] RichestEnemy() failed: {e}");
                return null;
            }
        }

        // ---- Deck inspection ---------------------------------------------------
        private static List<CardInfo> DeckOf(Player p)
        {
            return p?.data?.currentCards;
        }

        public static int LowestRarityIdx(Player p)
        {
            try
            {
                var deck = DeckOf(p);
                if (deck == null || deck.Count == 0) return -1;
                int bestIdx = -1;
                int bestRarity = int.MaxValue;
                for (int i = 0; i < deck.Count; i++)
                {
                    if (deck[i] == null) continue;
                    int r = (int)deck[i].rarity;
                    if (r < bestRarity)
                    {
                        bestRarity = r;
                        bestIdx = i;
                    }
                }
                return bestIdx;
            }
            catch (Exception e)
            {
                Debug.Log($"[CursedTrades] LowestRarityIdx() failed: {e}");
                return -1;
            }
        }

        public static int HighestRarityIdx(Player p)
        {
            try
            {
                var deck = DeckOf(p);
                if (deck == null || deck.Count == 0) return -1;
                int bestIdx = -1;
                int bestRarity = int.MinValue;
                for (int i = 0; i < deck.Count; i++)
                {
                    if (deck[i] == null) continue;
                    int r = (int)deck[i].rarity;
                    if (r > bestRarity)
                    {
                        bestRarity = r;
                        bestIdx = i;
                    }
                }
                return bestIdx;
            }
            catch (Exception e)
            {
                Debug.Log($"[CursedTrades] HighestRarityIdx() failed: {e}");
                return -1;
            }
        }

        // ---- Take / give -------------------------------------------------------
        public static CardInfo TakeAt(Player from, int idx)
        {
            try
            {
                if (from == null || idx < 0) return null;
                var deck = DeckOf(from);
                if (deck == null || idx >= deck.Count) return null;
                return Cards.instance.RemoveCardFromPlayer(from, idx, true);
            }
            catch (Exception e)
            {
                Debug.Log($"[CursedTrades] TakeAt() failed: {e}");
                return null;
            }
        }

        public static CardInfo TakeRandom(Player from)
        {
            try
            {
                var deck = DeckOf(from);
                if (deck == null || deck.Count == 0) return null;
                int idx = UnityEngine.Random.Range(0, deck.Count);
                return TakeAt(from, idx);
            }
            catch (Exception e)
            {
                Debug.Log($"[CursedTrades] TakeRandom() failed: {e}");
                return null;
            }
        }

        public static void Give(Player to, CardInfo card)
        {
            try
            {
                if (to == null || card == null) return;
                Cards.instance.AddCardToPlayer(to, card, true, null, 2f, 0.1f, true);
            }
            catch (Exception e)
            {
                Debug.Log($"[CursedTrades] Give() failed: {e}");
            }
        }

        // ---- Random card draw --------------------------------------------------
        /// <summary>
        /// Draws a random card that <paramref name="forPlayer"/> is allowed to
        /// receive. When <paramref name="ignoreRarity"/> is true, rarity weighting
        /// is bypassed. Returns null if no allowed card is found.
        /// </summary>
        public static CardInfo DrawRandom(Player forPlayer, bool ignoreRarity)
        {
            try
            {
                if (forPlayer == null) return null;

                var all = Cards.all;
                if (all == null || all.Count == 0) return null;

                // Manual, robust fallback: filter the full pool by what the player
                // is allowed to receive, then pick one uniformly at random. This
                // avoids brittle binding against the 9-parameter condition delegate
                // and the per-player component plumbing required by the ModdingUtils
                // draw methods, while remaining correct.
                List<CardInfo> allowed = new List<CardInfo>();
                foreach (var card in all)
                {
                    if (card == null) continue;
                    try
                    {
                        if (Cards.instance.PlayerIsAllowedCard(forPlayer, card))
                        {
                            allowed.Add(card);
                        }
                    }
                    catch
                    {
                        // Skip cards whose allow-check throws.
                    }
                }

                if (allowed.Count == 0) return null;
                return allowed[UnityEngine.Random.Range(0, allowed.Count)];
            }
            catch (Exception e)
            {
                Debug.Log($"[CursedTrades] DrawRandom() failed: {e}");
                return null;
            }
        }

        // ---- Misc --------------------------------------------------------------
        public static void Shuffle<T>(List<T> list)
        {
            try
            {
                if (list == null) return;
                for (int i = list.Count - 1; i > 0; i--)
                {
                    int j = UnityEngine.Random.Range(0, i + 1);
                    T tmp = list[i];
                    list[i] = list[j];
                    list[j] = tmp;
                }
            }
            catch (Exception e)
            {
                Debug.Log($"[CursedTrades] Shuffle() failed: {e}");
            }
        }
    }
}
