using Markdig;
using Markdig.Extensions.CustomContainers;
using Markdig.Extensions.TableOfContents;

namespace RazorFolio.Core.Content;

public static class MarkdownPipelineFactory
{
    public static MarkdownPipeline Create()
    {
        var builder = new MarkdownPipelineBuilder()
            .UsePreciseSourceLocation()
            .UseYamlFrontMatter()
            .UsePipeTables()
            .UseTaskLists()
            .UseFootnotes()
            .UseMathematics()
            .UseCustomContainers();
        // Preserve escapes and entities until the title's inline parser can distinguish code from text.
        builder.BlockParsers.Insert(0, new CustomContainerParser { InfoParser = CustomContainerParser.RoundtripInfoParser });
        builder.Extensions.Add(new ExplicitHeadingIdsExtension());

        return builder.UseAutoIdentifiers()
            .UseTableOfContents(new TableOfContentsOptions { MinLevel = 2, MaxLevel = 6 })
            .Build();
    }
}
