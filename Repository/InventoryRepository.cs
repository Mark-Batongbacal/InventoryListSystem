using InventoryListSystem.Models.Database;

namespace InventoryListSystem.Repository
{
    public class InventoryRepository(InventoryDbContext context) : IInventoryRepository
    {
        private readonly InventoryDbContext _context = context;
        public void AddItem(InventoryItem item)
        {
            _context.InventoryItems.Add(item);
            _context.SaveChanges();
        }

        public void DeleteItem(int id)
        {
            var item = _context.InventoryItems.Find(id);
            if (item != null)
            {
                _context.InventoryItems.Remove(item);
                _context.SaveChanges();
            }
        }

        public InventoryItem GetItemById(int id)
        {
            return _context.InventoryItems.Find(id);
        }

        public List<InventoryItem> GetItemsByUser(int userId, string search, int page, int pageSize)
        {
            IQueryable<InventoryItem> query = _context.InventoryItems.Where(item => item.UserId == userId);

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(item => item.ItemName.Contains(search));
            }

            return query.Skip((page - 1) * pageSize).Take(pageSize).ToList();
        }

        public int GetTotalItems(int userId, string search)
        {
            IQueryable<InventoryItem> query = _context.InventoryItems.Where(item => item.UserId == userId);

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(item => item.ItemName.Contains(search));
            }

            return query.Count();
        }

        public void UpdateItem(InventoryItem item)
        {
            var existingItem = _context.InventoryItems.Find(item.Id);
            if (existingItem != null)
            {
                existingItem.ItemName = item.ItemName;
                existingItem.Quantity = item.Quantity;
                existingItem.Price = item.Price;
                _context.SaveChanges();
            }
        }
    }
}
