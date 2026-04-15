using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FreshPizza.Data;
using FreshPizza.Models;
using System.Text.Json;

namespace FreshPizza.Controllers
{
    public class OrderController : Controller
    {
        private readonly AppDbContext _db;

        public OrderController(AppDbContext db)
        {
            _db = db;
        }

        [HttpPost]
        public async Task<IActionResult> PlaceOrder([FromBody] OrderRequest request)
        {
            try
            {
                var userId = HttpContext.Session.GetString("UserId");
                if (string.IsNullOrEmpty(userId))
                {
                    return Json(new { success = false, message = "Необходимо войти в систему" });
                }

                var user = await _db.Users.FindAsync(int.Parse(userId));
                if (user == null)
                {
                    return Json(new { success = false, message = "Пользователь не найден" });
                }

                if (request.Items == null || !request.Items.Any())
                {
                    return Json(new { success = false, message = "Корзина пуста" });
                }

                var itemsText = request.Items.Select(i => $"{i.Name} x{i.Quantity}").ToList();

                var order = new Order
                {
                    PhoneNumber = HttpContext.Session.GetString("UserPhone") ?? "",
                    OrderDate = DateTime.Now,
                    TotalAmount = request.TotalAmount,
                    Status = "Новый",
                    OrderItemsJson = string.Join(", ", itemsText)
                };

                _db.Orders.Add(order);
                await _db.SaveChangesAsync();

                if (user.Orders == null)
                    user.Orders = new List<Order>();
                user.Orders.Add(order);
                await _db.SaveChangesAsync();

                return Json(new { success = true, orderId = order.Id });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public async Task<IActionResult> Success(int id)
        {
            var order = await _db.Orders.FindAsync(id);
            ViewBag.OrderId = id;
            ViewBag.OrderStatus = order?.Status ?? "Новый";
            return View();
        }
    }

    public class OrderRequest
    {
        public List<OrderItemRequest> Items { get; set; } = new();
        public decimal TotalAmount { get; set; }
    }

    public class OrderItemRequest
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public int Price { get; set; }
        public int Quantity { get; set; }
    }
}