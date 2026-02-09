using AutoMapper;
using NutritionalRecipeBook.Application.DTOs;
using NutritionalRecipeBook.Domain.Entities;

namespace NutritionalRecipeBook.Application.Mapping
{
    public class RegistrationDTOMappingProfile : Profile
    {
        public RegistrationDTOMappingProfile()
        {
            CreateMap<RegistrationDTO, User>();
        }
    }
}