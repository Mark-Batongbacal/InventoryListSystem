using InventoryListSystem.Models.Database;

namespace InventoryListSystem.Repository
{
    public interface IUserRepository
    {
        User GetByUsername(string username);
        bool UsernameExists(string username);
        void AddUser(User user);
        User ValidateUser(string username, string passwordHash);
    }
}
