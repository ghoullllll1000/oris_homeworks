using System.Text.RegularExpressions;

namespace MiniHttpServer.ORM.UnitTests
{
    [TestClass]
    public class SqlScriptBuilderTests
    {
        [TestMethod]
        public void EscapeIdentifier_ValidName_ReturnsBracketedIdentifier()
        {
            string identifier = "Users";

            string result = SqlScriptBuilder.EscapeIdentifier(identifier);

            Assert.AreEqual("[Users]", result);
        }

        [TestMethod]
        public void EscapeIdentifier_EmptyName_ThrowsArgumentException()
        {
            string identifier = string.Empty;

            Assert.ThrowsExactly<ArgumentException>(
                () => SqlScriptBuilder.EscapeIdentifier(identifier));
        }

        [TestMethod]
        public void EscapeIdentifier_WhitespaceName_ThrowsArgumentException()
        {
            string identifier = "  ";

            Assert.ThrowsExactly<ArgumentException>(
                () => SqlScriptBuilder.EscapeIdentifier(identifier));
        }

        [TestMethod]
        public void EscapeIdentifier_IdentifierWithQuotes_ThrowsArgumentException()
        {
            string identifier = "Users\"; --";

            Assert.ThrowsExactly<ArgumentException>(
                () => SqlScriptBuilder.EscapeIdentifier(identifier));
        }

        [TestMethod]
        public void EscapeIdentifier_IdentifierStartingWithDigit_ThrowsArgumentException()
        {
            string identifier = "2Users";

            Assert.ThrowsExactly<ArgumentException>(
                () => SqlScriptBuilder.EscapeIdentifier(identifier));
        }

        [TestMethod]
        public void EscapeIdentifier_IdentifierWithDash_ThrowsArgumentException()
        {
            string identifier = "Users-Table";

            Assert.ThrowsExactly<ArgumentException>(
                () => SqlScriptBuilder.EscapeIdentifier(identifier));
        }

        [TestMethod]
        public void EscapeIdentifier_IdentifierWithSpace_ThrowsArgumentException()
        {
            string identifier = "Users Table";

            Assert.ThrowsExactly<ArgumentException>(
                () => SqlScriptBuilder.EscapeIdentifier(identifier));
        }

        [TestMethod]
        public void BuildGetAll_ValidTable_ReturnsSelectCommand()
        {
            string tableName = "Users";

            var command = SqlScriptBuilder.BuildGetAll(tableName);

            Assert.AreEqual("SELECT * FROM [Users]", command.CommandText);
            Assert.AreEqual(0, command.Parameters.Count);
        }

        [TestMethod]
        public void BuildGetById_ValidData_ReturnsSelectByIdCommand()
        {
            string tableName = "Users";
            int id = 1;

            var command = SqlScriptBuilder.BuildGetById(tableName, id);

            Assert.AreEqual("SELECT * FROM [Users] WHERE Id = @id", command.CommandText);
            Assert.AreEqual(1, command.Parameters.Count);
            Assert.AreEqual(id, command.Parameters["@id"].Value);
        }

        [TestMethod]
        public void BuildInsert_User_GeneratesParameterizedInsert()
        {
            string tableName = "Users";
            var user = new TestUser
            {
                Id = 5,
                Name = "Oleg",
                Email = "oleg@example.com",
                Age = 22
            };

            var command = SqlScriptBuilder.BuildInsert(tableName, user);

            Assert.AreEqual(
                "INSERT INTO [Users] ([Name], [Email], [Age]) VALUES (@p0, @p1, @p2)",
                command.CommandText);
            Assert.AreEqual(3, command.Parameters.Count);
            Assert.AreEqual("Oleg", command.Parameters["@p0"].Value);
            Assert.AreEqual("oleg@example.com", command.Parameters["@p1"].Value);
            Assert.AreEqual(22, command.Parameters["@p2"].Value);
        }

        [TestMethod]
        public void BuildInsert_User_ExcludesIdColumnCreatedByDatabase()
        {
            var user = new TestUser
            {
                Id = 5,
                Name = "Oleg",
                Email = "oleg@example.com",
                Age = 22
            };

            var command = SqlScriptBuilder.BuildInsert("Users", user);

            StringAssert.DoesNotMatch(command.CommandText, new Regex(@"\[Id\]"));
            Assert.AreEqual(3, command.Parameters.Count);
        }

        [TestMethod]
        public void BuildInsert_PropertyWithNullValue_PassesDbNullParameter()
        {
            var record = new TestRecord { Nickname = null, Bonus = 10 };

            var command = SqlScriptBuilder.BuildInsert("Records", record);

            Assert.AreEqual(DBNull.Value, command.Parameters["@p0"].Value);
            Assert.AreEqual(10, command.Parameters["@p1"].Value);
        }

        [TestMethod]
        public void BuildInsert_EnumProperty_PassesUnderlyingNumericValue()
        {
            var record = new TestRecord
            {
                Nickname = "alex",
                Status = TestStatus.Blocked
            };

            var command = SqlScriptBuilder.BuildInsert("Records", record);

            Assert.AreEqual(2, command.Parameters["@p2"].Value);
        }

        [TestMethod]
        public void BuildInsert_NullEntity_ThrowsArgumentNullException()
        {
            TestUser? user = null;

            Assert.ThrowsExactly<ArgumentNullException>(
                () => SqlScriptBuilder.BuildInsert("Users", user!));
        }

        [TestMethod]
        public void BuildInsert_ModelWithOnlyIdProperty_ThrowsInvalidOperationException()
        {
            var entity = new TestOnlyId { Id = 1 };

            Assert.ThrowsExactly<InvalidOperationException>(
                () => SqlScriptBuilder.BuildInsert("Users", entity));
        }

        [TestMethod]
        public void BuildInsert_InvalidTableName_ThrowsArgumentException()
        {
            var user = new TestUser { Name = "Oleg" };

            Assert.ThrowsExactly<ArgumentException>(
                () => SqlScriptBuilder.BuildInsert("Users; DROP TABLE Users", user));
        }

        [TestMethod]
        public void BuildUpdate_User_GeneratesParameterizedUpdate()
        {
            string tableName = "Users";
            int id = 1;
            var user = new TestUser
            {
                Name = "Oleg",
                Email = "newoleg@example.com",
                Age = 23
            };

            var command = SqlScriptBuilder.BuildUpdate(tableName, id, user);

            Assert.AreEqual(
                "UPDATE [Users] SET [Name] = @p0, [Email] = @p1, [Age] = @p2 WHERE Id = @id",
                command.CommandText);
            Assert.AreEqual(4, command.Parameters.Count);
            Assert.AreEqual("Oleg", command.Parameters["@p0"].Value);
            Assert.AreEqual("newoleg@example.com", command.Parameters["@p1"].Value);
            Assert.AreEqual(23, command.Parameters["@p2"].Value);
            Assert.AreEqual(1, command.Parameters["@id"].Value);
        }

        [TestMethod]
        public void BuildUpdate_User_DoesNotModifyPrimaryKey()
        {
            int id = 1;
            var user = new TestUser
            {
                Id = 99,
                Name = "Oleg",
                Email = "newoleg@example.com",
                Age = 23
            };

            var command = SqlScriptBuilder.BuildUpdate("Users", id, user);

            StringAssert.DoesNotMatch(command.CommandText, new Regex(@"SET.*\[Id\]"));
            Assert.AreEqual(id, command.Parameters["@id"].Value);
            Assert.AreEqual(4, command.Parameters.Count);
        }

        [TestMethod]
        public void BuildUpdate_ZeroId_ThrowsArgumentOutOfRangeException()
        {
            var user = new TestUser { Name = "Oleg" };

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(
                () => SqlScriptBuilder.BuildUpdate("Users", 0, user));
        }

        [TestMethod]
        public void BuildUpdate_NullEntity_ThrowsArgumentNullException()
        {
            TestUser? user = null;

            Assert.ThrowsExactly<ArgumentNullException>(
                () => SqlScriptBuilder.BuildUpdate("Users", 1, user!));
        }

        [TestMethod]
        public void BuildDelete_ValidData_GeneratesParameterizedDelete()
        {
            string tableName = "Users";
            int id = 1;

            var command = SqlScriptBuilder.BuildDelete(tableName, id);

            Assert.AreEqual("DELETE FROM [Users] WHERE Id = @id", command.CommandText);
            Assert.AreEqual(1, command.Parameters.Count);
            Assert.AreEqual(id, command.Parameters["@id"].Value);
        }

        [TestMethod]
        public void BuildDelete_NegativeId_ThrowsArgumentOutOfRangeException()
        {
            int id = -5;

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(
                () => SqlScriptBuilder.BuildDelete("Users", id));
        }

        [TestMethod]
        public void BuildDelete_InvalidTableName_ThrowsArgumentException()
        {
            string tableName = "Users; DROP TABLE Users";

            Assert.ThrowsExactly<ArgumentException>(
                () => SqlScriptBuilder.BuildDelete(tableName, 1));
        }
    }
}