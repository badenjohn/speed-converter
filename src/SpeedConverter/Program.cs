using SpeedConverter;

bool isRunning = true;

try
{
    while (isRunning)
    {
        Menu.DisplayMenu();

        // Read and validate the selected menu option.
        if (!InputValidator.TryReadOption(out int selectedOption))
        {
            Console.WriteLine("Invalid menu input.");
            continue;
        }

        switch ((Menu.MenuOption)selectedOption)
        {
            case Menu.MenuOption.Convert:
                {
                    // Request the source unit.
                    Console.WriteLine("\nSelect your source unit:");
                    Menu.DisplaySpeedUnits();

                    if (!InputValidator.TryReadSpeedUnit(out SpeedUnit sourceUnit))
                    {
                        Console.WriteLine("Invalid source unit.");
                        continue;
                    }

                    // Request the numerical speed.
                    Console.WriteLine("\nEnter your speed:");

                    if (!InputValidator.TryReadSpeed(out double speed))
                    {
                        Console.WriteLine("Invalid speed.");
                        continue;
                    }

                    // Request the target unit.
                    Console.WriteLine("\nSelect your target unit:");
                    Menu.DisplaySpeedUnits();

                    if (!InputValidator.TryReadSpeedUnit(out SpeedUnit targetUnit))
                    {
                        Console.WriteLine("Invalid target unit.");
                        continue;
                    }

                    // Delegate the calculation to the conversion engine.
                    double result = SpeedConv.Convert(
                        speed,
                        sourceUnit,
                        targetUnit
                    );

                    // Reject conversion results that exceed the supported range.
                    if (!double.IsFinite(result))
                    {
                        Console.WriteLine("Invalid conversion result.");
                        continue;
                    }

                    // Display the original speed and converted result.
                    Menu.DisplayResult(speed, sourceUnit, result, targetUnit);

                    break;
                }

            case Menu.MenuOption.Exit:
                {
                    Console.WriteLine("Exiting program...");
                    isRunning = false;
                    break;
                }

            default:
                {
                    Console.WriteLine("Invalid menu option.");
                    continue;
                }
        }

        // Ask whether the user wishes to perform another conversion.
        if (isRunning)
        {
            Menu.DisplayContinuePrompt();
            isRunning = InputValidator.ReadContinueResponse();

            if (!Console.IsOutputRedirected)
            {
                Console.Clear();
            }
        }
    }
}
catch (EndOfInputException)
{
    Console.WriteLine("\nEnd of input reached. Exiting...");
}