using BlazorJobSearch.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using System.Net;
using System.Net.Mail;
using System.Text;

namespace BlazorJobSearch.Components.Account
{
    public class EmailSender(IOptions<AuthMessageSenderOptions> optionsAccessor,
    ILogger<EmailSender> logger) : IEmailSender<ApplicationUser>
    {
        private readonly ILogger logger = logger;

        public AuthMessageSenderOptions Options { get; } = optionsAccessor.Value;

        public Task SendConfirmationLinkAsync(ApplicationUser user, string email,
            string confirmationLink) => SendEmailAsync(email, "Підтвердіть вашу електронну пошту",
            "<html lang=\"uk\"><head></head><body>Підтвердіть акаунт, " +
            $"<a href='{confirmationLink}'>натиснувши тут</a>.</body></html>");

        public Task SendPasswordResetLinkAsync(ApplicationUser user, string email,
            string resetLink) => SendEmailAsync(email, "Скидання пароля",
            "<html lang=\"uk\"><head></head><body>Щоб скинути пароль, " +
            $"<a href='{resetLink}'>натисніть тут</a>.</body></html>");

        public Task SendPasswordResetCodeAsync(ApplicationUser user, string email,
            string resetCode) => SendEmailAsync(email, "Скидання пароля",
            "<html lang=\"uk\"><head></head><body>Щоб скинути пароль, " +
            $"використайте код:<br>{resetCode}</body></html>");

        public async Task SendEmailAsync(string toEmail, string subject, string htmlMessage)
        {
            if (string.IsNullOrEmpty(Options.Host) ||
                string.IsNullOrEmpty(Options.User) ||
                string.IsNullOrEmpty(Options.Password) ||
                string.IsNullOrEmpty(Options.FromEmail))
            {
                throw new InvalidOperationException("SMTP settings are not configured.");
            }

            using var message = new MailMessage
            {
                From = new MailAddress(Options.FromEmail, Options.FromName, Encoding.UTF8),
                Subject = subject,
                SubjectEncoding = Encoding.UTF8,
                Body = htmlMessage,
                BodyEncoding = Encoding.UTF8,
                IsBodyHtml = true
            };
            message.To.Add(new MailAddress(toEmail));

            using var client = new SmtpClient(Options.Host, Options.Port)
            {
                EnableSsl = Options.EnableSsl,
                Credentials = new NetworkCredential(Options.User, Options.Password),
                DeliveryMethod = SmtpDeliveryMethod.Network
            };

            await client.SendMailAsync(message);

            logger.LogInformation("Email to {EmailAddress} sent!", toEmail);
        }
    }
}
