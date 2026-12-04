using DotAndGame.Shared;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;

namespace DotAndGame.Server
{
    public class TcpGameServer
    {
        private readonly TcpListener _tcpListener;
        private readonly object _clientsLock = new();
        private readonly List<ClientHandler> _clients = [];

        public GameState State { get; } = new();

        public TcpGameServer(int port = 8888)
        {
            _tcpListener = new TcpListener(IPAddress.Any, port);
        }

        internal void RemoveConnection(string id)
        {
            ClientHandler? client;
            lock (_clientsLock)
            {
                client = _clients.FirstOrDefault(c => c.Id == id);
                if (client != null)
                {
                    _clients.Remove(client);
                }
            }

            client?.Close();
        }

        public async Task ListenAsync()
        {
            try
            {
                _tcpListener.Start();
                Console.WriteLine("Сервер запущен. Ожидание подключений...");

                while (true)
                {
                    TcpClient tcpClient = await _tcpListener.AcceptTcpClientAsync();

                    var handler = new ClientHandler(tcpClient, this);
                    lock (_clientsLock)
                    {
                        _clients.Add(handler);
                    }

                    _ = Task.Run(handler.ProcessAsync);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Disconnect();
            }
        }

        internal async Task BroadcastPlayersAsync()
        {
            var response = new GameMessage
            {
                Type = "Players",
                Players = State.Players.ToList()
            };

            await BroadcastGameMessageAsync(response);
        }

        internal async Task BroadcastGameMessageAsync(GameMessage gameMessage)
        {
            string json = JsonSerializer.Serialize(gameMessage);

            List<ClientHandler> snapshot;
            lock (_clientsLock)
            {
                snapshot = _clients.ToList();
            }

            foreach (ClientHandler client in snapshot)
            {
                try
                {
                    await client.Writer.WriteLineAsync(json);
                    await client.Writer.FlushAsync();
                }
                catch
                {
                }
            }
        }

        public void Disconnect()
        {
            List<ClientHandler> snapshot;
            lock (_clientsLock)
            {
                snapshot = _clients.ToList();
                _clients.Clear();
            }

            foreach (ClientHandler client in snapshot)
            {
                client.Close();
            }

            _tcpListener.Stop();
        }
    }
}
