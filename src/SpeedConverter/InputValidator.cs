namespace SpeedConverter;

public static class InputValidator
{
    // Attempt to parse the user's menu selection as an integer.
    public static bool TryReadOption(out int option)
    {
        return int.TryParse(Console.ReadLine(), out option);
    }

    // Attempt to parse and validate the user's numerical speed.
    public static bool TryReadSpeed(out float speed)
    {
        return float.TryParse(Console.ReadLine(), out speed)
            && float.IsFinite(speed)
            && speed >= 0;
    }

// Read and validate the user's continuation response.
public static bool ReadContinueResponse()
    {
        while (true)
        {
            string? response = Console.ReadLine()?.Trim().ToLowerInvariant();

            if (response == "y")
            {
                return true;
            }
            else if (response == "n" || response == null)
            {
                return false;
            }

            Console.WriteLine("Invalid input. Please enter Y or N.");
        }
    }

}