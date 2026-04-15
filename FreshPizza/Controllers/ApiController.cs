using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FreshPizza.Data;

namespace FreshPizza.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApiController : ControllerBase
    {
        private readonly AppDbContext _db;

        public ApiController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet("products")]
        public async Task<IActionResult> GetProducts()
        {
            var products = await _db.Products
                .Where(p => p.IsVisible)
                .Select(p => new
                {
                    p.Id,
                    p.Name,
                    p.Description,
                    p.Price,
                    Category = p.Category,
                    p.Status,
                    p.ImageUrl,
                    p.AverageRating,
                    p.ReviewsCount,
                    p.Tag
                })
                .ToListAsync();

            return Ok(products);
        }
    }
}