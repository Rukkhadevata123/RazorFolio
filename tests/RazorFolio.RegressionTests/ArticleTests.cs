using System.Text.RegularExpressions;
using System.Xml.Linq;
using RazorFolio.Core;
using RazorFolio.Core.Diagnostics;
using static TestSite;

internal static class ArticleTests
{
    public static async Task CheckDraftTransitionAsync(string site)
    {
        var builder = CreateBuilder();
        var target = SiteBuildTarget.Production(site, urlOverride: null, strictLinks: true);
        var output = target.OutputDirectory;
        Write(site, "content/index-link.md", "[Read](legacy.html)");
        Write(site, "content/post.md", "---\naliases: [/legacy.html]\n---\nPublished");
        await builder.BuildAsync(target);
        Write(site, "content/post.md", "---\ndraft: true\naliases: [/legacy.html]\n---\nPrivate");
        try
        {
            await builder.BuildAsync(target);
            throw new InvalidOperationException("An alias left on disk must not hide a link to a draft.");
        }
        catch (InvalidDataException exception) when (exception.Message.Contains("1 local link error"))
        {
            Require(Read(output, "post.html").Contains("Published") && File.Exists(Path.Combine(output, "legacy.html")),
                "A rejected draft transition must preserve the published page and alias.");
        }

        Write(site, "content/index-link.md", "No link.");
        await builder.BuildAsync(target);
        var index = Read(output, "search-index.json");
        Require(!File.Exists(Path.Combine(output, "post.html")) && !File.Exists(Path.Combine(output, "legacy.html"))
            && !index.Contains("post.html") && !index.Contains("Private"),
            "A successful draft transition must remove the published page, alias and search result.");
    }

    public static async Task CheckGeneratedPageAnchorsAsync(string site)
    {
        Write(site, "content/post.md", """
            [Home](index.html#rf-articles)
            [Not found](404.html#not-found-title)
            [Missing home anchor](/blog/#missing)
            [Missing archive anchor](archives.html#missing)
            [Missing error page anchor](404.html#missing)
            [Outside](/blogger/index.html)
            """);
        var diagnostics = new List<ContentLinkDiagnostic>();
        await CreateBuilder(diagnostics.Add).BuildAsync(SiteBuildTarget.Production(site, "https://example.org/blog/"));
        var issues = diagnostics.Select(issue => (issue.Line, issue.Code));
        Require(issues.SequenceEqual([(3, "RF1005"), (4, "RF1005"), (5, "RF1005"), (6, "RF1003")]),
            "Expected three missing anchors and one out-of-site link. Got: " + string.Join(", ", issues));
    }

    public static async Task BuildArticleSiteAsync(string site)
    {
        Write(site, "razorfolio.json", """{"title":"Regression blog","url":"https://example.com/blog/"}""");
        Write(site, "content/notes/安装.md", """
            ---
            title: Setup
            date: 2025-01-01
            updated: 2025-02-01
            url: /guides/setup.html
            aliases: [/old.html]
            ---
            ## Install {#install}
            """);
        Write(site, "content/notes/links.md", """
            ---
            article: false
            ---
            [Source](%E5%AE%89%E8%A3%85.md#install)
            [Alias](../old.html#install)
            [Wrong case](../guides/Setup.html)
            [Missing anchor](%E5%AE%89%E8%A3%85.md#missing)
            [Draft](draft.md)
            """);
        Write(site, "content/notes/draft.md", "---\ndraft: true\n---\nDraft body.");

        var diagnostics = new List<ContentLinkDiagnostic>();
        var builder = CreateBuilder(diagnostics.Add);
        var production = SiteBuildTarget.Production(site);
        await builder.BuildAsync(production);
        var output = production.OutputDirectory;

        var links = Read(output, "notes/links.html");
        Require(links.Contains("href=\"../guides/setup.html#install\"", StringComparison.Ordinal),
            "The encoded Markdown link must resolve to the custom URL and keep its fragment.");
        Require(Read(output, "old.html").Contains("href=\"./guides/setup.html\"", StringComparison.Ordinal),
            "The legacy alias must link to the relocated article.");
        Require(!File.Exists(Path.Combine(output, "notes/安装.html")), "Only the custom article URL should be emitted.");
        Require(!File.Exists(Path.Combine(output, "notes/draft.html")), "The draft must be absent in production.");

        (string Code, string Link)[] expected =
        [
            ("RF1002", "../guides/Setup.html"),
            ("RF1005", "%E5%AE%89%E8%A3%85.md#missing"),
            ("RF1001", "draft.md")
        ];
        var actual = diagnostics.Select(diagnostic => (diagnostic.Code, diagnostic.Link)).ToArray();
        Require(actual.Length == expected.Length && expected.All(actual.Contains),
            "Expected only case, missing anchor and unpublished draft warnings. Got: " + string.Join(", ", actual));

        var item = XDocument.Load(Path.Combine(output, "feed.xml")).Descendants("item").Single();
        const string canonical = "https://example.com/blog/guides/setup.html";
        Require((string?)item.Element("link") == canonical, "RSS must use the deployed custom URL.");
        Require((string?)item.Element("pubDate") == "Wed, 01 Jan 2025 00:00:00 GMT",
            "RSS must use the publication date.");
        XNamespace sitemapNamespace = "http://www.sitemaps.org/schemas/sitemap/0.9";
        var entry = XDocument.Load(Path.Combine(output, "sitemap.xml")).Descendants(sitemapNamespace + "url")
            .Single(url => (string?)url.Element(sitemapNamespace + "loc") == canonical);
        Require((string?)entry.Element(sitemapNamespace + "lastmod") == "2025-02-01",
            "Sitemap must use the update date.");

        diagnostics.Clear();
        var development = SiteBuildTarget.Development(site);
        await builder.BuildAsync(development);
        Require(File.Exists(Path.Combine(development.OutputDirectory, "notes/draft.html")),
            "The development build must include drafts.");
        Require(!diagnostics.Any(diagnostic => diagnostic.Link == "draft.md"),
            "Development links to generated drafts must resolve.");

        var originalConfig = File.ReadAllBytes(Path.Combine(site, "razorfolio.json"));
        await builder.BuildAsync(SiteBuildTarget.Production(site, "https://publish.example.com/notes"));
        const string overriddenUrl = "https://publish.example.com/notes/guides/setup.html";
        Require(Read(output, "guides/setup.html").Contains($"rel=\"canonical\" href=\"{overriddenUrl}\"", StringComparison.Ordinal),
            "The build URL must replace the configured origin and path.");
        Require(Read(output, "404.html").Contains("href=\"/notes/assets/", StringComparison.Ordinal),
            "404 assets must use the overridden deployment path.");
        Require(Read(output, "feed.xml").Contains(overriddenUrl, StringComparison.Ordinal),
            "RSS links must use the build URL.");
        Require(originalConfig.SequenceEqual(File.ReadAllBytes(Path.Combine(site, "razorfolio.json"))),
            "The build URL must leave the site configuration untouched.");
    }

    public static async Task BuildMarkdownThemeAsync(string site)
    {
        Write(site, "content/formatting.md", """
            :::: details `static/custom.css` &amp; <x> *literal*
            ::: warning Use `` a`b &amp; <x> `` and \` &#96; `open
            Inner **body**.
            :::
            After.
            ::::

            ::: tip
            Default title.
            :::

            | Name | Center | Right |
            | ---- | :----: | ----: |
            | a\|b | `inline` | value |
            """);
        var target = SiteBuildTarget.Production(site);
        await CreateBuilder().BuildAsync(target);
        var html = Read(target.OutputDirectory, "formatting.html");

        Require(Regex.IsMatch(html, """<th style="text-align:\s*center;?">Center</th>""") &&
                Regex.IsMatch(html, """<td style="text-align:\s*right;?">value</td>""") &&
                html.Contains("<td>a|b</td>", StringComparison.Ordinal),
            "GFM table alignment and escaped pipes must survive article rendering.");
        Require(html.Contains("<summary><code>static/custom.css</code> &amp; &lt;x&gt; *literal*</summary>",
            StringComparison.Ordinal), "A details title must render code spans and escape plain text.");
        Require(html.Contains("<p class=\"custom-container-title\">Use <code>a`b &amp;amp; &lt;x&gt;</code> and ` ` `open</p>",
            StringComparison.Ordinal), "A callout title must preserve code contents and render escaped backticks as text.");
        Require(Regex.IsMatch(html, """<details class="custom-container details">.*?<aside class="custom-container warning">.*?Inner <strong>body</strong>\..*?</aside>\s*<p>After\.</p>\s*</details>""",
            RegexOptions.Singleline), "A nested warning must stay inside its details container.");
        Require(html.Contains("<p class=\"custom-container-title\">提示</p>", StringComparison.Ordinal),
            "A callout without a title must use its default label.");
    }

    public static async Task BuildRelatedArticlesAsync(string site)
    {
        Write(site, "content/deep/current.md", "---\ntags: [cli, linux]\ncategory: [notes]\n---\nCurrent.");
        Write(site, "content/both.md", "---\ntags: [cli, linux]\nurl: /guides/both.html\n---\nTwo shared tags.");
        Write(site, "content/same-newer.md", "---\ntags: [cli]\ncategory: [notes]\ndate: 2025-01-01\n---\nSame category.");
        Write(site, "content/same-older.md", "---\ntags: [cli]\ncategory: [notes]\ndate: 2024-01-01\n---\nSame category.");
        Write(site, "content/other.md", "---\ntags: [cli]\ndate: 2026-01-01\n---\nDifferent category.");
        Write(site, "content/fallback.md", "---\ncategory: [notes]\n---\nOnly a category.");
        Write(site, "content/draft.md", "---\ntags: [cli, linux]\ncategory: [notes]\ndraft: true\n---\nDraft.");
        Write(site, "content/plain.md", "---\ntags: [cli, linux]\ncategory: [notes]\narticle: false\n---\nPlain page.");
        Write(site, "content/unrelated.md", "---\ntags: [unrelated]\n---\nIndependent article.");

        var builder = CreateBuilder();
        var production = SiteBuildTarget.Production(site);
        await builder.BuildAsync(production);
        var output = production.OutputDirectory;

        string[] expected = ["../guides/both.html", "../same-newer.html", "../same-older.html"];
        Require(RelatedUrls(output, "deep/current.html").SequenceEqual(expected),
            "Related links must rank tag matches, then category ties and existing article order, with a limit of three.");
        Require(RelatedUrls(output, "fallback.html").Contains("./deep/current.html"),
            "A matching category alone must qualify.");
        Require(RelatedUrls(output, "plain.html").Length == 0, "Plain pages must not show related articles.");
        Require(RelatedUrls(output, "unrelated.html").Length == 0, "Hide the block when no other article matches.");

        var development = SiteBuildTarget.Development(site);
        await builder.BuildAsync(development);
        string[] devExpected = ["../draft.html", "../guides/both.html", "../same-newer.html"];
        Require(RelatedUrls(development.OutputDirectory, "deep/current.html").SequenceEqual(devExpected),
            "Drafts can appear in related links only during development.");

        static string[] RelatedUrls(string output, string page)
        {
            var section = Regex.Match(Read(output, page), "<section class=\"related-articles\">.*?</section>", RegexOptions.Singleline);
            return [.. Regex.Matches(section.Value, "href=\"([^\"]+)\"").Select(match => match.Groups[1].Value)];
        }
    }
}
