using MiniHttpServer.Framework.Attributes;
using MiniHttpServer.Framework.Authentication;
using MiniHttpServer.Framework.Controllers;
using MiniHttpServer.Framework.Results;
using MiniHttpServer.Framework.Routing;
using System.Net;
using System.Reflection;
using System.Text;

namespace MiniHttpServer.Framework.Handlers
{
    public class ControllersHandler : RequestHandler
    {
        private const string ServerHeader = "MiniHttpServer/1.0";
        private readonly IUserSessionService _sessionService;

        public ControllersHandler(IUserSessionService sessionService)
        {
            _sessionService = sessionService;
        }

        public override async Task HandleAsync(HttpListenerContext context)
        {
            HttpListenerRequest request = context.Request;
            HttpListenerResponse response = context.Response;

            if (request.Url == null)
            {
                await HandleNextAsync(context);
                return;
            }

            string[] parts = request.Url.LocalPath.Split('/', StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length < 2)
            {
                await HandleNextAsync(context);
                return;
            }

            string controllerName = parts[0];
            string methodName = parts[1];

            Assembly targetAssembly = Assembly.GetEntryAssembly() ?? Assembly.GetExecutingAssembly();

            RouteInfo? route = RouteResolver.ResolveRoute(request.HttpMethod, controllerName, methodName, targetAssembly);

            if (route == null)
            {
                await HandleNextAsync(context);
                return;
            }

            if (!IsAuthorized(context, route.ControllerType, route.Method))
            {
                await WriteAsync(response, 401, "Unauthorized", "text/plain; charset=utf-8");
                return;
            }

            ParameterInfo[] parameters = route.Method.GetParameters();

            Dictionary<string, string> values = await GetRequestValuesAsync(request);

            ParameterBinding binding = RequestParamsBinder.BindParameters(parameters, values);

            if (binding.Error != null)
            {
                await WriteAsync(response, 400, binding.Error, "text/plain; charset=utf-8");
                return;
            }

            object?[] args = binding.Arguments;

            var controller = (BaseController)Activator.CreateInstance(route.ControllerType)!;
            controller.Initialize(context, _sessionService);

            object? result;
            try
            {
                result = route.Method.Invoke(controller, args);

                if (result is Task task)
                {
                    await task;

                    result = ExtractTaskResult(task);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в методе контроллера: {ex.Message}");
                await WriteAsync(response, 500, "Ошибка выполнения запроса", "text/plain; charset=utf-8");
                return;
            }

            if (result is IHttpResult httpResult)
            {
                await httpResult.ExecuteAsync(response);
                Console.WriteLine($"ControllersHandler: {request.HttpMethod} {request.Url.LocalPath}");
                return;
            }

            string body = result?.ToString() ?? string.Empty;
            await WriteAsync(response, 200, body, "text/html; charset=utf-8");
        }

        private bool IsAuthorized(
            HttpListenerContext context,
            Type controllerType,
            MethodInfo method)
        {
            bool requiresAuthorization =
                controllerType.IsDefined(
                    typeof(AuthorizeAttribute), true)
                || method.IsDefined(
                    typeof(AuthorizeAttribute), true);

            if (!requiresAuthorization)
            {
                return true;
            }

            string? sessionId =
                context.Request.Cookies["sessionId"]?.Value;

            int? userId =
                _sessionService.GetUserId(sessionId);

            return userId.HasValue;
        }

        private static object? ExtractTaskResult(Task task)
        {
            Type taskType = task.GetType();

            if (!taskType.IsGenericType)
            {
                return null;
            }

            PropertyInfo? resultProperty = taskType.GetProperty("Result");

            return resultProperty?.GetValue(task);
        }

        private static async Task<Dictionary<string, string>> GetRequestValuesAsync(HttpListenerRequest request)
        {
            if (request.HttpMethod == "POST" && request.HasEntityBody)
            {
                Encoding encoding = request.ContentEncoding ?? Encoding.UTF8;
                using var reader = new StreamReader(request.InputStream, encoding);
                string body = await reader.ReadToEndAsync();

                return RequestParamsBinder.ParseFormUrlEncoded(body);
            }

            return RequestParamsBinder.ParseQuery(request.QueryString);
        }

        private static async Task WriteAsync(
            HttpListenerResponse response, int statusCode, string text, string contentType)
        {
            byte[] buffer = Encoding.UTF8.GetBytes(text);
            response.StatusCode = statusCode;
            response.ContentType = contentType;
            response.ContentLength64 = buffer.Length;
            response.Headers["Server"] = ServerHeader;
            await response.OutputStream.WriteAsync(buffer);
            await response.OutputStream.FlushAsync();
            response.Close();
        }
    }
}