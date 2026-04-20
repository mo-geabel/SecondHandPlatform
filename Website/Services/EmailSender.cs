using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Options;
using System.Net;
using System.Net.Mail;
using Website.Settings;

namespace Website.Services
{
    public class EmailSender : IEmailSender
    {
        private readonly MailSettings _mailSettings;
        // ADD LOGGER
        private readonly ILogger<EmailSender> _logger;

        public EmailSender(IOptions<MailSettings> mailSettings, ILogger<EmailSender> logger)
        {
            _mailSettings = mailSettings.Value;
            _logger = logger;
        }

        public async Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            _logger.LogInformation($"Attempting to send email to {email}...");

            try
            {
                var client = new SmtpClient(_mailSettings.Host, _mailSettings.Port)
                {
                    Credentials = new NetworkCredential(_mailSettings.Mail, _mailSettings.Password),
                    EnableSsl = true
                };

                var mailMessage = new MailMessage
                {
                    From = new MailAddress(_mailSettings.Mail, _mailSettings.DisplayName),
                    Subject = subject,
                    Body = htmlMessage,
                    IsBodyHtml = true
                };

                mailMessage.To.Add(email);

                await client.SendMailAsync(mailMessage);
                _logger.LogInformation("Email sent successfully!");
            }
            catch (Exception ex)
            {
                // THIS WILL SHOW THE ERROR IN YOUR TERMINAL
                _logger.LogError($"Email sending failed: {ex.Message}");
                throw; // Crash the app so you see the error page
            }
        }
    }
}