using System.Net;
using MiniHttpServer.Framework.Attributes;
using MiniHttpServer.Framework.Controllers;
using MiniHttpServer.Framework.Results;

namespace MiniHttpServer.Controllers
{
    [Controller]
    public class TestController : BaseController
    {
        [Get]
        public IHttpResult Index()
        {
            return Html("<h1>Hello from controller</h1>");
        }

        [Get]
        public IHttpResult Info()
        {
            return Json(new
            {
                Id = 1,
                Message = "Hello World!",
                Success = true
            });
        }

        [Get]
        public IHttpResult RequestInfo()
        {
            HttpListenerRequest req = Context.Request;
            return Json(new
            {
                method = req.HttpMethod,
                path = req.Url?.LocalPath ?? string.Empty,
                userAgent = req.Headers["User-Agent"] ?? string.Empty
            });
        }

        [Get]
        public IHttpResult Hello()
        {
            return Html("<p>Hello!</p>");
        }

        [Post]
        public IHttpResult Submit()
        {
            return Json(new { success = true, message = "POST request processed" });
        }

        [Get]
        public IHttpResult Details(int id, string name)
        {
            return Json(new { id, name });
        }
    }
}
