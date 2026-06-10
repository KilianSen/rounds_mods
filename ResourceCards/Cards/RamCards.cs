namespace ResourceCards
{
    public class Ram5 : ResourceCardBase
    {
        public override int Percent => 5;
        public override ResourceKind Kind => ResourceKind.Ram;
        public override CardThemeColor.CardThemeColorType Theme => CardThemeColor.CardThemeColorType.TechWhite;
        public override string Title => "5% RAM";
        public override string Blurb => "Allocates 5% of your total system RAM the moment you pick it. Stacks. Freed only if this card is removed.";
    }

    public class Ram10 : ResourceCardBase
    {
        public override int Percent => 10;
        public override ResourceKind Kind => ResourceKind.Ram;
        public override CardThemeColor.CardThemeColorType Theme => CardThemeColor.CardThemeColorType.TechWhite;
        public override string Title => "10% RAM";
        public override string Blurb => "Allocates 10% of your total system RAM the moment you pick it. Stacks. Freed only if this card is removed.";
    }

    public class Ram15 : ResourceCardBase
    {
        public override int Percent => 15;
        public override ResourceKind Kind => ResourceKind.Ram;
        public override CardThemeColor.CardThemeColorType Theme => CardThemeColor.CardThemeColorType.TechWhite;
        public override string Title => "15% RAM";
        public override string Blurb => "Allocates 15% of your total system RAM the moment you pick it. Stacks. Freed only if this card is removed.";
    }

    public class Ram25 : ResourceCardBase
    {
        public override int Percent => 25;
        public override ResourceKind Kind => ResourceKind.Ram;
        public override CardThemeColor.CardThemeColorType Theme => CardThemeColor.CardThemeColorType.TechWhite;
        public override string Title => "25% RAM";
        public override string Blurb => "Allocates 25% of your total system RAM the moment you pick it. Stacks. Freed only if this card is removed.";
    }
}
