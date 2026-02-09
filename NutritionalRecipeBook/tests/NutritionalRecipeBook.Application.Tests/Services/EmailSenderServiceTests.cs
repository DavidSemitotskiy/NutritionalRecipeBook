using System.Net.Mail;
using Microsoft.Extensions.Options;
using AutoFixture;
using Moq;
using NutritionalRecipeBook.Application.Interfaces;
using NutritionalRecipeBook.Application.Services;
using NutritionalRecipeBook.Application.Utils;

namespace NutritionalRecipeBook.Application.Tests.Services
{
    public class EmailSenderServiceTests
    {
        private readonly IFixture _fixture;
        private readonly Mock<ISmtpClient> _smtpClientMock;
        private readonly EmailSenderOptions _emailSenderOptions;
        private readonly EmailSenderService _systemUnderTest;

        public EmailSenderServiceTests()
        {
            _fixture = new Fixture();

            _emailSenderOptions = new EmailSenderOptions
            {
                FromEmail = "fakeFromEmail@gmail.com"
            };

            _smtpClientMock = new Mock<ISmtpClient>();

            var optionsMock = new Mock<IOptions<EmailSenderOptions>>();
            optionsMock.Setup(options => options.Value).Returns(_emailSenderOptions);

            _systemUnderTest = new EmailSenderService(_smtpClientMock.Object, optionsMock.Object);
        }

        [Fact]
        public async Task SendEmailAsync_ShouldSendCorrectMailMessage_WhenDataProvided()
        {
            // Arrange
            var email = "fakeEmail@gmail.com";
            var subject = _fixture.Create<string>();
            var body = _fixture.Create<string>();
            var isBodyHtml = false;

            // Act
            await _systemUnderTest.SendEmailAsync(email, subject, body, isBodyHtml);

            // Assert
            VerifySentMailMessage(_emailSenderOptions.FromEmail, email, subject, body, isBodyHtml);
        }

        [Fact]
        public async Task SendConfirmationEmailAsync_ShouldSendCorrectMailMessage_WhenDataProvided()
        {
            // Arrange
            var email = "fakeEmail@gmail.com";
            var confirmEmailLink = _fixture.Create<string>();
            var expectedSubject = "Confirm Your Email";
            var expectedBody = $"Please confirm your email by clicking the link below:\n{confirmEmailLink}\n\nBest regards,\nThe Nutritional Recipe Book";
            var expectedIsBodyHtml = false;

            // Act
            await _systemUnderTest.SendConfirmationEmailAsync(email, confirmEmailLink);

            // Assert
            VerifySentMailMessage(_emailSenderOptions.FromEmail, email, expectedSubject, expectedBody, expectedIsBodyHtml);
        }

        private void VerifySentMailMessage(
            string expectedFromEmail,
            string expectedToEmail,
            string expectedSubject,
            string expectedBody,
            bool expectedIsBodyHtml)
        {
            _smtpClientMock.Verify(
                smtpClient => smtpClient.SendMailAsync(It.Is<MailMessage>(sentMailMessage =>
                    sentMailMessage.From.Address == expectedFromEmail &&
                    sentMailMessage.Subject == expectedSubject &&
                    sentMailMessage.Body == expectedBody &&
                    sentMailMessage.IsBodyHtml == expectedIsBodyHtml &&
                    sentMailMessage.To[0].Address == expectedToEmail)),
                Times.Once);
        }
    }
}