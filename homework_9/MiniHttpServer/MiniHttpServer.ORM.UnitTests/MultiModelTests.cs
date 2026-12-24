using System.Data;
using System.Data.Common;
using MiniHttpServer.ORM;

namespace MiniHttpServer.ORM.UnitTests
{
    [TestClass]
    public class MultiModelTests
    {
        [TestMethod]
        public void BuildInsert_UserAndProduct_WorksForBothModelsWithoutCodeChanges()
        {
            var user = new TestUser { Name = "Oleg", Email = "oleg@example.com", Age = 22 };
            var product = new TestProduct { Name = "Screwdriver", Price = 199.99m };

            var userCommand = SqlScriptBuilder.BuildInsert("Users", user);
            var productCommand = SqlScriptBuilder.BuildInsert("Products", product);

            Assert.AreEqual(
                "INSERT INTO [Users] ([Name], [Email], [Age]) VALUES (@p0, @p1, @p2)",
                userCommand.CommandText);

            Assert.AreEqual(
                "INSERT INTO [Products] ([Name], [Price]) VALUES (@p0, @p1)",
                productCommand.CommandText);

            Assert.AreEqual(199.99m, productCommand.Parameters["@p1"].Value);
        }

        [TestMethod]
        public void BuildUpdate_UserAndProduct_WorksForBothModelsWithoutCodeChanges()
        {
            var user = new TestUser { Name = "Oleg", Email = "newoleg@example.com", Age = 23 };
            var product = new TestProduct { Name = "Wrench", Price = 49.50m };

            var userCommand = SqlScriptBuilder.BuildUpdate("Users", 1, user);
            var productCommand = SqlScriptBuilder.BuildUpdate("Products", 2, product);

            Assert.AreEqual(
                "UPDATE [Users] SET [Name] = @p0, [Email] = @p1, [Age] = @p2 WHERE Id = @id",
                userCommand.CommandText);

            Assert.AreEqual(
                "UPDATE [Products] SET [Name] = @p0, [Price] = @p1 WHERE Id = @id",
                productCommand.CommandText);
        }

        [TestMethod]
        public async Task MapAllAsync_UserAndProduct_MapsBothModels()
        {
            var userTable = new DataTable("Users");
            userTable.Columns.Add("Id", typeof(int));
            userTable.Columns.Add("Name", typeof(string));
            userTable.Columns.Add("Email", typeof(string));
            userTable.Columns.Add("Age", typeof(int));
            userTable.Rows.Add(1, "Alex", "alex@example.com", 20);

            var productTable = new DataTable("Products");
            productTable.Columns.Add("Id", typeof(int));
            productTable.Columns.Add("Name", typeof(string));
            productTable.Columns.Add("Price", typeof(decimal));
            productTable.Rows.Add(1, "Screwdriver", 199.99m);

            using DbDataReader userReader = userTable.CreateDataReader();
            using DbDataReader productReader = productTable.CreateDataReader();

            List<TestUser> users = await DataMapper.MapAllAsync<TestUser>(userReader);
            List<TestProduct> products = await DataMapper.MapAllAsync<TestProduct>(productReader);

            Assert.AreEqual(1, users.Count);
            Assert.AreEqual("Alex", users[0].Name);
            Assert.AreEqual(20, users[0].Age);

            Assert.AreEqual(1, products.Count);
            Assert.AreEqual("Screwdriver", products[0].Name);
            Assert.AreEqual(199.99m, products[0].Price);
        }
    }
}