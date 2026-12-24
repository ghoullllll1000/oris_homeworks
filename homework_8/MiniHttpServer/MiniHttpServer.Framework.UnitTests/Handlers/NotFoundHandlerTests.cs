using MiniHttpServer.Framework.Handlers;
using MiniHttpServer.Framework.Configuration;
using System.Net;
using System.Net.Sockets;

namespace MiniHttpServer.Framework.UnitTests.Handlers
{
    [TestClass]
    [DoNotParallelize]
    public class NotFoundHandlerTests
    {
        private string _originalDirectory = null!;
        private string _testDirectory = null!;

        [TestInitialize]
        public void Initialize()
        {
            _originalDirectory = Directory.GetCurrentDirectory();
            _ = ConfigurationManager.Instance;

            _testDirectory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());

            Directory.CreateDirectory(_testDirectory);
            Directory.SetCurrentDirectory(_testDirectory);
            Directory.CreateDirectory("static");

            ConfigurationManager.Instance.Reload();
        }

        [TestCleanup]
        public void Cleanup()
        {
            Directory.SetCurrentDirectory(_originalDirectory);
            ConfigurationManager.Instance.Reload();

            if (Directory.Exists(_testDirectory))
            {
                Directory.Delete(_testDirectory, true);
            }
        }

        [TestMethod]
        public async Task HandleAsync_ReturnsNotFoundStatusCode()
        {
            using var listener = CreateListener();
            var handler = new NotFoundHandler();

            var result = await SendRequestAsync(listener, handler);

            Assert.AreEqual(404, result.StatusCode);
        }

        [TestMethod]
        public async Task HandleAsync_WhenErrorFileExists_ReturnsFileContent()
        {
            string expectedContent = "<h1>Страница не найдена</h1>";
            File.WriteAllText(Path.Combine("static", "404.html"), expectedContent);

            using var listener = CreateListener();
            var handler = new NotFoundHandler();

            var result = await SendRequestAsync(listener, handler);

            Assert.AreEqual(expectedContent, result.Content);
            Assert.AreEqual("text/html; charset=utf-8", result.ContentType);
        }

        [TestMethod]
        public async Task HandleAsync_WhenErrorFileDoesNotExist_ReturnsDefaultMessage()
        {
            string expectedContent = "404 Not Found: запрошенный ресурс не найден.";

            using var listener = CreateListener();
            var handler = new NotFoundHandler();

            var result = await SendRequestAsync(listener, handler);

            Assert.AreEqual(expectedContent, result.Content);
            Assert.AreEqual("text/plain; charset=utf-8", result.ContentType);
        }

        private static HttpListener CreateListener()
        {
            var listener = new HttpListener();
            listener.Prefixes.Add($"http://localhost:{GetFreePort()}/");
            listener.Start();
            return listener;
        }

        private static int GetFreePort()
        {
            using var socket = new TcpListener(IPAddress.Loopback, 0);
            socket.Start();
            return ((IPEndPoint)socket.LocalEndpoint).Port;
        }

        private static async Task<(string Content, int StatusCode, string? ContentType)>
            SendRequestAsync(HttpListener listener, RequestHandler handler)
        {
            using var client = new HttpClient();

            Task<HttpListenerContext> contextTask = listener.GetContextAsync();

            Task<HttpResponseMessage> responseTask = client.GetAsync(listener.Prefixes.First());

            HttpListenerContext context = await contextTask;

            await handler.HandleAsync(context);

            using HttpResponseMessage response = await responseTask;

            return (
                await response.Content.ReadAsStringAsync(),
                (int)response.StatusCode,
                response.Content.Headers.ContentType?.ToString()
            );
        }
    }
}