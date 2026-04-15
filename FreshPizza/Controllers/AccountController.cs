using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FreshPizza.Data;
using FreshPizza.Models;

namespace FreshPizza.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _db;

        public AccountController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public IActionResult Login(string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string phoneNumber, string name, string returnUrl)
        {
            if (string.IsNullOrEmpty(phoneNumber) || string.IsNullOrEmpty(name))
            {
                ViewBag.Error = "Заполните все поля";
                ViewBag.ReturnUrl = returnUrl;
                return View();
            }

            // Проверяем, существует ли пользователь
            var user = await _db.Users.FirstOrDefaultAsync(u => u.PhoneNumber == phoneNumber);
            if (user == null)
            {
                ViewBag.Error = "Пользователь с таким номером телефона не найден. Пожалуйста, зарегистрируйтесь.";
                ViewBag.ReturnUrl = returnUrl;
                return View();
            }

            HttpContext.Session.SetString("UserId", user.Id.ToString());
            HttpContext.Session.SetString("UserName", name);
            HttpContext.Session.SetString("UserPhone", phoneNumber);

            // Проверяем, есть ли корзина для оформления
            var cartJson = HttpContext.Session.GetString("CheckoutCart");
            if (!string.IsNullOrEmpty(cartJson))
            {
                HttpContext.Session.Remove("CheckoutCart");
                TempData["RestoreCart"] = cartJson;
                return RedirectToAction("Index", "Cart");
            }

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction("Profile");
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(string phoneNumber, string name)
        {
            if (string.IsNullOrEmpty(phoneNumber) || string.IsNullOrEmpty(name))
            {
                ViewBag.Error = "Заполните все поля";
                return View();
            }

            var existingUser = await _db.Users.FirstOrDefaultAsync(u => u.PhoneNumber == phoneNumber);
            if (existingUser != null)
            {
                ViewBag.Error = "Пользователь с таким номером телефона уже существует";
                return View();
            }

            var user = new User { PhoneNumber = phoneNumber };
            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            HttpContext.Session.SetString("UserId", user.Id.ToString());
            HttpContext.Session.SetString("UserName", name);
            HttpContext.Session.SetString("UserPhone", phoneNumber);

            return RedirectToAction("Profile");
        }

        [HttpGet]
        public IActionResult IsLoggedIn()
        {
            var userId = HttpContext.Session.GetString("UserId");
            return Json(new { isLoggedIn = !string.IsNullOrEmpty(userId) });
        }

        public async Task<IActionResult> Profile()
        {
            var userId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login");
            }

            var user = await _db.Users
                .Include(u => u.Orders)
                .FirstOrDefaultAsync(u => u.Id == int.Parse(userId));

            ViewBag.UserName = HttpContext.Session.GetString("UserName");
            ViewBag.UserPhone = HttpContext.Session.GetString("UserPhone");

            return View(user);
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}