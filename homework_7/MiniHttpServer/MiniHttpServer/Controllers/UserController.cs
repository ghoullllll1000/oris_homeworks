using MiniHttpServer.Framework.Attributes;
using MiniHttpServer.Framework.Controllers;
using MiniHttpServer.Framework.Results;

namespace MiniHttpServer.Controllers
{
    [Controller]
    public class UserController : BaseController
    {
        [Get]
        public IHttpResult Profile()
        {
            var model = new
            {
                Name = "Alex",
                Age = 20,
                Email = "alex@example.com",
                IsActive = true,
                User = new
                {
                    Name = "Alex",
                    Email = "alex@example.com"
                },
                Users = new[]
                {
                    new { Name = "Alex", IsActive = true },
                    new { Name = "Maria", IsActive = false },
                    new { Name = "Ivan", IsActive = true }
                }
            };

            return Page("User/Profile.html", model);
        }

        [Get]
        public IHttpResult List()
        {
            var model = new
            {
                Users = new[]
                {
                    new { Name = "Alex", IsActive = true },
                    new { Name = "Maria", IsActive = false }
                }
            };

            return Page("User/List.html", model);
        }
    }
}