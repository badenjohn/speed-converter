// Controls the main application loop.
bool isRunning = true;

// Repeatedly display the menu and process user selections.
while (isRunning)
{
    DisplayMenu();

    Console.WriteLine("\nSelect an option: ");

    // Attempt to parse the user's menu selection as an integer.
    bool isOptionValid = TryReadOption(out int selectedOption);

    // Reject invalid input and return to the main menu.
    if (!isOptionValid)
    {
        Console.WriteLine("Invalid menu input.");
        continue;
    }

    // Execute the appropriate operation based on the selected menu option.
    switch (selectedOption)
    {
        // Convert megabits per second to megabytes per second.
        case 1:
        {
            Console.WriteLine("SELECTED: Convert Mbps to MB/s");

            Console.WriteLine("Enter your internet speed in Mbps:");
            bool isValid = TryReadSpeed(out float mbpsSpeed);

            // Reject unsuccessful parsing and negative speed values.
            if (!isValid || mbpsSpeed < 0)
            {
                Console.WriteLine("Input is invalid.");
                continue;
            }

            Console.WriteLine($"Internet speed: {mbpsSpeed} Mbps");

            // One byte contains eight bits, so divide by eight.
            float megabytesPerSecond = mbpsSpeed / 8;

            Console.WriteLine($"Download speed: {megabytesPerSecond} MB/s");

            break;
        }

        // Convert megabytes per second to megabits per second.
        case 2:
        {
            Console.WriteLine("SELECTED: Convert MB/s to Mbps");

            Console.WriteLine("Enter your speed in MB/s:");
            bool isValid = TryReadSpeed(out float megabytesPerSecond);

            // Reject unsuccessful parsing and negative speed values.
            if (!isValid || megabytesPerSecond < 0)
            {
                Console.WriteLine("Input is invalid.");
                continue;
            }

            Console.WriteLine($"Download speed: {megabytesPerSecond} MB/s");

            // One byte contains eight bits, so multiply by eight.
            float mbpsSpeed = megabytesPerSecond * 8;

            Console.WriteLine($"Internet speed: {mbpsSpeed} Mbps");

            break;
        }

        // Terminate the application.
        case 3:
            Console.WriteLine("Exiting program...");
            return;

        // Handle integer selections outside the supported menu options.
        default:
            Console.WriteLine("Invalid menu option.");
            break;
    }

    // Displays the application title and available conversion options.
    static void DisplayMenu()
    {
        Console.WriteLine("=== Speed Converter v0.1.1 ===");
        Console.WriteLine("1. Convert Mbps to MB/s");
        Console.WriteLine("2. Convert MB/s to Mbps");
        Console.WriteLine("3. Exit");
    }

    // Reads a menu selection and returns whether parsing succeeded.
    // The parsed integer is supplied through the output parameter.
    static bool TryReadOption(out int option)
    {
        bool isOptionValid = int.TryParse(Console.ReadLine(), out option);
        return isOptionValid;
    }

    // Provides reusable input parsing for both conversion options.
    // Returns whether parsing succeeded and supplies the parsed speed
    // through the output parameter.
    static bool TryReadSpeed(out float speed)
    {
        bool isValid = float.TryParse(Console.ReadLine(), out speed);
        return isValid;
    }
}
