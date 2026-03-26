namespace InventorySystem.Models
{
    public class Product
    {
        private int _id;
        private string _name;
        private string _description;
        private decimal _price;
        private int _quantity;
        private int _lowStockThreshold;
        private int _categoryId;
        private int _supplierId;
        private DateTime _dateAdded;

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        public string Name
        {
            get { return _name; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Product name cannot be empty.");
                _name = value.Trim();
            }
        }

        public string Description
        {
            get { return _description; }
            set { _description = value?.Trim() ?? ""; }
        }

        public decimal Price
        {
            get { return _price; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Price cannot be negative.");
                _price = value;
            }
        }

        public int Quantity
        {
            get { return _quantity; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Quantity cannot be negative.");
                _quantity = value;
            }
        }

        public int LowStockThreshold
        {
            get { return _lowStockThreshold; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Low stock threshold cannot be negative.");
                _lowStockThreshold = value;
            }
        }

        public int CategoryId
        {
            get { return _categoryId; }
            set { _categoryId = value; }
        }

        public int SupplierId
        {
            get { return _supplierId; }
            set { _supplierId = value; }
        }

        public DateTime DateAdded
        {
            get { return _dateAdded; }
            set { _dateAdded = value; }
        }

        public bool IsLowStock => _quantity <= _lowStockThreshold;

        public decimal TotalValue => _price * _quantity;

        public Product(int id, string name, string description, decimal price, int quantity,
                       int categoryId, int supplierId, int lowStockThreshold = 5)
        {
            Id = id;
            Name = name;
            Description = description;
            Price = price;
            Quantity = quantity;
            CategoryId = categoryId;
            SupplierId = supplierId;
            LowStockThreshold = lowStockThreshold;
            DateAdded = DateTime.Now;
        }

        public override string ToString()
        {
            return $"[{Id}] {Name} | Price: {Price:C} | Qty: {Quantity} | Category ID: {CategoryId} | Supplier ID: {SupplierId}";
        }
    }
}
