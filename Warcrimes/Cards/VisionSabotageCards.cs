namespace Warcrimes
{
    // ---------------------------------------------------------------- ContrastDown

    public class DimTheLights : SabotageCardBase
    {
        public override string Title => "Dim the Lights";
        public override string Blurb => "A random enemy's screen loses 50% contrast while you hold this.";
        public override CardThemeColor.CardThemeColorType Theme => CardThemeColor.CardThemeColorType.ColdBlue;
        public override CardInfo.Rarity Rarity => CardInfo.Rarity.Common;
        public override int EffectId => ClientFx.ContrastDown;
        public override DurationMode Duration => DurationMode.WhileHeld;
        public override string EffectStatText => "-50% contrast";
    }

    public class DimTheLights3R : SabotageCardBase
    {
        public override string Title => "Dim the Lights (3 Rounds)";
        public override string Blurb => "A random enemy's screen loses 50% contrast for 3 rounds.";
        public override CardThemeColor.CardThemeColorType Theme => CardThemeColor.CardThemeColorType.ColdBlue;
        public override CardInfo.Rarity Rarity => CardInfo.Rarity.Uncommon;
        public override int EffectId => ClientFx.ContrastDown;
        public override DurationMode Duration => DurationMode.ThreeRounds;
        public override string EffectStatText => "-50% contrast";
    }

    public class DimTheLightsForever : SabotageCardBase
    {
        public override string Title => "Dim the Lights (Forever)";
        public override string Blurb => "A random enemy's screen loses 50% contrast. Permanently.";
        public override CardThemeColor.CardThemeColorType Theme => CardThemeColor.CardThemeColorType.ColdBlue;
        public override CardInfo.Rarity Rarity => CardInfo.Rarity.Rare;
        public override int EffectId => ClientFx.ContrastDown;
        public override DurationMode Duration => DurationMode.Permanent;
        public override string EffectStatText => "-50% contrast";
    }

    // ---------------------------------------------------------------- ContrastUp

    public class EyeStrain : SabotageCardBase
    {
        public override string Title => "Eye Strain";
        public override string Blurb => "A random enemy's screen gains 50% searing contrast while you hold this.";
        public override CardThemeColor.CardThemeColorType Theme => CardThemeColor.CardThemeColorType.FirepowerYellow;
        public override CardInfo.Rarity Rarity => CardInfo.Rarity.Common;
        public override int EffectId => ClientFx.ContrastUp;
        public override DurationMode Duration => DurationMode.WhileHeld;
        public override string EffectStatText => "+50% contrast";
    }

    public class EyeStrain3R : SabotageCardBase
    {
        public override string Title => "Eye Strain (3 Rounds)";
        public override string Blurb => "A random enemy's screen gains 50% searing contrast for 3 rounds.";
        public override CardThemeColor.CardThemeColorType Theme => CardThemeColor.CardThemeColorType.FirepowerYellow;
        public override CardInfo.Rarity Rarity => CardInfo.Rarity.Uncommon;
        public override int EffectId => ClientFx.ContrastUp;
        public override DurationMode Duration => DurationMode.ThreeRounds;
        public override string EffectStatText => "+50% contrast";
    }

    public class EyeStrainForever : SabotageCardBase
    {
        public override string Title => "Eye Strain (Forever)";
        public override string Blurb => "A random enemy's screen gains 50% searing contrast. Permanently.";
        public override CardThemeColor.CardThemeColorType Theme => CardThemeColor.CardThemeColorType.FirepowerYellow;
        public override CardInfo.Rarity Rarity => CardInfo.Rarity.Rare;
        public override int EffectId => ClientFx.ContrastUp;
        public override DurationMode Duration => DurationMode.Permanent;
        public override string EffectStatText => "+50% contrast";
    }

    // ---------------------------------------------------------------- Grayscale

    public class BlackAndWhite : SabotageCardBase
    {
        public override string Title => "Black & White";
        public override string Blurb => "A random enemy sees only black and white while you hold this.";
        public override CardThemeColor.CardThemeColorType Theme => CardThemeColor.CardThemeColorType.EvilPurple;
        public override CardInfo.Rarity Rarity => CardInfo.Rarity.Common;
        public override int EffectId => ClientFx.Grayscale;
        public override DurationMode Duration => DurationMode.WhileHeld;
        public override string EffectStatText => "No colors";
    }

    public class BlackAndWhite3R : SabotageCardBase
    {
        public override string Title => "Black & White (3 Rounds)";
        public override string Blurb => "A random enemy sees only black and white for 3 rounds.";
        public override CardThemeColor.CardThemeColorType Theme => CardThemeColor.CardThemeColorType.EvilPurple;
        public override CardInfo.Rarity Rarity => CardInfo.Rarity.Uncommon;
        public override int EffectId => ClientFx.Grayscale;
        public override DurationMode Duration => DurationMode.ThreeRounds;
        public override string EffectStatText => "No colors";
    }

    public class BlackAndWhiteForever : SabotageCardBase
    {
        public override string Title => "Black & White (Forever)";
        public override string Blurb => "A random enemy sees only black and white. Permanently.";
        public override CardThemeColor.CardThemeColorType Theme => CardThemeColor.CardThemeColorType.EvilPurple;
        public override CardInfo.Rarity Rarity => CardInfo.Rarity.Rare;
        public override int EffectId => ClientFx.Grayscale;
        public override DurationMode Duration => DurationMode.Permanent;
        public override string EffectStatText => "No colors";
    }
}
