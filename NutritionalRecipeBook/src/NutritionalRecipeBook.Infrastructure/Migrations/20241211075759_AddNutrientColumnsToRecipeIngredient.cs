using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NutritionalRecipeBook.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddNutrientColumnsToRecipeIngredient : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<float>(
                name: "Calories",
                table: "RecipeIngredient",
                type: "real",
                nullable: true);

            migrationBuilder.AddColumn<float>(
                name: "Cholesterol",
                table: "RecipeIngredient",
                type: "real",
                nullable: true);

            migrationBuilder.AddColumn<float>(
                name: "DietaryFiber",
                table: "RecipeIngredient",
                type: "real",
                nullable: true);

            migrationBuilder.AddColumn<float>(
                name: "Phosphorus",
                table: "RecipeIngredient",
                type: "real",
                nullable: true);

            migrationBuilder.AddColumn<float>(
                name: "Potassium",
                table: "RecipeIngredient",
                type: "real",
                nullable: true);

            migrationBuilder.AddColumn<float>(
                name: "Protein",
                table: "RecipeIngredient",
                type: "real",
                nullable: true);

            migrationBuilder.AddColumn<float>(
                name: "SaturatedFat",
                table: "RecipeIngredient",
                type: "real",
                nullable: true);

            migrationBuilder.AddColumn<float>(
                name: "ServingWeightGrams",
                table: "RecipeIngredient",
                type: "real",
                nullable: true);

            migrationBuilder.AddColumn<float>(
                name: "Sodium",
                table: "RecipeIngredient",
                type: "real",
                nullable: true);

            migrationBuilder.AddColumn<float>(
                name: "Sugars",
                table: "RecipeIngredient",
                type: "real",
                nullable: true);

            migrationBuilder.AddColumn<float>(
                name: "TotalCarbohydrate",
                table: "RecipeIngredient",
                type: "real",
                nullable: true);

            migrationBuilder.AddColumn<float>(
                name: "TotalFat",
                table: "RecipeIngredient",
                type: "real",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Calories",
                table: "RecipeIngredient");

            migrationBuilder.DropColumn(
                name: "Cholesterol",
                table: "RecipeIngredient");

            migrationBuilder.DropColumn(
                name: "DietaryFiber",
                table: "RecipeIngredient");

            migrationBuilder.DropColumn(
                name: "Phosphorus",
                table: "RecipeIngredient");

            migrationBuilder.DropColumn(
                name: "Potassium",
                table: "RecipeIngredient");

            migrationBuilder.DropColumn(
                name: "Protein",
                table: "RecipeIngredient");

            migrationBuilder.DropColumn(
                name: "SaturatedFat",
                table: "RecipeIngredient");

            migrationBuilder.DropColumn(
                name: "ServingWeightGrams",
                table: "RecipeIngredient");

            migrationBuilder.DropColumn(
                name: "Sodium",
                table: "RecipeIngredient");

            migrationBuilder.DropColumn(
                name: "Sugars",
                table: "RecipeIngredient");

            migrationBuilder.DropColumn(
                name: "TotalCarbohydrate",
                table: "RecipeIngredient");

            migrationBuilder.DropColumn(
                name: "TotalFat",
                table: "RecipeIngredient");
        }
    }
}
