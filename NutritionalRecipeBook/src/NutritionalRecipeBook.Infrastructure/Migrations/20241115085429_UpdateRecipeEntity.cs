using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NutritionalRecipeBook.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateRecipeEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "VideoTutorialUrl",
                table: "Recipe",
                newName: "VideoTutorialFileName");

            migrationBuilder.RenameColumn(
                name: "PhotoUrl",
                table: "Recipe",
                newName: "PhotoFileName");

            migrationBuilder.AddColumn<string>(
                name: "PhotoName",
                table: "Recipe",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VideoTutorialName",
                table: "Recipe",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Recipe",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "PhotoFileName", "PhotoName", "VideoTutorialName" },
                values: new object[] { "e20854c4-4a7b-43fe-b864-e6df23ccb815", "bananaCake", null });

            migrationBuilder.UpdateData(
                table: "Recipe",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "PhotoFileName", "PhotoName", "VideoTutorialName" },
                values: new object[] { "1d873caf-45d0-45b2-b13b-f0de98b0c74d", "omelette", null });

            migrationBuilder.UpdateData(
                table: "Recipe",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "PhotoFileName", "PhotoName", "VideoTutorialName" },
                values: new object[] { "31a57c37-1fd0-4c4f-bd3b-4b4bb4bba68d", "salad", null });

            migrationBuilder.UpdateData(
                table: "Recipe",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "PhotoFileName", "PhotoName", "VideoTutorialName" },
                values: new object[] { "471bf18e-cde8-42ba-8d45-84624ea6d811", "soup", null });

            migrationBuilder.UpdateData(
                table: "Recipe",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "PhotoFileName", "PhotoName", "VideoTutorialName" },
                values: new object[] { "d534f96f-b93f-4bf6-8c6a-7a5ea05d797b", "pasta", null });

            migrationBuilder.UpdateData(
                table: "Recipe",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "PhotoFileName", "PhotoName", "VideoTutorialName" },
                values: new object[] { "7843e438-d361-4590-96ee-36f0bdb10446", "roastedMeat", null });

            migrationBuilder.UpdateData(
                table: "Recipe",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "PhotoFileName", "PhotoName", "VideoTutorialName" },
                values: new object[] { "df3aa781-9969-4205-b24d-17d72f58734b", "cookies", null });

            migrationBuilder.UpdateData(
                table: "Recipe",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "PhotoFileName", "PhotoName", "VideoTutorialName" },
                values: new object[] { "50d8eb58-f404-4e1d-89f6-2564e7697bdd", "pie", null });

            migrationBuilder.UpdateData(
                table: "Recipe",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "PhotoName", "VideoTutorialName" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Recipe",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "PhotoFileName", "PhotoName", "VideoTutorialName" },
                values: new object[] { "adce0786-96be-4680-9fa7-05c2aac2e5d9", "iceCream", null });

            migrationBuilder.UpdateData(
                table: "Recipe",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "PhotoFileName", "PhotoName", "VideoTutorialName" },
                values: new object[] { "67e72332-1057-4d29-984d-c6013460d4c7", "fruitCup", null });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PhotoName",
                table: "Recipe");

            migrationBuilder.DropColumn(
                name: "VideoTutorialName",
                table: "Recipe");

            migrationBuilder.RenameColumn(
                name: "VideoTutorialFileName",
                table: "Recipe",
                newName: "VideoTutorialUrl");

            migrationBuilder.RenameColumn(
                name: "PhotoFileName",
                table: "Recipe",
                newName: "PhotoUrl");

            migrationBuilder.UpdateData(
                table: "Recipe",
                keyColumn: "Id",
                keyValue: 1,
                column: "PhotoUrl",
                value: "bananaCake");

            migrationBuilder.UpdateData(
                table: "Recipe",
                keyColumn: "Id",
                keyValue: 2,
                column: "PhotoUrl",
                value: "omelette");

            migrationBuilder.UpdateData(
                table: "Recipe",
                keyColumn: "Id",
                keyValue: 3,
                column: "PhotoUrl",
                value: "salad");

            migrationBuilder.UpdateData(
                table: "Recipe",
                keyColumn: "Id",
                keyValue: 4,
                column: "PhotoUrl",
                value: "soup");

            migrationBuilder.UpdateData(
                table: "Recipe",
                keyColumn: "Id",
                keyValue: 5,
                column: "PhotoUrl",
                value: "pasta");

            migrationBuilder.UpdateData(
                table: "Recipe",
                keyColumn: "Id",
                keyValue: 6,
                column: "PhotoUrl",
                value: "roastedMeat");

            migrationBuilder.UpdateData(
                table: "Recipe",
                keyColumn: "Id",
                keyValue: 7,
                column: "PhotoUrl",
                value: "cookies");

            migrationBuilder.UpdateData(
                table: "Recipe",
                keyColumn: "Id",
                keyValue: 8,
                column: "PhotoUrl",
                value: "pie");

            migrationBuilder.UpdateData(
                table: "Recipe",
                keyColumn: "Id",
                keyValue: 10,
                column: "PhotoUrl",
                value: "iceCream");

            migrationBuilder.UpdateData(
                table: "Recipe",
                keyColumn: "Id",
                keyValue: 11,
                column: "PhotoUrl",
                value: "fruitCup");
        }
    }
}
