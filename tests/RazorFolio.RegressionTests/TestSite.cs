using RazorFolio.Core;
using RazorFolio.Core.Assets;
using RazorFolio.Core.Content;
using RazorFolio.Core.Diagnostics;
using RazorFolio.Core.Rendering;
using RazorFolio.Themes.Default;

internal static class TestSite
{
    public static SiteBuilder CreateBuilder(Action<ContentLinkDiagnostic>? reportDiagnostic = null)
    {
        var pipeline = MarkdownPipelineFactory.Create();
        return new SiteBuilder(new ArticleParser(pipeline), new MarkdownRenderer(pipeline),
            new RazorPageRenderer(), new StaticAssetCopier(), DefaultThemeAssets.All, reportDiagnostic);
    }

    public static string Read(string root, string path) => File.ReadAllText(Path.Combine(root, path));

    public static void Write(string root, string path, string content)
    {
        var file = Path.Combine(root, path);
        Directory.CreateDirectory(Path.GetDirectoryName(file)!);
        File.WriteAllText(file, content);
    }

    public static void Require(bool condition, string message)
    {
        if (!condition)
        {
            throw new InvalidOperationException(message);
        }
    }
}
