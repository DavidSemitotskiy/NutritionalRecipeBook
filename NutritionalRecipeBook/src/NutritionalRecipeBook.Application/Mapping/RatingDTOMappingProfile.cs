using AutoMapper;
using NutritionalRecipeBook.Application.DTOs;
using NutritionalRecipeBook.Domain.Entities;

namespace NutritionalRecipeBook.Application.Mapping
{
    public class RatingDTOMappingProfile : Profile
    {
        public RatingDTOMappingProfile()
        {
            CreateMap<RatingDTO, Rating>();
        }
    }
}