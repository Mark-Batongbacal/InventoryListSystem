using InventoryListSystem.Helpers;
using InventoryListSystem.Models;
using InventoryListSystem.Models.Database;
using InventoryListSystem.Repository;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
namespace InventoryListSystem.Controllers
{
    public class AccountsController(IUserRepository repo) : Controller
    {
        private readonly IUserRepository _repo = repo;
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Register(RegistrationModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (model.Password != model.ConfirmPassword)
            {
                ModelState.AddModelError("ConfirmPassword", "Passwords do not match.");
                return View(model);
            }

            var user = new User
            {
                Username = model.Username,
                PasswordHash = SecurityHelper.HashPassword(model.Password)
            };

            try
            {
                _repo.AddUser(user);
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("Username", ex.Message);
                return View(model);
            }

            return RedirectToAction("Index", "Inventory");
        }



        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string username, string password)
        {
            var user = _repo.GetByUsername(username);

            if (user != null && SecurityHelper.VerifyPassword(password, user.PasswordHash))
            {
                var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username)
        };

                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var principal = new ClaimsPrincipal(identity);

                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

                return RedirectToAction("Index", "Inventory");
            }

            ModelState.AddModelError("", "Invalid username or password");
            return View();
        }

    }
}
