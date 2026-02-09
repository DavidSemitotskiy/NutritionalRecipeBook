using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace NutritionalRecipeBook.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateRatingRecords : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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

            migrationBuilder.UpdateData(
                table: "Rating",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "RecipeId", "Score" },
                values: new object[] { 2, (short)2 });

            migrationBuilder.UpdateData(
                table: "Rating",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "RecipeId", "Score" },
                values: new object[] { 3, (short)4 });

            migrationBuilder.UpdateData(
                table: "Rating",
                keyColumn: "Id",
                keyValue: 4,
                column: "RecipeId",
                value: 4);

            migrationBuilder.UpdateData(
                table: "Rating",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "RecipeId", "Score" },
                values: new object[] { 5, (short)5 });

            migrationBuilder.UpdateData(
                table: "Rating",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "RecipeId", "Score" },
                values: new object[] { 6, (short)1 });

            migrationBuilder.UpdateData(
                table: "Rating",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "RecipeId", "Score" },
                values: new object[] { 7, (short)4 });

            migrationBuilder.UpdateData(
                table: "Rating",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "RecipeId", "Score" },
                values: new object[] { 8, (short)2 });

            migrationBuilder.UpdateData(
                table: "Rating",
                keyColumn: "Id",
                keyValue: 9,
                column: "RecipeId",
                value: 9);

            migrationBuilder.UpdateData(
                table: "Rating",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "RecipeId", "Score" },
                values: new object[] { 10, (short)4 });

            migrationBuilder.UpdateData(
                table: "Rating",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "RecipeId", "Score" },
                values: new object[] { 11, (short)3 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Rating",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "RecipeId", "Score" },
                values: new object[] { 1, (short)3 });

            migrationBuilder.UpdateData(
                table: "Rating",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "RecipeId", "Score" },
                values: new object[] { 2, (short)2 });

            migrationBuilder.UpdateData(
                table: "Rating",
                keyColumn: "Id",
                keyValue: 4,
                column: "RecipeId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "Rating",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "RecipeId", "Score" },
                values: new object[] { 4, (short)4 });

            migrationBuilder.UpdateData(
                table: "Rating",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "RecipeId", "Score" },
                values: new object[] { 5, (short)5 });

            migrationBuilder.UpdateData(
                table: "Rating",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "RecipeId", "Score" },
                values: new object[] { 5, (short)3 });

            migrationBuilder.UpdateData(
                table: "Rating",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "RecipeId", "Score" },
                values: new object[] { 6, (short)1 });

            migrationBuilder.UpdateData(
                table: "Rating",
                keyColumn: "Id",
                keyValue: 9,
                column: "RecipeId",
                value: 6);

            migrationBuilder.UpdateData(
                table: "Rating",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "RecipeId", "Score" },
                values: new object[] { 6, (short)3 });

            migrationBuilder.UpdateData(
                table: "Rating",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "RecipeId", "Score" },
                values: new object[] { 7, (short)4 });

            migrationBuilder.InsertData(
                table: "Rating",
                columns: new[] { "Id", "RecipeId", "Score", "UserId" },
                values: new object[,]
                {
                    { 12, 8, (short)2, 1 },
                    { 13, 9, (short)4, 1 },
                    { 14, 10, (short)4, 1 },
                    { 15, 10, (short)5, 1 },
                    { 16, 11, (short)3, 1 }
                });
        }
    }
}
