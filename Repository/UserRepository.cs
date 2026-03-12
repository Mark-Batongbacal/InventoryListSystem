using InventoryListSystem.Models.Database;

namespace InventoryListSystem.Repository
{

    public class UserRepository(InventoryDbContext context) : IUserRepository
    {
        private readonly InventoryDbContext _context = context;
        public void AddUser(User user)
        {
            if (string.IsNullOrWhiteSpace(user.Username))
                throw new ArgumentException("Username is required.");

            if (string.IsNullOrWhiteSpace(user.PasswordHash))
                throw new ArgumentException("Password is required.");

            bool exists = _context.Users.Any(u => u.Username.ToLower() == user.Username.ToLower());
            if (exists)
                throw new InvalidOperationException("Username already taken.");

            _context.Users.Add(user);
            _context.SaveChanges();
        }

        public User GetByUsername(string username)
        {
            return _context.Users.FirstOrDefault(u => u.Username == username);
        }

        public bool UsernameExists(string username)
        {
            return _context.Users.Any(u => u.Username == username);
        }

        public User ValidateUser(string username, string passwordHash)
        {
            return _context.Users.FirstOrDefault(u => u.Username == username && u.PasswordHash == passwordHash);
        }
    }
}
