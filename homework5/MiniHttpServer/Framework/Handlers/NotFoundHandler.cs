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

            string? staticDirectory = ConfigurationManager.Instance.Settings?.Server.StaticDirectory;
            if (string.IsNullOrWhiteSpace(staticDirectory))
            {
                staticDirectory = "static";
            }

            string errorFilePath = Path.Combine(
                Directory.GetCurrentDirectory(), staticDirectory, "404.html");

            if (File.Exists(errorFilePath))
            {
                FileInfo fi = new FileInfo(errorFilePath);
                response.ContentType = "text/html; charset=utf-8";
                response.ContentLength64 = fi.Length;

                using (FileStream fileStream = File.OpenRead(errorFilePath))
                using (Stream output = response.OutputStream)
                {
                    await fileStream.CopyToAsync(output);
                    await output.FlushAsync();
                }
            }
            else
            {
                byte[] buffer = Encoding.UTF8.GetBytes("404 Not Found: запрошенный ресурс не найден.");
                response.ContentType = "text/plain; charset=utf-8";
                response.ContentLength64 = buffer.Length;

                using (Stream output = response.OutputStream)
                {
                    await output.WriteAsync(buffer);
                    await output.FlushAsync();
                }
            }

            Console.WriteLine($"NotFoundHandler: {request.Url?.LocalPath ?? "/"} -> 404");

            response.Close();
        }
    }
}
