using System.Net;
using System.Text;
using MiniHttpServer.Framework.Configuration;

namespace MiniHttpServer.Framework.Handlers
{
    public class NotFoundHandler : RequestHandler
    {
        private const string ServerHeader = "MiniHttpServer/1.0";

        public override async Task HandleAsync(HttpListenerContext context)
        {
            HttpListenerResponse response = context.Response;
            HttpListenerRequest request = context.Request;

            response.StatusCode = 404;
            response.Headers["Server"] = ServerHeader;

            (string content, string contentType) = BuildNotFoundResponse(
                ConfigurationManager.Instance.Settings?.Server.StaticDirectory,
                Directory.GetCurrentDirectory());

            byte[] buffer = Encoding.UTF8.GetBytes(content);

            response.ContentType = contentType;
            response.ContentLength64 = buffer.Length;

            using (Stream output = response.OutputStream)
            {
                await output.WriteAsync(buffer);
                await output.FlushAsync();
            }

            Console.WriteLine($"NotFoundHandler: {request.Url?.LocalPath ?? "/"} -> 404");

            response.Close();
        }

        public static (string Content, string ContentType) BuildNotFoundResponse(
            string? staticDirectory, string baseDirectory)
        {
            string root = string.IsNullOrWhiteSpace(staticDirectory)
                ? "static"
                : staticDirectory;

            string errorFilePath = Path.Combine(baseDirectory, root, "404.html");

            if (File.Exists(errorFilePath))
            {
                return (File.ReadAllText(errorFilePath), "text/html; charset=utf-8");
            }

            return ("404 Not Found: запрошенный ресурс не найден.", "text/plain; charset=utf-8");
        }
    }
}
