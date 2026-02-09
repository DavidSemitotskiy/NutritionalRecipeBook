using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MassTransit;
using Messaging.Enums;

namespace Messaging.Interfaces
{
    public interface IMessageTransportConfigurator
    {
        public MessageBrokerType MessageBrokerType { get; }

        public void AddMessageProducer<TMessage>(IServiceCollection services) where TMessage : class;

        public Action<IBusRegistrationConfigurator> UseConfiguration(
            IServiceCollection services,
            IConfiguration configuration,
            IReadOnlyList<Type> producers,
            IReadOnlyDictionary<Type, Type> consumers);

        public Action<IBusRegistrationConfigurator> UseConfiguration(
            IServiceCollection services,
            IConfiguration configuration,
            Action<object> configure,
            IReadOnlyList<Type> producers,
            IReadOnlyDictionary<Type, Type> consumers);
    }
}