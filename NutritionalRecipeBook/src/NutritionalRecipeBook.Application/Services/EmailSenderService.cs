using System.Net.Mail;
using Microsoft.Extensions.Options;
using NutritionalRecipeBook.Application.Interfaces;
using NutritionalRecipeBook.Application.Utils;

namespace NutritionalRecipeBook.Application.Services
{
    public class EmailSenderService : IEmailSenderService
    {
        private const string ConfirmationEmailSubject = "Confirm Your Email";
        private const string ConfirmationEmailBodyFormat = "Please confirm your email by clicking the link below:\n{0}\n\nBest regards,\nThe Nutritional Recipe Book";

        private readonly ISmtpClient _smtpClient;
        private readonly EmailSenderOptions _emailSenderOptions;

        public EmailSenderService(ISmtpClient smtpClient, IOptions<EmailSenderOptions> options)
        {
            _smtpClient = smtpClient;
            _emailSenderOptions = options.Value;
        }

        public async Task SendEmailAsync(string email, string subject, string body, bool isBodyHtml)
        {
            using var mailMessage = new MailMessage
            {
                From = new MailAddress(_emailSenderOptions.FromEmail),
                Subject = subject,
                Body = body,
                IsBodyHtml = isBodyHtml
            };

            mailMessage.To.Add(email);

            await _smtpClient.SendMailAsync(mailMessage);
        }

        public async Task SendConfirmationEmailAsync(string email, string confirmEmailLink)
        {
            var body = string.Format(ConfirmationEmailBodyFormat, confirmEmailLink);
            var bodyHtml = false;

            await SendEmailAsync(email, ConfirmationEmailSubject, body, bodyHtml);
        }
    }
}