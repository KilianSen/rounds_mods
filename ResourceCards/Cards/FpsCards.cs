namespace ResourceCards
{
    public class Fps30 : FpsCardBase
    {
        public override int FpsCap => 30;
        public override CardThemeColor.CardThemeColorType Theme => CardThemeColor.CardThemeColorType.PoisonGreen;
        public override string Title => "Cap 30 FPS";
        public override string Blurb => "Caps your framerate at 30 FPS while held. Lowest cap wins if you stack FPS cards. Freed only if this card is removed.";
    }

    public class Fps20 : FpsCardBase
    {
        public override int FpsCap => 20;
        public override CardThemeColor.CardThemeColorType Theme => CardThemeColor.CardThemeColorType.PoisonGreen;
        public override string Title => "Cap 20 FPS";
        public override string Blurb => "Caps your framerate at 20 FPS while held. Lowest cap wins if you stack FPS cards. Freed only if this card is removed.";
    }

    public class Fps10 : FpsCardBase
    {
        public override int FpsCap => 10;
        public override CardThemeColor.CardThemeColorType Theme => CardThemeColor.CardThemeColorType.PoisonGreen;
        public override string Title => "Cap 10 FPS";
        public override string Blurb => "Caps your framerate at 10 FPS while held. Lowest cap wins if you stack FPS cards. Freed only if this card is removed.";
    }

    public class Fps3 : FpsCardBase
    {
        public override int FpsCap => 3;
        public override CardThemeColor.CardThemeColorType Theme => CardThemeColor.CardThemeColorType.PoisonGreen;
        public override string Title => "Cap 3 FPS";
        public override string Blurb => "Caps your framerate at 3 FPS while held — a slideshow. Lowest cap wins if you stack FPS cards. Freed only if this card is removed.";
    }

    public class FpsUnlock : FpsCardBase
    {
        public override bool IsUnlock => true;
        public override CardThemeColor.CardThemeColorType Theme => CardThemeColor.CardThemeColorType.FirepowerYellow;
        public override string Title => "FPS Unlock";
        public override string Blurb => "Removes all FPS caps you're holding, restoring your uncapped framerate.";
    }
}
