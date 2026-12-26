namespace MiniHttpServer.Framework.Handlers
{
    public static class StaticPathResolver
    {
        public static string? ResolveFilePath(string localPath, string? staticDirectory, string baseDirectory)
        {
            string root = string.IsNullOrWhiteSpace(staticDirectory)
                ? "static"
                : staticDirectory;

            string rootPath = Path.GetFullPath(Path.Combine(baseDirectory, root));

            string requestUrl = localPath.Trim('/');
            string filePath = Path.GetFullPath(Path.Combine(rootPath, requestUrl));

            bool insideStatic = filePath == rootPath || filePath.StartsWith(rootPath + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase);

            if (!insideStatic)
                return null;

            if (Directory.Exists(filePath))
            {
                filePath = Path.Combine(filePath, "index.html");
            }

            return File.Exists(filePath) ? filePath : null;
        }
    }
}
