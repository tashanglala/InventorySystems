using InventorySystem.Models;

namespace InventorySystem.Services
{
    public class InventoryManager
    {
        private List<Product> _products = new List<Product>();
        private List<Category> _categories = new List<Category>();
        private List<Supplier> _suppliers = new List<Supplier>();
        private List<User> _users = new List<User>();
        private List<TransactionRecord> _transactions = new List<TransactionRecord>();

        private int _productIdCounter = 1;
        private int _categoryIdCounter = 1;
        private int _supplierIdCounter = 1;
        private int _userIdCounter = 1;
        private int _transactionIdCounter = 1;

        public User CurrentUser { get; private set; }

        public InventoryManager()
        {
            SeedData();
        }

        private void SeedData()
        {
            // Default admin user
            _users.Add(new User(_userIdCounter++, "admin", "admin123", "System Administrator", UserRole.Admin));
            _users.Add(new User(_userIdCounter++, "staff1", "staff123", "Juan Dela Cruz", UserRole.Staff));

            // Default categories
            _categories.Add(new Category(_categoryIdCounter++, "Electronics", "Electronic devices and accessories"));
            _categories.Add(new Category(_categoryIdCounter++, "Office Supplies", "Stationery and office materials"));
            _categories.Add(new Category(_categoryIdCounter++, "Beverages", "Drinks and refreshments"));

            // Default suppliers
            _suppliers.Add(new Supplier(_supplierIdCounter++, "TechSource PH", "Maria Santos", "09171234567", "techsource@email.com"));
            _suppliers.Add(new Supplier(_supplierIdCounter++, "OfficeDepot PH", "Pedro Reyes", "09281234567", "office@email.com"));

            // Default products
            _products.Add(new Product(_productIdCounter++, "USB Flash Drive 32GB", "USB 3.0 flash storage", 350.00m, 50, 1, 1, 10));
            _products.Add(new Product(_productIdCounter++, "Ballpen (Box)", "Black ink ballpen, 12pcs/box", 85.00m, 30, 2, 2, 5));
            _products.Add(new Product(_productIdCounter++, "Wireless Mouse", "2.4GHz wireless optical mouse", 650.00m, 4, 1, 1, 5));
        }

        // ─── AUTH ──────────────────────────────────────────────────────────────

        public bool Login(string username, string password)
        {
            var user = _users.Find(u => u.Username == username.ToLower());
            if (user != null && user.ValidatePassword(password))
            {
                CurrentUser = user;
                return true;
            }
            return false;
        }

        public void Logout() => CurrentUser = null;

        // ─── CATEGORIES ────────────────────────────────────────────────────────

        public void AddCategory(string name, string description)
        {
            if (_categories.Exists(c => c.Name.ToLower() == name.ToLower()))
                throw new InvalidOperationException($"Category '{name}' already exists.");
            _categories.Add(new Category(_categoryIdCounter++, name, description));
        }

        public List<Category> GetAllCategories() => new List<Category>(_categories);

        public Category GetCategoryById(int id) => _categories.Find(c => c.Id == id);

        // ─── SUPPLIERS ─────────────────────────────────────────────────────────

        public void AddSupplier(string name, string contactPerson, string phone, string email)
        {
            if (_suppliers.Exists(s => s.Name.ToLower() == name.ToLower()))
                throw new InvalidOperationException($"Supplier '{name}' already exists.");
            _suppliers.Add(new Supplier(_supplierIdCounter++, name, contactPerson, phone, email));
        }

        public List<Supplier> GetAllSuppliers() => new List<Supplier>(_suppliers);

        public Supplier GetSupplierById(int id) => _suppliers.Find(s => s.Id == id);

        // ─── PRODUCTS ──────────────────────────────────────────────────────────

        public void AddProduct(string name, string description, decimal price, int quantity,
                               int categoryId, int supplierId, int lowStockThreshold)
        {
            if (GetCategoryById(categoryId) == null)
                throw new ArgumentException($"Category ID {categoryId} does not exist.");
            if (GetSupplierById(supplierId) == null)
                throw new ArgumentException($"Supplier ID {supplierId} does not exist.");
            if (_products.Exists(p => p.Name.ToLower() == name.ToLower()))
                throw new InvalidOperationException($"Product '{name}' already exists.");

            var product = new Product(_productIdCounter++, name, description, price, quantity,
                                      categoryId, supplierId, lowStockThreshold);
            _products.Add(product);

            LogTransaction(product.Id, product.Name, TransactionType.ProductAdded,
                           quantity, 0, quantity, "Product added to inventory");
        }

        public List<Product> GetAllProducts() => new List<Product>(_products);

        public Product GetProductById(int id) => _products.Find(p => p.Id == id);

        public List<Product> SearchProducts(string keyword)
        {
            keyword = keyword.ToLower();
            return _products.FindAll(p =>
                p.Name.ToLower().Contains(keyword) ||
                p.Description.ToLower().Contains(keyword));
        }

        public void UpdateProduct(int id, string name, string description, decimal price,
                                  int categoryId, int supplierId, int lowStockThreshold)
        {
            var product = GetProductById(id)
                ?? throw new ArgumentException($"Product ID {id} not found.");

            if (GetCategoryById(categoryId) == null)
                throw new ArgumentException($"Category ID {categoryId} does not exist.");
            if (GetSupplierById(supplierId) == null)
                throw new ArgumentException($"Supplier ID {supplierId} does not exist.");

            // Check duplicate name (excluding itself)
            if (_products.Exists(p => p.Name.ToLower() == name.ToLower() && p.Id != id))
                throw new InvalidOperationException($"Another product named '{name}' already exists.");

            product.Name = name;
            product.Description = description;
            product.Price = price;
            product.CategoryId = categoryId;
            product.SupplierId = supplierId;
            product.LowStockThreshold = lowStockThreshold;

            LogTransaction(product.Id, product.Name, TransactionType.ProductUpdated,
                           0, product.Quantity, product.Quantity, "Product details updated");
        }

        public void DeleteProduct(int id)
        {
            var product = GetProductById(id)
                ?? throw new ArgumentException($"Product ID {id} not found.");

            LogTransaction(product.Id, product.Name, TransactionType.ProductDeleted,
                           -product.Quantity, product.Quantity, 0, "Product deleted from inventory");

            _products.Remove(product);
        }

        public void RestockProduct(int id, int quantity, string remarks = "")
        {
            if (quantity <= 0)
                throw new ArgumentException("Restock quantity must be greater than zero.");

            var product = GetProductById(id)
                ?? throw new ArgumentException($"Product ID {id} not found.");

            int before = product.Quantity;
            product.Quantity += quantity;

            LogTransaction(product.Id, product.Name, TransactionType.StockIn,
                           quantity, before, product.Quantity, remarks);
        }

        public void DeductStock(int id, int quantity, string remarks = "")
        {
            if (quantity <= 0)
                throw new ArgumentException("Deduct quantity must be greater than zero.");

            var product = GetProductById(id)
                ?? throw new ArgumentException($"Product ID {id} not found.");

            if (quantity > product.Quantity)
                throw new InvalidOperationException(
                    $"Insufficient stock. Available: {product.Quantity}, Requested: {quantity}");

            int before = product.Quantity;
            product.Quantity -= quantity;

            LogTransaction(product.Id, product.Name, TransactionType.StockOut,
                           -quantity, before, product.Quantity, remarks);
        }

        public List<Product> GetLowStockProducts() => _products.FindAll(p => p.IsLowStock);

        public decimal GetTotalInventoryValue() =>
            _products.Sum(p => p.TotalValue);

        // ─── TRANSACTIONS ──────────────────────────────────────────────────────

        public List<TransactionRecord> GetAllTransactions() => new List<TransactionRecord>(_transactions);

        public List<TransactionRecord> GetTransactionsByProduct(int productId) =>
            _transactions.FindAll(t => t.ProductId == productId);

        private void LogTransaction(int productId, string productName, TransactionType type,
                                    int quantityChanged, int before, int after, string remarks = "")
        {
            int userId = CurrentUser?.Id ?? 0;
            string username = CurrentUser?.Username ?? "system";

            _transactions.Add(new TransactionRecord(
                _transactionIdCounter++, productId, productName, type,
                quantityChanged, before, after, userId, username, remarks));
        }

        // ─── USERS ─────────────────────────────────────────────────────────────

        public List<User> GetAllUsers() => new List<User>(_users);

        public void AddUser(string username, string password, string fullName, UserRole role)
        {
            if (_users.Exists(u => u.Username == username.ToLower()))
                throw new InvalidOperationException($"Username '{username}' is already taken.");
            _users.Add(new User(_userIdCounter++, username, password, fullName, role));
        }
    }
}
