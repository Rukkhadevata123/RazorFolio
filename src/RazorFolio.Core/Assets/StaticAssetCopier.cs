using RazorFolio.Core.Output;

namespace RazorFolio.Core.Assets;

public sealed class StaticAssetCopier
{
    public async Task<IReadOnlyList<string>> CopyAsync(
        string sourceDirectory,
        string outputDirectory,
        IReadOnlyCollection<string> reservedPaths,
        CancellationToken cancellationToken = default)
    {
        var copies = Plan(sourceDirectory, outputDirectory, reservedPaths);
        await CopyAsync(copies, cancellationToken);
        return [.. copies.Select(copy => copy.Target)];
    }

    internal static (string Source, string Target)[] Plan(
        string sourceDirectory, string outputDirectory, IReadOnlyCollection<string> reservedPaths)
    {
        if (!Directory.Exists(sourceDirectory))
        {
            return [];
        }

        var files = Directory.GetFiles(sourceDirectory, "*", SearchOption.AllDirectories);
        (string Source, string Target)[] copies =
        [
            .. files.Select(source => (
                source,
                Path.Combine(outputDirectory, Path.GetRelativePath(sourceDirectory, source))))
        ];
        // Reject file and directory conflicts before copying any assets.
        foreach (var (sourcePath, targetPath) in copies)
        {
            if (reservedPaths.Any(path => OutputPathValidator.PathsConflict(path, targetPath)))
            {
                throw new InvalidDataException($"Static asset conflicts with generated output: {sourcePath}");
            }
        }
        return copies;
    }

    internal async Task CopyAsync(
        (string Source, string Target)[] copies, CancellationToken cancellationToken)
    {
        foreach (var (sourcePath, targetPath) in copies)
        {
            cancellationToken.ThrowIfCancellationRequested();
            await using var source = File.OpenRead(sourcePath);
            await OutputFile.WriteAsync(targetPath, source.CopyToAsync, cancellationToken);
        }
    }
}
