using System.Text;
using MiniHttpServer.Framework.Results;

namespace MiniHttpServer.Framework.UnitTests.Results
{
    [TestClass]
    public class JsonResultTests
    {
        [TestMethod]
        public void BuildResponse_ReturnsJsonContentAndDefaultStatusCode()
        {
            var data = new { Name = "Alex", Age = 20 };
            var result = new JsonResult(data);

            (int statusCode, string contentType, byte[] body) = result.BuildResponse();

            Assert.AreEqual(200, statusCode);
            Assert.AreEqual("application/json; charset=utf-8", contentType);
            Assert.AreEqual("{\"Name\":\"Alex\",\"Age\":20}", Encoding.UTF8.GetString(body));
        }

        [TestMethod]
        public void BuildResponse_WhenCustomStatusCode_ReturnsCustomStatusCode()
        {
            var result = new JsonResult(new { Error = "Not found" }, 404);

            (int statusCode, string contentType, byte[] body) = result.BuildResponse();

            Assert.AreEqual(404, statusCode);
            Assert.AreEqual("application/json; charset=utf-8", contentType);
            Assert.AreEqual("{\"Error\":\"Not found\"}", Encoding.UTF8.GetString(body));
        }

        [TestMethod]
        public void BuildResponse_WhenDataIsNull_ReturnsNullJson()
        {
            var result = new JsonResult(null);

            (int statusCode, string contentType, byte[] body) = result.BuildResponse();

            Assert.AreEqual("null", Encoding.UTF8.GetString(body));
        }
    }
}
