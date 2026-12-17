using System.Net.Mail;
using MiniHttpServer.Framework.Attributes;
using MiniHttpServer.Framework.Configuration;
using MiniHttpServer.Services;

namespace MiniHttpServer.Controllers
{
    [Controller]
    public class AuthController
    {
        private readonly IEmailService _emailService;

        public AuthController()
        {
            _emailService = new EmailService(ConfigurationManager.Instance.Settings);
        }

        [Post]
        public string SendEmail(string toEmail, string message)
        {
            if (string.IsNullOrWhiteSpace(toEmail) || !MailAddress.TryCreate(toEmail.Trim(), out _))
            {
                return "Ошибка: некорректный или пустой адрес получателя 'toEmail'.";
            }

            if (string.IsNullOrWhiteSpace(message))
            {
                return "Ошибка: отсутствует обязательный параметр 'message'.";
            }

            EmailResult result = _emailService.Send(toEmail.Trim(), message);

            return result.Success
                ? $"Письмо успешно сформировано и отправлено. {result.Detail}"
                : $"Не удалось отправить письмо: {result.Detail}";
        }
    }
}