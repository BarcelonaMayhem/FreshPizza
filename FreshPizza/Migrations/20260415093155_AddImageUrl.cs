using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FreshPizza.Migrations
{
    /// <inheritdoc />
    public partial class AddImageUrl : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                column: "ImageUrl",
                value: "/images/pizza/margarita.jpg");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                column: "ImageUrl",
                value: "/images/pizza/pepperoni.jpg");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                column: "ImageUrl",
                value: "/images/pizza/hawaiian.jpg");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Tag" },
                values: new object[] { "Шампиньоны, вешенки, белые грибы, сыр", "/images/pizza/mushroom.jpg", "Грибная", 590m, 1 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Tag" },
                values: new object[] { "Ветчина, шампиньоны, моцарелла", "/images/pizza/ham_mushroom.jpg", "Ветчина и грибы", 560m, 2 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Category", "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { "Pizza", "Домашняя колбаса, помидоры, болгарский перец", "/images/pizza/homemade.jpg", "Домашняя", 540m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Category", "Description", "ImageUrl", "Name", "Price", "Tag" },
                values: new object[] { "Pizza", "Креветки, моцарелла, томатный соус", "/images/pizza/shrimp.jpg", "С креветками", 720m, 2 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Category", "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { "Pizza", "Сырный соус, моцарелла, пармезан", "/images/pizza/cheese.jpg", "Сырная", 480m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Category", "Description", "DrinkType", "ImageUrl", "Name", "Price", "Tag" },
                values: new object[] { "Pizza", "Соус барбекю, курица, бекон, красный лук", null, "/images/pizza/barbecue.jpg", "Барбекю", 620m, 2 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Category", "Description", "DrinkType", "ImageUrl", "Name", "Price", "Tag" },
                values: new object[] { "Pizza", "Соус бешамель, курица, шампиньоны, сыр", null, "/images/pizza/bechamel.jpg", "Бешамель", 610m, 2 });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "AverageRating", "Category", "Description", "DrinkType", "ImageUrl", "IsVisible", "Name", "Price", "ReviewsCount", "SetItems", "Status", "Tag" },
                values: new object[,]
                {
                    { 11, 0.0, "Pizza", "Баварские колбаски, горчица, квашеная капуста", null, "/images/pizza/bavarian.jpg", true, "Баварская", 650m, 0, null, "Available", 2 },
                    { 12, 0.0, "Pizza", "Фета, маслины, помидоры, болгарский перец", null, "/images/pizza/greek.jpg", true, "Греческая", 580m, 0, null, "Available", 1 },
                    { 13, 0.0, "Pizza", "Соус терияки, курица, ананас, кунжут", null, "/images/pizza/teriyaki.jpg", true, "Терияки", 640m, 0, null, "Available", 2 },
                    { 14, 0.0, "Pizza", "Моцарелла, пармезан, горгонзола, фета", null, "/images/pizza/4cheese.jpg", true, "Четыре сыра", 600m, 0, null, "Available", 1 },
                    { 15, 0.0, "Pizza", "Ветчина, моцарелла, сырный соус", null, "/images/pizza/ham_cheese.jpg", true, "Ветчина и сыр", 530m, 0, null, "Available", 2 },
                    { 16, 0.0, "Pizza", "Ветчина, пепперони, бекон, говядина", null, "/images/pizza/meat.jpg", true, "Мясная", 680m, 0, null, "Available", 2 },
                    { 17, 0.0, "Pizza", "Острый соус, пепперони, халапеньо", null, "/images/pizza/spicy.jpg", true, "Спайси", 590m, 0, null, "Available", 3 },
                    { 18, 0.0, "Pizza", "Бекон, яйцо, пармезан, сливочный соус", null, "/images/pizza/carbonara.jpg", true, "Карбонара", 630m, 0, null, "Available", 2 },
                    { 19, 0.0, "Pizza", "Острый соус, пепперони, халапеньо, красный перец", null, "/images/pizza/diablo.jpg", true, "Диабло", 610m, 0, null, "Available", 3 },
                    { 20, 0.0, "Burger", "Говядина, сыр чеддер, салат, соус", null, "/images/burger/cheese.jpg", true, "Чизбургер", 320m, 0, null, "Available", 2 },
                    { 21, 0.0, "Burger", "Говяжья котлета, салат, помидор, лук", null, "/images/burger/hamburger.jpg", true, "Гамбургер", 290m, 0, null, "Available", 2 },
                    { 22, 0.0, "Burger", "Две котлеты, двойной сыр, бекон", null, "/images/burger/double_cheese.jpg", true, "Двойной чизбургер", 450m, 0, null, "Available", 2 },
                    { 23, 0.0, "Burger", "Куриная котлета, салат, помидор, соус", null, "/images/burger/fresh.jpg", true, "Фрешбургер", 340m, 0, null, "Available", 2 },
                    { 24, 0.0, "Burger", "Говядина, бекон, яйцо пашот, сыр", null, "/images/burger/chef.jpg", true, "От шефа", 480m, 0, null, "Available", 2 },
                    { 25, 0.0, "Burger", "Острая котлета, перец халапеньо, соус чили", null, "/images/burger/spicy.jpg", true, "Острый", 370m, 0, null, "Available", 3 },
                    { 26, 0.0, "Burger", "Рубленая говядина, карамелизованный лук", null, "/images/burger/minced.jpg", true, "Рубленный", 420m, 0, null, "Available", 2 },
                    { 27, 0.0, "Burger", "Говядина, бекон, колбаски, двойной сыр", null, "/images/burger/meat.jpg", true, "Мясной", 520m, 0, null, "Available", 2 },
                    { 28, 0.0, "Drink", "Кофе с молоком 0.3л", "Hot", "/images/drink/cappuccino.jpg", true, "Капучино", 180m, 0, null, "Available", 0 },
                    { 29, 0.0, "Drink", "Кофе с большим количеством молока 0.3л", "Hot", "/images/drink/latte.jpg", true, "Латте", 190m, 0, null, "Available", 0 },
                    { 30, 0.0, "Drink", "Черный кофе 0.1л", "Hot", "/images/drink/espresso.jpg", true, "Эспрессо", 120m, 0, null, "Available", 0 },
                    { 31, 0.0, "Drink", "Двойной эспрессо 0.2л", "Hot", "/images/drink/doppio.jpg", true, "Доппио", 160m, 0, null, "Available", 0 },
                    { 32, 0.0, "Drink", "Холодный кофе с ванилью 0.4л", "Cold", "/images/drink/icecoffee_vanilla.jpg", true, "Айс кофе ванильный", 220m, 0, null, "Available", 0 },
                    { 33, 0.0, "Drink", "Холодный кофе с бананом 0.4л", "Cold", "/images/drink/icecoffee_banana.jpg", true, "Айс кофе банановый", 220m, 0, null, "Available", 0 },
                    { 34, 0.0, "Drink", "Холодный кофе с миндалем 0.4л", "Cold", "/images/drink/icecoffee_almond.jpg", true, "Айс кофе миндальный", 230m, 0, null, "Available", 0 },
                    { 35, 0.0, "Drink", "Холодный кофе с орехом 0.4л", "Cold", "/images/drink/icecoffee_nut.jpg", true, "Айс кофе ореховый", 230m, 0, null, "Available", 0 },
                    { 36, 0.0, "Drink", "Холодный кофе с карамелью 0.4л", "Cold", "/images/drink/icecoffee_caramel.jpg", true, "Айс кофе карамельный", 220m, 0, null, "Available", 0 },
                    { 37, 0.0, "Drink", "Ванильный коктейль 0.4л", "Cold", "/images/drink/milkshake_vanilla.jpg", true, "Молочный коктейль ванильный", 210m, 0, null, "Available", 0 },
                    { 38, 0.0, "Drink", "Шоколадный коктейль 0.4л", "Cold", "/images/drink/milkshake_chocolate.jpg", true, "Молочный коктейль шоколадный", 210m, 0, null, "Available", 0 },
                    { 39, 0.0, "Drink", "Ягодный коктейль 0.4л", "Cold", "/images/drink/milkshake_berry.jpg", true, "Молочный коктейль ягодный", 220m, 0, null, "Available", 0 },
                    { 40, 0.0, "Drink", "Питьевая вода 0.5л", "Cold", "/images/drink/water.jpg", true, "Вода", 80m, 0, null, "Available", 0 },
                    { 41, 0.0, "Drink", "Coca-Cola 0.5л", "Cold", "/images/drink/cola.jpg", true, "Кола", 120m, 0, null, "Available", 0 },
                    { 42, 0.0, "Drink", "Sprite 0.5л", "Cold", "/images/drink/sprite.jpg", true, "Спрайт", 120m, 0, null, "Available", 0 },
                    { 43, 0.0, "Drink", "Fanta 0.5л", "Cold", "/images/drink/fanta.jpg", true, "Фанта", 120m, 0, null, "Available", 0 },
                    { 44, 0.0, "Snack", "Хрустящий картофель фри с солью", null, "/images/snack/fries.jpg", true, "Картофель фри", 150m, 0, null, "Available", 1 },
                    { 45, 0.0, "Snack", "Картофель с кожурой и специями", null, "/images/snack/country_potato.jpg", true, "Картофель по деревенски", 170m, 0, null, "Available", 1 },
                    { 46, 0.0, "Snack", "Картофельные чипсы с солью", null, "/images/snack/chips.jpg", true, "Чипсы картофельные", 130m, 0, null, "Available", 1 },
                    { 47, 0.0, "Set", "2 пиццы + 2 напитка + 2 закуски (скидка 10%)", null, "/images/set/double.jpg", true, "Двойной сет", 1800m, 0, null, "Available", 0 },
                    { 48, 0.0, "Set", "4 пиццы + 4 напитка + 4 закуски (скидка 20%)", null, "/images/set/company.jpg", true, "Сет на компанию", 3200m, 0, null, "Available", 0 },
                    { 49, 0.0, "Set", "2 бургера + 2 напитка + 2 закуски (скидка 10%)", null, "/images/set/freshstop.jpg", true, "ФрешСтоп", 1200m, 0, null, "Available", 0 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                column: "ImageUrl",
                value: "/images/pizza_margarita.jpg");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                column: "ImageUrl",
                value: "/images/pizza_pepperoni.jpg");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                column: "ImageUrl",
                value: "/images/pizza_hawaiian.jpg");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Tag" },
                values: new object[] { "Острый соус, пепперони, халапеньо, красный перец", "/images/pizza_diablo.jpg", "Диабло", 610m, 3 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Tag" },
                values: new object[] { "Острый соус, пепперони, халапеньо", "/images/pizza_spicy.jpg", "Спайси", 590m, 3 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Category", "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { "Burger", "Говядина, сыр чеддер, салат, соус", "/images/burger_cheese.jpg", "Чизбургер", 320m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Category", "Description", "ImageUrl", "Name", "Price", "Tag" },
                values: new object[] { "Burger", "Острая котлета, перец халапеньо, соус чили", "/images/burger_spicy.jpg", "Острый бургер", 370m, 3 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Category", "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { "Snack", "Хрустящий картофель фри с солью", "/images/snack_fries.jpg", "Картофель фри", 150m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Category", "Description", "DrinkType", "ImageUrl", "Name", "Price", "Tag" },
                values: new object[] { "Drink", "Coca-Cola 0.5л", "Cold", "/images/drink_cola.jpg", "Кола", 120m, 0 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Category", "Description", "DrinkType", "ImageUrl", "Name", "Price", "Tag" },
                values: new object[] { "Drink", "Кофе с молоком 0.3л", "Hot", "/images/drink_cappuccino.jpg", "Капучино", 180m, 0 });
        }
    }
}
