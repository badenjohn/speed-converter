namespace SpeedConverter;

public static class InputValidator
{
    private static string ReadRequiredLine()
    {
        string? line = Console.ReadLine();
        if (line is null)
        {
            throw new EndOfInputException();
        }

        return line;
    }

    // Attempt to parse the user's menu selection as an integer.
    public static bool TryReadOption(out int option)
    {
        return int.TryParse(ReadRequiredLine(), out option);
    }

    // Attempt to parse and validate the user's numerical speed.
    public static bool TryReadSpeed(out double speed)
    {
        return TryReadNonNegativeNumber(out speed);
    }

    public static bool TryReadPositiveSpeed(out double speed)
    {
        return TryReadSpeed(out speed) && speed > 0;
    }

    public static bool TryReadDataSize(out double size)
    {
        return TryReadNonNegativeNumber(out size);
    }

    private static bool TryReadNonNegativeNumber(out double value)
    {
        return double.TryParse(ReadRequiredLine(), out value)
            && double.IsFinite(value)
            && value >= 0;
    }

    public static bool TryReadDataSizeUnit(out DataSizeUnit unit)
    {
        bool isValid = TryReadOption(out int selectedUnit);
        unit = (DataSizeUnit)selectedUnit;
        return isValid && Enum.IsDefined(unit);
    }

    // Read and validate the user's continuation response.
    public static bool ReadContinueResponse()
    {
        while (true)
        {
            string response = ReadRequiredLine().Trim().ToLowerInvariant();

            if (response == "y")
            {
                return true;
            }
            else if (response == "n")
            {
                return false;
            }

            Console.WriteLine("Invalid input. Please enter Y or N.");
        }
    }

    // Read and validate the user's selected speed unit.
    public static bool TryReadSpeedUnit(out SpeedUnit unit)
    {
        bool isValid = int.TryParse(
            ReadRequiredLine(), out int selectedUnit);

        unit = (SpeedUnit)selectedUnit;

        return isValid && Enum.IsDefined(unit);
    }
}