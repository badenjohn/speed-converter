namespace SpeedConverter;

public static class SpeedConv
{
    public static double Convert(
        double speed,
        SpeedUnit sourceUnit,
        SpeedUnit targetUnit)
    {
        double sourceFactor = GetConversionFactor(sourceUnit);
        double targetFactor = GetConversionFactor(targetUnit);

        return speed * (sourceFactor / targetFactor);
    }
    internal static double GetConversionFactor(SpeedUnit unit)
    {
        switch (unit)
        {
            case SpeedUnit.KilobitsPerSecond:
                return 1_000;

            case SpeedUnit.MegabitsPerSecond:
                return 1_000_000;

            case SpeedUnit.GigabitsPerSecond:
                return 1_000_000_000;

            case SpeedUnit.KilobytesPerSecond:
                return 8_000;

            case SpeedUnit.MegabytesPerSecond:
                return 8_000_000;

            case SpeedUnit.GigabytesPerSecond:
                return 8_000_000_000;

            default:
                throw new ArgumentOutOfRangeException(nameof(unit));
        }
    }
}
