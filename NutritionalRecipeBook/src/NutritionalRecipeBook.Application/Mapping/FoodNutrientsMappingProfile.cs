using AutoMapper;
using NutritionalRecipeBook.Domain.Entities;
using NutritionalRecipeBook.Infrastructure.DTOs;

namespace NutritionalRecipeBook.Application.Mapping
{
    public class FoodNutrientsMappingProfile : Profile
    {
        public FoodNutrientsMappingProfile()
        {
            CreateMap<FoodNutrients, RecipeIngredient>();
        }
    }
}