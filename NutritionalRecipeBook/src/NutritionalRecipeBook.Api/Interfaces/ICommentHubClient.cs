using NutritionalRecipeBook.Domain.Entities;

namespace NutritionalRecipeBook.Api.Interfaces
{
    public interface ICommentHubClient
    {
        public Task RecieveComment(Comment comment);
    }
}