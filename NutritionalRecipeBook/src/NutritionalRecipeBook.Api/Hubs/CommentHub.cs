using Microsoft.AspNetCore.SignalR;
using NutritionalRecipeBook.Api.Interfaces;
using NutritionalRecipeBook.Domain.Entities;

namespace NutritionalRecipeBook.Api.Hubs
{
    public class CommentHub : Hub<ICommentHubClient>
    {
        public async Task SendComment(Comment comment)
        {
            await Clients.All.RecieveComment(comment);
        }
    }
}