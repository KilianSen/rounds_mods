using System;
using System.Collections;
using UnboundLib.Cards;
using UnityEngine;

namespace CursedTrades
{
    /// <summary>
    /// Base class for every Cursed Trades card. Concrete cards override the five
    /// abstract members below; all CustomCard plumbing lives here.
    ///
    /// Effects run ONCE on the master client (PhotonNetwork.IsMasterClient, true
    /// offline/local) and rely on ModdingUtils RPCs to sync to other clients.
    /// </summary>
    public abstract class CursedCardBase : CustomCard
    {
        // ---- Members concrete cards must provide -------------------------------
        public abstract string Title { get; }
        public abstract string Blurb { get; }
        public abstract CardThemeColor.CardThemeColorType Theme { get; }
        public abstract CardInfo.Rarity Rarity { get; }

        /// <summary>The cursed effect. Runs only on the master client.</summary>
        public abstract IEnumerator Execute(Player picker);

        // ---- CustomCard plumbing -----------------------------------------------
        public override void SetupCard(CardInfo cardInfo, Gun gun, ApplyCardStats cardStats, CharacterStatModifiers statModifiers)
        {
            // No-op: nothing to set up at card-build time. Effects run in OnAddCard.
        }

        protected override string GetTitle() => Title;

        protected override string GetDescription() => Blurb;

        protected override CardThemeColor.CardThemeColorType GetTheme() => Theme;

        protected override CardInfo.Rarity GetRarity() => Rarity;

        public override string GetModName() => "CursedTrades";

        protected override GameObject GetCardArt() => null;

        protected override CardInfoStat[] GetStats()
        {
            return new[]
            {
                new CardInfoStat
                {
                    positive = true,
                    stat = "Effect",
                    amount = "Cursed"
                }
            };
        }

        public override void OnAddCard(Player player, Gun gun, GunAmmo gunAmmo, CharacterData data, HealthHandler health, Gravity gravity, Block block, CharacterStatModifiers statModifiers)
        {
            try
            {
                if (Photon.Pun.PhotonNetwork.IsMasterClient && ChaosRunner.Instance != null)
                {
                    Debug.Log($"[CursedTrades] Executing cursed effect '{Title}' for player {player?.playerID}");
                    ChaosRunner.Instance.StartCoroutine(Execute(player));
                }
            }
            catch (Exception e)
            {
                Debug.Log($"[CursedTrades] OnAddCard failed for '{Title}': {e}");
            }
        }

        public override void OnRemoveCard(Player player, Gun gun, GunAmmo gunAmmo, CharacterData data, HealthHandler health, Gravity gravity, Block block, CharacterStatModifiers statModifiers)
        {
            // No-op for this mod.
        }
    }
}
