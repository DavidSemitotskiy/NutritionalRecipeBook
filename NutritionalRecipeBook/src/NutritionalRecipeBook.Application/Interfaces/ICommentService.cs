using NutritionalRecipeBook.Application.DTOs;
using NutritionalRecipeBook.Domain.Entities;

namespace NutritionalRecipeBook.Application.Interfaces
{
    public interface ICommentService
    {
        public Task<Comment> AddAsync(int userId, int recipeId, CommentDTO commentDTO);
    }
}