using System;
using System.IO;
using MiniHttpServer.Framework.Handlers;

namespace MiniHttpServer.Framework.UnitTests.Handlers
{
    [TestClass]
    public class StaticPathResolverTests
    {
        private string _baseDirectory = null!;
        private string _staticDirectory = null!;

        [TestInitialize]
        public void Initialize()
        {
            _baseDirectory = Path.Combine(Path.GetTempPath(), "StaticPathResolverTests_" + Guid.NewGuid().ToString("N"));

            _staticDirectory = Path.Combine(_baseDirectory, "static");
            Directory.CreateDirectory(_staticDirectory);
        }

        [TestCleanup]
        public void Cleanup()
        {
            if (Directory.Exists(_baseDirectory))
            {
                Directory.Delete(_baseDirectory, recursive: true);
            }
        }

        [TestMethod]
        public void ResolveFilePath_ExistingFile_ReturnsFullPath()
        {
            string expectedPath = Path.Combine(_staticDirectory, "index.html");
            File.WriteAllText(expectedPath, "<h1>Hello</h1>");

            string? result = StaticPathResolver.ResolveFilePath("/index.html", "static", _baseDirectory);

            Assert.IsNotNull(result);
            Assert.AreEqual(expectedPath, result);
        }

        [TestMethod]
        public void ResolveFilePath_WhenDirectoryRequested_ReturnsIndexFile()
        {
            string pagesDirectory = Path.Combine(_staticDirectory, "pages");
            Directory.CreateDirectory(pagesDirectory);

            string expectedPath = Path.Combine(pagesDirectory, "index.html");
            File.WriteAllText(expectedPath, "<h1>Home</h1>");

            string? result = StaticPathResolver.ResolveFilePath("/pages/", "static", _baseDirectory);

            Assert.IsNotNull(result);
            Assert.AreEqual(expectedPath, result);
        }

        [TestMethod]
        public void ResolveFilePath_WhenRootRequested_ReturnsIndexFile()
        {
            string expectedPath = Path.Combine(_staticDirectory, "index.html");
            File.WriteAllText(expectedPath, "<h1>Home</h1>");

            string? result = StaticPathResolver.ResolveFilePath("/", "static", _baseDirectory);

            Assert.IsNotNull(result);
            Assert.AreEqual(expectedPath, result);
        }

        [TestMethod]
        public void ResolveFilePath_WhenFileMissing_ReturnsNull()
        {
            string? result = StaticPathResolver.ResolveFilePath("/missing.html", "static", _baseDirectory);

            Assert.IsNull(result);
        }

        [TestMethod]
        public void ResolveFilePath_WhenPathOutsideStaticRoot_ReturnsNull()
        {
            File.WriteAllText(Path.Combine(_baseDirectory, "secret.txt"), "secret");

            string? result = StaticPathResolver.ResolveFilePath("/../secret.txt", "static", _baseDirectory);

            Assert.IsNull(result);
        }

        [TestMethod]
        public void ResolveFilePath_WhenStaticDirectoryNotSet_UsesDefaultDirectory()
        {
            string expectedPath = Path.Combine(_staticDirectory, "index.html");
            File.WriteAllText(expectedPath, "<h1>Hello</h1>");

            string? result = StaticPathResolver.ResolveFilePath("/index.html", null, _baseDirectory);

            Assert.IsNotNull(result);
            Assert.AreEqual(expectedPath, result);
        }
    }
}
