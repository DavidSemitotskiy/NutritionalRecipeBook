using MassTransit;
using RabbitMQ.Shared.Constants;
using RabbitMQ.Shared.Utils;

namespace RabbitMQ.Consumer.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddMessaging(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddMassTransit(massTransitConfigurator =>
            {
                var assembly = typeof(Program).Assembly;

                massTransitConfigurator.AddConsumers(assembly);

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

                    rabbitMQConfigurator.ConfigureEndpoints(busRegistrationContext);
                });
            });

            return services;
        }
    }
}