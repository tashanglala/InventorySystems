namespace InventorySystem.Models
{
    public enum TransactionType
    {
        StockIn,
        StockOut,
        ProductAdded,
        ProductUpdated,
        ProductDeleted
    }

    public class TransactionRecord
    {
        private int _id;
        private int _productId;
        private string _productName;
        private TransactionType _type;
        private int _quantityChanged;
        private int _quantityBefore;
        private int _quantityAfter;
        private string _remarks;
        private int _performedByUserId;
        private string _performedByUsername;
        private DateTime _timestamp;

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        public int ProductId
        {
            get { return _productId; }
            set { _productId = value; }
        }

        public string ProductName
        {
            get { return _productName; }
            set { _productName = value ?? "Unknown"; }
        }

        public TransactionType Type
        {
            get { return _type; }
            set { _type = value; }
        }

        public int QuantityChanged
        {
            get { return _quantityChanged; }
            set { _quantityChanged = value; }
        }

        public int QuantityBefore
        {
            get { return _quantityBefore; }
            set { _quantityBefore = value; }
        }

        public int QuantityAfter
        {
            get { return _quantityAfter; }
            set { _quantityAfter = value; }
        }

        public string Remarks
        {
            get { return _remarks; }
            set { _remarks = value?.Trim() ?? ""; }
        }

        public int PerformedByUserId
        {
            get { return _performedByUserId; }
            set { _performedByUserId = value; }
        }

        public string PerformedByUsername
        {
            get { return _performedByUsername; }
            set { _performedByUsername = value ?? "system"; }
        }

        public DateTime Timestamp
        {
            get { return _timestamp; }
            private set { _timestamp = value; }
        }

        public TransactionRecord(int id, int productId, string productName, TransactionType type,
                                  int quantityChanged, int quantityBefore, int quantityAfter,
                                  int performedByUserId, string performedByUsername, string remarks = "")
        {
            Id = id;
            ProductId = productId;
            ProductName = productName;
            Type = type;
            QuantityChanged = quantityChanged;
            QuantityBefore = quantityBefore;
            QuantityAfter = quantityAfter;
            PerformedByUserId = performedByUserId;
            PerformedByUsername = performedByUsername;
            Remarks = remarks;
            Timestamp = DateTime.Now;
        }

        public override string ToString()
        {
            string change = QuantityChanged >= 0 ? $"+{QuantityChanged}" : $"{QuantityChanged}";
            return $"[{Id}] {Timestamp:MM/dd/yyyy HH:mm} | {Type,-15} | Product: {ProductName} | " +
                   $"Qty: {QuantityBefore} -> {QuantityAfter} ({change}) | By: {PerformedByUsername}" +
                   (string.IsNullOrEmpty(Remarks) ? "" : $" | Note: {Remarks}");
        }
    }
}
