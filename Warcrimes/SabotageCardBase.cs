using System.Collections.Generic;
using UnboundLib.Cards;
using UnityEngine;

namespace Warcrimes
{
    /// <summary>How long a client-side sabotage effect lasts on the victim's machine.</summary>
    public enum DurationMode
    {
        /// <summary>Reverted when the card is removed from the picker.</summary>
        WhileHeld = 0,
        /// <summary>Auto-reverts on the victim's machine after 3 round starts.</summary>
        ThreeRounds = 1,
        /// <summary>Never reverted.</summary>
        Permanent = 2
    }

    /// <summary>Who gets hit by a sabotage card.</summary>
    public enum TargetMode
    {
        RandomEnemy = 0,
        AllEnemies = 1
    }

    /// <summary>
    /// Base class for sabotage cards that apply a ClientFx effect to opponents'
    /// machines. Concrete cards only provide Title/Blurb/Theme/Rarity/EffectId/
    /// Duration (and optionally Target / EffectStatText).
    ///
    /// Flow (handled entirely here):
    ///  - OnAddCard fires on EVERY client; only the master client decides targets
    ///    (random picks roll exactly once) and broadcasts NetFx.ApplyFx — the
    ///    effect then manifests only on the targets' machines.
    ///  - Each application gets a unique instanceKey "{pickerID}:{Title}:{counter}"
    ///    so stacking and precise reverts work.
    ///  - For WhileHeld cards, OnRemoveCard (master only) pops the newest remembered
    ///    application batch for (picker, Title) and broadcasts NetFx.RevertFx.
    /// </summary>
    public abstract class SabotageCardBase : CustomCard
    {
        // ---- Members concrete cards must provide -------------------------------
        public abstract string Title { get; }
        public abstract string Blurb { get; }
        public abstract CardThemeColor.CardThemeColorType Theme { get; }
        public abstract CardInfo.Rarity Rarity { get; }
        /// <summary>One of the ClientFx.* effect id constants.</summary>
        public abstract int EffectId { get; }
        public abstract DurationMode Duration { get; }
        public virtual TargetMode Target => TargetMode.RandomEnemy;
        /// <summary>Short effect text shown on the card's single stat line.</summary>
        public virtual string EffectStatText => "Sabotaged";

        // ---- instanceKey bookkeeping (master client only) ------------------------
        private static int instanceCounter;

        // (pickerID|Title) -> stack of application batches (one batch per OnAddCard,
        // each batch holds one (target, key) pair per affected enemy).
        private static readonly Dictionary<string, List<List<AppliedInstance>>> appliedByPickerAndTitle =
            new Dictionary<string, List<List<AppliedInstance>>>();

        private struct AppliedInstance
        {
            public int targetPlayerID;
            public string key;
        }

        private static string MapKey(Player picker, string title) => picker.playerID + "|" + title;

        // ---- CustomCard plumbing -----------------------------------------------
        public override void SetupCard(CardInfo cardInfo, Gun gun, ApplyCardStats cardStats, CharacterStatModifiers statModifiers)
        {
            // No-op: nothing to set up at card-build time. Effects run in OnAddCard.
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
                    stat = "Enemy",
                    amount = EffectStatText
                }
            };
        }

        public override void OnAddCard(Player player, Gun gun, GunAmmo gunAmmo, CharacterData data, HealthHandler health, Gravity gravity, Block block, CharacterStatModifiers statModifiers)
        {
            try
            {
                // OnAddCard runs on every client — only the master decides targets.
                if (!Photon.Pun.PhotonNetwork.IsMasterClient || player == null)
                {
                    return;
                }

                List<Player> targets = new List<Player>();
                if (Target == TargetMode.AllEnemies)
                {
                    targets.AddRange(TargetUtils.AliveEnemies(player));
                    if (targets.Count == 0)
                    {
                        targets.AddRange(TargetUtils.Enemies(player));
                    }
                }
                else
                {
                    Player enemy = TargetUtils.RandomEnemy(player);
                    if (enemy != null)
                    {
                        targets.Add(enemy);
                    }
                }

                if (targets.Count == 0)
                {
                    Debug.Log($"[Warcrimes] '{Title}': no enemies to sabotage for player {player.playerID}");
                    return;
                }

                List<AppliedInstance> batch = new List<AppliedInstance>();
                foreach (Player target in targets)
                {
                    string key = $"{player.playerID}:{Title}:{instanceCounter++}";
                    batch.Add(new AppliedInstance { targetPlayerID = target.playerID, key = key });
                    NetFx.ApplyFx(EffectId, target.playerID, (int)Duration, key);
                    Debug.Log($"[Warcrimes] '{Title}' (picker {player.playerID}) -> player {target.playerID}, key={key}, duration={Duration}");
                }

                string mapKey = MapKey(player, Title);
                if (!appliedByPickerAndTitle.TryGetValue(mapKey, out List<List<AppliedInstance>> batches))
                {
                    batches = new List<List<AppliedInstance>>();
                    appliedByPickerAndTitle[mapKey] = batches;
                }
                batches.Add(batch);
            }
            catch (System.Exception e)
            {
                Debug.Log($"[Warcrimes] OnAddCard failed for '{Title}': {e}");
            }
        }

        public override void OnRemoveCard(Player player, Gun gun, GunAmmo gunAmmo, CharacterData data, HealthHandler health, Gravity gravity, Block block, CharacterStatModifiers statModifiers)
        {
            try
            {
                if (!Photon.Pun.PhotonNetwork.IsMasterClient || player == null)
                {
                    return;
                }

                if (Duration != DurationMode.WhileHeld)
                {
                    // ThreeRounds expires by itself; Permanent never reverts.
                    return;
                }

                string mapKey = MapKey(player, Title);
                if (!appliedByPickerAndTitle.TryGetValue(mapKey, out List<List<AppliedInstance>> batches) || batches.Count == 0)
                {
                    return;
                }

                // Pop the newest application batch for (picker, Title).
                List<AppliedInstance> batch = batches[batches.Count - 1];
                batches.RemoveAt(batches.Count - 1);

                foreach (AppliedInstance inst in batch)
                {
                    NetFx.RevertFx(EffectId, inst.targetPlayerID, inst.key);
                    Debug.Log($"[Warcrimes] '{Title}' removed from picker {player.playerID}: reverting key={inst.key} on player {inst.targetPlayerID}");
                }
            }
            catch (System.Exception e)
            {
                Debug.Log($"[Warcrimes] OnRemoveCard failed for '{Title}': {e}");
            }
        }
    }
}
