namespace RazorFolio.Core;

public sealed class SiteBuildTarget
{
    public string SiteDirectory { get; }
    public string OutputDirectory { get; }
    public string ManifestPath { get; }
    public bool IncludeDrafts { get; }
    internal string? UrlOverride { get; }
    internal bool StrictLinks { get; }

    private SiteBuildTarget(string siteDirectory, bool development, string? urlOverride = null, bool strictLinks = false)
    {
        SiteDirectory = Path.GetFullPath(siteDirectory);
        var stateDirectory = Path.Combine(SiteDirectory, ".razorfolio");

        OutputDirectory = development
            ? Path.Combine(stateDirectory, "dev")
            : Path.Combine(SiteDirectory, "public");
        ManifestPath = Path.Combine(stateDirectory, development ? "dev-outputs.json" : "outputs.json");
        IncludeDrafts = development;
        UrlOverride = urlOverride;
        StrictLinks = strictLinks;
    }

    public static SiteBuildTarget Production(string siteDirectory) => new(siteDirectory, development: false);

    public static SiteBuildTarget Production(string siteDirectory, string? urlOverride) =>
        Production(siteDirectory, urlOverride, strictLinks: false);

    public static SiteBuildTarget Production(string siteDirectory, string? urlOverride, bool strictLinks) =>
        new(siteDirectory, development: false, urlOverride: urlOverride, strictLinks: strictLinks);

    public static SiteBuildTarget Development(string siteDirectory) => new(siteDirectory, development: true);
}
