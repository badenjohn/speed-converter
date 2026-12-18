namespace SpeedConverter;

public static class DataSizeConv
{
    public static double Convert(double size, DataSizeUnit sourceUnit, DataSizeUnit targetUnit)
    {
        return size * (GetConversionFactor(sourceUnit) / GetConversionFactor(targetUnit));
    }

    // Decimal units use bytes as the common reference.
    internal static double GetConversionFactor(DataSizeUnit unit)
    {
        return unit switch
        {
            DataSizeUnit.Bytes => 1,
            DataSizeUnit.Kilobytes => 1_000,
            DataSizeUnit.Megabytes => 1_000_000,
            DataSizeUnit.Gigabytes => 1_000_000_000,
            DataSizeUnit.Terabytes => 1_000_000_000_000,
            _ => throw new ArgumentOutOfRangeException(nameof(unit))
        };
    }
}
