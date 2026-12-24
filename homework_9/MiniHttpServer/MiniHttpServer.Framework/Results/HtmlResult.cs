using System.Net;
using System.Text;

namespace MiniHttpServer.Framework.Results
{
    public class HtmlResult : IHttpResult
    {
        private readonly string _html;
        private readonly int _statusCode;

        public HtmlResult(string html, int statusCode = 200)
        {
            _html = html ?? string.Empty;
            _statusCode = statusCode;
        }

        public (int StatusCode, string ContentType, byte[] Body) BuildResponse()
        {
            byte[] bytes = Encoding.UTF8.GetBytes(_html);
            return (_statusCode, "text/html; charset=utf-8", bytes);
        }

        public async Task ExecuteAsync(
            HttpListenerResponse response,
            CancellationToken cancellationToken = default)
        {
            (int statusCode, string contentType, byte[] bytes) = BuildResponse();

            response.StatusCode = statusCode;
            response.ContentType = contentType;
            response.ContentLength64 = bytes.Length;

            try
            {
                await response.OutputStream.WriteAsync(bytes, 0, bytes.Length, cancellationToken);
                await response.OutputStream.FlushAsync(cancellationToken);
                response.Close();
            }
            catch
            {
            }
        }
    }
}
