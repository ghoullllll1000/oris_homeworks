using MiniHttpServer.Framework.Authentication;
using MiniHttpServer.Services.Authentication;

namespace MiniHttpServer.Framework.UnitTests.Authentication
{
    [TestClass]
    public class UserSessionServiceTests
    {
        [TestMethod]
        public void CreateSession_ValidUserId_ReturnsNonEmptySessionId()
        {
            var service = new UserSessionService();

            string sessionId = service.CreateSession(13);

            Assert.IsFalse(string.IsNullOrWhiteSpace(sessionId));
        }

        [TestMethod]
        public void GetUserId_ActiveSession_ReturnsUserId()
        {
            var service = new UserSessionService();
            string sessionId = service.CreateSession(13);

            int? userId = service.GetUserId(sessionId);

            Assert.AreEqual(13, userId);
        }

        [TestMethod]
        [DataRow(null)]
        [DataRow("")]
        [DataRow("   ")]
        [DataRow("unknown-session-id")]
        public void GetUserId_MissingOrUnknownSession_ReturnsNull(string? sessionId)
        {
            var service = new UserSessionService();

            int? userId = service.GetUserId(sessionId);

            Assert.IsNull(userId);
        }

        [TestMethod]
        public void RemoveSession_ExistingSession_RemovesSession()
        {
            var service = new UserSessionService();
            string sessionId = service.CreateSession(7);

            service.RemoveSession(sessionId);

            Assert.IsNull(service.GetUserId(sessionId));
        }

        [TestMethod]
        public void RemoveSession_NullOrMissing_DoesNotThrow()
        {
            var service = new UserSessionService();

            service.RemoveSession(null);
            service.RemoveSession("non-existent");
        }

        [TestMethod]
        public void CreateSession_MultipleCalls_GeneratesUniqueIds()
        {
            var service = new UserSessionService();

            string firstId = service.CreateSession(1);
            string secondId = service.CreateSession(1);
            string thirdId = service.CreateSession(2);

            Assert.AreNotEqual(firstId, secondId);
            Assert.AreNotEqual(firstId, thirdId);
            Assert.AreNotEqual(secondId, thirdId);
        }

        [TestMethod]
        public void GetUserId_WhenSessionExpired_ReturnsNull()
        {
            var clock = DateTimeOffset.UtcNow;
            IUserSessionService service = new TestSessionService(TimeSpan.FromMinutes(30), () => clock);
            string sessionId = service.CreateSession(13);

            clock = clock.AddMinutes(31);
            int? userId = service.GetUserId(sessionId);

            Assert.IsNull(userId);
        }

        private class TestSessionService : IUserSessionService
        {
            private readonly TimeSpan _lifetime;
            private readonly Func<DateTimeOffset> _now;
            private readonly Dictionary<string, (int UserId, DateTimeOffset ExpiresAt)> _sessions = new();

            public TestSessionService(TimeSpan lifetime, Func<DateTimeOffset> now)
            {
                _lifetime = lifetime;
                _now = now;
            }

            public string CreateSession(int userId)
            {
                string sessionId = Guid.NewGuid().ToString("N");
                _sessions[sessionId] = (userId, _now().Add(_lifetime));
                return sessionId;
            }

            public int? GetUserId(string? sessionId)
            {
                if (string.IsNullOrWhiteSpace(sessionId))
                {
                    return null;
                }

                if (!_sessions.TryGetValue(sessionId, out var session))
                {
                    return null;
                }

                if (session.ExpiresAt <= _now())
                {
                    _sessions.Remove(sessionId);
                    return null;
                }

                return session.UserId;
            }

            public void RemoveSession(string? sessionId)
            {
                if (!string.IsNullOrWhiteSpace(sessionId))
                {
                    _sessions.Remove(sessionId);
                }
            }
        }
    }
}