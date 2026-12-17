using MiniHttpServer.Framework.Attributes;
using MiniHttpServer.Framework.Controllers;
using MiniHttpServer.Framework.Results;
using MiniHttpServer.Framework.Routing;
using System.Globalization;
using System.Net;
using System.Reflection;
using System.Text;

namespace MiniHttpServer.Framework.Handlers
{
    public class ControllersHandler : RequestHandler
    {
        private const string ControllerSuffix = "Controller";
        private const string ServerHeader = "MiniHttpServer/1.0";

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

           
            RouteInfo? route = ResolveRoute(request.HttpMethod, controllerName, methodName);

            if (route == null)
            {               
                await HandleNextAsync(context);
                return;
            }

            ParameterInfo[] parameters = route.Method.GetParameters();
            object?[] args = new object?[parameters.Length];

            Dictionary<string, string> values = await GetRequestValuesAsync(request);

            for (int i = 0; i < parameters.Length; i++)
            {
                ParameterInfo p = parameters[i];
                string paramName = p.Name ?? "";

                if (values.TryGetValue(paramName, out string? raw) && !string.IsNullOrEmpty(raw))
                {
                    try
                    {
                        args[i] = ConvertValue(raw, p.ParameterType);
                    }
                    catch
                    {
                        await WriteAsync(response, 400, $"Некорректное значение параметра '{paramName}'.", "text/plain; charset=utf-8");
                        return;
                    }
                }
                else
                {
                    if (IsRequiredValueType(p.ParameterType))
                    {
                        await WriteAsync(response, 400, $"Отсутствует обязательный параметр '{paramName}'.", "text/plain; charset=utf-8");
                        return;
                    }
                    args[i] = GetDefaultValue(p.ParameterType);
                }
            }

            object? controllerInstance = Activator.CreateInstance(route.ControllerType);

            if (controllerInstance is BaseController baseController)
            {
                baseController.SetContext(context);
            }

            object? result;
            try
            {
                result = route.Method.Invoke(controllerInstance, args);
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

        private static RouteInfo? ResolveRoute(string httpMethod, string controllerName, string methodName)
        {
            Type methodAttributeType = httpMethod.Equals("GET", StringComparison.OrdinalIgnoreCase)
                ? typeof(GetAttribute)
                : typeof(PostAttribute);

            Assembly targetAssembly = Assembly.GetEntryAssembly() ?? Assembly.GetExecutingAssembly();

            foreach (var type in targetAssembly.GetTypes())
            {
                if (!type.IsDefined(typeof(ControllerAttribute), inherit: false))
                    continue;

                string routeName = type.Name.EndsWith(ControllerSuffix, StringComparison.OrdinalIgnoreCase)
                    ? type.Name[..^ControllerSuffix.Length]
                    : type.Name;

                if (!routeName.Equals(controllerName, StringComparison.OrdinalIgnoreCase))
                    continue;

                foreach (var method in type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
                {
                    if (!method.IsDefined(methodAttributeType, inherit: false))
                        continue;

                    if (method.Name.Equals(methodName, StringComparison.OrdinalIgnoreCase))
                        return new RouteInfo(type, method);
                }
            }

            return null;
        }

        private static async Task<Dictionary<string, string>> GetRequestValuesAsync(HttpListenerRequest request)
        {
            var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            if (request.HttpMethod == "POST" && request.HasEntityBody)
            {
                Encoding encoding = request.ContentEncoding ?? Encoding.UTF8;
                using var reader = new StreamReader(request.InputStream, encoding);
                string body = await reader.ReadToEndAsync();

                foreach (var pair in ParseFormUrlEncoded(body))
                    values[pair.Key] = pair.Value;
            }
            else
            {
                foreach (string? key in request.QueryString.AllKeys)
                {
                    if (key != null)
                        values[key] = request.QueryString[key] ?? "";
                }
            }

            return values;
        }

        private static Dictionary<string, string> ParseFormUrlEncoded(string body)
        {
            var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            if (string.IsNullOrEmpty(body))
                return result;

            foreach (string pair in body.Split('&', StringSplitOptions.RemoveEmptyEntries))
            {
                int eq = pair.IndexOf('=');
                string key = eq < 0 ? pair : pair[..eq];
                string val = eq < 0 ? "" : pair[(eq + 1)..];
                result[Unescape(key)] = Unescape(val);
            }

            return result;
        }

        private static string Unescape(string s)
        {
            return Uri.UnescapeDataString(s.Replace('+', ' '));
        }

        private static object ConvertValue(string raw, Type targetType)
        {
            Type type = Nullable.GetUnderlyingType(targetType) ?? targetType;

            if (type == typeof(string))
                return raw;
            if (type.IsEnum)
                return Enum.Parse(type, raw, ignoreCase: true);

            return Convert.ChangeType(raw, type, CultureInfo.InvariantCulture);
        }

        private static bool IsRequiredValueType(Type type)
        {
            if (Nullable.GetUnderlyingType(type) != null)
                return false;
            if (!type.IsValueType)
                return false;
            return true;
        }

        private static object? GetDefaultValue(Type type)
        {
            if (type == typeof(string))
                return "";
            if (Nullable.GetUnderlyingType(type) != null)
                return null;
            if (!type.IsValueType)
                return null;
            return Activator.CreateInstance(type);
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
