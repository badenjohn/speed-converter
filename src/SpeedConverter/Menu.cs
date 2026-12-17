namespace SpeedConverter;

public static class Menu
{
    public enum MenuOption
    {
        Convert = 1,
        Exit = 2
    }

    // Display the menu options to the user.
    public static void DisplayMenu()
    {
        Console.WriteLine("=== Speed Converter v0.1.4 ===");
        Console.WriteLine("1. Convert a speed");
        Console.WriteLine("2. Exit");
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
}

