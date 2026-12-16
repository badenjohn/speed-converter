using SpeedConverter;

bool isRunning = true;

while (isRunning)
{
    // Display the application menu.
    Menu.DisplayMenu();

    // Read and validate the selected menu option.
    if (!InputValidator.TryReadOption(out int selectedOption))
    {
        Console.WriteLine("Invalid menu input.");
        continue;
    }

    switch (selectedOption)
    {
        case 1:
        {
            Console.WriteLine("SELECTED: Convert Mbps to MB/s");
            Console.WriteLine("Enter your internet speed in Mbps:");

            if (!InputValidator.TryReadSpeed(out float mbpsSpeed))
            {
                Console.WriteLine("Input is invalid.");
                continue;
            }

            // Delegate the calculation to the SpeedConverter class.
            float megabytesPerSecond =
                SpeedConv.ConvertToMegabytes(mbpsSpeed);

            Console.WriteLine($"Internet speed: {mbpsSpeed} Mbps");
            Console.WriteLine($"Download speed: {megabytesPerSecond} MB/s");

            break;
        }

        case 2:
        {
            Console.WriteLine("SELECTED: Convert MB/s to Mbps");
            Console.WriteLine("Enter your speed in MB/s:");

            if (!InputValidator.TryReadSpeed(out float megabytesPerSecond))
            {
                Console.WriteLine("Input is invalid.");
                continue;
            }

            // Delegate the calculation to the SpeedConverter class.
            float mbpsSpeed =
                SpeedConv.ConvertToMegabits(megabytesPerSecond);

            Console.WriteLine($"Download speed: {megabytesPerSecond} MB/s");
            Console.WriteLine($"Internet speed: {mbpsSpeed} Mbps");

            break;
        }

        case 3:
            Console.WriteLine("Exiting program...");
            isRunning = false;
            break;

        default:
            Console.WriteLine("Invalid menu option.");
            continue;
    }

    // Ask the user if they want to perform another conversion.
    if (isRunning)
    {
        Menu.DisplayContinuePrompt();
        isRunning = InputValidator.ReadContinueResponse();

        // Clear only an interactive console; automated tests pipe input and output.
        if (!Console.IsOutputRedirected)
        {
            Console.Clear();
        }
    }
}