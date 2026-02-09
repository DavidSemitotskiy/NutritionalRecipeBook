using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NutritionalRecipeBook.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class DeletePhotoNameColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PhotoName",
                table: "Recipe");

            migrationBuilder.UpdateData(
                table: "Recipe",
                keyColumn: "Id",
                keyValue: 1,
                column: "PhotoFileName",
                value: "bananaCake_e20854c4-4a7b-43fe-b864-e6df23ccb815.jpg");

            migrationBuilder.UpdateData(
                table: "Recipe",
                keyColumn: "Id",
                keyValue: 2,
                column: "PhotoFileName",
                value: "omelette_1d873caf-45d0-45b2-b13b-f0de98b0c74d.jpg");

            migrationBuilder.UpdateData(
                table: "Recipe",
                keyColumn: "Id",
                keyValue: 3,
                column: "PhotoFileName",
                value: "salad_31a57c37-1fd0-4c4f-bd3b-4b4bb4bba68d.jpg");

            migrationBuilder.UpdateData(
                table: "Recipe",
                keyColumn: "Id",
                keyValue: 4,
                column: "PhotoFileName",
                value: "soup_471bf18e-cde8-42ba-8d45-84624ea6d811.jpg");

            migrationBuilder.UpdateData(
                table: "Recipe",
                keyColumn: "Id",
                keyValue: 5,
                column: "PhotoFileName",
                value: "pasta_d534f96f-b93f-4bf6-8c6a-7a5ea05d797b.jpg");

            migrationBuilder.UpdateData(
                table: "Recipe",
                keyColumn: "Id",
                keyValue: 6,
                column: "PhotoFileName",
                value: "roastedMeat_7843e438-d361-4590-96ee-36f0bdb10446.jpg");

            migrationBuilder.UpdateData(
                table: "Recipe",
                keyColumn: "Id",
                keyValue: 7,
                column: "PhotoFileName",
                value: "cookies_df3aa781-9969-4205-b24d-17d72f58734b.jpg");

            migrationBuilder.UpdateData(
                table: "Recipe",
                keyColumn: "Id",
                keyValue: 8,
                column: "PhotoFileName",
                value: "pie_50d8eb58-f404-4e1d-89f6-2564e7697bdd.jpg");

            migrationBuilder.UpdateData(
                table: "Recipe",
                keyColumn: "Id",
                keyValue: 10,
                column: "PhotoFileName",
                value: "iceCream_adce0786-96be-4680-9fa7-05c2aac2e5d9.jpg");

            migrationBuilder.UpdateData(
                table: "Recipe",
                keyColumn: "Id",
                keyValue: 11,
                column: "PhotoFileName",
                value: "fruitCup_67e72332-1057-4d29-984d-c6013460d4c7.jpg");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PhotoName",
                table: "Recipe",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Recipe",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "PhotoFileName", "PhotoName" },
                values: new object[] { "e20854c4-4a7b-43fe-b864-e6df23ccb815", "bananaCake" });

            migrationBuilder.UpdateData(
                table: "Recipe",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "PhotoFileName", "PhotoName" },
                values: new object[] { "1d873caf-45d0-45b2-b13b-f0de98b0c74d", "omelette" });

            migrationBuilder.UpdateData(
                table: "Recipe",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "PhotoFileName", "PhotoName" },
                values: new object[] { "31a57c37-1fd0-4c4f-bd3b-4b4bb4bba68d", "salad" });

            migrationBuilder.UpdateData(
                table: "Recipe",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "PhotoFileName", "PhotoName" },
                values: new object[] { "471bf18e-cde8-42ba-8d45-84624ea6d811", "soup" });

            migrationBuilder.UpdateData(
                table: "Recipe",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "PhotoFileName", "PhotoName" },
                values: new object[] { "d534f96f-b93f-4bf6-8c6a-7a5ea05d797b", "pasta" });

            migrationBuilder.UpdateData(
                table: "Recipe",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "PhotoFileName", "PhotoName" },
                values: new object[] { "7843e438-d361-4590-96ee-36f0bdb10446", "roastedMeat" });

            migrationBuilder.UpdateData(
                table: "Recipe",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "PhotoFileName", "PhotoName" },
                values: new object[] { "df3aa781-9969-4205-b24d-17d72f58734b", "cookies" });

            migrationBuilder.UpdateData(
                table: "Recipe",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "PhotoFileName", "PhotoName" },
                values: new object[] { "50d8eb58-f404-4e1d-89f6-2564e7697bdd", "pie" });

            migrationBuilder.UpdateData(
                table: "Recipe",
                keyColumn: "Id",
                keyValue: 9,
                column: "PhotoName",
                value: null);

            migrationBuilder.UpdateData(
                table: "Recipe",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "PhotoFileName", "PhotoName" },
                values: new object[] { "adce0786-96be-4680-9fa7-05c2aac2e5d9", "iceCream" });

            migrationBuilder.UpdateData(
                table: "Recipe",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "PhotoFileName", "PhotoName" },
                values: new object[] { "67e72332-1057-4d29-984d-c6013460d4c7", "fruitCup" });
        }
    }
}
