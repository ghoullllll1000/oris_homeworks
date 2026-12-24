using System.Data.Common;
using System.Globalization;
using System.Reflection;

namespace MiniHttpServer.ORM
{
    public static class DataMapper
    {
        public static async Task<List<T>> MapAllAsync<T>(
            DbDataReader reader,
            CancellationToken cancellationToken = default)
            where T : class, new()
        {
            var result = new List<T>();

            PropertyInfo[] properties = SqlScriptBuilder
                .GetWritableProperties<T>()
                .ToArray();

            var columns = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            for (int index = 0; index < reader.FieldCount; index++)
            {
                columns[reader.GetName(index)] = index;
            }

            while (await reader.ReadAsync(cancellationToken))
            {
                T entity = new();

                foreach (PropertyInfo property in properties)
                {
                    if (!columns.TryGetValue(property.Name, out int ordinal))
                    {
                        continue;
                    }

                    if (await reader.IsDBNullAsync(
                            ordinal,
                            cancellationToken))
                    {
                        if (!property.PropertyType.IsValueType ||
                            Nullable.GetUnderlyingType(
                                property.PropertyType) != null)
                        {
                            property.SetValue(entity, null);
                        }

                        continue;
                    }

                    object value = reader.GetValue(ordinal);

                    object convertedValue = ConvertValue(value, property.PropertyType);

                    if (convertedValue != null)
                    {
                        property.SetValue(entity, convertedValue);
                    }
                }

                result.Add(entity);
            }

            return result;
        }

        public static object? ConvertValue(object? value, Type targetType)
        {
            if (value == null || value is DBNull)
            {
                Type nullableUnderlying = Nullable.GetUnderlyingType(targetType);

                if (nullableUnderlying != null || !targetType.IsValueType)
                {
                    return null;
                }

                return Activator.CreateInstance(targetType);
            }

            Type effectiveType = Nullable.GetUnderlyingType(targetType) ?? targetType;

            if (effectiveType.IsInstanceOfType(value))
            {
                return value;
            }

            if (effectiveType.IsEnum)
            {
                return Enum.ToObject(effectiveType, value);
            }

            return Convert.ChangeType(
                value,
                effectiveType,
                CultureInfo.InvariantCulture);
        }
    }
}
