using System.ComponentModel.DataAnnotations;

namespace FreshPizza.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        public string PhoneNumber { get; set; } = "";

        public List<Order> Orders { get; set; } = new List<Order>();
    }
}