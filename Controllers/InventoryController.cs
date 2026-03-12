using InventoryListSystem.Models.Database;
using InventoryListSystem.Repository;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace InventoryListSystem.Controllers
{
    [Authorize]
    public class InventoryController(IInventoryRepository inventoryRepository) : Controller
    {
        private readonly IInventoryRepository _inventoryRepository = inventoryRepository;
        public IActionResult Index(string search, int page = 1)
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userIdString))
            {
                return RedirectToAction("Login", "Accounts");
            }

            int userId = int.Parse(userIdString);

            int pageSize = 10;

            var items = _inventoryRepository.GetItemsByUser(userId, search, page, pageSize);

            ViewBag.TotalItems = _inventoryRepository.GetTotalItems(userId, search);
            ViewBag.Page = page;
            ViewBag.PageSize = pageSize;
            ViewBag.Search = search;

            return View(items);
        }


        [HttpPost]
        public IActionResult Create(string itemName, int quantity, decimal price)
        {
            // Get the logged-in user's ID
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
                return RedirectToAction("Login", "Accounts"); 

            int userId = int.Parse(userIdClaim);

            var newItem = new InventoryItem
            {
                ItemName = itemName,
                Quantity = quantity,
                Price = price,
                UserId = userId  
            };

            _inventoryRepository.AddItem(newItem);

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "Accounts");
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            _inventoryRepository.DeleteItem(id);
            return RedirectToAction("Index");
        }
    }
}
