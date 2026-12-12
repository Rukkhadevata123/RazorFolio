using System.Diagnostics;
using System.Security.Cryptography;
using static TestSite;

internal static class CliBuildTests
{
    public static async Task CheckInvalidFeedAsync(string site)
    {
        Write(site, "content/post.md", "Post");
        Write(site, "razorfolio.json", """{"title":"Bad\u0001title","url":"https://example.org/"}""");
        Write(site, "public/feed.xml", "Previous feed");
        var message = await BuildAsync(site, strict: false, expectedExit: 1);
        Require(message.Contains("build failed:") && message.Contains("feed.xml")
            && Read(site, "public/feed.xml") == "Previous feed", "The failed feed must be identified and preserved.");
    }

    public static async Task CheckStrictLinksAsync(string site)
    {
        const string valid = "[Guide](target.md#intro)\n[Alias](old.html#intro)\n[File](file.txt)\n";
        const string broken = valid + "\nBad [missing](gone.md)\n[Missing section](old.html#no)\n[Draft](draft.md)";
        Write(site, "razorfolio.json", """{"url":"https://example.org/blog/"}""");
        Write(site, "content/target.md", "---\nurl: /guide/start.html\naliases: [/old.html]\n---\n## Intro {#intro}");
        Write(site, "content/draft.md", "---\ndraft: true\nurl: /soon.html\n---\nSecret");
        Write(site, "content/post.md", valid);
        Write(site, "static/file.txt", "Original");
        Write(site, "static/custom.css", "body { color: blue; }");

        var output = Path.Combine(site, "public");
        var manifest = Path.Combine(site, ".razorfolio", "outputs.json");
        await BuildAsync(site, strict: true, expectedExit: 0);
        Write(output, "unmanaged.txt", "User file");
        var original = Snapshot(output, manifest);

        Write(site, "content/post.md", broken);
        Write(site, "static/file.txt", "Revised");
        Write(site, "static/custom.css", "body { color: red; }");
        Write(site, "static/new.txt", "New");
        var errors = await BuildAsync(site, strict: true, expectedExit: 1);
        Require(errors.Contains("post.md(5,5): error RF1001:") && errors.Contains("post.md(6,1): error RF1005:")
            && errors.Contains("post.md(7,1): error RF1001:") && errors.Contains("build failed: 3 local link error(s)."),
            $"Expected all three diagnostics at their source locations. Got: {errors}");
        Require(original.SequenceEqual(Snapshot(output, manifest)),
            "Strict link errors must preserve every published file and the manifest.");

        var warnings = await BuildAsync(site, strict: false, expectedExit: 0);
        Require(warnings.Contains("post.md(5,5): warning RF1001:") && warnings.Contains("post.md(6,1): warning RF1005:")
            && warnings.Contains("post.md(7,1): warning RF1001:"), "Ordinary builds must report warnings.");
        Require(Read(output, "post.html").Contains("gone.html") && Read(output, "file.txt") == "Revised"
            && Read(output, "new.txt") == "New", "Warnings must allow publishing pages and static assets.");

        Write(site, "content/post.md", valid);
        Write(site, "static/file.txt", "Original");
        Write(site, "static/custom.css", "body { color: blue; }");
        File.Delete(Path.Combine(site, "static", "new.txt"));
        await BuildAsync(site, strict: true, expectedExit: 0);
        Require(original.SequenceEqual(Snapshot(output, manifest)),
            "Recovery must restore the original site, remove stale fingerprints and preserve unmanaged files.");

        var fresh = Path.Combine(site, "fresh");
        Write(fresh, "content/first.md", "[Broken](missing.md)");
        Write(fresh, "static/file.txt", "Do not publish");
        await BuildAsync(fresh, strict: true, expectedExit: 1);
        Require(!Directory.Exists(Path.Combine(fresh, "public"))
            && !File.Exists(Path.Combine(fresh, ".razorfolio", "outputs.json")),
            "A failed first build must not create a public site or a manifest.");
    }

    private static (string Path, string Hash)[] Snapshot(string output, string manifest)
    {
        var paths = Directory.EnumerateFiles(output, "*", SearchOption.AllDirectories).Append(manifest);
        return paths.Order(StringComparer.Ordinal).Select(path =>
        {
            using var stream = File.OpenRead(path);
            return (Path.GetRelativePath(output, path), Convert.ToHexString(SHA256.HashData(stream)));
        }).ToArray();
    }

    private static async Task<string> BuildAsync(string site, bool strict, int expectedExit)
    {
        var start = new ProcessStartInfo("dotnet")
        {
            ArgumentList = { Path.Combine(AppContext.BaseDirectory, "rf.dll"), "build", "--site", site },
            RedirectStandardError = true,
            UseShellExecute = false
        };
        if (strict) start.ArgumentList.Add("--strict-links");

        using var process = Process.Start(start) ?? throw new InvalidOperationException("Could not start rf.");
        var diagnostics = await process.StandardError.ReadToEndAsync();
        await process.WaitForExitAsync();
        Require(process.ExitCode == expectedExit, $"Expected exit {expectedExit}, got {process.ExitCode}: {diagnostics}");
        return diagnostics;
    }
}
