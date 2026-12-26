namespace MiniHttpServer.ORM.UnitTests
{
    public class TestUser
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public int Age { get; set; }
    }

    public class TestProduct
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public decimal Price { get; set; }
    }

    public class TestRecord
    {
        public int Id { get; set; }

        public string? Nickname { get; set; }

        public int? Bonus { get; set; }

        public TestStatus Status { get; set; }
    }

    public enum TestStatus
    {
        None = 0,
        Active = 1,
        Blocked = 2
    }

    public class TestOnlyId
    {
        public int Id { get; set; }
    }
}