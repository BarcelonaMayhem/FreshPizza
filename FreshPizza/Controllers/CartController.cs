using Microsoft.AspNetCore.Mvc;
using FreshPizza.Models;
using FreshPizza.Data;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace FreshPizza.Controllers
{
    public class CartController : Controller
    {
        private readonly AppDbContext _db;

        public CartController(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            // Передаем все товары для получения картинок
            var products = await _db.Products.ToListAsync();
            ViewBag.Products = products;
            return View();
        }
    }
}