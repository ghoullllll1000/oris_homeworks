namespace MiniHttpServer
{
    public class ServerSettings
    {
        public Server Server { get; set; } = new();

        public SmtpSettings Smtp { get; set; } = new();
    }

    public class Server
    {
        public string Port { get; set; } = "8888";
        public string Host { get; set; } = "127.0.0.1";
        public string Path { get; set; } = "";
        public string StaticDirectory { get; set; } = "static";
        public string ConnectionString { get; set; } = "";
    }

    public class SmtpSettings
    {
        public string Host { get; set; } = "smtp.yandex.ru";
        public int Port { get; set; } = 465;
        public string FromAddress { get; set; } = "";
        public string UserName { get; set; } = "";
        public string Password { get; set; } = "";
        public string ToAddress { get; set; } = "";
    }
}
