namespace MiniHttpServer.Services
{
    public sealed class EmailResult
    {
        public bool Success { get; init; }
        public string Detail { get; init; } = "";

        public static EmailResult Ok(string detail) => new() { Success = true, Detail = detail };
        public static EmailResult Fail(string detail) => new() { Success = false, Detail = detail };
    }

    public interface IEmailService
    {
        EmailResult Send(string toEmail, string message);
    }
}