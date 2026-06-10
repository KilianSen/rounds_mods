using UnboundLib.Cards;
using UnityEngine;

namespace ResourceCards
{
    /// <summary>
    /// Base for framerate cards. Cap cards set a target framerate (lowest active cap wins,
    /// held until removed). The unlock card clears all of the owning player's caps.
    /// Only affects the local/owning player's machine (player.data.view.IsMine).
    /// </summary>
    public abstract class FpsCardBase : CustomCard
    {
        public abstract CardThemeColor.CardThemeColorType Theme { get; }
        public abstract string Title { get; }
        public abstract string Blurb { get; }

        /// <summary>Framerate cap for cap cards. Ignored when IsUnlock is true.</summary>
        public virtual int FpsCap => -1;

        /// <summary>True for the "FPS Unlock" card, which removes caps instead of adding one.</summary>
        public virtual bool IsUnlock => false;

        private string Key(Player p) => $"{p.playerID}:{Title}";

        public override void SetupCard(CardInfo cardInfo, Gun gun, ApplyCardStats cardStats, CharacterStatModifiers statModifiers)
        {
            // No base stat modifications; effects are applied in OnAddCard.
        }

        protected override string GetTitle() => Title;

        protected override string GetDescription() => Blurb;

        protected override CardThemeColor.CardThemeColorType GetTheme() => Theme;

        public override string GetModName() => "ResourceCards";

        protected override GameObject GetCardArt() => null;

        protected override CardInfo.Rarity GetRarity()
        {
            if (IsUnlock) return CardInfo.Rarity.Uncommon;
            switch (FpsCap)
            {
                case 30:
                case 20:
                    return CardInfo.Rarity.Common;
                case 10:
                    return CardInfo.Rarity.Uncommon;
                case 3:
                    return CardInfo.Rarity.Rare;
                default:
                    return CardInfo.Rarity.Common;
            }
        }

        protected override CardInfoStat[] GetStats()
        {
            return new[]
            {
                new CardInfoStat
                {
                    positive = IsUnlock,
                    stat = "FPS",
                    amount = IsUnlock ? "Unlocked" : ("Cap " + FpsCap)
                }
            };
        }

        public override void OnAddCard(Player player, Gun gun, GunAmmo gunAmmo, CharacterData data, HealthHandler health, Gravity gravity, Block block, CharacterStatModifiers statModifiers)
        {
            if (!player.data.view.IsMine) return;

            if (IsUnlock)
            {
                Debug.Log($"[ResourceCards] FPS card picked (mine): {Title} -> UnlockAll");
                FpsLimiter.UnlockAll();
            }
            else
            {
                Debug.Log($"[ResourceCards] FPS card picked (mine): {Title} -> AddCap {FpsCap}");
                FpsLimiter.AddCap(Key(player), FpsCap);
            }
        }

        public override void OnRemoveCard(Player player, Gun gun, GunAmmo gunAmmo, CharacterData data, HealthHandler health, Gravity gravity, Block block, CharacterStatModifiers statModifiers)
        {
            if (!IsUnlock && player.data.view.IsMine)
            {
                Debug.Log($"[ResourceCards] FPS card removed (mine): {Title} -> RemoveCap");
                FpsLimiter.RemoveCap(Key(player));
            }
        }
    }
}
