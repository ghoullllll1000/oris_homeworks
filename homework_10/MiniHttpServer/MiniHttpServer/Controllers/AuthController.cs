using MiniHttpServer.Framework.Attributes;
using MiniHttpServer.Framework.Configuration;
using MiniHttpServer.Framework.Controllers;
using MiniHttpServer.Framework.Results;
using MiniHttpServer.Services;
using System.Net;
using System.Net.Mail;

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
        public IHttpResult Login(
            string login,
            string password)
        {
            const string testLogin = "student";
            const string testPassword = "test123";

            if (login != testLogin ||
                password != testPassword)
            {
                return new JsonResult(
                    new
                    {
                        Success = false,
                        Message = "Неверный логин или пароль"
                    },
                    401);
            }

            int userId = 1;

            string sessionId = SessionService.CreateSession(userId);

            var cookie = new Cookie(
                "sessionId",
                sessionId,
                "/")
            {
                HttpOnly = true,
                Secure = Context.Request.IsSecureConnection,
                Expires = DateTime.UtcNow.AddMinutes(30)
            };

            Context.Response.SetCookie(cookie);

            return Json(new
            {
                Success = true,
                Message = "Вход выполнен"
            });
        }

        [Post]
        public IHttpResult Logout()
        {
            string? sessionId = Context.Request.Cookies["sessionId"]?.Value;

            SessionService.RemoveSession(sessionId);

            var cookie = new Cookie(
                "sessionId",
                string.Empty,
                "/")
            {
                HttpOnly = true,
                Secure = Context.Request.IsSecureConnection,
                Expires = DateTime.UtcNow.AddDays(-1)
            };

            Context.Response.SetCookie(cookie);

            return Json(new
            {
                Success = true,
                Message = "Выход выполнен"
            });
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
