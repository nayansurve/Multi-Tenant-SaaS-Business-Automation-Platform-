using MailKit.Net.Smtp;
using MimeKit;

namespace InventorySalesSystem.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _config;

        public EmailService(IConfiguration config)
        {
            _config = config;
        }

        public async Task SendEmailAsync(string toEmail , string subject, string body)
        {
            var email = new MimeMessage();

            email.From.Add(new MailboxAddress(
                "no-reply - Inventory System",
                _config["EmailSettings:Email"]
                ));

            // Reciver (any mail)
            email.To.Add(MailboxAddress.Parse(toEmail));

            email.Subject = subject;

            email.Body = new TextPart("plain")
            {
                Text = body
            };

            using var smtp = new SmtpClient();

            await smtp.ConnectAsync(
                _config["EmailSettings:Host"],
                int.Parse(_config["EmailSettings:Port"]),
                MailKit.Security.SecureSocketOptions.StartTls
                );

            await smtp.AuthenticateAsync(
                _config["EmailSettings:Email"],
                _config["EmailSettings:Password"]
                );

            await smtp.SendAsync(email);
            await smtp.DisconnectAsync(true);
        }
    }
}
