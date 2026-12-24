using System.Data;
using System.Data.Common;
using MiniHttpServer.ORM;

namespace MiniHttpServer.ORM.UnitTests
{
    [TestClass]
    public class DataMapperTests
    {
        [TestMethod]
        public async Task MapAllAsync_UserRows_MapsColumnsToProperties()
        {
            var table = new DataTable("Users");
            table.Columns.Add("Id", typeof(int));
            table.Columns.Add("Name", typeof(string));
            table.Columns.Add("Email", typeof(string));
            table.Columns.Add("Age", typeof(int));

            table.Rows.Add(1, "Alex", "alex@example.com", 20);
            table.Rows.Add(2, "Maria", "maria@example.com", 21);

            using DbDataReader reader = table.CreateDataReader();

            List<TestUser> users = await DataMapper.MapAllAsync<TestUser>(reader);

            Assert.AreEqual(2, users.Count);

            Assert.AreEqual(1, users[0].Id);
            Assert.AreEqual("Alex", users[0].Name);
            Assert.AreEqual("alex@example.com", users[0].Email);
            Assert.AreEqual(20, users[0].Age);

            Assert.AreEqual(2, users[1].Id);
            Assert.AreEqual("Maria", users[1].Name);
            Assert.AreEqual("maria@example.com", users[1].Email);
            Assert.AreEqual(21, users[1].Age);
        }

        [TestMethod]
        public async Task MapAllAsync_ColumnsInDifferentOrder_StillMappedByColumnName()
        {
            var table = new DataTable("Users");
            table.Columns.Add("Age", typeof(int));
            table.Columns.Add("Email", typeof(string));
            table.Columns.Add("Name", typeof(string));
            table.Columns.Add("Id", typeof(int));

            table.Rows.Add(19, "ivan@example.com", "Ivan", 3);

            using DbDataReader reader = table.CreateDataReader();

            List<TestUser> users = await DataMapper.MapAllAsync<TestUser>(reader);

            Assert.AreEqual(1, users.Count);
            Assert.AreEqual(3, users[0].Id);
            Assert.AreEqual("Ivan", users[0].Name);
            Assert.AreEqual("ivan@example.com", users[0].Email);
            Assert.AreEqual(19, users[0].Age);
        }

        [TestMethod]
        public async Task MapAllAsync_ExtraColumn_IsIgnored()
        {
            var table = new DataTable("Users");
            table.Columns.Add("Id", typeof(int));
            table.Columns.Add("Name", typeof(string));
            table.Columns.Add("Phone", typeof(string));

            table.Rows.Add(1, "Alex", "+7-000-000-00-00");

            using DbDataReader reader = table.CreateDataReader();

            List<TestUser> users = await DataMapper.MapAllAsync<TestUser>(reader);

            Assert.AreEqual(1, users.Count);
            Assert.AreEqual("Alex", users[0].Name);
        }

        [TestMethod]
        public async Task MapAllAsync_MissingColumn_PropertyKeepsDefaultValue()
        {
            var table = new DataTable("Users");
            table.Columns.Add("Id", typeof(int));
            table.Columns.Add("Name", typeof(string));

            table.Rows.Add(1, "Alex");

            using DbDataReader reader = table.CreateDataReader();

            List<TestUser> users = await DataMapper.MapAllAsync<TestUser>(reader);

            Assert.AreEqual(1, users.Count);
            Assert.AreEqual(0, users[0].Age);
            Assert.AreEqual(string.Empty, users[0].Email);
        }

        [TestMethod]
        public async Task MapAllAsync_EmptyReader_ReturnsEmptyCollection()
        {
            var table = new DataTable("Users");
            table.Columns.Add("Id", typeof(int));
            table.Columns.Add("Name", typeof(string));
            table.Columns.Add("Email", typeof(string));
            table.Columns.Add("Age", typeof(int));

            using DbDataReader reader = table.CreateDataReader();

            List<TestUser> users = await DataMapper.MapAllAsync<TestUser>(reader);

            Assert.IsNotNull(users);
            Assert.AreEqual(0, users.Count);
        }

        [TestMethod]
        public async Task MapAllAsync_NullReferenceProperty_SetToNull()
        {
            var table = new DataTable("Records");
            table.Columns.Add("Id", typeof(int));
            table.Columns.Add("Nickname", typeof(string));

            table.Rows.Add(1, DBNull.Value);

            using DbDataReader reader = table.CreateDataReader();

            List<TestRecord> records = await DataMapper.MapAllAsync<TestRecord>(reader);

            Assert.AreEqual(1, records.Count);
            Assert.IsNull(records[0].Nickname);
        }

        [TestMethod]
        public async Task MapAllAsync_NullNullableProperty_SetToNull()
        {
            var table = new DataTable("Records");
            table.Columns.Add("Id", typeof(int));
            table.Columns.Add("Bonus", typeof(int));

            table.Rows.Add(1, DBNull.Value);

            using DbDataReader reader = table.CreateDataReader();

            List<TestRecord> records = await DataMapper.MapAllAsync<TestRecord>(reader);

            Assert.AreEqual(1, records.Count);
            Assert.IsNull(records[0].Bonus);
        }

        [TestMethod]
        public async Task MapAllAsync_NullNonNullableProperty_KeepsDefaultValue()
        {
            var table = new DataTable("Users");
            table.Columns.Add("Id", typeof(int));
            table.Columns.Add("Age", typeof(int));

            table.Rows.Add(1, DBNull.Value);

            using DbDataReader reader = table.CreateDataReader();

            List<TestUser> users = await DataMapper.MapAllAsync<TestUser>(reader);

            Assert.AreEqual(1, users.Count);
            Assert.AreEqual(0, users[0].Age);
        }

        [TestMethod]
        public async Task MapAllAsync_Product_MapsDecimalPrice()
        {
            var table = new DataTable("Products");
            table.Columns.Add("Id", typeof(int));
            table.Columns.Add("Name", typeof(string));
            table.Columns.Add("Price", typeof(decimal));

            table.Rows.Add(1, "Screwdriver", 199.99m);

            using DbDataReader reader = table.CreateDataReader();

            List<TestProduct> products = await DataMapper.MapAllAsync<TestProduct>(reader);

            Assert.AreEqual(1, products.Count);
            Assert.AreEqual(1, products[0].Id);
            Assert.AreEqual("Screwdriver", products[0].Name);
            Assert.AreEqual(199.99m, products[0].Price);
        }

        [TestMethod]
        public async Task MapAllAsync_IntColumnConvertedToEnumProperty()
        {
            var table = new DataTable("Records");
            table.Columns.Add("Id", typeof(int));
            table.Columns.Add("Status", typeof(int));

            table.Rows.Add(1, 2);

            using DbDataReader reader = table.CreateDataReader();

            List<TestRecord> records = await DataMapper.MapAllAsync<TestRecord>(reader);

            Assert.AreEqual(1, records.Count);
            Assert.AreEqual(TestStatus.Blocked, records[0].Status);
        }

        [TestMethod]
        public void ConvertValue_SameType_ReturnsSameValue()
        {
            object value = 42;

            object? converted = DataMapper.ConvertValue(value, typeof(int));

            Assert.AreEqual(42, converted);
        }

        [TestMethod]
        public void ConvertValue_IntToDecimal_ConvertsValue()
        {
            object value = 20;

            object? converted = DataMapper.ConvertValue(value, typeof(decimal));

            Assert.AreEqual(20m, converted);
        }

        [TestMethod]
        public void ConvertValue_IntToNullable_ConvertsValue()
        {
            object value = 7;

            object? converted = DataMapper.ConvertValue(value, typeof(int?));

            Assert.AreEqual(7, converted);
        }

        [TestMethod]
        public void ConvertValue_StringToInvariantInt_ConvertsValue()
        {
            object value = "123";

            object? converted = DataMapper.ConvertValue(value, typeof(int));

            Assert.AreEqual(123, converted);
        }

        [TestMethod]
        public void ConvertValue_IntToEnum_CreatesEnumValue()
        {
            object value = 1;

            object? converted = DataMapper.ConvertValue(value, typeof(TestStatus));

            Assert.AreEqual(TestStatus.Active, converted);
        }

        [TestMethod]
        public void ConvertValue_DbNullToNullableType_ReturnsNull()
        {
            object value = DBNull.Value;

            object? converted = DataMapper.ConvertValue(value, typeof(int?));

            Assert.IsNull(converted);
        }

        [TestMethod]
        public void ConvertValue_DbNullToReferenceType_ReturnsNull()
        {
            object value = DBNull.Value;

            object? converted = DataMapper.ConvertValue(value, typeof(string));

            Assert.IsNull(converted);
        }

        [TestMethod]
        public void ConvertValue_DbNullToNonNullableValueType_ReturnsDefault()
        {
            object value = DBNull.Value;

            object? converted = DataMapper.ConvertValue(value, typeof(int));

            Assert.AreEqual(0, converted);
        }

        [TestMethod]
        public void ConvertValue_NullValue_ReturnsNull()
        {
            object? value = null;

            object? converted = DataMapper.ConvertValue(value, typeof(string));

            Assert.IsNull(converted);
        }
    }
}