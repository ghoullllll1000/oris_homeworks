using System.Net;
using System.Text;
using System.Text.Json;

namespace MiniHttpServer.Framework.Results
{
    public class JsonResult : IHttpResult
    {
        private readonly object? _data;
        private readonly int _statusCode;

        public JsonResult(object? data, int statusCode = 200)
        {
            _data = data;
            _statusCode = statusCode;
        }

        public (int StatusCode, string ContentType, byte[] Body) BuildResponse()
        {
            string json = JsonSerializer.Serialize(_data);
            return (_statusCode, "application/json; charset=utf-8", Encoding.UTF8.GetBytes(json));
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
