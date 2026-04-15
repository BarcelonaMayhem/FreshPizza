using Microsoft.AspNetCore.Mvc;
using FreshPizza.Data;
using Microsoft.EntityFrameworkCore;

namespace FreshPizza.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _db;

        public HomeController(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            var pizzas = await _db.Products.Where(p => p.Category == "Pizza").Take(4).ToListAsync();
            var burgers = await _db.Products.Where(p => p.Category == "Burger").Take(4).ToListAsync();
            var snacks = await _db.Products.Where(p => p.Category == "Snack").Take(3).ToListAsync();

            ViewBag.Pizzas = pizzas;
            ViewBag.Burgers = burgers;
            ViewBag.Snacks = snacks;

            return View();
        }
    }
}