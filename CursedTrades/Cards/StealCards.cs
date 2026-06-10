using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace CursedTrades
{
    /// <summary>Steal the weakest card from the enemy holding the most cards.</summary>
    public class Pickpocket : CursedCardBase
    {
        public override string Title => "Pickpocket";
        public override string Blurb => "Steal the weakest card from the enemy holding the most cards.";
        public override CardThemeColor.CardThemeColorType Theme => CardThemeColor.CardThemeColorType.DefensiveBlue;
        public override CardInfo.Rarity Rarity => CardInfo.Rarity.Uncommon;

        public override IEnumerator Execute(Player picker)
        {
            yield return new WaitForSecondsRealtime(0.1f);

            var target = DeckUtils.RichestEnemy(picker);
            if (target == null) yield break;

            int idx = DeckUtils.LowestRarityIdx(target);
            if (idx < 0) yield break;

            var card = DeckUtils.TakeAt(target, idx);
            if (card != null) DeckUtils.Give(picker, card);

            yield break;
        }
    }

    /// <summary>Steal a random card from a random enemy.</summary>
    public class Mugging : CursedCardBase
    {
        public override string Title => "Mugging";
        public override string Blurb => "Steal a random card from a random enemy.";
        public override CardThemeColor.CardThemeColorType Theme => CardThemeColor.CardThemeColorType.EvilPurple;
        public override CardInfo.Rarity Rarity => CardInfo.Rarity.Common;

        public override IEnumerator Execute(Player picker)
        {
            yield return new WaitForSecondsRealtime(0.1f);

            var target = DeckUtils.RandomEnemy(picker);
            if (target == null) yield break;

            var card = DeckUtils.TakeRandom(target);
            if (card != null) DeckUtils.Give(picker, card);

            yield break;
        }
    }

    /// <summary>Steal one random card from EVERY enemy.</summary>
    public class Heist : CursedCardBase
    {
        public override string Title => "Heist";
        public override string Blurb => "Steal one random card from EVERY enemy.";
        public override CardThemeColor.CardThemeColorType Theme => CardThemeColor.CardThemeColorType.EvilPurple;
        public override CardInfo.Rarity Rarity => CardInfo.Rarity.Rare;

        public override IEnumerator Execute(Player picker)
        {
            yield return new WaitForSecondsRealtime(0.1f);

            foreach (var e in DeckUtils.Enemies(picker))
            {
                var card = DeckUtils.TakeRandom(e);
                if (card != null) DeckUtils.Give(picker, card);
                yield return new WaitForSecondsRealtime(0.05f);
            }

            yield break;
        }
    }
}
