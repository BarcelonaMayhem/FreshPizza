using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FreshPizza.Data;
using FreshPizza.Models;

namespace FreshPizza.Controllers
{
    public class ReviewController : Controller
    {
        private readonly AppDbContext _db;

        public ReviewController(AppDbContext db)
        {
            _db = db;
        }

        [HttpPost]
        public async Task<IActionResult> Rate(int productId, int rating)
        {
            var userId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
            {
                return Json(new { success = false, message = "Войдите в аккаунт" });
            }

            var user = await _db.Users.FindAsync(int.Parse(userId));
            if (user == null)
            {
                return Json(new { success = false, message = "Пользователь не найден" });
            }

            var existingReview = await _db.Reviews
                .FirstOrDefaultAsync(r => r.ProductId == productId && r.UserId == user.Id);

            if (existingReview != null)
            {
                // Спрашиваем, хочет ли пользователь изменить оценку
                return Json(new { success = false, exists = true, message = "У вас уже есть оценка этого товара. Хотите изменить?" });
            }

            var review = new Review
            {
                ProductId = productId,
                UserId = user.Id,
                Rating = rating,
                CreatedAt = DateTime.Now
            };

            _db.Reviews.Add(review);
            await _db.SaveChangesAsync();

            await UpdateProductRating(productId);

            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> UpdateRating(int productId, int rating)
        {
            var userId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
            {
                return Json(new { success = false, message = "Войдите в аккаунт" });
            }

            var user = await _db.Users.FindAsync(int.Parse(userId));
            if (user == null)
            {
                return Json(new { success = false, message = "Пользователь не найден" });
            }

            var existingReview = await _db.Reviews
                .FirstOrDefaultAsync(r => r.ProductId == productId && r.UserId == user.Id);

            if (existingReview != null)
            {
                existingReview.Rating = rating;
                existingReview.UpdatedAt = DateTime.Now;
                await _db.SaveChangesAsync();

                await UpdateProductRating(productId);

                return Json(new { success = true });
            }

            return Json(new { success = false, message = "Оценка не найдена" });
        }

        public async Task<IActionResult> GetUserRating(int productId)
        {
            var userId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
            {
                return Json(new { hasRating = false });
            }

            var user = await _db.Users.FindAsync(int.Parse(userId));
            if (user == null)
            {
                return Json(new { hasRating = false });
            }

            var review = await _db.Reviews
                .FirstOrDefaultAsync(r => r.ProductId == productId && r.UserId == user.Id);

            if (review != null)
            {
                return Json(new { hasRating = true, rating = review.Rating });
            }

            return Json(new { hasRating = false });
        }

        private async Task UpdateProductRating(int productId)
        {
            var product = await _db.Products.FindAsync(productId);
            if (product != null)
            {
                var reviews = await _db.Reviews.Where(r => r.ProductId == productId).ToListAsync();
                product.ReviewsCount = reviews.Count;
                product.AverageRating = reviews.Count > 0 ? reviews.Average(r => r.Rating) : 0;
                await _db.SaveChangesAsync();
            }
        }
    }
}