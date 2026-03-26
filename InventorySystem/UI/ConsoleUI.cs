namespace InventorySystem.UI
{
    public static class ConsoleUI
    {
        private const int Width = 70;

        public static void PrintHeader(string title)
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔" + new string('═', Width) + "╗");
            Console.WriteLine("║" + title.PadLeft((Width + title.Length) / 2).PadRight(Width) + "║");
            Console.WriteLine("╚" + new string('═', Width) + "╝");
            Console.ResetColor();
        }

        public static void PrintSectionLine()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine(new string('─', Width + 2));
            Console.ResetColor();
        }

        public static void PrintSuccess(string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"  ✓ {message}");
            Console.ResetColor();
        }

        public static void PrintError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"  ✗ ERROR: {message}");
            Console.ResetColor();
        }

        public static void PrintWarning(string message)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"  ⚠ {message}");
            Console.ResetColor();
        }

        public static void PrintInfo(string message)
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"  {message}");
            Console.ResetColor();
        }

        public static void PrintMenuOption(string key, string label)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write($"  [{key}]");
            Console.ResetColor();
            Console.WriteLine($" {label}");
        }

        public static string ReadInput(string prompt)
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write($"  {prompt}: ");
            Console.ResetColor();
            return Console.ReadLine()?.Trim() ?? "";
        }

        public static string ReadPassword(string prompt)
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write($"  {prompt}: ");
            Console.ResetColor();

            string password = "";
            ConsoleKeyInfo key;
            do
            {
                key = Console.ReadKey(true);
                if (key.Key != ConsoleKey.Backspace && key.Key != ConsoleKey.Enter)
                {
                    password += key.KeyChar;
                    Console.Write("*");
                }
                else if (key.Key == ConsoleKey.Backspace && password.Length > 0)
                {
                    password = password[..^1];
                    Console.Write("\b \b");
                }
            } while (key.Key != ConsoleKey.Enter);
            Console.WriteLine();
            return password;
        }

        public static int ReadInt(string prompt, int min = int.MinValue, int max = int.MaxValue)
        {
            while (true)
            {
                string input = ReadInput(prompt);
                if (int.TryParse(input, out int value) && value >= min && value <= max)
                    return value;
                PrintError($"Please enter a valid integer between {min} and {max}.");
            }
        }

        public static decimal ReadDecimal(string prompt, decimal min = 0)
        {
            while (true)
            {
                string input = ReadInput(prompt);
                if (decimal.TryParse(input, out decimal value) && value >= min)
                    return value;
                PrintError($"Please enter a valid decimal number (minimum: {min}).");
            }
        }

        public static bool Confirm(string prompt)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write($"  {prompt} (y/n): ");
            Console.ResetColor();
            string input = Console.ReadLine()?.Trim().ToLower() ?? "n";
            return input == "y" || input == "yes";
        }

        public static void PressAnyKey()
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("  Press any key to continue...");
            Console.ResetColor();
            Console.ReadKey(true);
        }
    }
}
