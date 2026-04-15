using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FreshPizza.Data;
using FreshPizza.Models;

namespace FreshPizza.Controllers
{
    public class MenuController : Controller
    {
        private readonly AppDbContext _db;

        public MenuController(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Pizzas(string? filter)
        {
            var query = _db.Products.Where(p => p.Category == "Pizza" && p.IsVisible);

            if (filter == "vegan")
            {
                query = query.Where(p => p.Tag == ProductTag.Vegan);
                ViewBag.SelectedFilter = "vegan";
            }
            else if (filter == "meat")
            {
                query = query.Where(p => p.Tag == ProductTag.Meat);
                ViewBag.SelectedFilter = "meat";
            }
            else if (filter == "spicy")
            {
                query = query.Where(p => p.Tag == ProductTag.Spicy);
                ViewBag.SelectedFilter = "spicy";
            }
            else
            {
                ViewBag.SelectedFilter = null;
            }

            var products = await query.ToListAsync();
            return View(products);
        }

        public async Task<IActionResult> Burgers()
        {
            var products = await _db.Products.Where(p => p.Category == "Burger" && p.IsVisible).ToListAsync();
            return View(products);
        }

        public async Task<IActionResult> Snacks()
        {
            var products = await _db.Products.Where(p => p.Category == "Snack" && p.IsVisible).ToListAsync();
            return View(products);
        }

        public async Task<IActionResult> Sets()
        {
            var sets = await _db.Products.Where(p => p.Category == "Set" && p.IsVisible).ToListAsync();
            ViewBag.Sets = sets;
            return View();
        }

        public async Task<IActionResult> Drinks(string? type)
        {
            var query = _db.Products.Where(p => p.Category == "Drink" && p.IsVisible);
            if (!string.IsNullOrEmpty(type) && (type == "Cold" || type == "Hot"))
            {
                query = query.Where(p => p.DrinkType == type);
            }
            var products = await query.ToListAsync();
            ViewBag.SelectedType = type;
            return View(products);
        }
    }
}