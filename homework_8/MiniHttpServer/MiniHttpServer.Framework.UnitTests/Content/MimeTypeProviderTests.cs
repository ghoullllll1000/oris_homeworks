using MiniHttpServer.Framework.Content;

namespace MiniHttpServer.Framework.UnitTests.Content
{
    [TestClass]
    public class MimeTypeProviderTests
    {
        [TestMethod]
        public void GetContentType_HtmlFile_ReturnsHtmlMimeType()
        {
            string filename = "index.html";

            var result = MimeTypeProvider.GetContentType(filename);

            Assert.AreEqual("text/html; charset=utf-8", result);
        }

        [TestMethod]
        public void GetContentType_CssFile_ReturnsCssMimeType()
        {
            string filename = "style.css";

            var result = MimeTypeProvider.GetContentType(filename);

            Assert.AreEqual("text/css; charset=utf-8", result);
        }

        [TestMethod]
        public void GetContentType_JsonFile_ReturnsJsonMimeType()
        {
            string filename = "data.json";

            var result = MimeTypeProvider.GetContentType(filename);

            Assert.AreEqual("application/json; charset=utf-8", result);
        }

        [TestMethod]
        public void GetContentType_JsFile_ReturnsJsMimeType()
        {
            string filename = "index.js";

            var result = MimeTypeProvider.GetContentType(filename);

            Assert.AreEqual("text/javascript; charset=utf-8", result);
        }

        [TestMethod]
        public void GetContentType_TxtFile_ReturnsTxtMimeType()
        {
            string filename = "file.txt";

            var result = MimeTypeProvider.GetContentType(filename);

            Assert.AreEqual("text/plain; charset=utf-8", result);
        }

        [TestMethod]
        public void GetContentType_PngFile_ReturnsPngMimeType()
        {
            string filename = "image.png";

            var result = MimeTypeProvider.GetContentType(filename);

            Assert.AreEqual("image/png", result);
        }

        [TestMethod]
        public void GetContentType_JpgFile_ReturnsJpegMimeType()
        {
            string filename = "photo.jpeg";

            var result = MimeTypeProvider.GetContentType(filename);

            Assert.AreEqual("image/jpeg", result);
        }

        [TestMethod]
        public void GetContentType_UppercaseExtension_ReturnsCorrectMimeType()
        {
            string filename = "PAGE.HTML";

            var result = MimeTypeProvider.GetContentType(filename);

            Assert.AreEqual("text/html; charset=utf-8", result);
        }

        [TestMethod]
        public void GetContentType_SvgFile_ReturnsSvgMimeType()
        {
            string filename = "image.svg";

            var result = MimeTypeProvider.GetContentType(filename);

            Assert.AreEqual("image/svg+xml", result);
        }

        [TestMethod]
        public void GetContentType_ZipFile_ReturnsZipMimeType()
        {
            string filename = "file.zip";

            var result = MimeTypeProvider.GetContentType(filename);

            Assert.AreEqual("application/zip", result);
        }

        [TestMethod]
        public void GetContentType_UnknownExtension_ReturnsDefaultMimeType()
        {
            string filename = "file.unknown";

            var result = MimeTypeProvider.GetContentType(filename);

            Assert.AreEqual("application/octet-stream", result);
        }

        [TestMethod]
        public void GetContentType_FileWithoutExtension_ReturnsDefaultMimeType()
        {
            string filename = "file";

            var result = MimeTypeProvider.GetContentType(filename);

            Assert.AreEqual("application/octet-stream", result);
        }
    }
}