using NutritionalRecipeBook.Domain.Models;

namespace NutritionalRecipeBook.Application.DTOs
{
    public class RecipeDTO
    {
        public string RecipeName { get; set; }

        public string Description { get; set; }

        public string Category { get; set; }

        public string Preparation { get; set; }

        public short? TotalCookingTime { get; set; }

        public short? ServingSize { get; set; }

        public MultimediaFile Photo { get; set; }

        public string VideoTutorialName { get; set; }

        public ICollection<RecipeIngredientDTO> RecipeIngredients { get; set; }

        public ICollection<CookingStepDTO> CookingSteps { get; set; }
    }
}