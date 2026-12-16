namespace SpeedConverter;

public static class Menu
{
    // Display the menu options to the user.
    public static void DisplayMenu()
    {
        Console.WriteLine("=== Speed Converter v0.1.2 ===");
        Console.WriteLine("------------------------");
        Console.WriteLine("1. Convert Mbps to MB/s");
        Console.WriteLine("2. Convert MB/s to Mbps");
        Console.WriteLine("3. Exit");

        Console.WriteLine("\nSelect an option:");
    }

    // Display the continuation prompt.
    public static void DisplayContinuePrompt()
    {
        Console.WriteLine("\nWould you like to perform another conversion? (Y/N)");
    }
}
    
    