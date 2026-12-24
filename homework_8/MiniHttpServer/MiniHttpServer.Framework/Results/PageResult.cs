using System.Net;
using MiniHttpServer.HtmlTemplating;

namespace MiniHttpServer.Framework.Results
{
    public class PageResult : IHttpResult
    {
        private readonly string _templatePath;
        private readonly object _model;
        private readonly IHtmlTemplateRenderer _renderer;
        private readonly int _statusCode;

        public PageResult(
            string templatePath,
            object model,
            IHtmlTemplateRenderer? renderer = null,
            int statusCode = 200)
        {
            _templatePath = templatePath;
            _model = model;
            _renderer = renderer ?? new HtmlTemplateRenderer();
            _statusCode = statusCode;
        }

        public HtmlResult BuildHtmlResult()
        {
            string resolvedPath = ResolveTemplatePath(_templatePath);
            string html = _renderer.RenderFromFile(resolvedPath, _model);
            return new HtmlResult(html, _statusCode);
        }

        public async Task ExecuteAsync(
            HttpListenerResponse response,
            CancellationToken cancellationToken = default)
        {
            HtmlResult htmlResult = BuildHtmlResult();
            await htmlResult.ExecuteAsync(response, cancellationToken);
        }

        private static string ResolveTemplatePath(string templatePath)
        {
            if (Path.IsPathRooted(templatePath) && File.Exists(templatePath))
                return templatePath;

            string baseDir = AppContext.BaseDirectory;
            string[] candidates =
            [
                Path.Combine(baseDir, "Templates", templatePath),
                Path.Combine(baseDir, templatePath),
                Path.Combine(Directory.GetCurrentDirectory(), "Templates", templatePath),
                Path.Combine(Directory.GetCurrentDirectory(), templatePath)
            ];

            foreach (string candidate in candidates)
            {
                if (File.Exists(candidate))
                    return candidate;
            }

            return Path.Combine(baseDir, "Templates", templatePath);
        }
    }
}