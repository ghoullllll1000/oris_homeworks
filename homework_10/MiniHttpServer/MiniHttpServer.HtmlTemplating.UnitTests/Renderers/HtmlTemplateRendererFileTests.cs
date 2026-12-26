using System;
using System.IO;
using MiniHttpServer.HtmlTemplating;

namespace MiniHttpServer.HtmlTemplating.UnitTests.Renderers
{
    [TestClass]
    public class HtmlTemplateRendererFileTests
    {
        private HtmlTemplateRenderer _renderer = null!;
        private string _tempDirectory = null!;

        [TestInitialize]
        public void Initialize()
        {
            _renderer = new HtmlTemplateRenderer();

            _tempDirectory = Path.Combine(Path.GetTempPath(), "HtmlTemplateRendererFileTests_" + Guid.NewGuid().ToString("N"));

            Directory.CreateDirectory(_tempDirectory);
        }

        [TestCleanup]
        public void Cleanup()
        {
            if (Directory.Exists(_tempDirectory))
            {
                Directory.Delete(_tempDirectory, recursive: true);
            }
        }

        [TestMethod]
        public void RenderFromFile_TemplateFileExists_ReturnsRenderedContent()
        {
            string filePath = Path.Combine(_tempDirectory, "template.html");
            File.WriteAllText(filePath, "Hello ${user.Name}");

            var model = new { Name = "Alex" };

            string result = _renderer.RenderFromFile(filePath, model);

            Assert.AreEqual("Hello Alex", result);
        }

        [TestMethod]
        public void RenderFromFile_FileDoesNotExist_ThrowsFileNotFoundException()
        {
            string filePath = Path.Combine(_tempDirectory, "missing.html");
            var model = new { Name = "Alex" };

            Exception exception = Assert.ThrowsExactly<FileNotFoundException>(() => _renderer.RenderFromFile(filePath, model));

            Assert.Contains("missing.html", exception.Message);
        }

        [TestMethod]
        public void RenderToFile_WritesRenderedContentToOutputFile()
        {
            string inputPath = Path.Combine(_tempDirectory, "input.html");
            string outputPath = Path.Combine(_tempDirectory, "output.html");

            File.WriteAllText(inputPath, "Hello ${user.Name}");
            var model = new { Name = "Alex" };

            string result = _renderer.RenderToFile(inputPath, outputPath, model);

            Assert.AreEqual("Hello Alex", result);
            Assert.AreEqual("Hello Alex", File.ReadAllText(outputPath));
        }

        [TestMethod]
        public void RenderToFile_InputFileDoesNotExist_ThrowsFileNotFoundException()
        {
            string inputPath = Path.Combine(_tempDirectory, "missing.html");
            string outputPath = Path.Combine(_tempDirectory, "output.html");
            var model = new { Name = "Alex" };

            Exception exception = Assert.ThrowsExactly<FileNotFoundException>(() => _renderer.RenderToFile(inputPath, outputPath, model));

            Assert.Contains("missing.html", exception.Message);
        }
    }
}
