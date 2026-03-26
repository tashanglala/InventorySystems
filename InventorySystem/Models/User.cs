namespace InventorySystem.Models
{
    public enum UserRole
    {
        Admin,
        Staff
    }

    public class User
    {
        private int _id;
        private string _username;
        private string _passwordHash;
        private string _fullName;
        private UserRole _role;
        private DateTime _createdAt;

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        public string Username
        {
            get { return _username; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Username cannot be empty.");
                _username = value.Trim().ToLower();
            }
        }

        public string PasswordHash
        {
            get { return _passwordHash; }
            private set { _passwordHash = value; }
        }

        public string FullName
        {
            get { return _fullName; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Full name cannot be empty.");
                _fullName = value.Trim();
            }
        }

        public UserRole Role
        {
            get { return _role; }
            set { _role = value; }
        }

        public DateTime CreatedAt
        {
            get { return _createdAt; }
            private set { _createdAt = value; }
        }

        public User(int id, string username, string password, string fullName, UserRole role = UserRole.Staff)
        {
            Id = id;
            Username = username;
            PasswordHash = HashPassword(password);
            FullName = fullName;
            Role = role;
            CreatedAt = DateTime.Now;
        }

        private string HashPassword(string password)
        {
            // Simple hash for demo purposes
            int hash = 17;
            foreach (char c in password)
                hash = hash * 31 + c;
            return hash.ToString("X");
        }

        public bool ValidatePassword(string password)
        {
            return PasswordHash == HashPassword(password);
        }

        public override string ToString()
        {
            return $"[{Id}] {FullName} (@{Username}) | Role: {Role} | Joined: {CreatedAt:MM/dd/yyyy}";
        }
    }
}
