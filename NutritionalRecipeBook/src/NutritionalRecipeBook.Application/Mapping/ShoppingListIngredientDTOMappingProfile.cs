using AutoMapper;
using NutritionalRecipeBook.Application.DTOs;
using NutritionalRecipeBook.Domain.Entities;

namespace NutritionalRecipeBook.Application.Mapping
{
    public class ShoppingListIngredientDTOMappingProfile : Profile
    {
        public ShoppingListIngredientDTOMappingProfile()
        {
            CreateMap<ShoppingListIngredientDTO, ShoppingListIngredient>();
        }
    }
}