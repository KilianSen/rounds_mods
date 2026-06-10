using UnboundLib.Cards;
using UnityEngine;

namespace Warcrimes
{
    /// <summary>
    /// Base class for Warcrimes cards that are NOT simple "apply a ClientFx to an
    /// enemy" sabotage cards — e.g. trigger cards (stun at round start,
    /// steal-from-killer, flashbang-on-block) and stat cards.
    ///
    /// Concrete cards provide Title/Blurb/Theme/Rarity and implement their own
    /// behavior in SetupCard (for pure stat changes) and/or by overriding
    /// OnAddCard/OnRemoveCard.
    ///
    /// IMPORTANT for implementers:
    ///  - OnAddCard/OnRemoveCard run on EVERY client whenever ANY player gets/loses
    ///    the card. You MUST self-gate: use Photon.Pun.PhotonNetwork.IsMasterClient
    ///    for authoritative, once-only decisions (randomness, target picking,
    ///    damage/card manipulation via ModdingUtils) and player.data.view.IsMine
    ///    for strictly local-machine effects.
    ///  - Use Host (FxHost.Instance) to StartCoroutine — it survives scene loads.
    ///  - Anything random must be rolled ONCE (master) and synced via NetFx /
    ///    UnboundLib.NetworkingManager RPCs, never rolled per-client.
    ///  - Hook helpers: UnboundLib GameModeHooks (HookRoundStart, HookPointStart,
    ///    HookBattleStart, ...) via GameModeManager.AddHook;
    ///    PlayerManager.instance.AddPlayerDiedAction(Action&lt;Player, int&gt;) for kills;
    ///    Block.BlockAction (Action&lt;BlockTrigger.BlockTriggerType&gt;) + Block.blockedAtPos
    ///    for on-block triggers (e.g. NetFx.Flashbang(block.blockedAtPos)).
    /// </summary>
    public abstract class TriggerCardBase : CustomCard
    {
        // ---- Members concrete cards must provide -------------------------------
        public abstract string Title { get; }
        public abstract string Blurb { get; }
        public abstract CardThemeColor.CardThemeColorType Theme { get; }
        public abstract CardInfo.Rarity Rarity { get; }

        /// <summary>Persistent coroutine host (never destroyed on scene load).</summary>
        protected static FxHost Host => FxHost.Instance;

        // ---- CustomCard plumbing -----------------------------------------------
        public override void SetupCard(CardInfo cardInfo, Gun gun, ApplyCardStats cardStats, CharacterStatModifiers statModifiers)
        {
            // Default no-op; stat cards override this for build-time stat changes.
        }

        protected override string GetTitle() => Title;

        protected override string GetDescription() => Blurb;

        protected override CardThemeColor.CardThemeColorType GetTheme() => Theme;

        protected override CardInfo.Rarity GetRarity() => Rarity;

        public override string GetModName() => "Warcrimes";

        protected override GameObject GetCardArt() => null;

        protected override CardInfoStat[] GetStats()
        {
            return new[]
            {
                new CardInfoStat
                {
                    positive = false,
                    stat = "Effect",
                    amount = "Warcrime"
                }
            };
        }

        public override void OnAddCard(Player player, Gun gun, GunAmmo gunAmmo, CharacterData data, HealthHandler health, Gravity gravity, Block block, CharacterStatModifiers statModifiers)
        {
            // Default no-op. Concrete cards override and MUST self-gate (see class docs).
        }

        public override void OnRemoveCard(Player player, Gun gun, GunAmmo gunAmmo, CharacterData data, HealthHandler health, Gravity gravity, Block block, CharacterStatModifiers statModifiers)
        {
            // Default no-op.
        }
    }
}
