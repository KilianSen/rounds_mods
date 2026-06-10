using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ModdingUtils.Utils;

namespace CursedTrades
{
    /// <summary>Throw EVERY player's deck into one pile, shuffle, and deal them all back at random.</summary>
    public class Tableflip : CursedCardBase
    {
        public override string Title => "Tableflip";
        public override string Blurb => "Throw EVERY player's deck into one pile, shuffle, and deal them all back at random.";
        public override CardThemeColor.CardThemeColorType Theme => CardThemeColor.CardThemeColorType.MagicPink;
        public override CardInfo.Rarity Rarity => CardInfo.Rarity.Rare;

        public override IEnumerator Execute(Player picker)
        {
            yield return new WaitForSecondsRealtime(0.1f);

            var players = DeckUtils.Everyone();
            if (players.Count == 0) yield break;

            var pool = new List<CardInfo>();
            foreach (var p in players)
            {
                var removed = Cards.instance.RemoveAllCardsFromPlayer(p, true);
                if (removed != null) pool.AddRange(removed);
            }

            DeckUtils.Shuffle(pool);

            for (int i = 0; i < pool.Count; i++)
            {
                var target = players[i % players.Count];
                DeckUtils.Give(target, pool[i]);
                yield return new WaitForSecondsRealtime(0.03f);
            }

            yield break;
        }
    }

    /// <summary>Every player (including you) loses 2 random cards.</summary>
    public class SpringCleaning : CursedCardBase
    {
        public override string Title => "Spring Cleaning";
        public override string Blurb => "Every player (including you) loses 2 random cards.";
        public override CardThemeColor.CardThemeColorType Theme => CardThemeColor.CardThemeColorType.MagicPink;
        public override CardInfo.Rarity Rarity => CardInfo.Rarity.Uncommon;

        public override IEnumerator Execute(Player picker)
        {
            yield return new WaitForSecondsRealtime(0.1f);

            foreach (var p in DeckUtils.Everyone())
            {
                for (int k = 0; k < 2; k++)
                {
                    DeckUtils.TakeRandom(p);
                }
                yield return new WaitForSecondsRealtime(0.03f);
            }

            yield break;
        }
    }

    /// <summary>Every player's whole deck slides to the next player.</summary>
    public class MusicalChairs : CursedCardBase
    {
        public override string Title => "Musical Chairs";
        public override string Blurb => "Every player's whole deck slides to the next player.";
        public override CardThemeColor.CardThemeColorType Theme => CardThemeColor.CardThemeColorType.MagicPink;
        public override CardInfo.Rarity Rarity => CardInfo.Rarity.Uncommon;

        public override IEnumerator Execute(Player picker)
        {
            yield return new WaitForSecondsRealtime(0.1f);

            var players = DeckUtils.Everyone();
            int n = players.Count;
            if (n < 2) yield break;

            var decks = new List<CardInfo[]>();
            foreach (var p in players)
            {
                decks.Add(Cards.instance.RemoveAllCardsFromPlayer(p, true) ?? new CardInfo[0]);
            }

            for (int i = 0; i < n; i++)
            {
                var target = players[(i + 1) % n];
                foreach (var card in decks[i])
                {
                    DeckUtils.Give(target, card);
                }
                yield return new WaitForSecondsRealtime(0.03f);
            }

            yield break;
        }
    }
}
