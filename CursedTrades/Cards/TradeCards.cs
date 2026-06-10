using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace CursedTrades
{
    /// <summary>
    /// Give the richest enemy your weakest card; take their strongest in return.
    /// </summary>
    public class FairTrade : CursedCardBase
    {
        public override string Title => "Fair Trade";
        public override string Blurb => "Give the richest enemy your weakest card; take their strongest in return.";
        public override CardThemeColor.CardThemeColorType Theme => CardThemeColor.CardThemeColorType.DefensiveBlue;
        public override CardInfo.Rarity Rarity => CardInfo.Rarity.Uncommon;

        public override IEnumerator Execute(Player picker)
        {
            yield return new WaitForSecondsRealtime(0.1f);

            Player target = DeckUtils.RichestEnemy(picker);
            if (target == null) yield break;

            int myIdx = DeckUtils.LowestRarityIdx(picker);
            int theirIdx = DeckUtils.HighestRarityIdx(target);

            CardInfo mine = myIdx >= 0 ? DeckUtils.TakeAt(picker, myIdx) : null;
            CardInfo theirs = theirIdx >= 0 ? DeckUtils.TakeAt(target, theirIdx) : null;

            if (theirs != null) DeckUtils.Give(picker, theirs);
            if (mine != null) DeckUtils.Give(target, mine);

            yield break;
        }
    }

    /// <summary>
    /// Blindly swap a random card with a random enemy.
    /// </summary>
    public class BadTrade : CursedCardBase
    {
        public override string Title => "Bad Trade";
        public override string Blurb => "Blindly swap a random card with a random enemy.";
        public override CardThemeColor.CardThemeColorType Theme => CardThemeColor.CardThemeColorType.EvilPurple;
        public override CardInfo.Rarity Rarity => CardInfo.Rarity.Common;

        public override IEnumerator Execute(Player picker)
        {
            yield return new WaitForSecondsRealtime(0.1f);

            Player target = DeckUtils.RandomEnemy(picker);
            if (target == null) yield break;

            CardInfo mine = DeckUtils.TakeRandom(picker);
            CardInfo theirs = DeckUtils.TakeRandom(target);

            if (theirs != null) DeckUtils.Give(picker, theirs);
            if (mine != null) DeckUtils.Give(target, mine);

            yield break;
        }
    }

    /// <summary>
    /// Hand your BEST card to a random enemy and take a random one back.
    /// </summary>
    public class HotPotato : CursedCardBase
    {
        public override string Title => "Hot Potato";
        public override string Blurb => "Hand your BEST card to a random enemy and take a random one back.";
        public override CardThemeColor.CardThemeColorType Theme => CardThemeColor.CardThemeColorType.EvilPurple;
        public override CardInfo.Rarity Rarity => CardInfo.Rarity.Uncommon;

        public override IEnumerator Execute(Player picker)
        {
            yield return new WaitForSecondsRealtime(0.1f);

            Player target = DeckUtils.RandomEnemy(picker);
            if (target == null) yield break;

            int myIdx = DeckUtils.HighestRarityIdx(picker);
            CardInfo myBest = myIdx >= 0 ? DeckUtils.TakeAt(picker, myIdx) : null;
            CardInfo theirs = DeckUtils.TakeRandom(target);

            if (myBest != null) DeckUtils.Give(target, myBest);
            if (theirs != null) DeckUtils.Give(picker, theirs);

            yield break;
        }
    }
}
