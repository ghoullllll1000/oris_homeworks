
using System.Reflection;

namespace MiniHttpServer.Framework.Routing
{
    internal sealed record RouteInfo(Type ControllerType, MethodInfo Method);
}