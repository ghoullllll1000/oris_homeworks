using DotAndGame.Server;

TcpGameServer server = new TcpGameServer(8888);
await server.ListenAsync();