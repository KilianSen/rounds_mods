namespace ResourceCards
{
    public class RamCleaner5 : ResourceCardBase
    {
        public override int Percent => 5;
        public override ResourceKind Kind => ResourceKind.Ram;
        public override CardThemeColor.CardThemeColorType Theme => CardThemeColor.CardThemeColorType.DefensiveBlue;
        public override bool IsReducer => true;
        public override string Title => "RAM Cleaner -5%";
        public override string Blurb => "Frees up to 5% of your total system RAM that other RAM cards are holding (newest first).";
    }

    public class RamCleaner10 : ResourceCardBase
    {
        public override int Percent => 10;
        public override ResourceKind Kind => ResourceKind.Ram;
        public override CardThemeColor.CardThemeColorType Theme => CardThemeColor.CardThemeColorType.DefensiveBlue;
        public override bool IsReducer => true;
        public override string Title => "RAM Cleaner -10%";
        public override string Blurb => "Frees up to 10% of your total system RAM that other RAM cards are holding (newest first).";
    }

    public class RamCleaner15 : ResourceCardBase
    {
        public override int Percent => 15;
        public override ResourceKind Kind => ResourceKind.Ram;
        public override CardThemeColor.CardThemeColorType Theme => CardThemeColor.CardThemeColorType.DefensiveBlue;
        public override bool IsReducer => true;
        public override string Title => "RAM Cleaner -15%";
        public override string Blurb => "Frees up to 15% of your total system RAM that other RAM cards are holding (newest first).";
    }

    public class RamCleaner25 : ResourceCardBase
    {
        public override int Percent => 25;
        public override ResourceKind Kind => ResourceKind.Ram;
        public override CardThemeColor.CardThemeColorType Theme => CardThemeColor.CardThemeColorType.DefensiveBlue;
        public override bool IsReducer => true;
        public override string Title => "RAM Cleaner -25%";
        public override string Blurb => "Frees up to 25% of your total system RAM that other RAM cards are holding (newest first).";
    }
}
