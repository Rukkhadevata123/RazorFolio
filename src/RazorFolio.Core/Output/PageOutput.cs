using RazorFolio.Core.Diagnostics;

namespace RazorFolio.Core.Output;

internal sealed class PageOutput(SiteBuildTarget target, Action<ContentLinkDiagnostic>? reportDiagnostic)
{
    // Only strict builds retain HTML. Validate the exact rendered pages, including layout and template IDs.
    private readonly List<(string Path, string Html)>? pendingPages = target.StrictLinks ? [] : null;
    private readonly Dictionary<string, HashSet<string>>? anchors = target.StrictLinks || reportDiagnostic is not null
        ? new(StringComparer.Ordinal)
        : null;

    public Task WriteAsync(string path, string html, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        anchors?.Add(RelativePath(path), HtmlAnchorReader.Read(html));
        if (pendingPages is null)
        {
            return OutputFile.WriteTextAsync(path, html, cancellationToken);
        }

        pendingPages.Add((path, html));
        return Task.CompletedTask;
    }

    public void CheckLinks(SiteOutputPlan plan, IReadOnlyList<string> outputPaths, string? siteUrl,
        CancellationToken cancellationToken)
    {
        if (anchors is null) return;

        foreach (var alias in plan.Aliases)
        {
            anchors.Add(RelativePath(alias.OutputPath), anchors[RelativePath(alias.TargetPath)]);
        }

        var checker = new ContentLinkChecker(target.OutputDirectory, outputPaths, siteUrl, anchors);
        var issues = 0;
        foreach (var output in plan.ContentPages)
        {
            cancellationToken.ThrowIfCancellationRequested();
            foreach (var diagnostic in checker.Check(output.Article.Body, output.SourcePath,
                output.OriginalPath, output.OutputPath, plan.LinkResolver))
            {
                issues++;
                reportDiagnostic?.Invoke(diagnostic);
            }
        }

        if (target.StrictLinks && issues > 0)
        {
            throw new InvalidDataException($"{issues} local link error(s).");
        }
    }

    public async Task FlushAsync(CancellationToken cancellationToken)
    {
        if (pendingPages is null) return;

        foreach (var (path, html) in pendingPages)
        {
            await OutputFile.WriteTextAsync(path, html, cancellationToken);
        }
        pendingPages.Clear();
    }

    private string RelativePath(string path) =>
        Path.GetRelativePath(target.OutputDirectory, path).Replace(Path.DirectorySeparatorChar, '/');
}
