namespace NutritionalRecipeBook.Api.Interfaces
{
    public interface INotificationHubClient
    {
        public Task RecieveNotification(string message);
    }
}