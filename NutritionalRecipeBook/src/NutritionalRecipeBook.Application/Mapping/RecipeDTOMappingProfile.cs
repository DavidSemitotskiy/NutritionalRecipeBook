using AutoMapper;
using NutritionalRecipeBook.Application.DTOs;
using NutritionalRecipeBook.Domain.Entities;

namespace NutritionalRecipeBook.Application.Mapping
{
    public class RecipeDTOMappingProfile : Profile
    {
        public RecipeDTOMappingProfile()
        {
            CreateMap<RecipeDTO, Recipe>();
            CreateMap<RecipeIngredientDTO, RecipeIngredient>();
            CreateMap<CookingStepDTO, CookingStep>();
        }
    }
}