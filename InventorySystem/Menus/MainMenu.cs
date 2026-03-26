using InventorySystem.Models;
using InventorySystem.Services;
using InventorySystem.UI;

namespace InventorySystem.Menus
{
    public class MainMenu
    {
        private readonly InventoryManager _manager;

        public MainMenu(InventoryManager manager)
        {
            _manager = manager;
        }

        // ═══════════════════════════════════════════════════════════
        //  LOGIN
        // ═══════════════════════════════════════════════════════════

        public bool ShowLoginScreen()
        {
            Console.Clear();
            ConsoleUI.PrintHeader("CLI-BASED INVENTORY MANAGEMENT SYSTEM");
            Console.WriteLine();
            ConsoleUI.PrintInfo("Please log in to continue.");
            Console.WriteLine();

            try
            {
                string username = ConsoleUI.ReadInput("Username");
                string password = ConsoleUI.ReadPassword("Password");

                if (_manager.Login(username, password))
                {
                    ConsoleUI.PrintSuccess($"Welcome, {_manager.CurrentUser.FullName}! ({_manager.CurrentUser.Role})");
                    ConsoleUI.PressAnyKey();
                    return true;
                }
                else
                {
                    ConsoleUI.PrintError("Invalid username or password.");
                    ConsoleUI.PressAnyKey();
                    return false;
                }
            }
            catch (Exception ex)
            {
                ConsoleUI.PrintError(ex.Message);
                ConsoleUI.PressAnyKey();
                return false;
            }
        }

        // ═══════════════════════════════════════════════════════════
        //  MAIN MENU
        // ═══════════════════════════════════════════════════════════

        public void Show()
        {
            bool running = true;
            while (running)
            {
                Console.Clear();
                ConsoleUI.PrintHeader("MAIN MENU");
                ConsoleUI.PrintInfo($"Logged in as: {_manager.CurrentUser.FullName} ({_manager.CurrentUser.Role})");
                Console.WriteLine();

                ConsoleUI.PrintMenuOption("1", "Category Management");
                ConsoleUI.PrintMenuOption("2", "Supplier Management");
                ConsoleUI.PrintMenuOption("3", "Product Management");
                ConsoleUI.PrintMenuOption("4", "Stock Management");
                ConsoleUI.PrintMenuOption("5", "Transaction History");
                ConsoleUI.PrintMenuOption("6", "Inventory Reports");
                if (_manager.CurrentUser.Role == UserRole.Admin)
                    ConsoleUI.PrintMenuOption("7", "User Management");
                ConsoleUI.PrintMenuOption("0", "Logout");
                Console.WriteLine();

                string choice = ConsoleUI.ReadInput("Enter choice");

                switch (choice)
                {
                    case "1": ShowCategoryMenu(); break;
                    case "2": ShowSupplierMenu(); break;
                    case "3": ShowProductMenu(); break;
                    case "4": ShowStockMenu(); break;
                    case "5": ShowTransactionHistory(); break;
                    case "6": ShowReports(); break;
                    case "7":
                        if (_manager.CurrentUser.Role == UserRole.Admin)
                            ShowUserMenu();
                        else
                            ConsoleUI.PrintError("Access denied.");
                        break;
                    case "0":
                        running = false;
                        _manager.Logout();
                        break;
                    default:
                        ConsoleUI.PrintWarning("Invalid choice. Try again.");
                        ConsoleUI.PressAnyKey();
                        break;
                }
            }
        }

        // ═══════════════════════════════════════════════════════════
        //  CATEGORY MENU
        // ═══════════════════════════════════════════════════════════

        private void ShowCategoryMenu()
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                ConsoleUI.PrintHeader("CATEGORY MANAGEMENT");
                ConsoleUI.PrintMenuOption("1", "Add Category");
                ConsoleUI.PrintMenuOption("2", "View All Categories");
                ConsoleUI.PrintMenuOption("0", "Back");
                Console.WriteLine();

                string choice = ConsoleUI.ReadInput("Enter choice");
                switch (choice)
                {
                    case "1": AddCategory(); break;
                    case "2": ViewCategories(); break;
                    case "0": back = true; break;
                    default:
                        ConsoleUI.PrintWarning("Invalid choice.");
                        ConsoleUI.PressAnyKey();
                        break;
                }
            }
        }

        private void AddCategory()
        {
            Console.Clear();
            ConsoleUI.PrintHeader("ADD CATEGORY");
            try
            {
                string name = ConsoleUI.ReadInput("Category Name");
                if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name cannot be empty.");
                string desc = ConsoleUI.ReadInput("Description (optional)");

                _manager.AddCategory(name, desc);
                ConsoleUI.PrintSuccess($"Category '{name}' added successfully.");
            }
            catch (Exception ex)
            {
                ConsoleUI.PrintError(ex.Message);
            }
            ConsoleUI.PressAnyKey();
        }

        private void ViewCategories()
        {
            Console.Clear();
            ConsoleUI.PrintHeader("ALL CATEGORIES");
            var categories = _manager.GetAllCategories();
            if (categories.Count == 0)
            {
                ConsoleUI.PrintWarning("No categories found.");
            }
            else
            {
                foreach (var cat in categories)
                    ConsoleUI.PrintInfo(cat.ToString());
            }
            ConsoleUI.PressAnyKey();
        }

        // ═══════════════════════════════════════════════════════════
        //  SUPPLIER MENU
        // ═══════════════════════════════════════════════════════════

        private void ShowSupplierMenu()
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                ConsoleUI.PrintHeader("SUPPLIER MANAGEMENT");
                ConsoleUI.PrintMenuOption("1", "Add Supplier");
                ConsoleUI.PrintMenuOption("2", "View All Suppliers");
                ConsoleUI.PrintMenuOption("0", "Back");
                Console.WriteLine();

                string choice = ConsoleUI.ReadInput("Enter choice");
                switch (choice)
                {
                    case "1": AddSupplier(); break;
                    case "2": ViewSuppliers(); break;
                    case "0": back = true; break;
                    default:
                        ConsoleUI.PrintWarning("Invalid choice.");
                        ConsoleUI.PressAnyKey();
                        break;
                }
            }
        }

        private void AddSupplier()
        {
            Console.Clear();
            ConsoleUI.PrintHeader("ADD SUPPLIER");
            try
            {
                string name = ConsoleUI.ReadInput("Supplier Name");
                if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name cannot be empty.");
                string contact = ConsoleUI.ReadInput("Contact Person");
                string phone = ConsoleUI.ReadInput("Phone Number");
                string email = ConsoleUI.ReadInput("Email Address");

                _manager.AddSupplier(name, contact, phone, email);
                ConsoleUI.PrintSuccess($"Supplier '{name}' added successfully.");
            }
            catch (Exception ex)
            {
                ConsoleUI.PrintError(ex.Message);
            }
            ConsoleUI.PressAnyKey();
        }

        private void ViewSuppliers()
        {
            Console.Clear();
            ConsoleUI.PrintHeader("ALL SUPPLIERS");
            var suppliers = _manager.GetAllSuppliers();
            if (suppliers.Count == 0)
            {
                ConsoleUI.PrintWarning("No suppliers found.");
            }
            else
            {
                foreach (var s in suppliers)
                    ConsoleUI.PrintInfo(s.ToString());
            }
            ConsoleUI.PressAnyKey();
        }

        // ═══════════════════════════════════════════════════════════
        //  PRODUCT MENU
        // ═══════════════════════════════════════════════════════════

        private void ShowProductMenu()
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                ConsoleUI.PrintHeader("PRODUCT MANAGEMENT");
                ConsoleUI.PrintMenuOption("1", "Add Product");
                ConsoleUI.PrintMenuOption("2", "View All Products");
                ConsoleUI.PrintMenuOption("3", "Search Product");
                ConsoleUI.PrintMenuOption("4", "Update Product");
                ConsoleUI.PrintMenuOption("5", "Delete Product");
                ConsoleUI.PrintMenuOption("0", "Back");
                Console.WriteLine();

                string choice = ConsoleUI.ReadInput("Enter choice");
                switch (choice)
                {
                    case "1": AddProduct(); break;
                    case "2": ViewAllProducts(); break;
                    case "3": SearchProduct(); break;
                    case "4": UpdateProduct(); break;
                    case "5": DeleteProduct(); break;
                    case "0": back = true; break;
                    default:
                        ConsoleUI.PrintWarning("Invalid choice.");
                        ConsoleUI.PressAnyKey();
                        break;
                }
            }
        }

        private void AddProduct()
        {
            Console.Clear();
            ConsoleUI.PrintHeader("ADD PRODUCT");
            try
            {
                // Show available categories and suppliers first
                var cats = _manager.GetAllCategories();
                var sups = _manager.GetAllSuppliers();

                if (cats.Count == 0 || sups.Count == 0)
                {
                    ConsoleUI.PrintWarning("You need at least one category and one supplier before adding a product.");
                    ConsoleUI.PressAnyKey();
                    return;
                }

                ConsoleUI.PrintInfo("Available Categories:");
                foreach (var c in cats) ConsoleUI.PrintInfo($"  {c}");
                Console.WriteLine();
                ConsoleUI.PrintInfo("Available Suppliers:");
                foreach (var s in sups) ConsoleUI.PrintInfo($"  {s}");
                Console.WriteLine();

                string name = ConsoleUI.ReadInput("Product Name");
                if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name cannot be empty.");

                string desc = ConsoleUI.ReadInput("Description");
                decimal price = ConsoleUI.ReadDecimal("Price (PHP)", 0);
                int qty = ConsoleUI.ReadInt("Initial Quantity", 0);
                int catId = ConsoleUI.ReadInt("Category ID", 1);
                int supId = ConsoleUI.ReadInt("Supplier ID", 1);
                int threshold = ConsoleUI.ReadInt("Low Stock Threshold", 0);

                _manager.AddProduct(name, desc, price, qty, catId, supId, threshold);
                ConsoleUI.PrintSuccess($"Product '{name}' added successfully.");
            }
            catch (Exception ex)
            {
                ConsoleUI.PrintError(ex.Message);
            }
            ConsoleUI.PressAnyKey();
        }

        private void ViewAllProducts()
        {
            Console.Clear();
            ConsoleUI.PrintHeader("ALL PRODUCTS");
            var products = _manager.GetAllProducts();
            if (products.Count == 0)
            {
                ConsoleUI.PrintWarning("No products found.");
            }
            else
            {
                PrintProductTable(products);
            }
            ConsoleUI.PressAnyKey();
        }

        private void SearchProduct()
        {
            Console.Clear();
            ConsoleUI.PrintHeader("SEARCH PRODUCT");
            try
            {
                string keyword = ConsoleUI.ReadInput("Enter keyword");
                if (string.IsNullOrWhiteSpace(keyword)) throw new ArgumentException("Keyword cannot be empty.");

                var results = _manager.SearchProducts(keyword);
                Console.WriteLine();
                if (results.Count == 0)
                {
                    ConsoleUI.PrintWarning($"No products found matching '{keyword}'.");
                }
                else
                {
                    ConsoleUI.PrintSuccess($"{results.Count} product(s) found:");
                    PrintProductTable(results);
                }
            }
            catch (Exception ex)
            {
                ConsoleUI.PrintError(ex.Message);
            }
            ConsoleUI.PressAnyKey();
        }

        private void UpdateProduct()
        {
            Console.Clear();
            ConsoleUI.PrintHeader("UPDATE PRODUCT");
            try
            {
                ViewAllProducts();

                int id = ConsoleUI.ReadInt("Enter Product ID to update", 1);
                var product = _manager.GetProductById(id)
                    ?? throw new ArgumentException($"Product ID {id} not found.");

                ConsoleUI.PrintInfo($"Updating: {product.Name}");
                ConsoleUI.PrintInfo("(Press Enter to keep current value)");
                Console.WriteLine();

                var cats = _manager.GetAllCategories();
                var sups = _manager.GetAllSuppliers();
                ConsoleUI.PrintInfo("Available Categories:");
                foreach (var c in cats) ConsoleUI.PrintInfo($"  {c}");
                ConsoleUI.PrintInfo("Available Suppliers:");
                foreach (var s in sups) ConsoleUI.PrintInfo($"  {s}");
                Console.WriteLine();

                string name = ConsoleUI.ReadInput($"Name [{product.Name}]");
                if (string.IsNullOrWhiteSpace(name)) name = product.Name;

                string desc = ConsoleUI.ReadInput($"Description [{product.Description}]");
                if (string.IsNullOrWhiteSpace(desc)) desc = product.Description;

                string priceInput = ConsoleUI.ReadInput($"Price [{product.Price:F2}]");
                decimal price = string.IsNullOrWhiteSpace(priceInput) ? product.Price : decimal.Parse(priceInput);

                string catInput = ConsoleUI.ReadInput($"Category ID [{product.CategoryId}]");
                int catId = string.IsNullOrWhiteSpace(catInput) ? product.CategoryId : int.Parse(catInput);

                string supInput = ConsoleUI.ReadInput($"Supplier ID [{product.SupplierId}]");
                int supId = string.IsNullOrWhiteSpace(supInput) ? product.SupplierId : int.Parse(supInput);

                string thrInput = ConsoleUI.ReadInput($"Low Stock Threshold [{product.LowStockThreshold}]");
                int threshold = string.IsNullOrWhiteSpace(thrInput) ? product.LowStockThreshold : int.Parse(thrInput);

                _manager.UpdateProduct(id, name, desc, price, catId, supId, threshold);
                ConsoleUI.PrintSuccess("Product updated successfully.");
            }
            catch (Exception ex)
            {
                ConsoleUI.PrintError(ex.Message);
            }
            ConsoleUI.PressAnyKey();
        }

        private void DeleteProduct()
        {
            Console.Clear();
            ConsoleUI.PrintHeader("DELETE PRODUCT");
            try
            {
                ViewAllProducts();
                int id = ConsoleUI.ReadInt("Enter Product ID to delete", 1);
                var product = _manager.GetProductById(id)
                    ?? throw new ArgumentException($"Product ID {id} not found.");

                ConsoleUI.PrintWarning($"You are about to delete: {product.Name}");
                if (ConsoleUI.Confirm("Are you sure?"))
                {
                    _manager.DeleteProduct(id);
                    ConsoleUI.PrintSuccess("Product deleted successfully.");
                }
                else
                {
                    ConsoleUI.PrintInfo("Deletion cancelled.");
                }
            }
            catch (Exception ex)
            {
                ConsoleUI.PrintError(ex.Message);
            }
            ConsoleUI.PressAnyKey();
        }

        // ═══════════════════════════════════════════════════════════
        //  STOCK MENU
        // ═══════════════════════════════════════════════════════════

        private void ShowStockMenu()
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                ConsoleUI.PrintHeader("STOCK MANAGEMENT");
                ConsoleUI.PrintMenuOption("1", "Restock Product");
                ConsoleUI.PrintMenuOption("2", "Deduct Stock");
                ConsoleUI.PrintMenuOption("0", "Back");
                Console.WriteLine();

                string choice = ConsoleUI.ReadInput("Enter choice");
                switch (choice)
                {
                    case "1": RestockProduct(); break;
                    case "2": DeductStock(); break;
                    case "0": back = true; break;
                    default:
                        ConsoleUI.PrintWarning("Invalid choice.");
                        ConsoleUI.PressAnyKey();
                        break;
                }
            }
        }

        private void RestockProduct()
        {
            Console.Clear();
            ConsoleUI.PrintHeader("RESTOCK PRODUCT");
            try
            {
                PrintProductTable(_manager.GetAllProducts());
                int id = ConsoleUI.ReadInt("Enter Product ID", 1);
                int qty = ConsoleUI.ReadInt("Quantity to Add", 1);
                string remarks = ConsoleUI.ReadInput("Remarks (optional)");

                _manager.RestockProduct(id, qty, remarks);
                var product = _manager.GetProductById(id);
                ConsoleUI.PrintSuccess($"Restocked successfully. New quantity: {product.Quantity}");
            }
            catch (Exception ex)
            {
                ConsoleUI.PrintError(ex.Message);
            }
            ConsoleUI.PressAnyKey();
        }

        private void DeductStock()
        {
            Console.Clear();
            ConsoleUI.PrintHeader("DEDUCT STOCK");
            try
            {
                PrintProductTable(_manager.GetAllProducts());
                int id = ConsoleUI.ReadInt("Enter Product ID", 1);
                int qty = ConsoleUI.ReadInt("Quantity to Deduct", 1);
                string remarks = ConsoleUI.ReadInput("Remarks (optional)");

                _manager.DeductStock(id, qty, remarks);
                var product = _manager.GetProductById(id);
                ConsoleUI.PrintSuccess($"Stock deducted successfully. New quantity: {product.Quantity}");
                if (product.IsLowStock)
                    ConsoleUI.PrintWarning($"⚠ LOW STOCK ALERT: Only {product.Quantity} unit(s) remaining!");
            }
            catch (Exception ex)
            {
                ConsoleUI.PrintError(ex.Message);
            }
            ConsoleUI.PressAnyKey();
        }

        // ═══════════════════════════════════════════════════════════
        //  TRANSACTION HISTORY
        // ═══════════════════════════════════════════════════════════

        private void ShowTransactionHistory()
        {
            Console.Clear();
            ConsoleUI.PrintHeader("TRANSACTION HISTORY");
            var transactions = _manager.GetAllTransactions();
            if (transactions.Count == 0)
            {
                ConsoleUI.PrintWarning("No transactions recorded yet.");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.DarkCyan;
                Console.WriteLine($"  {"#",-5} {"Date & Time",-17} {"Type",-15} {"Product",-22} {"Before",6} {"After",6} {"Change",7} {"By",-10} {"Remarks"}");
                ConsoleUI.PrintSectionLine();
                Console.ResetColor();
                foreach (var t in transactions)
                {
                    string change = t.QuantityChanged >= 0 ? $"+{t.QuantityChanged}" : $"{t.QuantityChanged}";
                    Console.ForegroundColor = t.Type == TransactionType.StockIn ? ConsoleColor.Green :
                                              t.Type == TransactionType.StockOut ? ConsoleColor.Red :
                                              ConsoleColor.Gray;
                    Console.WriteLine($"  {t.Id,-5} {t.Timestamp:MM/dd/yy HH:mm}  {t.Type,-15} {t.ProductName,-22} " +
                                      $"{t.QuantityBefore,6} {t.QuantityAfter,6} {change,7}   {t.PerformedByUsername,-10} {t.Remarks}");
                    Console.ResetColor();
                }
            }
            ConsoleUI.PressAnyKey();
        }

        // ═══════════════════════════════════════════════════════════
        //  REPORTS
        // ═══════════════════════════════════════════════════════════

        private void ShowReports()
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                ConsoleUI.PrintHeader("INVENTORY REPORTS");
                ConsoleUI.PrintMenuOption("1", "Low Stock Items");
                ConsoleUI.PrintMenuOption("2", "Total Inventory Value");
                ConsoleUI.PrintMenuOption("3", "Full Inventory Report");
                ConsoleUI.PrintMenuOption("0", "Back");
                Console.WriteLine();

                string choice = ConsoleUI.ReadInput("Enter choice");
                switch (choice)
                {
                    case "1": ShowLowStockItems(); break;
                    case "2": ShowTotalInventoryValue(); break;
                    case "3": ShowFullReport(); break;
                    case "0": back = true; break;
                    default:
                        ConsoleUI.PrintWarning("Invalid choice.");
                        ConsoleUI.PressAnyKey();
                        break;
                }
            }
        }

        private void ShowLowStockItems()
        {
            Console.Clear();
            ConsoleUI.PrintHeader("LOW STOCK ITEMS");
            var lowStock = _manager.GetLowStockProducts();
            if (lowStock.Count == 0)
            {
                ConsoleUI.PrintSuccess("All products have sufficient stock.");
            }
            else
            {
                ConsoleUI.PrintWarning($"{lowStock.Count} product(s) are low on stock:");
                Console.WriteLine();
                PrintProductTable(lowStock);
            }
            ConsoleUI.PressAnyKey();
        }

        private void ShowTotalInventoryValue()
        {
            Console.Clear();
            ConsoleUI.PrintHeader("TOTAL INVENTORY VALUE");
            var products = _manager.GetAllProducts();
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine($"  {"Product",-30} {"Price",10} {"Qty",6} {"Total Value",14}");
            ConsoleUI.PrintSectionLine();
            Console.ResetColor();
            foreach (var p in products)
            {
                Console.WriteLine($"  {p.Name,-30} {p.Price,10:C} {p.Quantity,6} {p.TotalValue,14:C}");
            }
            ConsoleUI.PrintSectionLine();
            decimal total = _manager.GetTotalInventoryValue();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"  {"TOTAL INVENTORY VALUE",-48} {total,14:C}");
            Console.ResetColor();
            ConsoleUI.PressAnyKey();
        }

        private void ShowFullReport()
        {
            Console.Clear();
            ConsoleUI.PrintHeader("FULL INVENTORY REPORT");
            var products = _manager.GetAllProducts();
            ConsoleUI.PrintInfo($"Total Products: {products.Count}");
            ConsoleUI.PrintInfo($"Total Inventory Value: {_manager.GetTotalInventoryValue():C}");
            ConsoleUI.PrintInfo($"Low Stock Items: {_manager.GetLowStockProducts().Count}");
            ConsoleUI.PrintInfo($"Total Transactions: {_manager.GetAllTransactions().Count}");
            Console.WriteLine();
            PrintProductTable(products);
            ConsoleUI.PressAnyKey();
        }

        // ═══════════════════════════════════════════════════════════
        //  USER MANAGEMENT (Admin only)
        // ═══════════════════════════════════════════════════════════

        private void ShowUserMenu()
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                ConsoleUI.PrintHeader("USER MANAGEMENT (Admin Only)");
                ConsoleUI.PrintMenuOption("1", "Add User");
                ConsoleUI.PrintMenuOption("2", "View All Users");
                ConsoleUI.PrintMenuOption("0", "Back");
                Console.WriteLine();

                string choice = ConsoleUI.ReadInput("Enter choice");
                switch (choice)
                {
                    case "1": AddUser(); break;
                    case "2": ViewUsers(); break;
                    case "0": back = true; break;
                    default:
                        ConsoleUI.PrintWarning("Invalid choice.");
                        ConsoleUI.PressAnyKey();
                        break;
                }
            }
        }

        private void AddUser()
        {
            Console.Clear();
            ConsoleUI.PrintHeader("ADD USER");
            try
            {
                string username = ConsoleUI.ReadInput("Username");
                string password = ConsoleUI.ReadPassword("Password");
                string fullName = ConsoleUI.ReadInput("Full Name");

                ConsoleUI.PrintInfo("Roles: 1 = Admin, 2 = Staff");
                int roleChoice = ConsoleUI.ReadInt("Select Role", 1, 2);
                UserRole role = roleChoice == 1 ? UserRole.Admin : UserRole.Staff;

                _manager.AddUser(username, password, fullName, role);
                ConsoleUI.PrintSuccess($"User '{username}' created as {role}.");
            }
            catch (Exception ex)
            {
                ConsoleUI.PrintError(ex.Message);
            }
            ConsoleUI.PressAnyKey();
        }

        private void ViewUsers()
        {
            Console.Clear();
            ConsoleUI.PrintHeader("ALL USERS");
            foreach (var u in _manager.GetAllUsers())
                ConsoleUI.PrintInfo(u.ToString());
            ConsoleUI.PressAnyKey();
        }

        // ═══════════════════════════════════════════════════════════
        //  HELPERS
        // ═══════════════════════════════════════════════════════════

        private void PrintProductTable(List<Product> products)
        {
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine($"  {"ID",-5} {"Name",-25} {"Price",10} {"Qty",6} {"Low?",6} {"Cat",4} {"Sup",4}  {"Description"}");
            ConsoleUI.PrintSectionLine();
            Console.ResetColor();

            foreach (var p in products)
            {
                if (p.IsLowStock) Console.ForegroundColor = ConsoleColor.Red;
                else Console.ForegroundColor = ConsoleColor.White;

                string lowFlag = p.IsLowStock ? " ⚠" : "";
                Console.WriteLine($"  {p.Id,-5} {p.Name,-25} {p.Price,10:C} {p.Quantity,6} {lowFlag,6} {p.CategoryId,4} {p.SupplierId,4}  {p.Description}");
                Console.ResetColor();
            }
        }
    }
}
