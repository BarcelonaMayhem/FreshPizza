using System.ComponentModel.DataAnnotations;

namespace FreshPizza.Models
{
    public class Order
    {
        public int Id { get; set; }

        [Required]
        public string PhoneNumber { get; set; } = "";

        public DateTime OrderDate { get; set; } = DateTime.Now;

        public decimal TotalAmount { get; set; }

        public string Status { get; set; } = "Новый";

        public string OrderItemsJson { get; set; } = "";
    }
}