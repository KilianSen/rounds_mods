namespace Warcrimes
{
    // ShakeUp

    public class Earthquake : SabotageCardBase
    {
        public override string Title => "Earthquake";
        public override string Blurb => "A random enemy's camera won't stop shaking while you hold this.";
        public override CardThemeColor.CardThemeColorType Theme => CardThemeColor.CardThemeColorType.NatureBrown;
        public override CardInfo.Rarity Rarity => CardInfo.Rarity.Common;
        public override int EffectId => ClientFx.ShakeUp;
        public override DurationMode Duration => DurationMode.WhileHeld;
        public override string EffectStatText => "Screen shake";
    }

    public class Earthquake3R : SabotageCardBase
    {
        public override string Title => "Earthquake (3 Rounds)";
        public override string Blurb => "A random enemy's camera won't stop shaking for 3 rounds.";
        public override CardThemeColor.CardThemeColorType Theme => CardThemeColor.CardThemeColorType.NatureBrown;
        public override CardInfo.Rarity Rarity => CardInfo.Rarity.Uncommon;
        public override int EffectId => ClientFx.ShakeUp;
        public override DurationMode Duration => DurationMode.ThreeRounds;
        public override string EffectStatText => "Screen shake";
    }

    public class EarthquakeForever : SabotageCardBase
    {
        public override string Title => "Earthquake (Forever)";
        public override string Blurb => "A random enemy's camera won't stop shaking. Permanently.";
        public override CardThemeColor.CardThemeColorType Theme => CardThemeColor.CardThemeColorType.NatureBrown;
        public override CardInfo.Rarity Rarity => CardInfo.Rarity.Rare;
        public override int EffectId => ClientFx.ShakeUp;
        public override DurationMode Duration => DurationMode.Permanent;
        public override string EffectStatText => "Screen shake";
    }

    // VolumeUp

    public class LoudnessWar : SabotageCardBase
    {
        public override string Title => "Loudness War";
        public override string Blurb => "A random enemy's game gets twice as loud while you hold this.";
        public override CardThemeColor.CardThemeColorType Theme => CardThemeColor.CardThemeColorType.DestructiveRed;
        public override CardInfo.Rarity Rarity => CardInfo.Rarity.Common;
        public override int EffectId => ClientFx.VolumeUp;
        public override DurationMode Duration => DurationMode.WhileHeld;
        public override string EffectStatText => "+100% volume";
    }

    public class LoudnessWar3R : SabotageCardBase
    {
        public override string Title => "Loudness War (3 Rounds)";
        public override string Blurb => "A random enemy's game gets twice as loud for 3 rounds.";
        public override CardThemeColor.CardThemeColorType Theme => CardThemeColor.CardThemeColorType.DestructiveRed;
        public override CardInfo.Rarity Rarity => CardInfo.Rarity.Uncommon;
        public override int EffectId => ClientFx.VolumeUp;
        public override DurationMode Duration => DurationMode.ThreeRounds;
        public override string EffectStatText => "+100% volume";
    }

    public class LoudnessWarForever : SabotageCardBase
    {
        public override string Title => "Loudness War (Forever)";
        public override string Blurb => "A random enemy's game gets twice as loud. Permanently.";
        public override CardThemeColor.CardThemeColorType Theme => CardThemeColor.CardThemeColorType.DestructiveRed;
        public override CardInfo.Rarity Rarity => CardInfo.Rarity.Rare;
        public override int EffectId => ClientFx.VolumeUp;
        public override DurationMode Duration => DurationMode.Permanent;
        public override string EffectStatText => "+100% volume";
    }

    // Windowed

    public class WindowSeat : SabotageCardBase
    {
        public override string Title => "Window Seat";
        public override string Blurb => "Forces a random enemy's game into a window at half their screen size while you hold this.";
        public override CardThemeColor.CardThemeColorType Theme => CardThemeColor.CardThemeColorType.TechWhite;
        public override CardInfo.Rarity Rarity => CardInfo.Rarity.Common;
        public override int EffectId => ClientFx.Windowed;
        public override DurationMode Duration => DurationMode.WhileHeld;
        public override string EffectStatText => "Windowed 50%";
    }

    public class WindowSeat3R : SabotageCardBase
    {
        public override string Title => "Window Seat (3 Rounds)";
        public override string Blurb => "Forces a random enemy's game into a window at half their screen size for 3 rounds.";
        public override CardThemeColor.CardThemeColorType Theme => CardThemeColor.CardThemeColorType.TechWhite;
        public override CardInfo.Rarity Rarity => CardInfo.Rarity.Uncommon;
        public override int EffectId => ClientFx.Windowed;
        public override DurationMode Duration => DurationMode.ThreeRounds;
        public override string EffectStatText => "Windowed 50%";
    }

    public class WindowSeatForever : SabotageCardBase
    {
        public override string Title => "Window Seat (Forever)";
        public override string Blurb => "Forces a random enemy's game into a window at half their screen size. Permanently.";
        public override CardThemeColor.CardThemeColorType Theme => CardThemeColor.CardThemeColorType.TechWhite;
        public override CardInfo.Rarity Rarity => CardInfo.Rarity.Rare;
        public override int EffectId => ClientFx.Windowed;
        public override DurationMode Duration => DurationMode.Permanent;
        public override string EffectStatText => "Windowed 50%";
    }

    // GibberishLanguage

    public class LanguageBarrier : SabotageCardBase
    {
        public override string Title => "Language Barrier";
        public override string Blurb => "A random enemy's game switches to a language that doesn't quite exist while you hold this.";
        public override CardThemeColor.CardThemeColorType Theme => CardThemeColor.CardThemeColorType.EvilPurple;
        public override CardInfo.Rarity Rarity => CardInfo.Rarity.Common;
        public override int EffectId => ClientFx.GibberishLanguage;
        public override DurationMode Duration => DurationMode.WhileHeld;
        public override string EffectStatText => "???";
    }

    public class LanguageBarrier3R : SabotageCardBase
    {
        public override string Title => "Language Barrier (3 Rounds)";
        public override string Blurb => "A random enemy's game switches to a language that doesn't quite exist for 3 rounds.";
        public override CardThemeColor.CardThemeColorType Theme => CardThemeColor.CardThemeColorType.EvilPurple;
        public override CardInfo.Rarity Rarity => CardInfo.Rarity.Uncommon;
        public override int EffectId => ClientFx.GibberishLanguage;
        public override DurationMode Duration => DurationMode.ThreeRounds;
        public override string EffectStatText => "???";
    }

    public class LanguageBarrierForever : SabotageCardBase
    {
        public override string Title => "Language Barrier (Forever)";
        public override string Blurb => "A random enemy's game switches to a language that doesn't quite exist. Permanently.";
        public override CardThemeColor.CardThemeColorType Theme => CardThemeColor.CardThemeColorType.EvilPurple;
        public override CardInfo.Rarity Rarity => CardInfo.Rarity.Rare;
        public override int EffectId => ClientFx.GibberishLanguage;
        public override DurationMode Duration => DurationMode.Permanent;
        public override string EffectStatText => "???";
    }

    // HalfRes

    public class PotatoMode : SabotageCardBase
    {
        public override string Title => "Potato Mode";
        public override string Blurb => "Halves a random enemy's game resolution while you hold this.";
        public override CardThemeColor.CardThemeColorType Theme => CardThemeColor.CardThemeColorType.PoisonGreen;
        public override CardInfo.Rarity Rarity => CardInfo.Rarity.Common;
        public override int EffectId => ClientFx.HalfRes;
        public override DurationMode Duration => DurationMode.WhileHeld;
        public override string EffectStatText => "-50% resolution";
    }

    public class PotatoMode3R : SabotageCardBase
    {
        public override string Title => "Potato Mode (3 Rounds)";
        public override string Blurb => "Halves a random enemy's game resolution for 3 rounds.";
        public override CardThemeColor.CardThemeColorType Theme => CardThemeColor.CardThemeColorType.PoisonGreen;
        public override CardInfo.Rarity Rarity => CardInfo.Rarity.Uncommon;
        public override int EffectId => ClientFx.HalfRes;
        public override DurationMode Duration => DurationMode.ThreeRounds;
        public override string EffectStatText => "-50% resolution";
    }

    public class PotatoModeForever : SabotageCardBase
    {
        public override string Title => "Potato Mode (Forever)";
        public override string Blurb => "Halves a random enemy's game resolution. Permanently.";
        public override CardThemeColor.CardThemeColorType Theme => CardThemeColor.CardThemeColorType.PoisonGreen;
        public override CardInfo.Rarity Rarity => CardInfo.Rarity.Rare;
        public override int EffectId => ClientFx.HalfRes;
        public override DurationMode Duration => DurationMode.Permanent;
        public override string EffectStatText => "-50% resolution";
    }

    // Rotate15

    public class DutchAngle : SabotageCardBase
    {
        public override string Title => "Dutch Angle";
        public override string Blurb => "Tilts a random enemy's camera by 15 degrees while you hold this.";
        public override CardThemeColor.CardThemeColorType Theme => CardThemeColor.CardThemeColorType.MagicPink;
        public override CardInfo.Rarity Rarity => CardInfo.Rarity.Common;
        public override int EffectId => ClientFx.Rotate15;
        public override DurationMode Duration => DurationMode.WhileHeld;
        public override string EffectStatText => "+15° tilt";
    }

    public class DutchAngle3R : SabotageCardBase
    {
        public override string Title => "Dutch Angle (3 Rounds)";
        public override string Blurb => "Tilts a random enemy's camera by 15 degrees for 3 rounds.";
        public override CardThemeColor.CardThemeColorType Theme => CardThemeColor.CardThemeColorType.MagicPink;
        public override CardInfo.Rarity Rarity => CardInfo.Rarity.Uncommon;
        public override int EffectId => ClientFx.Rotate15;
        public override DurationMode Duration => DurationMode.ThreeRounds;
        public override string EffectStatText => "+15° tilt";
    }

    public class DutchAngleForever : SabotageCardBase
    {
        public override string Title => "Dutch Angle (Forever)";
        public override string Blurb => "Tilts a random enemy's camera by 15 degrees. Permanently.";
        public override CardThemeColor.CardThemeColorType Theme => CardThemeColor.CardThemeColorType.MagicPink;
        public override CardInfo.Rarity Rarity => CardInfo.Rarity.Rare;
        public override int EffectId => ClientFx.Rotate15;
        public override DurationMode Duration => DurationMode.Permanent;
        public override string EffectStatText => "+15° tilt";
    }
}
