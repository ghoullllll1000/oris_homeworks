using System.Text;
using MiniHttpServer.Framework.Results;
using MiniHttpServer.HtmlTemplating;

namespace MiniHttpServer.Framework.UnitTests.Results
{
    [TestClass]
    [DoNotParallelize]
    public class PageResultTests
    {
        private string _originalDirectory = null!;
        private string _tempDirectory = null!;

        [TestInitialize]
        public void Initialize()
        {
            _originalDirectory = Directory.GetCurrentDirectory();

            _tempDirectory = Path.Combine(Path.GetTempPath(), "PageResultTests_" + Guid.NewGuid().ToString("N"));

            Directory.CreateDirectory(_tempDirectory);
            Directory.SetCurrentDirectory(_tempDirectory);
        }

        [TestCleanup]
        public void Cleanup()
        {
            Directory.SetCurrentDirectory(_originalDirectory);

            if (Directory.Exists(_tempDirectory))
            {
                Directory.Delete(_tempDirectory, recursive: true);
            }
        }

        [TestMethod]
        public void BuildHtmlResult_WithFakeRenderer_ReturnsRenderedHtml()
        {
            var renderer = new TestTemplateRenderer("<h1>Hello</h1>");
            var model = new { Name = "Test" };
            var result = new PageResult("test.html", model, renderer);

            HtmlResult htmlResult = result.BuildHtmlResult();

            (int statusCode, string contentType, byte[] body) = htmlResult.BuildResponse();
            Assert.AreEqual(200, statusCode);
            Assert.AreEqual("text/html; charset=utf-8", contentType);
            Assert.AreEqual("<h1>Hello</h1>", Encoding.UTF8.GetString(body));
        }

        [TestMethod]
        public void BuildHtmlResult_WhenCustomStatusCode_UsesIt()
        {
            var renderer = new TestTemplateRenderer("<h1>Not Found</h1>");
            var model = new { Name = "Test" };
            var result = new PageResult("test.html", model, renderer, 404);

            HtmlResult htmlResult = result.BuildHtmlResult();

            (int statusCode, string contentType, byte[] body) = htmlResult.BuildResponse();
            Assert.AreEqual(404, statusCode);
            Assert.AreEqual("<h1>Not Found</h1>", Encoding.UTF8.GetString(body));
        }

        [TestMethod]
        public void BuildHtmlResult_PassesResolvedPathAndModelToRenderer()
        {
            var model = new { Name = "Test" };
            var renderer = new TestTemplateRenderer("Rendered");
            var result = new PageResult("page-test.html", model, renderer);

            result.BuildHtmlResult();

            Assert.IsNotNull(renderer.FilePath);
            Assert.AreEqual("page-test.html", Path.GetFileName(renderer.FilePath));
            Assert.AreSame(model, renderer.Model);
        }

        [TestMethod]
        public void BuildHtmlResult_WithRealRenderer_RendersTemplateFromTemplatesDirectory()
        {
            string expectedHtml = "<h1>Hi Alex</h1>";
            Directory.CreateDirectory(Path.Combine(_tempDirectory, "Templates"));
            File.WriteAllText(
                Path.Combine(_tempDirectory, "Templates", "page-real.html"),
                "<h1>Hi ${user.Name}</h1>");

            var model = new { Name = "Alex" };
            var result = new PageResult("page-real.html", model, new HtmlTemplateRenderer());

            HtmlResult htmlResult = result.BuildHtmlResult();

            (int statusCode, string contentType, byte[] body) = htmlResult.BuildResponse();
            Assert.AreEqual(expectedHtml, Encoding.UTF8.GetString(body));
        }
        private class TestTemplateRenderer : IHtmlTemplateRenderer
        {
            private readonly string _html;

            public string? FilePath { get; private set; }
            public object? Model { get; private set; }

            public TestTemplateRenderer(string html)
            {
                _html = html;
            }

            public string RenderFromString(string htmlTemplate, object dataModel)
            {
                return _html;
            }

            public string RenderFromFile(string filePath, object dataModel)
            {
                FilePath = filePath;
                Model = dataModel;
                return _html;
            }

            public string RenderToFile(
                string inputFilePath,
                string outputFilePath,
                object dataModel)
            {
                FilePath = inputFilePath;
                Model = dataModel;
                File.WriteAllText(outputFilePath, _html);
                return _html;
            }
        }
    }
}
