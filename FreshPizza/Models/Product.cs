using System.ComponentModel.DataAnnotations;

namespace FreshPizza.Models
{
    public enum ProductTag
    {
        None = 0,
        Vegan = 1,
        Meat = 2,
        Spicy = 3
    }

    public class Product
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = "";

        public string Description { get; set; } = "";

        [Required]
        public decimal Price { get; set; }

        [Required]
        public string Category { get; set; } = "";

        public string? DrinkType { get; set; }

        public string Status { get; set; } = "Available";

        public string ImageUrl { get; set; } = "";  // <--- НОВОЕ ПОЛЕ ДЛЯ КАРТИНОК

        public string? SetItems { get; set; }

        public ProductTag Tag { get; set; } = ProductTag.None;

        public bool IsVisible { get; set; } = true;

        public double AverageRating { get; set; } = 0;

        public int ReviewsCount { get; set; } = 0;

        public List<Review>? Reviews { get; set; }
    }
}