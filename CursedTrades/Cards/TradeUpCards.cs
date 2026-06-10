using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using ModdingUtils.Utils;

namespace CursedTrades
{
    /// <summary>
    /// Sacrifice your weakest card for a random one of strictly higher rarity.
    /// </summary>
    public class Upgrade : CursedCardBase
    {
        public override string Title => "Upgrade";
        public override string Blurb => "Sacrifice your weakest card for a random one of strictly higher rarity.";
        public override CardThemeColor.CardThemeColorType Theme => CardThemeColor.CardThemeColorType.DefensiveBlue;
        public override CardInfo.Rarity Rarity => CardInfo.Rarity.Uncommon;

        public override IEnumerator Execute(Player picker)
        {
            yield return new WaitForSecondsRealtime(0.1f);

            int idx = DeckUtils.LowestRarityIdx(picker);
            if (idx < 0) yield break;

            var removed = picker.data.currentCards[idx];
            if (removed == null) yield break;
            int removedRarity = (int)removed.rarity;

            DeckUtils.TakeAt(picker, idx);

            // Pick a strictly-higher-rarity allowed card.
            var pool = Cards.all
                .Where(c => c != null && (int)c.rarity > removedRarity && Cards.instance.PlayerIsAllowedCard(picker, c))
                .ToList();

            // Nothing higher (already top rarity): fall back to any allowed card so the pick isn't wasted.
            if (pool.Count == 0)
            {
                pool = Cards.all
                    .Where(c => c != null && Cards.instance.PlayerIsAllowedCard(picker, c))
                    .ToList();
            }

            if (pool.Count > 0)
            {
                DeckUtils.Give(picker, pool[UnityEngine.Random.Range(0, pool.Count)]);
            }
        }
    }

    /// <summary>
    /// Sacrifice a random card for a totally random one — junk or godly.
    /// </summary>
    public class Gamble : CursedCardBase
    {
        public override string Title => "Gamble";
        public override string Blurb => "Sacrifice a random card for a totally random one — junk or godly.";
        public override CardThemeColor.CardThemeColorType Theme => CardThemeColor.CardThemeColorType.EvilPurple;
        public override CardInfo.Rarity Rarity => CardInfo.Rarity.Rare;

        public override IEnumerator Execute(Player picker)
        {
            yield return new WaitForSecondsRealtime(0.1f);

            DeckUtils.TakeRandom(picker);

            var c = DeckUtils.DrawRandom(picker, true);
            if (c != null)
            {
                DeckUtils.Give(picker, c);
            }
        }
    }

    /// <summary>
    /// Discard your ENTIRE deck and redraw the same number of random cards.
    /// </summary>
    public class AllIn : CursedCardBase
    {
        public override string Title => "All In";
        public override string Blurb => "Discard your ENTIRE deck and redraw the same number of random cards.";
        public override CardThemeColor.CardThemeColorType Theme => CardThemeColor.CardThemeColorType.EvilPurple;
        public override CardInfo.Rarity Rarity => CardInfo.Rarity.Rare;

        public override IEnumerator Execute(Player picker)
        {
            yield return new WaitForSecondsRealtime(0.1f);

            int count = picker.data.currentCards?.Count ?? 0;
            if (count <= 0) yield break;

            Cards.instance.RemoveAllCardsFromPlayer(picker, true);

            for (int i = 0; i < count; i++)
            {
                var c = DeckUtils.DrawRandom(picker, true);
                if (c != null)
                {
                    DeckUtils.Give(picker, c);
                }
                yield return new WaitForSecondsRealtime(0.05f);
            }
        }
    }
}
