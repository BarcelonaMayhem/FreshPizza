using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FreshPizza.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: false),
                    Price = table.Column<decimal>(type: "TEXT", nullable: false),
                    Category = table.Column<string>(type: "TEXT", nullable: false),
                    DrinkType = table.Column<string>(type: "TEXT", nullable: true),
                    Status = table.Column<string>(type: "TEXT", nullable: false),
                    ImageUrl = table.Column<string>(type: "TEXT", nullable: false),
                    SetItems = table.Column<string>(type: "TEXT", nullable: true),
                    Tag = table.Column<int>(type: "INTEGER", nullable: false),
                    IsVisible = table.Column<bool>(type: "INTEGER", nullable: false),
                    AverageRating = table.Column<double>(type: "REAL", nullable: false),
                    ReviewsCount = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    PhoneNumber = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    PhoneNumber = table.Column<string>(type: "TEXT", nullable: false),
                    OrderDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    TotalAmount = table.Column<decimal>(type: "TEXT", nullable: false),
                    Status = table.Column<string>(type: "TEXT", nullable: false),
                    OrderItemsJson = table.Column<string>(type: "TEXT", nullable: false),
                    UserId = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Orders_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Reviews",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ProductId = table.Column<int>(type: "INTEGER", nullable: false),
                    UserId = table.Column<int>(type: "INTEGER", nullable: false),
                    Rating = table.Column<int>(type: "INTEGER", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reviews", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Reviews_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Reviews_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "AverageRating", "Category", "Description", "DrinkType", "ImageUrl", "IsVisible", "Name", "Price", "ReviewsCount", "SetItems", "Status", "Tag" },
                values: new object[,]
                {
                    { 1, 0.0, "Pizza", "Томатный соус, моцарелла, базилик", null, "/images/pizza_margarita.jpg", true, "Маргарита", 450m, 0, null, "Available", 1 },
                    { 2, 0.0, "Pizza", "Пепперони, моцарелла, томатный соус", null, "/images/pizza_pepperoni.jpg", true, "Пепперони", 550m, 0, null, "Available", 2 },
                    { 3, 0.0, "Pizza", "Курица, ананас, моцарелла", null, "/images/pizza_hawaiian.jpg", true, "Гавайская", 520m, 0, null, "Available", 2 },
                    { 4, 0.0, "Pizza", "Острый соус, пепперони, халапеньо, красный перец", null, "/images/pizza_diablo.jpg", true, "Диабло", 610m, 0, null, "Available", 3 },
                    { 5, 0.0, "Pizza", "Острый соус, пепперони, халапеньо", null, "/images/pizza_spicy.jpg", true, "Спайси", 590m, 0, null, "Available", 3 },
                    { 6, 0.0, "Burger", "Говядина, сыр чеддер, салат, соус", null, "/images/burger_cheese.jpg", true, "Чизбургер", 320m, 0, null, "Available", 2 },
                    { 7, 0.0, "Burger", "Острая котлета, перец халапеньо, соус чили", null, "/images/burger_spicy.jpg", true, "Острый бургер", 370m, 0, null, "Available", 3 },
                    { 8, 0.0, "Snack", "Хрустящий картофель фри с солью", null, "/images/snack_fries.jpg", true, "Картофель фри", 150m, 0, null, "Available", 1 },
                    { 9, 0.0, "Drink", "Coca-Cola 0.5л", "Cold", "/images/drink_cola.jpg", true, "Кола", 120m, 0, null, "Available", 0 },
                    { 10, 0.0, "Drink", "Кофе с молоком 0.3л", "Hot", "/images/drink_cappuccino.jpg", true, "Капучино", 180m, 0, null, "Available", 0 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Orders_UserId",
                table: "Orders",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_ProductId_UserId",
                table: "Reviews",
                columns: new[] { "ProductId", "UserId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_UserId",
                table: "Reviews",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Reviews");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
