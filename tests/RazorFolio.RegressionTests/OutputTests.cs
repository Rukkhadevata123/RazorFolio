using System.Security.Cryptography;
using RazorFolio.Core;
using RazorFolio.Core.Configuration;
using RazorFolio.Core.Output;
using static TestSite;

internal static class OutputTests
{
    public static async Task RebuildSiteAsync(string site)
    {
        Write(site, "content/post.md", "Original body.");
        Write(site, "content/removed.md", "Article to remove.");
        var builder = CreateBuilder();
        var target = SiteBuildTarget.Production(site);
        var output = target.OutputDirectory;

        await builder.BuildAsync(target);
        var removedArticle = Path.Combine(output, "removed.html");
        Require(File.Exists(removedArticle), "The initial build must emit the article that will be removed.");

        string SearchIndex() => Directory.GetFiles(output, "search-index.*.json").Single();
        var originalIndex = SearchIndex();
        var themeScript = Directory.GetFiles(Path.Combine(output, "assets"), "theme.*.js").Single();
        var diagramScript = Directory.GetFiles(Path.Combine(output, "assets"), "mermaid.*.js")
            .Single(path => !Path.GetFileName(path).StartsWith("mermaid.tiny.", StringComparison.Ordinal));
        var diagramLibrary = Directory.GetFiles(Path.Combine(output, "assets"), "mermaid.tiny.*.js").Single();
        Require(File.ReadAllText(diagramScript).Contains(Path.GetFileName(diagramLibrary), StringComparison.Ordinal),
            "The diagram loader must reference the fingerprinted library.");
        var diagramHash = Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(diagramScript)))[..16];
        Require(Path.GetFileName(diagramScript) == $"mermaid.{diagramHash}.js",
            "The loader fingerprint must match its final, rewritten bytes.");

        await builder.BuildAsync(target);
        Require(SearchIndex() == originalIndex, "An unchanged build must reuse the search index URL.");

        Write(output, "unmanaged.txt", "Keep this user file.");
        File.Delete(Path.Combine(site, "content", "removed.md"));
        Write(site, "content/post.md", "Revised body.");
        await builder.BuildAsync(target);

        var currentIndex = SearchIndex();
        Require(currentIndex != originalIndex, "A content change must produce a new search URL and remove the old index.");
        Require(Read(output, "post.html").Contains(Path.GetFileName(currentIndex), StringComparison.Ordinal),
            "The article must reference the current fingerprinted index.");
        Require(File.ReadAllBytes(currentIndex).SequenceEqual(File.ReadAllBytes(Path.Combine(output, "search-index.json"))),
            "The stable search endpoint must have the same contents as the fingerprinted index.");
        Require(File.Exists(themeScript), "An article edit must preserve the theme script URL.");
        Require(!File.Exists(removedArticle), "The removed article must be cleaned up.");
        Require(Read(output, "unmanaged.txt") == "Keep this user file.", "Cleanup must preserve untracked output.");
    }

    public static async Task RejectConflictsAsync(string site)
    {
        var builder = CreateBuilder();
        var target = SiteBuildTarget.Production(site);
        Write(site, "content/post.md", "---\naliases: [/notes.html]\n---\nPost.");
        Write(site, "content/notes.html/child.md", "Nested article.");
        await ExpectConflictAsync("both a file and a directory");

        File.Delete(Path.Combine(site, "content", "notes.html", "child.md"));
        Write(site, "static/notes.html", "Static file conflicts with an alias.");
        await ExpectConflictAsync("Static asset conflicts with generated output");
        Require(!File.Exists(Path.Combine(target.OutputDirectory, "notes.html")),
            "A conflicting static file must not be published.");

        async Task ExpectConflictAsync(string message)
        {
            try
            {
                await builder.BuildAsync(target);
            }
            catch (InvalidDataException exception) when (exception.Message.Contains(message, StringComparison.Ordinal))
            {
                return;
            }

            throw new InvalidOperationException($"Expected build to reject an output conflict: {message}.");
        }
    }

    public static async Task PreserveOutputOnWriteFailureAsync(string site)
    {
        const string existing = "Previous feed";
        Write(site, "feed.xml", existing);
        var feed = Path.Combine(site, "feed.xml");
        var invalidXml = new SiteConfiguration { Url = "https://example.com/", Title = "Invalid \u0001 title" };

        try
        {
            await RssWriter.WriteAsync(feed, invalidXml, []);
        }
        catch (ArgumentException)
        {
            Require(File.ReadAllText(feed) == existing, "A serialization failure must preserve the previous output.");
            Require(Directory.GetFiles(site).Length == 1, "A failed write must remove its temporary file.");
            return;
        }

        throw new InvalidOperationException("Expected RSS serialization to reject the illegal XML character.");
    }

    public static async Task RejectLinkedOutputAsync(string site)
    {
        Write(site, "content/post.md", "Post.");
        var target = SiteBuildTarget.Production(site);
        Directory.CreateDirectory(target.OutputDirectory);
        var link = Path.Combine(target.OutputDirectory, "index.html");
        var destination = Path.Combine(site, "outside-output.html");
        File.CreateSymbolicLink(link, destination);

        try
        {
            await CreateBuilder().BuildAsync(target);
        }
        catch (InvalidDataException exception) when (exception.Message.Contains("symbolic link", StringComparison.Ordinal))
        {
            Require(!File.Exists(destination), "A dangling output link must not create its target file.");
            Require(new FileInfo(link).LinkTarget == destination, "The build must leave the output link untouched.");
            return;
        }

        throw new InvalidOperationException("Expected the build to reject a dangling output link.");
    }
}
