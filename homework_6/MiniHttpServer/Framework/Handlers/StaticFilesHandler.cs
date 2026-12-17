using System.Net;
using MiniHttpServer.Framework.Configuration;
using MiniHttpServer.Framework.Content;

namespace MiniHttpServer.Framework.Handlers
{
    public class StaticFilesHandler : RequestHandler
    {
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

            string? staticDirectory = ConfigurationManager.Instance.Settings?.Server.StaticDirectory;
            if (string.IsNullOrWhiteSpace(staticDirectory))
            {
                staticDirectory = "static";
            }

            string rootPath = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), staticDirectory));

            string requestUrl = request.Url.LocalPath.Trim('/');
            string filePath = Path.GetFullPath(Path.Combine(rootPath, requestUrl));

            bool insideStatic = filePath == rootPath || filePath.StartsWith(rootPath + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase);

            if (!insideStatic)
            {
                await HandleNextAsync(context);
                return;
            }

            if (Directory.Exists(filePath))
            {
                filePath = Path.Combine(filePath, "index.html");
            }

            if (!File.Exists(filePath))
            {
                await HandleNextAsync(context);
                return;
            }

            FileInfo fileInfo = new FileInfo(filePath);

            response.StatusCode = 200;
            response.ContentType = MimeTypeProvider.GetContentType(filePath);
            response.ContentLength64 = fileInfo.Length;
            response.Headers["Server"] = ServerHeader;

            Console.WriteLine($"StaticFilesHandler: {request.Url.LocalPath}");

            using (FileStream fileStream = File.OpenRead(filePath))
            using (Stream output = response.OutputStream)
            {
                await fileStream.CopyToAsync(output);
                await output.FlushAsync();
            }

            response.Close();
        }
    }
}