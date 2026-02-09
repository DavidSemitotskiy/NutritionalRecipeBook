using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MassTransit;
using Messaging.Enums;
using Messaging.Interfaces;

namespace Messaging.MessageTransportConfiguration
{
    public class MessagingBuilder
    {
        private readonly IServiceCollection _services;
        private readonly IConfiguration _configuration;
        private readonly IMessageTransportConfigurator _messageTransportConfigurator;
        private readonly List<Type> _producers = new List<Type>();
        private readonly Dictionary<Type, Type> _consumers = new Dictionary<Type, Type>();

        public MessagingBuilder(
            IServiceCollection services,
            IConfiguration configuration,
            MessageBrokerType messageBrokerType)
        {
            _services = services;
            _configuration = configuration;
            _messageTransportConfigurator = new MessageTransportConfiguratorResolver()
                .Resolve(messageBrokerType);
        }

        public MessagingBuilder AddProducer<TMessage>() where TMessage : class
        {
            _producers.Add(typeof(TMessage));
            _messageTransportConfigurator.AddMessageProducer<TMessage>(_services);

            return this;
        }

        public MessagingBuilder AddConsumer<TConsumer, TMessage>()
            where TConsumer : class, IConsumer<TMessage>
            where TMessage : class
        {
            _consumers.Add(typeof(TMessage), typeof(TConsumer));

            return this;
        }

        public void Configure<TOptions>(Action<TOptions> configure)
        {
            var configureOptions = (object options) =>
            {
                configure((TOptions)options);
            };

            _services.AddMassTransit(
                _messageTransportConfigurator.UseConfiguration(
                    _services,
                    _configuration,
                    configureOptions,
                    _producers,
                    _consumers));
        }

        public void Configure()
        {
            _services.AddMassTransit(
                _messageTransportConfigurator.UseConfiguration(
                    _services,
                    _configuration,
                    _producers,
                    _consumers));
        }
    }
}