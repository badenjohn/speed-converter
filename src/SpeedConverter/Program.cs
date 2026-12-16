bool isRunning = true;

while (isRunning)
{
    DisplayMenu();

    Console.WriteLine("\nSelect an option: ");

    bool isOptionValid = TryReadOption(out int selectedOption);

    if (!isOptionValid)
    {
        Console.WriteLine("Invalid menu input.");
        continue;
    }

    // Separate case blocks allow local variable names to be reused safely.
    switch (selectedOption)
    {
        case 1:
        {
            Console.WriteLine("SELECTED: Convert Mbps to MB/s");

            Console.WriteLine("Enter your internet speed in Mbps:");
            bool isValid = TryReadSpeed(out float mbpsSpeed);

            if (!isValid || mbpsSpeed < 0)
            {
                Console.WriteLine("Input is invalid.");
                continue;
            }

            Console.WriteLine($"Internet speed: {mbpsSpeed} Mbps");

            // Eight bits per byte; Mbps and MB/s use the same decimal prefix.
            float megabytesPerSecond = mbpsSpeed / 8;

            Console.WriteLine($"Download speed: {megabytesPerSecond} MB/s");

            break;
        }

        case 2:
        {
            Console.WriteLine("SELECTED: Convert MB/s to Mbps");

            Console.WriteLine("Enter your speed in MB/s:");
            bool isValid = TryReadSpeed(out float megabytesPerSecond);

            if (!isValid || megabytesPerSecond < 0)
            {
                Console.WriteLine("Input is invalid.");
                continue;
            }

            Console.WriteLine($"Download speed: {megabytesPerSecond} MB/s");

            float mbpsSpeed = megabytesPerSecond * 8;

            Console.WriteLine($"Internet speed: {mbpsSpeed} Mbps");

            break;
        }

        case 3:
            Console.WriteLine("Exiting program...");
            return;

        default:
            Console.WriteLine("Invalid menu option.");
            break;
    }

    static void DisplayMenu()
    {
        Console.WriteLine("=== Speed Converter v0.1.1 ===");
        Console.WriteLine("1. Convert Mbps to MB/s");
        Console.WriteLine("2. Convert MB/s to Mbps");
        Console.WriteLine("3. Exit");
    }

    static bool TryReadOption(out int option)
    {
        bool isOptionValid = int.TryParse(Console.ReadLine(), out option);
        return isOptionValid;
    }

    static bool TryReadSpeed(out float speed)
    {
        bool isValid = float.TryParse(Console.ReadLine(), out speed);
        return isValid;
    }
}
