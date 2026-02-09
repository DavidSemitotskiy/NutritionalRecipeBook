using System.Net.Mail;

namespace NutritionalRecipeBook.Application.Interfaces
{
    public interface ISmtpClient
    {
        public Task SendMailAsync(MailMessage mail);
    }
}