using MiniHttpServer.Framework.Attributes;
using MiniHttpServer.Framework.Controllers;
using MiniHttpServer.Framework.Results;
using MiniHttpServer.ORM;
using MiniHttpServer.Models;
using MiniHttpServer.Framework.Configuration;

namespace MiniHttpServer.Controllers
{
    [Controller]
    public class UserController : BaseController
    {
        [Get]
        [Authorize]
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
        public async Task<IHttpResult> List()
        {
            ServerSettings? settings = ConfigurationManager.Instance.Settings;

            if (settings == null || string.IsNullOrWhiteSpace(settings.Server.ConnectionString))
            {
                return Html("Ошибка: не задан параметр ConnectionString в settings.json.", 500);
            }

            IOrmContext orm = new OrmContext(settings.Server.ConnectionString);

            IReadOnlyList<User> users = await orm.GetAllAsync<User>("Users");

            return Page("User/List.html", new
            {
                Users = users
            });
        }

        [Get]
        public async Task<IHttpResult> Products()
        {
            ServerSettings? settings = ConfigurationManager.Instance.Settings;

            if (settings == null ||
                string.IsNullOrWhiteSpace(settings.Server.ConnectionString))
            {
                return Html("Ошибка: не задан параметр ConnectionString в settings.json.", 500);
            }

            IOrmContext orm = new OrmContext(settings.Server.ConnectionString);

            IReadOnlyList<Product> products =
                await orm.GetAllAsync<Product>("Products");

            return Page("Product/List.html", new
            {
                Products = products
            });
        }

        [Post]
        public async Task<IHttpResult> Add(string name, string email, int age)
        {
            ServerSettings? settings = ConfigurationManager.Instance.Settings;

            if (settings == null ||
                string.IsNullOrWhiteSpace(settings.Server.ConnectionString))
            {
                return Html("Ошибка: не задан параметр ConnectionString в settings.json.", 500);
            }

            IOrmContext orm = new OrmContext(settings.Server.ConnectionString);

            var user = new User
            {
                Name = name,
                Email = email,
                Age = age
            };

            int affectedRows = await orm.InsertAsync("Users", user);

            IReadOnlyList<User> users = await orm.GetAllAsync<User>("Users");

            return Page("User/List.html", new
            {
                Users = users
            });
        }

        [Post]
        public async Task<IHttpResult> Update(int id, string name, string email, int age)
        {
            ServerSettings? settings = ConfigurationManager.Instance.Settings;

            if (settings == null ||
                string.IsNullOrWhiteSpace(settings.Server.ConnectionString))
            {
                return Html("Ошибка: не задан параметр ConnectionString в settings.json.", 500);
            }

            IOrmContext orm = new OrmContext(settings.Server.ConnectionString);

            var user = new User
            {
                Id = id,
                Name = name,
                Email = email,
                Age = age
            };

            int affectedRows = await orm.UpdateAsync("Users", id, user);

            if (affectedRows == 0)
            {
                return Html("Пользователь не найден.", 404);
            }

            IReadOnlyList<User> users = await orm.GetAllAsync<User>("Users");

            return Page("User/List.html", new
            {
                Users = users
            });
        }

        [Post]
        public async Task<IHttpResult> Delete(int id)
        {
            ServerSettings? settings = ConfigurationManager.Instance.Settings;

            if (settings == null ||
                string.IsNullOrWhiteSpace(settings.Server.ConnectionString))
            {
                return Html("Ошибка: не задан параметр ConnectionString в settings.json.", 500);
            }

            IOrmContext orm = new OrmContext(settings.Server.ConnectionString);

            int affectedRows = await orm.DeleteAsync("Users", id);

            if (affectedRows == 0)
            {
                return Html("Пользователь не найден.", 404);
            }

            IReadOnlyList<User> users = await orm.GetAllAsync<User>("Users");

            return Page("User/List.html", new
            {
                Users = users
            });
        }
    }
}