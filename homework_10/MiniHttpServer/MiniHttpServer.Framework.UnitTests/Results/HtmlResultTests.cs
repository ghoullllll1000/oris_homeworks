using MiniHttpServer.Framework.Results;
using System.Text;

namespace MiniHttpServer.Framework.UnitTests.Results
{
    [TestClass]
    public class HtmlResultTests
    {
        [TestMethod]
        public void BuildResponse_ReturnsHtmlContentAndDefaultStatusCode()
        {
            string expectedHtml = "<h1>Hello мир</h1>";
            var result = new HtmlResult(expectedHtml);

            (int statusCode, string contentType, byte[] body) = result.BuildResponse();

            Assert.AreEqual(200, statusCode);
            Assert.AreEqual("text/html; charset=utf-8", contentType);
            Assert.AreEqual(expectedHtml, Encoding.UTF8.GetString(body));
        }

        [TestMethod]
        public void BuildResponse_WhenCustomStatusCode_ReturnsCustomStatusCode()
        {
            var result = new HtmlResult("<h1>Error</h1>", 404);

            (int statusCode, string contentType, byte[] body) = result.BuildResponse();

            Assert.AreEqual(404, statusCode);
            Assert.AreEqual("text/html; charset=utf-8", contentType);
            Assert.AreEqual("<h1>Error</h1>", Encoding.UTF8.GetString(body));
        }

        [TestMethod]
        public void BuildResponse_WhenHtmlIsNull_ReturnsEmptyBody()
        {
            var result = new HtmlResult(null!);

            (int statusCode, string contentType, byte[] body) = result.BuildResponse();

            Assert.IsEmpty(Encoding.UTF8.GetString(body));
            Assert.IsEmpty(body);
        }
    }
}