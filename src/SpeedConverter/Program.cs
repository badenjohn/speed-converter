bool isRunning = true;

while (isRunning){
    // Display the application title and available conversion options.
    Console.WriteLine("=== Speed Converter ===");
    Console.WriteLine("1. Convert Mbps to MB/s");
    Console.WriteLine("2. Convert MB/s to Mbps");
    Console.WriteLine("3. Exit");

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
        Console.WriteLine("SELECTED: Convert Mbps to MB/s");

        // Request and parse the user's internet speed in Mbps.
        Console.WriteLine("Enter your internet speed in Mbps: ");
        bool isValid = float.TryParse(Console.ReadLine(), out float mbpsSpeed);

        // Reject non-numerical and negative values before performing the conversion.
        if (isValid && mbpsSpeed >= 0)
        {
            Console.WriteLine("Input is valid\n");
            Console.WriteLine($"Internet speed: {mbpsSpeed} Mbps");

            // One byte consists of eight bits; divide by eight
            // to convert megabits per second to megabytes per second.
            float megabytesPerSecond = mbpsSpeed / 8;

            Console.WriteLine($"Download speed: {megabytesPerSecond} MB/s");
        }
        else
        {
            Console.WriteLine("Input is invalid");
        }
    }

    // Option 2: Convert megabytes per second (MB/s) to megabits per second (Mbps).
    else if (selectedOption == 2)
    {
        Console.WriteLine("SELECTED: Convert MB/s to Mbps");

        // Request and parse the user's internet speed in MB/s.
        Console.WriteLine("Enter your internet speed in MB/s: ");
        bool isValid = float.TryParse(Console.ReadLine(), out float megabytesPerSecond);

        // Reject non-numerical and negative values before performing the conversion.
        if (isValid && megabytesPerSecond >= 0)
        {
            Console.WriteLine($"Download speed: {megabytesPerSecond} MB/s");

            // One byte consists of eight bits; multiply by eight
            // to convert megabytes per second to megabits per second.
            float megabitsPerSecond = megabytesPerSecond * 8;

            Console.WriteLine($"Internet speed: {megabitsPerSecond} Mbps");
        }
        else
        {
            Console.WriteLine("Input is invalid");
        }
    }

    // Option 3: Terminate the application normally.
    else if (selectedOption == 3)
    {
        Console.WriteLine("Exiting program...");
        return;
    }

    // Handle integer selections outside the supported menu options.
    else
    {
        Console.WriteLine("Invalid menu option.");
    }

}
