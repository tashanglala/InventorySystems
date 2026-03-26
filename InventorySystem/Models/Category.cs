namespace InventorySystem.Models
{
    public class Category
    {
        private int _id;
        private string _name;
        private string _description;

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
                    throw new ArgumentException("Category name cannot be empty.");
                _name = value.Trim();
            }
        }

        public string Description
        {
            get { return _description; }
            set { _description = value?.Trim() ?? ""; }
        }

        public Category(int id, string name, string description = "")
        {
            Id = id;
            Name = name;
            Description = description;
        }

        public override string ToString()
        {
            return $"[{Id}] {Name} - {Description}";
        }
    }
}
