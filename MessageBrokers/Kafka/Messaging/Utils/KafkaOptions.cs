namespace Messaging.Utils
{
    public class KafkaOptions
    {
        public string[] Hosts { get; set; }

        public string ConsumerGroup { get; set; }
    }
}