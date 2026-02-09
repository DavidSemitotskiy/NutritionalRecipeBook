using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;
using NutritionalRecipeBook.Application.Constants;
using NutritionalRecipeBook.Application.Interfaces;
using NutritionalRecipeBook.Application.Utils;

namespace NutritionalRecipeBook.Application.Wrappers
{
    public class SmtpClientWrapper : SmtpClient, ISmtpClient
    {
        private const string RequiredConfiguredPasswordMessage = "The '{0}:{1}' setting should be configured in user secrets.";

        public SmtpClientWrapper(IOptions<EmailSenderOptions> options)
        {
            var emailSenderOptions = options.Value;

            ArgumentNullException.ThrowIfNull(
                options.Value.Password,
                string.Format(
                    RequiredConfiguredPasswordMessage,
                    SectionNames.EmailSenderOptions,
                    nameof(EmailSenderOptions.Password)));

            Host = emailSenderOptions.Host;
            Port = emailSenderOptions.Port;
            EnableSsl = emailSenderOptions.EnableSsl;
            Credentials = new NetworkCredential(emailSenderOptions.FromEmail, emailSenderOptions.Password);
        }
    }
}