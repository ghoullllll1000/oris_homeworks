namespace MiniHttpServer.ORM.UnitTests
{
    [TestClass]
    public class OrmContextTests
    {
        private const string TestConnectionString = "Server=localhost;Database=OrisDb;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;";

        [TestMethod]
        public void Constructor_NullConnectionString_ThrowsArgumentNullException()
        {
            Assert.ThrowsExactly<ArgumentNullException>(() => new OrmContext(null!));
        }

        [TestMethod]
        public void Constructor_WhitespaceConnectionString_ThrowsArgumentException()
        {
            string connectionString = "   ";

            Assert.ThrowsExactly<ArgumentException>(() => new OrmContext(connectionString));
        }

        [TestMethod]
        public void Constructor_EmptyConnectionString_ThrowsArgumentException()
        {
            string connectionString = string.Empty;

            Assert.ThrowsExactly<ArgumentException>(() => new OrmContext(connectionString));
        }

        [TestMethod]
        public void Constructor_ValidConnectionString_CreatesContext()
        {
            string connectionString = TestConnectionString;

            var orm = new OrmContext(connectionString);

            Assert.IsNotNull(orm);
            Assert.IsInstanceOfType<IOrmContext>(orm);
        }

        [TestMethod]
        public async Task GetAllAsync_EmptyTableName_ThrowsArgumentException()
        {
            var orm = new OrmContext(TestConnectionString);

            await Assert.ThrowsExactlyAsync<ArgumentException>(() => orm.GetAllAsync<TestUser>(string.Empty));
        }

        [TestMethod]
        public async Task GetAllAsync_WhitespaceTableName_ThrowsArgumentException()
        {
            var orm = new OrmContext(TestConnectionString);

            await Assert.ThrowsExactlyAsync<ArgumentException>(() => orm.GetAllAsync<TestUser>("   "));
        }

        [TestMethod]
        public async Task GetAllAsync_TableNameWithSqlInjection_ThrowsArgumentException()
        {
            var orm = new OrmContext(TestConnectionString);
            string tableName = "Users; DROP TABLE Users; --";

            await Assert.ThrowsExactlyAsync<ArgumentException>(() => orm.GetAllAsync<TestUser>(tableName));
        }

        [TestMethod]
        public async Task GetAllAsync_TableNameStartingWithDigit_ThrowsArgumentException()
        {
            var orm = new OrmContext(TestConnectionString);

            await Assert.ThrowsExactlyAsync<ArgumentException>(() => orm.GetAllAsync<TestUser>("1Users"));
        }

        [TestMethod]
        public async Task GetAllAsync_TableNameWithDash_ThrowsArgumentException()
        {
            var orm = new OrmContext(TestConnectionString);

            await Assert.ThrowsExactlyAsync<ArgumentException>(() => orm.GetAllAsync<TestUser>("Users-Table"));
        }

        [TestMethod]
        public async Task DeleteAsync_InvalidTableName_ThrowsArgumentException()
        {
            var orm = new OrmContext(TestConnectionString);

            await Assert.ThrowsExactlyAsync<ArgumentException>(() => orm.DeleteAsync("Users Table", 1));
        }

        [TestMethod]
        public void EscapeIdentifier_ValidTableNames_ReturnsBracketedName()
        {
            string[] validNames = ["Users", "Users2", "_tmp", "Order_Items", "a"];

            foreach (string name in validNames)
            {
                Assert.AreEqual(
                    $"[{name}]",
                    SqlScriptBuilder.EscapeIdentifier(name),
                    $"Имя таблицы '{name}' должно считаться допустимым.");
            }
        }


        [TestMethod]
        public async Task DeleteAsync_IdIsZero_ThrowsArgumentOutOfRangeException()
        {
            var orm = new OrmContext(TestConnectionString);

            await Assert.ThrowsExactlyAsync<ArgumentOutOfRangeException>(() => orm.DeleteAsync("Users", 0));
        }

        [TestMethod]
        public async Task UpdateAsync_IdIsNegative_ThrowsArgumentOutOfRangeException()
        {
            var orm = new OrmContext(TestConnectionString);
            var user = new TestUser { Name = "Oleg", Email = "oleg@example.com", Age = 22 };

            await Assert.ThrowsExactlyAsync<ArgumentOutOfRangeException>(() => orm.UpdateAsync("Users", -1, user));
        }
    }
}
