using System.Text;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using MiniHttpServer.Framework.Configuration;

namespace MiniHttpServer.Services
{
    public class EmailService : IEmailService
    {
        private readonly SmtpSettings _smtp;

        public EmailService(ServerSettings? settings)
        {
            _smtp = settings?.Smtp ?? new SmtpSettings();
        }

        public EmailResult Send(string toEmail, string message)
        {
            if (string.IsNullOrEmpty(_smtp.Password))
            {
                const string msg = "SMTP не настроен: заполните Smtp.Password в settings.json ";
                Console.WriteLine($"{msg}");
                return EmailResult.Fail(msg);
            }

            try
            {
                MimeMessage letter = BuildLetter(toEmail, message);

                using var client = new SmtpClient();
                client.Connect(_smtp.Host, _smtp.Port, SecureSocketOptions.SslOnConnect);
                client.Authenticate(_smtp.UserName, _smtp.Password);
                client.Send(new SendRequest(letter));
                client.Disconnect(true);

                Console.WriteLine($"Письмо отправлено: {_smtp.FromAddress} -> {toEmail}");
                return EmailResult.Ok($"Письмо отправлено на {toEmail}.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка отправки: {ex.Message}");
                return EmailResult.Fail(ex.Message);
            }
        }

        private MimeMessage BuildLetter(string toEmail, string message)
        {
            var letter = new MimeMessage();
            letter.From.Add(new MailboxAddress("MiniHttpServer", _smtp.FromAddress));
            letter.To.Add(new MailboxAddress("Получатель", toEmail));
            letter.Subject = "MiniHttpServer";

            var body = new StringBuilder();
            body.AppendLine($"toEmail = {toEmail}");
            body.AppendLine($"message = {message}");
            body.AppendLine();
            body.AppendLine("--");
            body.AppendLine("Здравствуйте, домашняя работа от Рахматуллиной Айгуль, 11-541");

            letter.Body = new TextPart("plain") { Text = body.ToString() };
            letter.Date = DateTimeOffset.Now;

            return letter;
        }
    }
}