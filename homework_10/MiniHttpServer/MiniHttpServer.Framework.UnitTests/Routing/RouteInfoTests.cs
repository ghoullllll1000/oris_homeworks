using System.Reflection;
using MiniHttpServer.Framework.Attributes;
using MiniHttpServer.Framework.Routing;

namespace MiniHttpServer.Framework.UnitTests.Routing
{
    [TestClass]
    public class RouteResolverTests
    {
        private static readonly Assembly TestAssembly = typeof(RouteResolverTests).Assembly;

        [Controller]
        public class SampleController
        {
            [Get]
            public string Index() => "index";

            [Post]
            public string Save() => "save";

            [Get]
            public string GetNumber(int number) => number.ToString();

            public string WithoutAttribute() => "no-attribute";
        }

        public class NoControllerAttribute
        {
            [Get]
            public string Index() => "index";
        }

        [TestMethod]
        public void TrySplitPath_PathWithControllerAndMethod_ReturnsParts()
        {
            string localPath = "/sample/index";

            (string Controller, string Method)? result = RouteResolver.TrySplitPath(localPath);

            Assert.IsNotNull(result);
            Assert.AreEqual("sample", result.Value.Controller);
            Assert.AreEqual("index", result.Value.Method);
        }

        [TestMethod]
        public void TrySplitPath_WhenPathTooShort_ReturnsNull()
        {
            string localPath = "/sample";

            var result = RouteResolver.TrySplitPath(localPath);

            Assert.IsNull(result);
        }

        [TestMethod]
        public void TrySplitPath_WhenPathIsEmpty_ReturnsNull()
        {
            string localPath = "/";

            var result = RouteResolver.TrySplitPath(localPath);

            Assert.IsNull(result);
        }

        [TestMethod]
        public void ResolveRoute_ControllerAndMethodExist_ReturnsRoute()
        {
            RouteInfo? route = RouteResolver.ResolveRoute("GET", "sample", "index", TestAssembly);

            Assert.IsNotNull(route);
            Assert.AreEqual(typeof(SampleController), route.ControllerType);
            Assert.AreEqual(nameof(SampleController.Index), route.Method.Name);
        }

        [TestMethod]
        public void ResolveRoute_WhenControllerDoesNotExist_ReturnsNull()
        {
            RouteInfo? route = RouteResolver.ResolveRoute("GET", "unknown", "index", TestAssembly);

            Assert.IsNull(route);
        }

        [TestMethod]
        public void ResolveRoute_WhenMethodDoesNotExist_ReturnsNull()
        {
            RouteInfo? route = RouteResolver.ResolveRoute("GET", "sample", "unknown", TestAssembly);

            Assert.IsNull(route);
        }

        [TestMethod]
        public void ResolveRoute_WhenTypeHasNoControllerAttribute_ReturnsNull()
        {
            RouteInfo? route = RouteResolver.ResolveRoute("GET", "nocontrollerattribute", "index", TestAssembly);

            Assert.IsNull(route);
        }

        [TestMethod]
        public void ResolveRoute_WhenActionHasNoHttpAttribute_ReturnsNull()
        {
            RouteInfo? route = RouteResolver.ResolveRoute("GET", "sample", "withoutattribute", TestAssembly);

            Assert.IsNull(route);
        }

        [TestMethod]
        public void ResolveRoute_IsCaseInsensitive()
        {
            RouteInfo? route = RouteResolver.ResolveRoute("get", "SAMPLE", "INDEX", TestAssembly);

            Assert.IsNotNull(route);
            Assert.AreEqual(typeof(SampleController), route.ControllerType);
        }

        [TestMethod]
        public void ResolveRoute_PostActionWithPostMethod_ReturnsRoute()
        {
            RouteInfo? route = RouteResolver.ResolveRoute("POST", "sample", "save", TestAssembly);

            Assert.IsNotNull(route);
            Assert.AreEqual(typeof(SampleController), route.ControllerType);
        }

        [TestMethod]
        public void ResolveRoute_GetRequestToPostAction_ReturnsNull()
        {
            RouteInfo? route = RouteResolver.ResolveRoute("GET", "sample", "save", TestAssembly);

            Assert.IsNull(route);
        }

        [TestMethod]
        public void ResolveRoute_PostRequestToGetAction_ReturnsNull()
        {
            RouteInfo? route = RouteResolver.ResolveRoute("POST", "sample", "index", TestAssembly);

            Assert.IsNull(route);
        }

        [TestMethod]
        public void RouteInfo_StoresControllerTypeAndMethod()
        {
            Type controllerType = typeof(SampleController);
            MethodInfo method = controllerType.GetMethod(nameof(SampleController.Index))!;

            var routeInfo = new RouteInfo(controllerType, method);

            Assert.AreSame(controllerType, routeInfo.ControllerType);
            Assert.AreSame(method, routeInfo.Method);
        }
    }
}
