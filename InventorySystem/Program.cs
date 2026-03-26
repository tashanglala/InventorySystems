using InventorySystem.Menus;
using InventorySystem.Services;
using InventorySystem.UI;

class Program
{
    static void Main(string[] args)
    {
        Console.Title = "CLI Inventory Management System";
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        var manager = new InventoryManager();
        var menu = new MainMenu(manager);

        bool running = true;
        while (running)
        {
            bool loggedIn = menu.ShowLoginScreen();
            if (loggedIn)
            {
                menu.Show();
            }
            else
            {
                Console.Clear();
                ConsoleUI.PrintHeader("CLI-BASED INVENTORY MANAGEMENT SYSTEM");
                Console.WriteLine();
                ConsoleUI.PrintWarning("Login failed. Please try again.");
                Console.WriteLine();
                ConsoleUI.PrintMenuOption("1", "Try Again");
                ConsoleUI.PrintMenuOption("0", "Exit");
                Console.WriteLine();
                string choice = ConsoleUI.ReadInput("Enter choice");
                if (choice != "1") running = false;
            }
        }

        Console.Clear();
        ConsoleUI.PrintHeader("GOODBYE");
        ConsoleUI.PrintInfo("Thank you for using the Inventory Management System.");
        Console.WriteLine();
    }
}
