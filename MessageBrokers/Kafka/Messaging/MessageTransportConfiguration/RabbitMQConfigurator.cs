using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MassTransit;
using Messaging.Constants;
using Messaging.Enums;
using Messaging.Interfaces;
using Messaging.MessageProducers;
using Messaging.Utils;

namespace Messaging.MessageTransportConfigurators
{
    public class RabbitMQConfigurator : IMessageTransportConfigurator
    {
        public MessageBrokerType MessageBrokerType => MessageBrokerType.RabbitMQ;

        public void AddMessageProducer<TMessage>(IServiceCollection services) where TMessage : class
        {
            services.AddScoped<IMessageProducer<TMessage>, RabbitMQMessageProducer<TMessage>>();
        }

        public Action<IBusRegistrationConfigurator> UseConfiguration(
            IServiceCollection services,
            IConfiguration configuration,
            Action<object> configure,
            IReadOnlyList<Type> producers,
            IReadOnlyDictionary<Type, Type> consumers)
        {
            var rabbitMQOptions = new RabbitMQOptions();
            configure.Invoke(rabbitMQOptions);

            return UseConfiguration(services, configuration, rabbitMQOptions, producers, consumers);
        }

        public Action<IBusRegistrationConfigurator> UseConfiguration(
            IServiceCollection services,
            IConfiguration configuration,
            IReadOnlyList<Type> producers,
            IReadOnlyDictionary<Type, Type> consumers)
        {
            var rabbitMQOptions = configuration.GetRequiredSection(SectionNames.RabbitMQOptions).Get<RabbitMQOptions>();

            return UseConfiguration(services, configuration, rabbitMQOptions, producers, consumers);
        }

        private Action<IBusRegistrationConfigurator> UseConfiguration(
            IServiceCollection services,
            IConfiguration configuration,
            RabbitMQOptions rabbitMQOptions,
            IReadOnlyList<Type> producers,
            IReadOnlyDictionary<Type, Type> consumers)
        {
            return massTransitConfigurator =>
            {
                AddConsumers(massTransitConfigurator, consumers);

                massTransitConfigurator.UsingRabbitMq((busRegistrationContext, rabbitMQConfigurator) =>
                {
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
                    AddProducers(rabbitMQConfigurator, producers);
                });
            };
        }

        private void AddConsumers(IBusRegistrationConfigurator massTransitConfigurator, IReadOnlyDictionary<Type, Type> consumers)
        {
            foreach (var consumer in consumers)
            {
                massTransitConfigurator.AddConsumer(consumer.Value);
            }
        }

        private void AddProducers(IRabbitMqBusFactoryConfigurator rabbitMQConfigurator, IReadOnlyList<Type> producers)
        {
            foreach (var producer in producers)
            {
                rabbitMQConfigurator.Publish(producer);
            }
        }
    }
}