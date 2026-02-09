using System.Reflection;
using Messaging.Enums;
using Messaging.Interfaces;

namespace Messaging.MessageTransportConfiguration
{
    public class MessageTransportConfiguratorResolver
    {
        private readonly Dictionary<MessageBrokerType, IMessageTransportConfigurator> _messageTransportConfigurators;

        public MessageTransportConfiguratorResolver()
        {
            _messageTransportConfigurators = LoadMessageTransportConfigurators();
        }

        public IMessageTransportConfigurator Resolve(MessageBrokerType messageBrokerType)
        {
            return _messageTransportConfigurators[messageBrokerType];
        }

        private Dictionary<MessageBrokerType, IMessageTransportConfigurator> LoadMessageTransportConfigurators()
        {
            var assembly = Assembly.GetExecutingAssembly();

            var messageTransportConfigurators = assembly
                .GetTypes()
                .Where(type => typeof(IMessageTransportConfigurator).IsAssignableFrom(type) && !type.IsInterface && !type.IsAbstract)
                .Select(type => Activator.CreateInstance(type) as IMessageTransportConfigurator)
                .ToDictionary(messageTransportConfigurator => messageTransportConfigurator.MessageBrokerType);

            return messageTransportConfigurators;
        }
    }
}