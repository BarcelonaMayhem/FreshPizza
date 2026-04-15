using Microsoft.EntityFrameworkCore;
using FreshPizza.Models;

namespace FreshPizza.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Review> Reviews { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Уникальный индекс: один пользователь - один отзыв на товар
            modelBuilder.Entity<Review>()
                .HasIndex(r => new { r.ProductId, r.UserId })
                .IsUnique();

            // ========== ПИЦЦЫ (19 шт) ==========
            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Маргарита", Description = "Томатный соус, моцарелла, базилик", Price = 450, Category = "Pizza", Status = "Available", ImageUrl = "/images/pizza/margarita.jpg", Tag = ProductTag.Vegan },
                new Product { Id = 2, Name = "Пепперони", Description = "Пепперони, моцарелла, томатный соус", Price = 550, Category = "Pizza", Status = "Available", ImageUrl = "/images/pizza/pepperoni.jpg", Tag = ProductTag.Meat },
                new Product { Id = 3, Name = "Гавайская", Description = "Курица, ананас, моцарелла", Price = 520, Category = "Pizza", Status = "Available", ImageUrl = "/images/pizza/hawaiian.jpg", Tag = ProductTag.Meat },
                new Product { Id = 4, Name = "Грибная", Description = "Шампиньоны, вешенки, белые грибы, сыр", Price = 590, Category = "Pizza", Status = "Available", ImageUrl = "/images/pizza/mushroom.jpg", Tag = ProductTag.Vegan },
                new Product { Id = 5, Name = "Ветчина и грибы", Description = "Ветчина, шампиньоны, моцарелла", Price = 560, Category = "Pizza", Status = "Available", ImageUrl = "/images/pizza/ham_mushroom.jpg", Tag = ProductTag.Meat },
                new Product { Id = 6, Name = "Домашняя", Description = "Домашняя колбаса, помидоры, болгарский перец", Price = 540, Category = "Pizza", Status = "Available", ImageUrl = "/images/pizza/homemade.jpg", Tag = ProductTag.Meat },
                new Product { Id = 7, Name = "С креветками", Description = "Креветки, моцарелла, томатный соус", Price = 720, Category = "Pizza", Status = "Available", ImageUrl = "/images/pizza/shrimp.jpg", Tag = ProductTag.Meat },
                new Product { Id = 8, Name = "Сырная", Description = "Сырный соус, моцарелла, пармезан", Price = 480, Category = "Pizza", Status = "Available", ImageUrl = "/images/pizza/cheese.jpg", Tag = ProductTag.Vegan },
                new Product { Id = 9, Name = "Барбекю", Description = "Соус барбекю, курица, бекон, красный лук", Price = 620, Category = "Pizza", Status = "Available", ImageUrl = "/images/pizza/barbecue.jpg", Tag = ProductTag.Meat },
                new Product { Id = 10, Name = "Бешамель", Description = "Соус бешамель, курица, шампиньоны, сыр", Price = 610, Category = "Pizza", Status = "Available", ImageUrl = "/images/pizza/bechamel.jpg", Tag = ProductTag.Meat },
                new Product { Id = 11, Name = "Баварская", Description = "Баварские колбаски, горчица, квашеная капуста", Price = 650, Category = "Pizza", Status = "Available", ImageUrl = "/images/pizza/bavarian.jpg", Tag = ProductTag.Meat },
                new Product { Id = 12, Name = "Греческая", Description = "Фета, маслины, помидоры, болгарский перец", Price = 580, Category = "Pizza", Status = "Available", ImageUrl = "/images/pizza/greek.jpg", Tag = ProductTag.Vegan },
                new Product { Id = 13, Name = "Терияки", Description = "Соус терияки, курица, ананас, кунжут", Price = 640, Category = "Pizza", Status = "Available", ImageUrl = "/images/pizza/teriyaki.jpg", Tag = ProductTag.Meat },
                new Product { Id = 14, Name = "Четыре сыра", Description = "Моцарелла, пармезан, горгонзола, фета", Price = 600, Category = "Pizza", Status = "Available", ImageUrl = "/images/pizza/4cheese.jpg", Tag = ProductTag.Vegan },
                new Product { Id = 15, Name = "Ветчина и сыр", Description = "Ветчина, моцарелла, сырный соус", Price = 530, Category = "Pizza", Status = "Available", ImageUrl = "/images/pizza/ham_cheese.jpg", Tag = ProductTag.Meat },
                new Product { Id = 16, Name = "Мясная", Description = "Ветчина, пепперони, бекон, говядина", Price = 680, Category = "Pizza", Status = "Available", ImageUrl = "/images/pizza/meat.jpg", Tag = ProductTag.Meat },
                new Product { Id = 17, Name = "Спайси", Description = "Острый соус, пепперони, халапеньо", Price = 590, Category = "Pizza", Status = "Available", ImageUrl = "/images/pizza/spicy.jpg", Tag = ProductTag.Spicy },
                new Product { Id = 18, Name = "Карбонара", Description = "Бекон, яйцо, пармезан, сливочный соус", Price = 630, Category = "Pizza", Status = "Available", ImageUrl = "/images/pizza/carbonara.jpg", Tag = ProductTag.Meat },
                new Product { Id = 19, Name = "Диабло", Description = "Острый соус, пепперони, халапеньо, красный перец", Price = 610, Category = "Pizza", Status = "Available", ImageUrl = "/images/pizza/diablo.jpg", Tag = ProductTag.Spicy },

                // ========== БУРГЕРЫ (8 шт) ==========
                new Product { Id = 20, Name = "Чизбургер", Description = "Говядина, сыр чеддер, салат, соус", Price = 320, Category = "Burger", Status = "Available", ImageUrl = "/images/burger/cheese.jpg", Tag = ProductTag.Meat },
                new Product { Id = 21, Name = "Гамбургер", Description = "Говяжья котлета, салат, помидор, лук", Price = 290, Category = "Burger", Status = "Available", ImageUrl = "/images/burger/hamburger.jpg", Tag = ProductTag.Meat },
                new Product { Id = 22, Name = "Двойной чизбургер", Description = "Две котлеты, двойной сыр, бекон", Price = 450, Category = "Burger", Status = "Available", ImageUrl = "/images/burger/double_cheese.jpg", Tag = ProductTag.Meat },
                new Product { Id = 23, Name = "Фрешбургер", Description = "Куриная котлета, салат, помидор, соус", Price = 340, Category = "Burger", Status = "Available", ImageUrl = "/images/burger/fresh.jpg", Tag = ProductTag.Meat },
                new Product { Id = 24, Name = "От шефа", Description = "Говядина, бекон, яйцо пашот, сыр", Price = 480, Category = "Burger", Status = "Available", ImageUrl = "/images/burger/chef.jpg", Tag = ProductTag.Meat },
                new Product { Id = 25, Name = "Острый", Description = "Острая котлета, перец халапеньо, соус чили", Price = 370, Category = "Burger", Status = "Available", ImageUrl = "/images/burger/spicy.jpg", Tag = ProductTag.Spicy },
                new Product { Id = 26, Name = "Рубленный", Description = "Рубленая говядина, карамелизованный лук", Price = 420, Category = "Burger", Status = "Available", ImageUrl = "/images/burger/minced.jpg", Tag = ProductTag.Meat },
                new Product { Id = 27, Name = "Мясной", Description = "Говядина, бекон, колбаски, двойной сыр", Price = 520, Category = "Burger", Status = "Available", ImageUrl = "/images/burger/meat.jpg", Tag = ProductTag.Meat },

                // ========== НАПИТКИ ГОРЯЧИЕ (4 шт) ==========
                new Product { Id = 28, Name = "Капучино", Description = "Кофе с молоком 0.3л", Price = 180, Category = "Drink", DrinkType = "Hot", Status = "Available", ImageUrl = "/images/drink/cappuccino.jpg" },
                new Product { Id = 29, Name = "Латте", Description = "Кофе с большим количеством молока 0.3л", Price = 190, Category = "Drink", DrinkType = "Hot", Status = "Available", ImageUrl = "/images/drink/latte.jpg" },
                new Product { Id = 30, Name = "Эспрессо", Description = "Черный кофе 0.1л", Price = 120, Category = "Drink", DrinkType = "Hot", Status = "Available", ImageUrl = "/images/drink/espresso.jpg" },
                new Product { Id = 31, Name = "Доппио", Description = "Двойной эспрессо 0.2л", Price = 160, Category = "Drink", DrinkType = "Hot", Status = "Available", ImageUrl = "/images/drink/doppio.jpg" },

                // ========== АЙС КОФЕ (5 шт) ==========
                new Product { Id = 32, Name = "Айс кофе ванильный", Description = "Холодный кофе с ванилью 0.4л", Price = 220, Category = "Drink", DrinkType = "Cold", Status = "Available", ImageUrl = "/images/drink/icecoffee_vanilla.jpg" },
                new Product { Id = 33, Name = "Айс кофе банановый", Description = "Холодный кофе с бананом 0.4л", Price = 220, Category = "Drink", DrinkType = "Cold", Status = "Available", ImageUrl = "/images/drink/icecoffee_banana.jpg" },
                new Product { Id = 34, Name = "Айс кофе миндальный", Description = "Холодный кофе с миндалем 0.4л", Price = 230, Category = "Drink", DrinkType = "Cold", Status = "Available", ImageUrl = "/images/drink/icecoffee_almond.jpg" },
                new Product { Id = 35, Name = "Айс кофе ореховый", Description = "Холодный кофе с орехом 0.4л", Price = 230, Category = "Drink", DrinkType = "Cold", Status = "Available", ImageUrl = "/images/drink/icecoffee_nut.jpg" },
                new Product { Id = 36, Name = "Айс кофе карамельный", Description = "Холодный кофе с карамелью 0.4л", Price = 220, Category = "Drink", DrinkType = "Cold", Status = "Available", ImageUrl = "/images/drink/icecoffee_caramel.jpg" },

                // ========== МОЛОЧНЫЕ КОКТЕЙЛИ (3 шт) ==========
                new Product { Id = 37, Name = "Молочный коктейль ванильный", Description = "Ванильный коктейль 0.4л", Price = 210, Category = "Drink", DrinkType = "Cold", Status = "Available", ImageUrl = "/images/drink/milkshake_vanilla.jpg" },
                new Product { Id = 38, Name = "Молочный коктейль шоколадный", Description = "Шоколадный коктейль 0.4л", Price = 210, Category = "Drink", DrinkType = "Cold", Status = "Available", ImageUrl = "/images/drink/milkshake_chocolate.jpg" },
                new Product { Id = 39, Name = "Молочный коктейль ягодный", Description = "Ягодный коктейль 0.4л", Price = 220, Category = "Drink", DrinkType = "Cold", Status = "Available", ImageUrl = "/images/drink/milkshake_berry.jpg" },

                // ========== ВОДА И ГАЗИРОВКА (4 шт) ==========
                new Product { Id = 40, Name = "Вода", Description = "Питьевая вода 0.5л", Price = 80, Category = "Drink", DrinkType = "Cold", Status = "Available", ImageUrl = "/images/drink/water.jpg" },
                new Product { Id = 41, Name = "Кола", Description = "Coca-Cola 0.5л", Price = 120, Category = "Drink", DrinkType = "Cold", Status = "Available", ImageUrl = "/images/drink/cola.jpg" },
                new Product { Id = 42, Name = "Спрайт", Description = "Sprite 0.5л", Price = 120, Category = "Drink", DrinkType = "Cold", Status = "Available", ImageUrl = "/images/drink/sprite.jpg" },
                new Product { Id = 43, Name = "Фанта", Description = "Fanta 0.5л", Price = 120, Category = "Drink", DrinkType = "Cold", Status = "Available", ImageUrl = "/images/drink/fanta.jpg" },

                // ========== ЗАКУСКИ (3 шт) ==========
                new Product { Id = 44, Name = "Картофель фри", Description = "Хрустящий картофель фри с солью", Price = 150, Category = "Snack", Status = "Available", ImageUrl = "/images/snack/fries.jpg", Tag = ProductTag.Vegan },
                new Product { Id = 45, Name = "Картофель по деревенски", Description = "Картофель с кожурой и специями", Price = 170, Category = "Snack", Status = "Available", ImageUrl = "/images/snack/country_potato.jpg", Tag = ProductTag.Vegan },
                new Product { Id = 46, Name = "Чипсы картофельные", Description = "Картофельные чипсы с солью", Price = 130, Category = "Snack", Status = "Available", ImageUrl = "/images/snack/chips.jpg", Tag = ProductTag.Vegan },

                // ========== СЕТЫ (3 шт) ==========
                new Product { Id = 47, Name = "Двойной сет", Description = "2 пиццы + 2 напитка + 2 закуски (скидка 10%)", Price = 1800, Category = "Set", Status = "Available", ImageUrl = "/images/set/double.jpg" },
                new Product { Id = 48, Name = "Сет на компанию", Description = "4 пиццы + 4 напитка + 4 закуски (скидка 20%)", Price = 3200, Category = "Set", Status = "Available", ImageUrl = "/images/set/company.jpg" },
                new Product { Id = 49, Name = "ФрешСтоп", Description = "2 бургера + 2 напитка + 2 закуски (скидка 10%)", Price = 1200, Category = "Set", Status = "Available", ImageUrl = "/images/set/freshstop.jpg" }
            );

            base.OnModelCreating(modelBuilder);
        }
    }
}