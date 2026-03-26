namespace InventorySystem.Models
{
    public class Supplier
    {
        private int _id;
        private string _name;
        private string _contactPerson;
        private string _phone;
        private string _email;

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
                    throw new ArgumentException("Supplier name cannot be empty.");
                _name = value.Trim();
            }
        }

        public string ContactPerson
        {
            get { return _contactPerson; }
            set { _contactPerson = value?.Trim() ?? "N/A"; }
        }

        public string Phone
        {
            get { return _phone; }
            set { _phone = value?.Trim() ?? "N/A"; }
        }

        public string Email
        {
            get { return _email; }
            set { _email = value?.Trim() ?? "N/A"; }
        }

        public Supplier(int id, string name, string contactPerson = "N/A", string phone = "N/A", string email = "N/A")
        {
            Id = id;
            Name = name;
            ContactPerson = contactPerson;
            Phone = phone;
            Email = email;
        }

        public override string ToString()
        {
            return $"[{Id}] {Name} | Contact: {ContactPerson} | Phone: {Phone} | Email: {Email}";
        }
    }
}
