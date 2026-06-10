namespace ResourceCards
{
    public class Cpu5 : ResourceCardBase
    {
        public override int Percent => 5;
        public override ResourceKind Kind => ResourceKind.Cpu;
        public override CardThemeColor.CardThemeColorType Theme => CardThemeColor.CardThemeColorType.DestructiveRed;
        public override string Title => "5% CPU";
        public override string Blurb => "Pins 5% of your total CPU the moment you pick it. Stacks. Freed only if this card is removed.";
    }

    public class Cpu10 : ResourceCardBase
    {
        public override int Percent => 10;
        public override ResourceKind Kind => ResourceKind.Cpu;
        public override CardThemeColor.CardThemeColorType Theme => CardThemeColor.CardThemeColorType.DestructiveRed;
        public override string Title => "10% CPU";
        public override string Blurb => "Pins 10% of your total CPU the moment you pick it. Stacks. Freed only if this card is removed.";
    }

    public class Cpu15 : ResourceCardBase
    {
        public override int Percent => 15;
        public override ResourceKind Kind => ResourceKind.Cpu;
        public override CardThemeColor.CardThemeColorType Theme => CardThemeColor.CardThemeColorType.DestructiveRed;
        public override string Title => "15% CPU";
        public override string Blurb => "Pins 15% of your total CPU the moment you pick it. Stacks. Freed only if this card is removed.";
    }

    public class Cpu25 : ResourceCardBase
    {
        public override int Percent => 25;
        public override ResourceKind Kind => ResourceKind.Cpu;
        public override CardThemeColor.CardThemeColorType Theme => CardThemeColor.CardThemeColorType.DestructiveRed;
        public override string Title => "25% CPU";
        public override string Blurb => "Pins 25% of your total CPU the moment you pick it. Stacks. Freed only if this card is removed.";
    }
}
