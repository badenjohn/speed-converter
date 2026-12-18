using SpeedConverter;

bool isRunning = true;

try
{
    while (isRunning)
    {
        Menu.DisplayMenu();

        if (!InputValidator.TryReadOption(out int selectedOption))
        {
            Console.WriteLine("Invalid menu input.");
            continue;
        }

        bool completed;

        switch ((Menu.MenuOption)selectedOption)
        {
            case Menu.MenuOption.Convert:
                completed = ConvertSpeed();
                break;

            case Menu.MenuOption.EstimateDownloadTime:
                completed = EstimateDownloadTime();
                break;

            case Menu.MenuOption.ConvertDataSize:
                completed = ConvertDataSize();
                break;

            case Menu.MenuOption.Exit:
                Console.WriteLine("Exiting program...");
                isRunning = false;
                continue;

            default:
                Console.WriteLine("Invalid menu option.");
                continue;
        }

        if (completed)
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

static bool ConvertSpeed()
{
    Console.WriteLine("\nSelect your source unit:");
    Menu.DisplaySpeedUnits();

    if (!InputValidator.TryReadSpeedUnit(out SpeedUnit sourceUnit))
    {
        Console.WriteLine("Invalid source unit.");
        return false;
    }

    Console.WriteLine("\nEnter your speed:");

    if (!InputValidator.TryReadSpeed(out double speed))
    {
        Console.WriteLine("Invalid speed.");
        return false;
    }

    Console.WriteLine("\nSelect your target unit:");
    Menu.DisplaySpeedUnits();

    if (!InputValidator.TryReadSpeedUnit(out SpeedUnit targetUnit))
    {
        Console.WriteLine("Invalid target unit.");
        return false;
    }

    double result = SpeedConv.Convert(speed, sourceUnit, targetUnit);

    if (!double.IsFinite(result))
    {
        Console.WriteLine("Invalid conversion result.");
        return false;
    }

    Menu.DisplayResult(speed, sourceUnit, result, targetUnit);
    return true;
}

static bool ConvertDataSize()
{
    Console.WriteLine("\nSelect your source data-size unit:");
    Menu.DisplayDataSizeUnits();

    if (!InputValidator.TryReadDataSizeUnit(out DataSizeUnit sourceUnit))
    {
        Console.WriteLine("Invalid source unit.");
        return false;
    }

    Console.WriteLine("\nEnter your data size:");

    if (!InputValidator.TryReadDataSize(out double size))
    {
        Console.WriteLine("Invalid data size.");
        return false;
    }

    Console.WriteLine("\nSelect your target data-size unit:");
    Menu.DisplayDataSizeUnits();

    if (!InputValidator.TryReadDataSizeUnit(out DataSizeUnit targetUnit))
    {
        Console.WriteLine("Invalid target unit.");
        return false;
    }

    double result = DataSizeConv.Convert(size, sourceUnit, targetUnit);

    if (!double.IsFinite(result))
    {
        Console.WriteLine("Invalid conversion result.");
        return false;
    }

    Menu.DisplayDataSizeResult(size, sourceUnit, result, targetUnit);
    return true;
}

static bool EstimateDownloadTime()
{
    Console.WriteLine("\nSelect your file-size unit:");
    Menu.DisplayDataSizeUnits();

    if (!InputValidator.TryReadDataSizeUnit(out DataSizeUnit sizeUnit))
    {
        Console.WriteLine("Invalid file-size unit.");
        return false;
    }

    Console.WriteLine("\nEnter your file size:");

    if (!InputValidator.TryReadDataSize(out double size))
    {
        Console.WriteLine("Invalid data size.");
        return false;
    }

    Console.WriteLine("\nSelect your transfer rate unit:");
    Menu.DisplaySpeedUnits();

    if (!InputValidator.TryReadSpeedUnit(out SpeedUnit speedUnit))
    {
        Console.WriteLine("Invalid transfer rate unit.");
        return false;
    }

    Console.WriteLine("\nEnter your transfer rate:");

    if (!InputValidator.TryReadPositiveSpeed(out double speed))
    {
        Console.WriteLine("Invalid transfer rate. Enter a finite value greater than zero.");
        return false;
    }

    if (!DownloadTimeEstimator.TryEstimate(size, sizeUnit, speed, speedUnit, out TimeSpan duration))
    {
        Console.WriteLine("Invalid download time. The result exceeds the supported range.");
        return false;
    }

    Menu.DisplayDownloadTimeResult(size, sizeUnit, speed, speedUnit, duration);
    return true;
}
