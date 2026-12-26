using MiniHttpServer.Framework.Handlers;
using System.Net;

namespace MiniHttpServer.Framework.UnitTests.Handlers
{
    [TestClass]
    public class RequestHandlerTests
    {
        [TestMethod]
        public async Task HandleAsync_WhenNextHandlerExists_CallsNextHandler()
        {
            var firstHandler = new TestHandler();
            var secondHandler = new TestHandler();

            firstHandler.SetNext(secondHandler);

            await firstHandler.HandleAsync(null!);

            Assert.AreEqual(1, firstHandler.CallCount);
            Assert.AreEqual(1, secondHandler.CallCount);
        }

        [TestMethod]
        public async Task HandleAsync_WhenNextHandlerDoesNotExist_DoesNotThrow()
        {
            var handler = new TestHandler();

            await handler.HandleAsync(null!);

            Assert.AreEqual(1, handler.CallCount);
        }

        private class TestHandler : RequestHandler
        {
            public int CallCount { get; private set; }

            public override Task HandleAsync(HttpListenerContext context)
            {
                CallCount++;

                return HandleNextAsync(context);
            }
        }

        [TestMethod]
        public async Task HandleAsync_WhenMultipleHandlersExist_CallsHandlersInOrder()
        {
            var firstHandler = new TestHandler();
            var secondHandler = new TestHandler();
            var thirdHandler = new TestHandler();

            firstHandler.SetNext(secondHandler);
            secondHandler.SetNext(thirdHandler);

            await firstHandler.HandleAsync(null!);

            Assert.AreEqual(1, firstHandler.CallCount);
            Assert.AreEqual(1, secondHandler.CallCount);
            Assert.AreEqual(1, thirdHandler.CallCount);
        }

        [TestMethod]
        public async Task SetNext_WhenCalledAgain_ReplacesPreviousHandler()
        {
            var firstHandler = new TestHandler();
            var secondHandler = new TestHandler();
            var thirdHandler = new TestHandler();

            firstHandler.SetNext(secondHandler);
            firstHandler.SetNext(thirdHandler);

            await firstHandler.HandleAsync(null!);

            Assert.AreEqual(1, firstHandler.CallCount);
            Assert.AreEqual(0, secondHandler.CallCount);
            Assert.AreEqual(1, thirdHandler.CallCount);
        }
    }
}
