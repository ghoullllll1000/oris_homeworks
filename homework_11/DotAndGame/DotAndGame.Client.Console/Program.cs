using System.Net.Sockets;

string host = "127.0.0.1";
int port = 8888;

while (true)
{
    using var cancelTokenSource = new CancellationTokenSource();

    using TcpClient client = new TcpClient();
    StreamReader? Reader = null;
    StreamWriter? Writer = null;

    bool connected = false;
    while (!connected)
    {
        try
        {
            await client.ConnectAsync(host, port, cancelTokenSource.Token);
            connected = true;
        }
        catch (SocketException)
        {
            Console.WriteLine("Сервер недоступен");
            await Task.Delay(5000, cancelTokenSource.Token);
        }
    }

    Console.Write("Введите свое имя: ");
    string? userName = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(userName))
    {
        Console.WriteLine("Имя не может быть пустым");
        continue;
    }

    try
    {
        Reader = new StreamReader(client.GetStream());
        Writer = new StreamWriter(client.GetStream());
        Task receiveTask = ReceiveMessageAsync(Reader, cancelTokenSource);
        Task sendTask = SendMessageAsync(Writer, userName, cancelTokenSource.Token);
        await Task.WhenAny(receiveTask, sendTask);
    }
    catch (OperationCanceledException) { }
    catch (Exception ex)
    {
        Console.WriteLine(ex.Message);
    }
    finally
    {
        try
        {
            await cancelTokenSource.CancelAsync();
        }
        catch (ObjectDisposedException) { }
        Reader?.Dispose();
        Writer?.Dispose();
    }

}

async Task SendMessageAsync(StreamWriter writer, string name, CancellationToken token)
{
    await writer.WriteLineAsync(name);
    await writer.FlushAsync();
    Console.WriteLine($"Добро пожаловать, {name}");
    Console.WriteLine("Для отправки сообщений введите сообщение и нажмите Enter");

    while (!token.IsCancellationRequested)
    {
        string? message = Console.ReadLine();
        if (token.IsCancellationRequested)
        {
            break;
        }

        if (string.IsNullOrWhiteSpace(message))
        {
            continue;
        }

        try
        {
            await writer.WriteLineAsync(message);
            await writer.FlushAsync();
        }
        catch
        {
            break;
        }
    }
}
async Task ReceiveMessageAsync(StreamReader reader, CancellationTokenSource cts)
{

    try
    {
        while (!cts.Token.IsCancellationRequested)
        {
            string? message = await reader.ReadLineAsync();
            if (message == null)
            {
                Print("Соединение с сервером разорвано");
                break;
            }
            if (string.IsNullOrEmpty(message)) continue;
            Print(message); 
        }
    }
    catch
    {
        if (!cts.Token.IsCancellationRequested)
        {
            Print("Соединение с сервером разорвано");
        }
    }
    finally
    {
        try
        {
            cts.Cancel();
        }
        catch (ObjectDisposedException)
        {
        }
    }
}
void Print(string message)
{
    if (OperatingSystem.IsWindows())
    {
        var position = Console.GetCursorPosition();
        int left = position.Left;
        int top = position.Top;
        Console.MoveBufferArea(0, top, left, 1, 0, top + 1);
        Console.SetCursorPosition(0, top);
        Console.WriteLine(message);
        Console.SetCursorPosition(left, top + 1);
    }
    else Console.WriteLine(message);
}