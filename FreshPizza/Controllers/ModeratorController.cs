using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FreshPizza.Data;
using FreshPizza.Models;

namespace FreshPizza.Controllers
{
    public class ModeratorController : Controller
    {
        private readonly AppDbContext _db;

        public ModeratorController(AppDbContext db)
        {
            _db = db;
        }

        private bool IsModerator()
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            return userRole == "moderator" || userRole == "admin";
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string password)
        {
            if (password == "moder123")
            {
                HttpContext.Session.SetString("UserRole", "moderator");
                return RedirectToAction("Index");
            }
            ViewBag.Error = "Неверный пароль";
            return View();
        }

        public async Task<IActionResult> Index()
        {
            if (!IsModerator()) return RedirectToAction("Login");
            var products = await _db.Products.ToListAsync();
            return View(products);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            if (!IsModerator()) return Json(new { success = false });
            var product = await _db.Products.FindAsync(id);
            if (product != null)
            {
                product.Status = status;
                await _db.SaveChangesAsync();
                return Json(new { success = true });
            }
            return Json(new { success = false });
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Remove("UserRole");
            return RedirectToAction("Login");
        }
    }
}