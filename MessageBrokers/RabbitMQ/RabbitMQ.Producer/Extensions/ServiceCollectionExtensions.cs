using MassTransit;
using RabbitMQ.Shared.Constants;
using RabbitMQ.Shared.Messages;
using RabbitMQ.Shared.Utils;

namespace RabbitMQ.Producer.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddMessaging(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddMassTransit(massTransitConfigurator =>
            {
                massTransitConfigurator.UsingRabbitMq((busRegistrationContext, rabbitMQConfigurator) =>
                {
                    var rabbitMQOptions = configuration
                        .GetRequiredSection(SectionNames.RabbitMQSettings)
                        .Get<RabbitMQOptions>();

                    rabbitMQConfigurator.Host(
                        rabbitMQOptions.Host,
                        rabbitMQOptions.Port,
                        rabbitMQOptions.VirtualHost,
                        hostConfigurator =>
                        {
                            hostConfigurator.Username(rabbitMQOptions.Username);
                            hostConfigurator.Password(rabbitMQOptions.Password);
                        }
                    );

                    rabbitMQConfigurator.Publish<OrderCreated>();
                });
            });

            return services;
        }
    }
}