using System;
using System.Collections.Generic;
using System.Text;
using System.Net.Sockets;

namespace DotAndGame.Services
{
    public sealed class TcpChatClient : IDisposable
    {
        private TcpClient? _client;
        private StreamReader? _reader;
        private StreamWriter? _writer;
        private CancellationTokenSource? cancelTokenSource;
        public event Action<string>? MessageReceived;

        public event Action<string>? ConnectionLost;

        public async Task ConnectAsync(
            string host,
            int port,
            string userName)
        {
            if (_client is not null)
            {
                throw new InvalidOperationException("Клиент уже подключён.");
            }

            var client = new TcpClient();

            try
            {
                await client.ConnectAsync(host, port);

                NetworkStream stream = client.GetStream();

                var reader = new StreamReader(stream);
                var writer = new StreamWriter(stream)
                {
                    AutoFlush = true
                };

                _client = client;
                _reader = reader;
                _writer = writer;

                cancelTokenSource = new CancellationTokenSource();
                await writer.WriteLineAsync(userName);

                _ = ReceiveMessagesAsync(cancelTokenSource.Token);
            }
            catch
            {
                CleanUp();
                client.Dispose();
                throw; 
            }
        }

        public async Task SendMessageAsync(string message)
        {
            if (_writer is null)
            {
                throw new InvalidOperationException("Нет подключения к серверу.");
            }

            try
            {
                await _writer.WriteLineAsync(message);
            }
            catch (Exception ex) when (ex is IOException or SocketException or ObjectDisposedException)
            {
                CleanUp();
                throw new InvalidOperationException("Соединение с сервером потеряно.", ex);
            }
        }

        private async Task ReceiveMessagesAsync(CancellationToken token)
        {
            try
            {
                while (!token.IsCancellationRequested && _reader is not null)
                {
                    string? message = await _reader.ReadLineAsync(token);

                    if (message is null)
                    {
                        CleanUp();
                        ConnectionLost?.Invoke("Соединение с сервером потеряно.");
                        break;
                    }

                    MessageReceived?.Invoke(message);
                }
            }
            catch (OperationCanceledException)
            {
            }
            catch (ObjectDisposedException)
            {
            }
            catch (Exception ex) when (ex is IOException or SocketException)
            {
                if (!token.IsCancellationRequested)
                {
                    CleanUp();
                    ConnectionLost?.Invoke("Соединение с сервером прервано.");
                }
            }
        }

        public void Dispose()
        {
            _reader?.Dispose();
            _writer?.Dispose();
            _client?.Dispose();

            _reader = null;
            _writer = null;
            _client = null;
        }

        private void CleanUp()
        {
            try
            {
                cancelTokenSource?.Cancel();
            }
            catch (ObjectDisposedException)
            {
            }

            cancelTokenSource?.Dispose();
            cancelTokenSource = null;
            Dispose();
        }
    }
}
