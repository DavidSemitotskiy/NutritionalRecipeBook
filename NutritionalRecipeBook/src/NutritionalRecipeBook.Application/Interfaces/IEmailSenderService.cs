namespace NutritionalRecipeBook.Application.Interfaces
{
    public interface IEmailSenderService
    {
        public Task SendEmailAsync(string email, string subject, string body, bool isBodyHtml);

        public Task SendConfirmationEmailAsync(string email, string confirmEmailLink);
    }
}