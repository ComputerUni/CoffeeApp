using JwtWithIdentity.API.Settings;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;

namespace JwtWithIdentity.API.Services.MailServices
{
    public class MailService(IOptions<MailSettings> _mailSettings) : IMailService
    {
        private readonly MailSettings _settings = _mailSettings.Value;
        public async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            var email = new MimeMessage();
            email.From.Add(new MailboxAddress(_settings.DisplayName, _settings.Email));
            email.To.Add(MailboxAddress.Parse(toEmail));
            email.Subject = subject;
            
            var builder = new BodyBuilder { HtmlBody  = body };
            email.Body = builder.ToMessageBody();

            using var smtp = new SmtpClient();
            await smtp.ConnectAsync(_settings.Host, _settings.Port, SecureSocketOptions.StartTls);
            await smtp.AuthenticateAsync(_settings.Email, _settings.Password);
            await ((IMailTransport)smtp).SendAsync(email);
            await smtp.DisconnectAsync(true);
        }
    }
}
