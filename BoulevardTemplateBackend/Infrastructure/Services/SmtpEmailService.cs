using Application.Common.Interfaces.Services;
using Microsoft.Extensions.Configuration;
using System.Net;
using System.Net.Mail;

namespace Infrastructure.Services
{
    // Simple SMTP implementation
    public class SmtpEmailService : IEmailService
    {
        private readonly IConfiguration _configuration;

        public SmtpEmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendEmailAsync(string to, string subject, string body)
        {
            using var client = new SmtpClient(
                _configuration["Email:SmtpServer"],
                int.Parse(_configuration["Email:SmtpPort"])
            );

            client.Credentials = new NetworkCredential(
                _configuration["Email:Username"],
                _configuration["Email:Password"]
            );
            client.EnableSsl = true;

            var message = new MailMessage(
                _configuration["Email:FromEmail"],
                to,
                subject,
                body
            );

            await client.SendMailAsync(message);
        }
    }
}
