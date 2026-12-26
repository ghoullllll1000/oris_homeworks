using System.Globalization;
using System.Reflection;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;

namespace MiniHttpServer.ORM
{
    public static class SqlScriptBuilder
    {
        private const string IdColumnName = "Id";
        public static string EscapeIdentifier(string identifier)
        {
            if (string.IsNullOrWhiteSpace(identifier) ||
                !Regex.IsMatch(
                    identifier,
                    @"^[A-Za-z_][A-Za-z0-9_]*$"))
            {
                throw new ArgumentException( "Недопустимое имя SQL-идентификатора.", nameof(identifier));
            }

            return $"[{identifier}]";
        }

        public static IReadOnlyList<PropertyInfo> GetWritableProperties<T>()
        {
            return typeof(T)
                .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(property => property.CanWrite && property.SetMethod?.IsPublic == true)
                .ToArray();
        }

        public static bool IsIdProperty(PropertyInfo property)
        {
            return string.Equals(
                property.Name,
                IdColumnName,
                StringComparison.OrdinalIgnoreCase);
        }

        public static SqlCommand BuildGetAll(string tableName)
        {
            string safeTableName = EscapeIdentifier(tableName);

            var command = new SqlCommand($"SELECT * FROM {safeTableName}");

            return command;
        }


        public static SqlCommand BuildGetById(string tableName, int id)
        {
            ValidateId(id);

            string safeTableName = EscapeIdentifier(tableName);

            var command = new SqlCommand($"SELECT * FROM {safeTableName} WHERE Id = @id");

            command.Parameters.AddWithValue("@id", id);

            return command;
        }

        public static SqlCommand BuildInsert<T>(string tableName, T entity)
            where T : class
        {
            ArgumentNullException.ThrowIfNull(entity);

            string safeTableName = EscapeIdentifier(tableName);

            PropertyInfo[] properties = GetWritableProperties<T>()
                .Where(property => !IsIdProperty(property))
                .ToArray();

            if (properties.Length == 0)
            {
                throw new InvalidOperationException(
                    $"Модель {typeof(T).Name} не содержит записываемых свойств " +
                    "для вставки (кроме первичного ключа Id).");
            }

            string[] columnNames = properties
                .Select(property => EscapeIdentifier(property.Name))
                .ToArray();

            string[] parameterNames = properties
                .Select((_, index) => $"@p{index}")
                .ToArray();

            string sql =
                $"INSERT INTO {safeTableName} " +
                $"({string.Join(", ", columnNames)}) " +
                $"VALUES ({string.Join(", ", parameterNames)})";

            var command = new SqlCommand(sql);

            for (int index = 0; index < properties.Length; index++)
            {
                object? value = properties[index].GetValue(entity);

                command.Parameters.AddWithValue(
                    parameterNames[index],
                    NormalizeValue(value));
            }

            return command;
        }

        public static SqlCommand BuildUpdate<T>(string tableName, int id, T entity)
            where T : class
        {
            ValidateId(id);
            ArgumentNullException.ThrowIfNull(entity);

            string safeTableName = EscapeIdentifier(tableName);

            PropertyInfo[] properties = GetWritableProperties<T>()
                .Where(property => !IsIdProperty(property))
                .ToArray();

            if (properties.Length == 0)
            {
                throw new InvalidOperationException(
                    $"Модель {typeof(T).Name} не содержит записываемых свойств " +
                    "для обновления (кроме первичного ключа Id).");
            }

            string[] assignments = properties
                .Select((property, index) =>
                    $"{EscapeIdentifier(property.Name)} = @p{index}")
                .ToArray();

            string sql =
                $"UPDATE {safeTableName} " +
                $"SET {string.Join(", ", assignments)} " +
                $"WHERE Id = @id";

            var command = new SqlCommand(sql);

            for (int index = 0; index < properties.Length; index++)
            {
                object? value = properties[index].GetValue(entity);

                command.Parameters.AddWithValue(parameterName: $"@p{index}", NormalizeValue(value));
            }

            command.Parameters.AddWithValue("@id", id);

            return command;
        }

        public static SqlCommand BuildDelete(string tableName, int id)
        {
            ValidateId(id);

            string safeTableName = EscapeIdentifier(tableName);

            var command = new SqlCommand($"DELETE FROM {safeTableName} WHERE Id = @id");

            command.Parameters.AddWithValue("@id", id);

            return command;
        }

        private static void ValidateId(int id)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
        }

        public static object NormalizeValue(object? value)
        {
            if (value == null)
            {
                return DBNull.Value;
            }

            Type valueType = value.GetType();

            if (valueType.IsEnum)
            {
                return Convert.ChangeType(
                    value,
                    Enum.GetUnderlyingType(valueType),
                    CultureInfo.InvariantCulture);
            }

            return value;
        }
    }
}
