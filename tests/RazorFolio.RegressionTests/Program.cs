var runDirectory = Path.GetFullPath(Path.Combine("artifacts", "regression", Guid.NewGuid().ToString("N")));
Console.WriteLine($"Regression sites: {runDirectory}");

await ArticleTests.BuildArticleSiteAsync(Path.Combine(runDirectory, "articles"));
Console.WriteLine("PASS: article URLs, build URL override, link diagnostics, drafts and metadata");
await ArticleTests.BuildMarkdownThemeAsync(Path.Combine(runDirectory, "markdown-theme"));
Console.WriteLine("PASS: Markdown container titles and aligned tables");
await ArticleTests.BuildRelatedArticlesAsync(Path.Combine(runDirectory, "related"));
Console.WriteLine("PASS: related article ordering, fallbacks and draft filtering");
await ArticleTests.CheckDraftTransitionAsync(Path.Combine(runDirectory, "draft-transition"));
Console.WriteLine("PASS: strict validation without a reporter, draft transitions and stale aliases");
await ArticleTests.CheckGeneratedPageAnchorsAsync(Path.Combine(runDirectory, "generated-anchors"));
Console.WriteLine("PASS: anchors on generated pages and subpath boundaries");

await OutputTests.RebuildSiteAsync(Path.Combine(runDirectory, "rebuild"));
Console.WriteLine("PASS: resource fingerprints and stale output cleanup");
await OutputTests.RejectConflictsAsync(Path.Combine(runDirectory, "conflicts"));
Console.WriteLine("PASS: output path conflicts");
await OutputTests.PreserveOutputOnWriteFailureAsync(Path.Combine(runDirectory, "write-failure"));
Console.WriteLine("PASS: failed writes preserve the previous file");
if (OperatingSystem.IsLinux())
{
    await OutputTests.RejectLinkedOutputAsync(Path.Combine(runDirectory, "linked-output"));
    Console.WriteLine("PASS: dangling output links are rejected");
}

await CliBuildTests.CheckStrictLinksAsync(Path.Combine(runDirectory, "strict-links"));
Console.WriteLine("PASS: strict link failures preserve all output and warning builds recover");
await CliBuildTests.CheckInvalidFeedAsync(Path.Combine(runDirectory, "invalid-feed"));
Console.WriteLine("PASS: RSS serialization errors are reported as build failures");
