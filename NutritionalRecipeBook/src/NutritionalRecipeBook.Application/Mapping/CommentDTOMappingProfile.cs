using AutoMapper;
using NutritionalRecipeBook.Application.DTOs;
using NutritionalRecipeBook.Domain.Entities;

namespace NutritionalRecipeBook.Application.Mapping
{
    public class CommentDTOMappingProfile : Profile
    {
        public CommentDTOMappingProfile()
        {
            CreateMap<CommentDTO, Comment>();
        }
    }
}