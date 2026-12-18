namespace SpeedConverter;

public static class Menu
{
    public enum MenuOption
    {
        Convert = 1,
        EstimateDownloadTime = 2,
        ConvertDataSize = 3,
        Exit = 4
    }

    // Display the menu options to the user.
    public static void DisplayMenu()
    {
        Console.WriteLine("=== Speed Converter v0.2.0 ===");
        Console.WriteLine("1. Convert a speed");
        Console.WriteLine("2. Estimate download time");
        Console.WriteLine("3. Convert a data size");
        Console.WriteLine("4. Exit");
        Console.WriteLine("\nSelect an option:");
    }

    // Display the continuation prompt.
    public static void DisplayContinuePrompt()
    {
        Console.WriteLine("\nWould you like to perform another conversion? (Y/N)");
    }

    // Display all supported speed units.
    public static void DisplaySpeedUnits()
    {
        foreach (SpeedUnit unit in Enum.GetValues<SpeedUnit>())
        {
            Console.WriteLine($"{(int)unit}. {GetUnitLabel(unit)}");
        }
    }

    public static string GetUnitLabel(SpeedUnit unit)
    {
        return unit switch
        {
            SpeedUnit.KilobitsPerSecond => "Kbps",
            SpeedUnit.MegabitsPerSecond => "Mbps",
            SpeedUnit.GigabitsPerSecond => "Gbps",
            SpeedUnit.KilobytesPerSecond => "KB/s",
            SpeedUnit.MegabytesPerSecond => "MB/s",
            SpeedUnit.GigabytesPerSecond => "GB/s",

            _ => throw new ArgumentOutOfRangeException(nameof(unit))
        };
    }

    // Display the original speed and formatted conversion result.
    public static void DisplayResult(
        double speed,
        SpeedUnit sourceUnit,
        double result,
        SpeedUnit targetUnit)
    {
        Console.WriteLine("\n=== Conversion Result ===");
        Console.WriteLine("-------------------------");

        Console.WriteLine(
            $"Original speed:  {speed:G12} {GetUnitLabel(sourceUnit)}");

        Console.WriteLine(
            $"Converted speed: {result:G12} {GetUnitLabel(targetUnit)}");

        Console.WriteLine("-------------------------");
    }

    public static void DisplayDataSizeUnits()
    {
        foreach (DataSizeUnit unit in Enum.GetValues<DataSizeUnit>())
        {
            Console.WriteLine($"{(int)unit}. {GetUnitLabel(unit)}");
        }
    }

    public static string GetUnitLabel(DataSizeUnit unit)
    {
        return unit switch
        {
            DataSizeUnit.Bytes => "B",
            DataSizeUnit.Kilobytes => "KB",
            DataSizeUnit.Megabytes => "MB",
            DataSizeUnit.Gigabytes => "GB",
            DataSizeUnit.Terabytes => "TB",
            _ => throw new ArgumentOutOfRangeException(nameof(unit))
        };
    }

    public static void DisplayDataSizeResult(
        double size, DataSizeUnit sourceUnit, double result, DataSizeUnit targetUnit)
    {
        Console.WriteLine("\n=== Conversion Result ===");
        Console.WriteLine("-------------------------");
        Console.WriteLine($"Original size:  {size:G12} {GetUnitLabel(sourceUnit)}");
        Console.WriteLine($"Converted size: {result:G12} {GetUnitLabel(targetUnit)}");
        Console.WriteLine("-------------------------");
    }

    public static void DisplayDownloadTimeResult(
        double size, DataSizeUnit sizeUnit, double speed, SpeedUnit speedUnit,
        TimeSpan duration)
    {
        Console.WriteLine("\n=== Download Time Estimate ===");
        Console.WriteLine("-------------------------");
        Console.WriteLine($"File size: {size:G12} {GetUnitLabel(sizeUnit)}");
        Console.WriteLine($"Transfer rate: {speed:G12} {GetUnitLabel(speedUnit)}");
        Console.WriteLine($"Estimated download time: {FormatDuration(duration, size > 0)}");
        Console.WriteLine("Assumes a constant transfer rate without overhead.");
        Console.WriteLine("-------------------------");
    }

    private static string FormatDuration(TimeSpan duration, bool nonEmptyFile)
    {
        if (nonEmptyFile && duration.TotalSeconds < 1)
        {
            return "Less than 1 second";
        }

        var parts = new List<string>();
        if (duration.Days > 0) parts.Add($"{duration.Days}d");
        if (duration.Hours > 0) parts.Add($"{duration.Hours}h");
        if (duration.Minutes > 0) parts.Add($"{duration.Minutes}m");
        if (duration.Seconds > 0 || parts.Count == 0) parts.Add($"{duration.Seconds}s");
        return string.Join(" ", parts);
    }
}
