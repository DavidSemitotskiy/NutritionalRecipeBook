namespace NutritionalRecipeBook.Application.Utils
{
    public class EmailSenderOptions
    {
        public string FromEmail { get; set; }

        public string Password { get; set; }

        public string Host { get; set; }

        public short Port { get; set; }

        public bool EnableSsl { get; set; }
    }
}