using System.Net.Mail;
using MiniHttpServer.Framework.Attributes;
using MiniHttpServer.Framework.Configuration;
using MiniHttpServer.Framework.Controllers;
using MiniHttpServer.Framework.Results;
using MiniHttpServer.Services;

namespace MiniHttpServer.Controllers
{
    [Controller]
    public class AuthController : BaseController
    {
        private readonly IEmailService _emailService;

        public AuthController()
        {
            _emailService = new EmailService(ConfigurationManager.Instance.Settings);
        }

        [Post]
        public IHttpResult SendEmail(string toEmail, string message)
        {
            if (string.IsNullOrWhiteSpace(toEmail) ||
                !MailAddress.TryCreate(toEmail.Trim(), out _) ||
                string.IsNullOrWhiteSpace(message))
            {
                return Json(new { success = false, message = "Не удалось отправить сообщение" }, statusCode: 400);
            }

            EmailResult result = _emailService.Send(toEmail.Trim(), message);

            if (result.Success)
            {
                return Json(new { success = true, message = "Сообщение отправлено" }, 200);
            }

            return Json(new { success = false, message = "Не удалось отправить сообщение" }, 500);
        }
    }
}
