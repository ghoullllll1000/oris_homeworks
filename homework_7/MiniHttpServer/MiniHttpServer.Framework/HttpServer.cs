using System.Net;
using MiniHttpServer.Framework.Configuration;
using MiniHttpServer.Framework.Handlers;

namespace MiniHttpServer.Framework
{
    public class HttpServer
    {
        private readonly HttpListener server;
        private readonly RequestHandler firstHandler;
        private bool isRunning;

        public HttpServer(ServerSettings settings, RequestHandler firstHandler)
        {
            this.firstHandler = firstHandler;
            server = new HttpListener();

            string host = settings.Server.Host;
            string port = settings.Server.Port;
            string path = settings.Server.Path;

            server.Prefixes.Add($"http://{host}:{port}/{path}");
        }

        public async Task Start()
        {
            server.Start();
            isRunning = true;

            Console.WriteLine("Сервер запущен и слушает:");

            foreach (string prefix in server.Prefixes)
            {
                Console.WriteLine(prefix);
            }

            while (isRunning)
            {
                HttpListenerContext context;

                try
                {
                    context = await server.GetContextAsync();
                }
                catch (Exception)
                {
                    break;
                }

                try
                {
                    await firstHandler.HandleAsync(context);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка при обработке запроса");

                    try
                    {
                        context.Response.StatusCode = 500;
                        context.Response.Close();
                    }
                    catch
                    {
                    }
                }
            }

            Console.WriteLine("Сервер завершил работу.");
        }

        public void Stop()
        {
            if (!isRunning)
                return;

            isRunning = false;

            server.Stop();

            Console.WriteLine("Сервер остановлен.");
        }
    }
}
