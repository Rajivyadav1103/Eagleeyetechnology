using Microsoft.Extensions.Configuration;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace EagleEyeTechnology.Services
{
    public class EmailService
    {
        private readonly string _senderEmail;
        private readonly string _senderName;
        private readonly string _senderPassword;

        public EmailService(IConfiguration config)
        {
            _senderEmail = config["EmailSettings:SenderEmail"];
            _senderName = config["EmailSettings:SenderName"];
            _senderPassword = config["EmailSettings:SenderPassword"];
        }

        public async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            var smtpClient = new SmtpClient("smtp.gmail.com")
            {
                Port = 587,
                Credentials = new NetworkCredential(_senderEmail, _senderPassword),
                EnableSsl = true
            };

            var mail = new MailMessage
            {
                From = new MailAddress(_senderEmail, _senderName),
                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };

            mail.To.Add(toEmail);

            await smtpClient.SendMailAsync(mail);
        }
    }
}
