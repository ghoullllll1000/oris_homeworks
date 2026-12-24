using System.Collections.Specialized;
using System.Globalization;
using System.Reflection;

namespace MiniHttpServer.Framework.Handlers
{
    public sealed class ParameterBinding
    {
        public object?[] Arguments { get; init; } = Array.Empty<object?>();
        public string? Error { get; init; }
    }
    public static class RequestParamsBinder
    {
        public static Dictionary<string, string> ParseQuery(NameValueCollection? query)
        {
            var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            if (query == null)
                return values;

            foreach (string? key in query.AllKeys)
            {
                if (key != null)
                    values[key] = query[key] ?? "";
            }

            return values;
        }

        public static Dictionary<string, string> ParseFormUrlEncoded(string body)
        {
            var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            if (string.IsNullOrEmpty(body))
                return result;

            foreach (string pair in body.Split('&', StringSplitOptions.RemoveEmptyEntries))
            {
                int eq = pair.IndexOf('=');
                string key = eq < 0 ? pair : pair[..eq];
                string val = eq < 0 ? "" : pair[(eq + 1)..];
                result[Unescape(key)] = Unescape(val);
            }

            return result;
        }

        public static object? ConvertValue(string raw, Type targetType)
        {
            Type type = Nullable.GetUnderlyingType(targetType) ?? targetType;

            if (type == typeof(string))
                return raw;

            if (type.IsEnum)
                return Enum.Parse(type, raw, ignoreCase: true);

            return Convert.ChangeType(raw, type, CultureInfo.InvariantCulture);
        }

        public static ParameterBinding BindParameters(
            ParameterInfo[] parameters,
            IReadOnlyDictionary<string, string> values)
        {
            object?[] args = new object?[parameters.Length];

            for (int i = 0; i < parameters.Length; i++)
            {
                ParameterInfo p = parameters[i];
                string paramName = p.Name ?? "";

                if (values.TryGetValue(paramName, out string? raw) && !string.IsNullOrEmpty(raw))
                {
                    try
                    {
                        args[i] = ConvertValue(raw, p.ParameterType);
                    }
                    catch (Exception ex) when (
                        ex is FormatException or
                        InvalidCastException or
                        ArgumentException)
                    {
                        return new ParameterBinding
                        {
                            Error = $"Некорректное значение параметра '{paramName}'."
                        };
                    }
                }
                else
                {
                    if (IsRequiredValueType(p.ParameterType))
                    {
                        return new ParameterBinding
                        {
                            Error = $"Отсутствует обязательный параметр '{paramName}'."
                        };
                    }

                    args[i] = GetDefaultValue(p.ParameterType);
                }
            }

            return new ParameterBinding { Arguments = args };
        }

        private static string Unescape(string s)
        {
            return Uri.UnescapeDataString(s.Replace('+', ' '));
        }

        private static bool IsRequiredValueType(Type type)
        {
            if (Nullable.GetUnderlyingType(type) != null)
                return false;

            if (!type.IsValueType)
                return false;

            return true;
        }

        private static object? GetDefaultValue(Type type)
        {
            if (type == typeof(string))
                return "";

            if (Nullable.GetUnderlyingType(type) != null)
                return null;

            if (!type.IsValueType)
                return null;

            return Activator.CreateInstance(type);
        }
    }
}
