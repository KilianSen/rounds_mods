using UnboundLib.Cards;
using UnityEngine;

namespace ResourceCards
{
    public abstract class ResourceCardBase : CustomCard
    {
        public abstract int Percent { get; }
        public abstract ResourceKind Kind { get; }
        public abstract CardThemeColor.CardThemeColorType Theme { get; }
        public abstract string Title { get; }
        public abstract string Blurb { get; }

        public virtual bool IsReducer => false;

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
            switch (Percent)
            {
                case 5:
                case 10:
                    return CardInfo.Rarity.Common;
                case 15:
                    return CardInfo.Rarity.Uncommon;
                case 25:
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
                    positive = IsReducer,
                    stat = Kind == ResourceKind.Ram ? "RAM" : "CPU",
                    amount = (IsReducer ? "-" : "+") + Percent + "%"
                }
            };
        }

        public override void OnAddCard(Player player, Gun gun, GunAmmo gunAmmo, CharacterData data, HealthHandler health, Gravity gravity, Block block, CharacterStatModifiers statModifiers)
        {
            if (player.data.view.IsMine)
            {
                if (IsReducer)
                {
                    Debug.Log($"[ResourceCards] Reducer picked (mine): {Title} -> ReduceLoad {Kind} {Percent}%");
                    ResourceLoadManager.ReduceLoad(Kind, Percent);
                }
                else
                {
                    Debug.Log($"[ResourceCards] Cursed card picked (mine): {Title} -> Acquire {Kind} {Percent}%");
                    ResourceLoadManager.Acquire(Key(player), Kind, Percent);
                }
            }
        }

        public override void OnRemoveCard(Player player, Gun gun, GunAmmo gunAmmo, CharacterData data, HealthHandler health, Gravity gravity, Block block, CharacterStatModifiers statModifiers)
        {
            if (!IsReducer && player.data.view.IsMine)
            {
                Debug.Log($"[ResourceCards] Cursed card removed (mine): {Title} -> Release");
                ResourceLoadManager.Release(Key(player));
            }
        }
    }
}
