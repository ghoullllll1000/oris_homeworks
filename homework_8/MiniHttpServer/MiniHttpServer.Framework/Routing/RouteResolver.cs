using System.Reflection;
using MiniHttpServer.Framework.Attributes;

namespace MiniHttpServer.Framework.Routing
{
    public static class RouteResolver
    {
        public static (string Controller, string Method)? TrySplitPath(string? localPath)
        {
            if (string.IsNullOrEmpty(localPath))
                return null;

            string[] parts = localPath.Split('/', StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length < 2)
                return null;

            return (parts[0], parts[1]);
        }

        public static RouteInfo? ResolveRoute(
            string httpMethod,
            string controllerName,
            string methodName,
            Assembly controllersAssembly)
        {
            return ResolveRoute(httpMethod, controllerName, methodName, controllersAssembly.GetTypes());
        }

        public static RouteInfo? ResolveRoute(
            string httpMethod,
            string controllerName,
            string methodName,
            IEnumerable<Type> candidateTypes)
        {
            const string controllerSuffix = "Controller";

            Type methodAttributeType = httpMethod.Equals("GET", StringComparison.OrdinalIgnoreCase)
                ? typeof(GetAttribute)
                : typeof(PostAttribute);

            foreach (var type in candidateTypes)
            {
                if (!type.IsDefined(typeof(ControllerAttribute), inherit: false))
                    continue;

                string routeName = type.Name.EndsWith(controllerSuffix, StringComparison.OrdinalIgnoreCase)
                    ? type.Name[..^controllerSuffix.Length]
                    : type.Name;

                if (!routeName.Equals(controllerName, StringComparison.OrdinalIgnoreCase))
                    continue;

                foreach (var method in type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
                {
                    if (!method.IsDefined(methodAttributeType, inherit: false))
                        continue;

                    if (method.Name.Equals(methodName, StringComparison.OrdinalIgnoreCase))
                        return new RouteInfo(type, method);
                }
            }

            return null;
        }
    }
}
