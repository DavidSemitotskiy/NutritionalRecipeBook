using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Messaging.Enums;
using Messaging.MessageTransportConfiguration;

namespace Messaging.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static MessagingBuilder AddMessaging(
            this IServiceCollection services,
            MessageBrokerType messageBrokerType,
            IConfiguration configuration)
        {
            var messagingBuilder = new MessagingBuilder(services, configuration, messageBrokerType);

            return messagingBuilder;
        }
    }
}