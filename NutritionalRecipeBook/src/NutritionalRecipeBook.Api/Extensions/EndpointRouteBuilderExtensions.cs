using NutritionalRecipeBook.Api.Constants;
using NutritionalRecipeBook.Api.Hubs;

namespace NutritionalRecipeBook.Api.Extensions
{
    public static class EndpointRouteBuilderExtensions
    {
        public static IEndpointRouteBuilder MapHubs(this IEndpointRouteBuilder endpointRouteBuilder)
        {
            endpointRouteBuilder.MapHub<NotificationHub>(HubEndpoints.NotificationHubEndpoint);
            endpointRouteBuilder.MapHub<CommentHub>(HubEndpoints.CommentHubEndpoint);

            return endpointRouteBuilder;
        }
    }
}