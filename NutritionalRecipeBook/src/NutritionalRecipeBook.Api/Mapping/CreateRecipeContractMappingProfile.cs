using AutoMapper;
using NutritionalRecipeBook.Api.Contracts;
using NutritionalRecipeBook.Application.DTOs;

namespace NutritionalRecipeBook.Api.Mapping
{
    public class CreateRecipeContractMappingProfile : Profile
    {
        public CreateRecipeContractMappingProfile()
        {
            CreateMap<CreateRecipeIngredientContract, RecipeIngredientDTO>();
            CreateMap<CreateCookingStepContract, CookingStepDTO>();
            CreateMap<CreateRecipeContract, RecipeDTO>()
                .ForMember(destinationMember => destinationMember.RecipeIngredients, options => options.AllowNull())
                .ForMember(destinationMember => destinationMember.CookingSteps, options => options.AllowNull())
                .ForMember(destinationMember => destinationMember.Photo, options => options.Ignore());
        }
    }
}