using AutoMapper;
using NutritionalRecipeBook.Api.Contracts;
using NutritionalRecipeBook.Application.DTOs;

namespace NutritionalRecipeBook.Api.Mapping
{
    public class UpdateRecipeContractMappingProfile : Profile
    {
        public UpdateRecipeContractMappingProfile()
        {
            CreateMap<UpdateRecipeIngredientContract, RecipeIngredientDTO>();
            CreateMap<UpdateCookingStepContract, CookingStepDTO>();
            CreateMap<UpdateRecipeContract, RecipeDTO>()
                .ForMember(destinationMember => destinationMember.RecipeIngredients, options => options.AllowNull())
                .ForMember(destinationMember => destinationMember.CookingSteps, options => options.AllowNull())
                .ForMember(destinationMember => destinationMember.Photo, options => options.Ignore());
        }
    }
}