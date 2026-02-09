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
    public class KafkaConfigurator : IMessageTransportConfigurator
    {
        public MessageBrokerType MessageBrokerType => MessageBrokerType.Kafka;

        public void AddMessageProducer<TMessage>(IServiceCollection services) where TMessage : class
        {
            services.AddScoped<IMessageProducer<TMessage>, KafkaMessageProducer<TMessage>>();
        }

        public Action<IBusRegistrationConfigurator> UseConfiguration(
            IServiceCollection services,
            IConfiguration configuration,
            Action<object> configure,
            IReadOnlyList<Type> producers,
            IReadOnlyDictionary<Type, Type> consumers)
        {
            var kafkaOptions = new KafkaOptions();
            configure.Invoke(kafkaOptions);

            return UseConfiguration(services, configuration, kafkaOptions, producers, consumers);
        }

        public Action<IBusRegistrationConfigurator> UseConfiguration(
            IServiceCollection services,
            IConfiguration configuration,
            IReadOnlyList<Type> producers,
            IReadOnlyDictionary<Type, Type> consumers)
        {
            var kafkaOptions = configuration.GetRequiredSection(SectionNames.KafkaOptions).Get<KafkaOptions>();

            return UseConfiguration(services, configuration, kafkaOptions, producers, consumers);
        }

        private Action<IBusRegistrationConfigurator> UseConfiguration(
            IServiceCollection services,
            IConfiguration configuration,
            KafkaOptions kafkaOptions,
            IReadOnlyList<Type> producers,
            IReadOnlyDictionary<Type, Type> consumers)
        {
            return massTransitConfigurator =>
            {
                massTransitConfigurator.UsingInMemory((context, configurator) =>
                {
                    configurator.ConfigureEndpoints(context);
                });

                massTransitConfigurator.AddRider(rider =>
                {
                    AddConsumers(rider, consumers);
                    AddProducers(rider, producers);

                    rider.UsingKafka((context, kafkaConfigurator) =>
                    {
                        kafkaConfigurator.Host(kafkaOptions.Hosts);
                        ConfigureTopicEndpoints(kafkaOptions, context, kafkaConfigurator, consumers);
                    });
                });
            };
        }

        private void AddConsumers(IRiderRegistrationConfigurator rider, IReadOnlyDictionary<Type, Type> consumers)
        {
            foreach (var consumer in consumers)
            {
                rider.AddConsumer(consumer.Value);
            }
        }

        private void AddProducers(IRiderRegistrationConfigurator rider, IReadOnlyList<Type> producers)
        {
            foreach (var producer in producers)
            {
                var topicName = producer.Name.ToLower();
                var messageType = producer;

                var addProducerMethod = typeof(KafkaProducerRegistrationExtensions)
                    .GetMethods()
                    .First(method =>
                    {
                        var parameters = method.GetParameters();

                        return method.Name == "AddProducer"
                            && parameters.Length == 3
                            && parameters[0].ParameterType == typeof(IRiderRegistrationConfigurator)
                            && parameters[1].ParameterType == typeof(string);
                    })
                    .MakeGenericMethod(messageType);

                addProducerMethod.Invoke(null, new object[] { rider, topicName, null });
            }
        }

        private void ConfigureTopicEndpoints(
            KafkaOptions kafkaOptions,
            IRiderRegistrationContext riderContext,
            IKafkaFactoryConfigurator kafkaFactoryConfigurator,
            IReadOnlyDictionary<Type, Type> consumers)
        {
            foreach (var consumer in consumers)
            {
                var topicName = consumer.Key.Name.ToLower();
                var messageType = consumer.Key;
                var consumerType = consumer.Value;

                var topicEndpointMethod = typeof(KafkaConfiguratorExtensions)
                    .GetMethods()
                    .First(method =>
                    {
                        var parameters = method.GetParameters();

                        return method.Name == "TopicEndpoint"
                            && parameters.Length == 4
                            && parameters[0].ParameterType == typeof(IKafkaFactoryConfigurator)
                            && parameters[1].ParameterType == typeof(string)
                            && parameters[2].ParameterType == typeof(string);
                    })
                    .MakeGenericMethod(messageType);

                var endpointConfiguratorAction = (IKafkaTopicReceiveEndpointConfigurator endpointConfigurator) =>
                {
                    endpointConfigurator.ConfigureConsumer(riderContext, consumerType);
                    endpointConfigurator.CreateIfMissing();
                };

                topicEndpointMethod.Invoke(
                    null,
                    new object[]
                    {
                        kafkaFactoryConfigurator,
                        topicName,
                        kafkaOptions.ConsumerGroup,
                        endpointConfiguratorAction
                    });
            }
        }
    }
}