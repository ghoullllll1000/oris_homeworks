using DotAndGame.Shared;
using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;

namespace DotAndGame.Server
{
    internal class ClientHandler
    {
        private readonly TcpClient _client;
        private readonly TcpGameServer _server;

        internal string Id { get; } = Guid.NewGuid().ToString();
        internal StreamWriter Writer { get; }
        internal StreamReader Reader { get; }
        internal Player? CurrentPlayer { get; private set; }

        public ClientHandler(TcpClient tcpClient, TcpGameServer server)
        {
            _client = tcpClient;
            _server = server;

            NetworkStream stream = _client.GetStream();
            Reader = new StreamReader(stream);
            Writer = new StreamWriter(stream) { AutoFlush = true };
        }

        public async Task ProcessAsync()
        {
            bool playerAdded = false;

            try
            {
                string? firstLine = await Reader.ReadLineAsync();
                if (string.IsNullOrWhiteSpace(firstLine))
                {
                    return;
                }

                GameMessage? joinMessage = JsonSerializer.Deserialize<GameMessage>(firstLine);
                if (joinMessage?.Type == "Join" && !string.IsNullOrWhiteSpace(joinMessage.Name))
                {
                    CurrentPlayer = _server.State.AddPlayer(joinMessage.Name);
                    playerAdded = true;

                    Console.WriteLine($"Игрок подключился: {CurrentPlayer.Name}");
                    await _server.BroadcastPlayersAsync();

                    var gameStateMessage = new GameMessage
                    {
                        Type = "GameState",
                        Players = _server.State.Players.ToList(),
                        Points = _server.State.Points.ToList()
                    };

                    string stateJson = JsonSerializer.Serialize(gameStateMessage);
                    await Writer.WriteLineAsync(stateJson);
                    await Writer.FlushAsync();
                }

                while (true)
                {
                    string? line = await Reader.ReadLineAsync();
                    if (line == null)
                    {
                        break;
                    }

                    if (string.IsNullOrWhiteSpace(line))
                    {
                        continue;
                    }

                    GameMessage? message = JsonSerializer.Deserialize<GameMessage>(line);
                    if (message?.Type == "PlacePoint" && CurrentPlayer != null)
                    {
                        GamePoint? point = _server.State.AddPoint(CurrentPlayer.Id, message.X, message.Y);
                        if (point == null)
                        {
                            continue;
                        }

                        Console.WriteLine($"Точка от {CurrentPlayer.Name}: ({point.X:0.00}, {point.Y:0.00})");

                        var pointAddedMessage = new GameMessage
                        {
                            Type = "PointAdded",
                            PlayerId = point.PlayerId,
                            X = point.X,
                            Y = point.Y,
                            Color = point.Color
                        };

                        await _server.BroadcastGameMessageAsync(pointAddedMessage);
                    }
                }
            }
            catch (Exception ex)
            {
            }
            finally
            {
                bool sessionReset = false;

                if (CurrentPlayer != null && playerAdded)
                {
                    Console.WriteLine($"Игрок отключился: {CurrentPlayer.Name}");
                    _server.State.RemovePlayer(CurrentPlayer.Id, out sessionReset);

                    if (sessionReset)
                    {
                        Console.WriteLine("Игровое поле очищено");
                    }
                }

                _server.RemoveConnection(Id);

                if (playerAdded)
                {
                    await _server.BroadcastPlayersAsync();
                }
            }
        }

        internal void Close()
        {
            Writer.Close();
            Reader.Close();
            _client.Close();
        }
    }
}
