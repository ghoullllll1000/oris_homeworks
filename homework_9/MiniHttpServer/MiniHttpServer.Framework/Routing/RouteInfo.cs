using System.Reflection;

namespace MiniHttpServer.Framework.Routing
{
    public sealed record RouteInfo(Type ControllerType, MethodInfo Method);
}