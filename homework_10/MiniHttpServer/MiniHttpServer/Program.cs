using MiniHttpServer;
using MiniHttpServer.Framework;
using MiniHttpServer.Framework.Authentication;
using MiniHttpServer.Framework.Configuration;
using MiniHttpServer.Framework.Handlers;
using MiniHttpServer.Services.Authentication;

ServerSettings? settings = ConfigurationManager.Instance.Settings;

if (settings == null)
{
    Console.WriteLine("Ошибка: не удалось прочитать settings.json.");
    Console.ReadLine();
    return;
}

IUserSessionService sessionService = new UserSessionService();

RequestHandler staticFilesHandler = new StaticFilesHandler();
RequestHandler controllersHandler = new ControllersHandler(sessionService);
RequestHandler notFoundHandler = new NotFoundHandler();

staticFilesHandler.SetNext(controllersHandler);
controllersHandler.SetNext(notFoundHandler);

HttpServer server = new HttpServer(settings, staticFilesHandler);

Task serverTask = server.Start();

Console.WriteLine("Введите stop для остановки сервера.");

while (true)
{
    string? command = Console.ReadLine();

    if (command?.Trim().Equals("stop", StringComparison.OrdinalIgnoreCase) == true)
    {
        server.Stop();
        break;
    }
}

await serverTask;

Console.WriteLine("Программа завершена.");
