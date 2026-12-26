using System.Reflection;
using MiniHttpServer.Framework.Authentication;
using MiniHttpServer.Framework.Attributes;
using MiniHttpServer.Services.Authentication;

namespace MiniHttpServer.Framework.UnitTests.Handlers
{
    [TestClass]
    public class AuthorizeAttributeTests
    {
        private class PublicController
        {
            public void OpenAction()
            {
            }

            [Authorize]
            public void ProtectedAction()
            {
            }
        }

        [Authorize]
        private class ProtectedController
        {
            public void AnyAction()
            {
            }
        }

        private static bool RequiresAuthorization(Type controllerType, MethodInfo method)
        {
            return controllerType.IsDefined(typeof(AuthorizeAttribute), true) ||
                   method.IsDefined(typeof(AuthorizeAttribute), true);
        }

        private static bool IsSessionValid(IUserSessionService sessions, Type controllerType, MethodInfo method, string? sessionId)
        {
            if (!RequiresAuthorization(controllerType, method))
            {
                return true;
            }

            return sessions.GetUserId(sessionId).HasValue;
        }

        [TestMethod]
        public void RequiresAuthorization_WithoutAttribute_ReturnsFalse()
        {
            MethodInfo method = typeof(PublicController).GetMethod(nameof(PublicController.OpenAction))!;

            bool required = RequiresAuthorization(typeof(PublicController), method);

            Assert.IsFalse(required);
        }

        [TestMethod]
        public void RequiresAuthorization_OnMethod_ReturnsTrue()
        {
            MethodInfo method = typeof(PublicController).GetMethod(nameof(PublicController.ProtectedAction))!;

            bool required = RequiresAuthorization(typeof(PublicController), method);

            Assert.IsTrue(required);
        }

        [TestMethod]
        public void RequiresAuthorization_OnController_ReturnsTrue()
        {
            MethodInfo method = typeof(ProtectedController).GetMethod(nameof(ProtectedController.AnyAction))!;

            bool required = RequiresAuthorization(typeof(ProtectedController), method);

            Assert.IsTrue(required);
        }

        [TestMethod]
        public void ProtectedAction_WithValidSession_Allowed()
        {
            var sessions = new UserSessionService();
            string sessionId = sessions.CreateSession(1);
            MethodInfo method = typeof(PublicController).GetMethod(nameof(PublicController.ProtectedAction))!;

            bool allowed = IsSessionValid(sessions, typeof(PublicController), method, sessionId);

            Assert.IsTrue(allowed);
        }

        [TestMethod]
        public void ProtectedAction_WithoutSession_Denied()
        {
            var sessions = new UserSessionService();
            MethodInfo method = typeof(PublicController).GetMethod(nameof(PublicController.ProtectedAction))!;

            bool allowed = IsSessionValid(sessions, typeof(PublicController), method, null);

            Assert.IsFalse(allowed);
        }
    }
}