// Initialise the loop control variable to keep the application running.
bool isRunning = true;

// Repeatedly display the menu and process user selections
// until the application is terminated.
while (isRunning)
{
    // Display the application title and available conversion options.
    Console.WriteLine("=== Speed Converter ===");
    Console.WriteLine("1. Convert Mbps to MB/s");
    Console.WriteLine("2. Convert MB/s to Mbps");
    Console.WriteLine("3. Exit");

    // Prompt the user to select a menu option.
    Console.WriteLine("\nSelect an option: ");

    // Parse the menu selection as an integer and determine whether
    // the conversion was successful.
    bool isOptionValid = int.TryParse(Console.ReadLine(), out int selectedOption);

    // Guard clause: terminate execution if the menu input is not an integer.
    if (!isOptionValid)
    {
        Console.WriteLine("Invalid menu input.");
        return;
    }

    // Option 1: Convert megabits per second (Mbps) to megabytes per second (MB/s).
    if (selectedOption == 1)
    {
        // Confirm the selected conversion option.
        Console.WriteLine("SELECTED: Convert Mbps to MB/s");

        // Request and parse the user's internet speed in Mbps.
        Console.WriteLine("Enter your internet speed in Mbps: ");
        bool isValid = float.TryParse(Console.ReadLine(), out float mbpsSpeed);

        // Reject non-numerical and negative values before performing the conversion.
        if (isValid && mbpsSpeed >= 0)
        {
            // Confirm successful input validation and display the original speed.
            Console.WriteLine("Input is valid\n");
            Console.WriteLine($"Internet speed: {mbpsSpeed} Mbps");

            // One byte consists of eight bits; divide by eight
            // to convert megabits per second to megabytes per second.
            float megabytesPerSecond = mbpsSpeed / 8;

            // Display the converted download speed in MB/s.
            Console.WriteLine($"Download speed: {megabytesPerSecond} MB/s");
        }
        else
        {
            // Inform the user that the supplied speed is invalid.
            Console.WriteLine("Input is invalid");
        }
    }

    // Option 2: Convert megabytes per second (MB/s) to megabits per second (Mbps).
    else if (selectedOption == 2)
    {
        // Confirm the selected conversion option.
        Console.WriteLine("SELECTED: Convert MB/s to Mbps");

        // Request and parse the user's internet speed in MB/s.
        Console.WriteLine("Enter your internet speed in MB/s: ");
        bool isValid = float.TryParse(Console.ReadLine(), out float megabytesPerSecond);

        // Reject non-numerical and negative values before performing the conversion.
        if (isValid && megabytesPerSecond >= 0)
        {
            // Display the original download speed in MB/s.
            Console.WriteLine($"Download speed: {megabytesPerSecond} MB/s");

            // One byte consists of eight bits; multiply by eight
            // to convert megabytes per second to megabits per second.
            float megabitsPerSecond = megabytesPerSecond * 8;

            // Display the converted internet speed in Mbps.
            Console.WriteLine($"Internet speed: {megabitsPerSecond} Mbps");
        }
        else
        {
            // Inform the user that the supplied speed is invalid.
            Console.WriteLine("Input is invalid");
        }
    }

    // Option 3: Terminate the application normally.
    else if (selectedOption == 3)
    {
        // Display an exit message before terminating execution.
        Console.WriteLine("Exiting program...");
        return;
    }

    // Handle integer selections outside the supported menu options.
    else
    {
        Console.WriteLine("Invalid menu option.");
    }

    // Return to the beginning of the loop to display the menu again.
}
