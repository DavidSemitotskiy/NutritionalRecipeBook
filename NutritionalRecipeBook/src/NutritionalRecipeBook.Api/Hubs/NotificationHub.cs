using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using NutritionalRecipeBook.Api.Extensions;
using NutritionalRecipeBook.Api.Interfaces;

namespace NutritionalRecipeBook.Api.Hubs
{
    [Authorize]
    public class NotificationHub : Hub<INotificationHubClient>
    {
        public async Task NotifyUser(string userId, string message)
        {
            var id = Context.User.GetId();
            
            if (userId == id)
            {
                return;
            }

            await Clients.User(userId.ToLower()).RecieveNotification(message);
        }
    }
}