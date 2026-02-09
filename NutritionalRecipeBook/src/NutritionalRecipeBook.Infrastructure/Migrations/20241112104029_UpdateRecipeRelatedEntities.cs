using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace NutritionalRecipeBook.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateRecipeRelatedEntities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "IngredientName",
                table: "RecipeIngredient",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Measurement",
                table: "RecipeIngredient",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<short>(
                name: "Quantity",
                table: "RecipeIngredient",
                type: "smallint",
                nullable: false,
                defaultValue: (short)0);

            migrationBuilder.AddColumn<string>(
                name: "Category",
                table: "Recipe",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PhotoUrl",
                table: "Recipe",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Preparation",
                table: "Recipe",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "RecipeName",
                table: "Recipe",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<short>(
                name: "ServingSize",
                table: "Recipe",
                type: "smallint",
                nullable: false,
                defaultValue: (short)0);

            migrationBuilder.AddColumn<short>(
                name: "TotalCookingTime",
                table: "Recipe",
                type: "smallint",
                nullable: false,
                defaultValue: (short)0);

            migrationBuilder.AddColumn<string>(
                name: "VideoTutorialUrl",
                table: "Recipe",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<short>(
                name: "Score",
                table: "Rating",
                type: "smallint",
                maxLength: 5,
                nullable: false,
                defaultValue: (short)0);

            migrationBuilder.AddColumn<string>(
                name: "Instruction",
                table: "CookingStep",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<short>(
                name: "StepOrder",
                table: "CookingStep",
                type: "smallint",
                nullable: false,
                defaultValue: (short)0);

            migrationBuilder.AddColumn<string>(
                name: "Content",
                table: "Comment",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: false,
                defaultValue: "");

            migrationBuilder.InsertData(
                table: "User",
                columns: new[] { "Id", "Email", "IsEmailConfirmed", "FirstName", "LastLogin", "LastName", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "RegistrationDate", "SecurityStamp", "UserName" },
                values: new object[] { 1, "davidsemitotskiy@gmail.com", true, "Davyd", new DateTime(2024, 11, 12, 10, 40, 29, 543, DateTimeKind.Utc).AddTicks(6663), "Semytotskyi", "DAVIDSEMITOTSKIY@GMAIL.COM", "SIMIK", "AQAAAAIAAYagAAAAEOu8GM4TrhphEuhPZrP2gqkKGfhxbmZXNqMo7z51Su2jVl8UuWeOQ98xL6DOlwrr+A==", new DateTime(2024, 11, 12, 10, 40, 29, 543, DateTimeKind.Utc).AddTicks(6665), "OV7I3QXFAPY2XKR3CSWINUN42HTX42V5", "Simik" });

            migrationBuilder.InsertData(
                table: "Recipe",
                columns: new[] { "Id", "Category", "PhotoUrl", "Preparation", "RecipeName", "ServingSize", "TotalCookingTime", "UserId", "VideoTutorialUrl" },
                values: new object[,]
                {
                    { 1, "Dessert", "bananaCake", "Preparation steps....", "Banana cake", (short)2, (short)45, 1, null },
                    { 2, "Breakfast", "omelette", "Preparation steps....", "Omelette", (short)1, (short)20, 1, null },
                    { 3, "Lunch", "salad", "Preparation steps....", "Salad", (short)2, (short)15, 1, null },
                    { 4, "Lunch", "soup", "Preparation steps....", "Soup", (short)2, (short)100, 1, null },
                    { 5, "Dinner", "pasta", "Preparation steps....", "Pasta", (short)2, (short)34, 1, null },
                    { 6, "Dinner", "roastedMeat", "Preparation steps....", "Roasted meat", (short)2, (short)120, 1, null },
                    { 7, "Dessert", "cookies", "Preparation steps....", "Cookies", (short)5, (short)120, 1, null },
                    { 8, "Dessert", "pie", "Preparation steps....", "Pie", (short)2, (short)60, 1, null },
                    { 9, "Snack", null, "Preparation steps....", "Granola bar", (short)1, (short)15, 1, null },
                    { 10, "Dessert", "iceCream", "Preparation steps....", "Ice cream", (short)1, (short)40, 1, null },
                    { 11, "Snack", "fruitCup", "Preparation steps....", "Fruit cup", (short)1, (short)20, 1, null }
                });

            migrationBuilder.InsertData(
                table: "Rating",
                columns: new[] { "Id", "RecipeId", "Score", "UserId" },
                values: new object[,]
                {
                    { 1, 1, (short)4, 1 },
                    { 2, 1, (short)3, 1 },
                    { 3, 2, (short)2, 1 },
                    { 4, 3, (short)4, 1 },
                    { 5, 4, (short)4, 1 },
                    { 6, 5, (short)5, 1 },
                    { 7, 5, (short)3, 1 },
                    { 8, 6, (short)1, 1 },
                    { 9, 6, (short)4, 1 },
                    { 10, 6, (short)3, 1 },
                    { 11, 7, (short)4, 1 },
                    { 12, 8, (short)2, 1 },
                    { 13, 9, (short)4, 1 },
                    { 14, 10, (short)4, 1 },
                    { 15, 10, (short)5, 1 },
                    { 16, 11, (short)3, 1 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Rating",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Rating",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Rating",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Rating",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Rating",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Rating",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Rating",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Rating",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Rating",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Rating",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Rating",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Rating",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Rating",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Rating",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Rating",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Rating",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Recipe",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Recipe",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Recipe",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Recipe",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Recipe",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Recipe",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Recipe",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Recipe",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Recipe",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Recipe",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Recipe",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "User",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DropColumn(
                name: "IngredientName",
                table: "RecipeIngredient");

            migrationBuilder.DropColumn(
                name: "Measurement",
                table: "RecipeIngredient");

            migrationBuilder.DropColumn(
                name: "Quantity",
                table: "RecipeIngredient");

            migrationBuilder.DropColumn(
                name: "Category",
                table: "Recipe");

            migrationBuilder.DropColumn(
                name: "PhotoUrl",
                table: "Recipe");

            migrationBuilder.DropColumn(
                name: "Preparation",
                table: "Recipe");

            migrationBuilder.DropColumn(
                name: "RecipeName",
                table: "Recipe");

            migrationBuilder.DropColumn(
                name: "ServingSize",
                table: "Recipe");

            migrationBuilder.DropColumn(
                name: "TotalCookingTime",
                table: "Recipe");

            migrationBuilder.DropColumn(
                name: "VideoTutorialUrl",
                table: "Recipe");

            migrationBuilder.DropColumn(
                name: "Score",
                table: "Rating");

            migrationBuilder.DropColumn(
                name: "Instruction",
                table: "CookingStep");

            migrationBuilder.DropColumn(
                name: "StepOrder",
                table: "CookingStep");

            migrationBuilder.DropColumn(
                name: "Content",
                table: "Comment");
        }
    }
}
