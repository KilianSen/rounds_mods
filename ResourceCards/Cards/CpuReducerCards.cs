namespace ResourceCards
{
    public class CpuCooldown5 : ResourceCardBase
    {
        public override int Percent => 5;
        public override ResourceKind Kind => ResourceKind.Cpu;
        public override CardThemeColor.CardThemeColorType Theme => CardThemeColor.CardThemeColorType.ColdBlue;
        public override bool IsReducer => true;
        public override string Title => "CPU Cooldown -5%";
        public override string Blurb => "Stops CPU-card load equal to about 5% of your CPU (newest first).";
    }

    public class CpuCooldown10 : ResourceCardBase
    {
        public override int Percent => 10;
        public override ResourceKind Kind => ResourceKind.Cpu;
        public override CardThemeColor.CardThemeColorType Theme => CardThemeColor.CardThemeColorType.ColdBlue;
        public override bool IsReducer => true;
        public override string Title => "CPU Cooldown -10%";
        public override string Blurb => "Stops CPU-card load equal to about 10% of your CPU (newest first).";
    }

    public class CpuCooldown15 : ResourceCardBase
    {
        public override int Percent => 15;
        public override ResourceKind Kind => ResourceKind.Cpu;
        public override CardThemeColor.CardThemeColorType Theme => CardThemeColor.CardThemeColorType.ColdBlue;
        public override bool IsReducer => true;
        public override string Title => "CPU Cooldown -15%";
        public override string Blurb => "Stops CPU-card load equal to about 15% of your CPU (newest first).";
    }

    public class CpuCooldown25 : ResourceCardBase
    {
        public override int Percent => 25;
        public override ResourceKind Kind => ResourceKind.Cpu;
        public override CardThemeColor.CardThemeColorType Theme => CardThemeColor.CardThemeColorType.ColdBlue;
        public override bool IsReducer => true;
        public override string Title => "CPU Cooldown -25%";
        public override string Blurb => "Stops CPU-card load equal to about 25% of your CPU (newest first).";
    }
}
