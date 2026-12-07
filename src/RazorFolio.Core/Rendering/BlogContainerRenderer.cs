using Markdig.Extensions.CustomContainers;
using Markdig.Helpers;
using Markdig.Parsers;
using Markdig.Parsers.Inlines;
using Markdig.Renderers;
using Markdig.Syntax;

namespace RazorFolio.Core.Rendering;

public sealed class BlogContainerRenderer : HtmlCustomContainerRenderer
{
    // Container labels accept code spans; all other punctuation stays literal.
    private static readonly InlineParserList TitleParsers = new(
        [new CodeInlineParser(), new EscapeInlineParser(), new HtmlEntityParser()]);

    protected override void Write(HtmlRenderer renderer, CustomContainer container)
    {
        var kind = container.Info;
        if (kind is not ("tip" or "warning" or "details") || !renderer.EnableHtmlForBlock)
        {
            base.Write(renderer, container);
            return;
        }

        renderer.EnsureLine();
        var isDetails = kind == "details";
        if (isDetails)
        {
            renderer.WriteLine("<details class=\"custom-container details\">");
            renderer.Write("<summary>");
        }
        else
        {
            renderer.Write("<aside class=\"custom-container ").Write(kind).WriteLine("\">");
            renderer.Write("<p class=\"custom-container-title\">");
        }
        WriteTitle(renderer, container);
        renderer.WriteLine(isDetails ? "</summary>" : "</p>");
        renderer.WriteChildren(container);
        renderer.WriteLine(isDetails ? "</details>" : "</aside>");
    }

    private static void WriteTitle(HtmlRenderer renderer, CustomContainer container)
    {
        if (string.IsNullOrWhiteSpace(container.Arguments))
        {
            renderer.Write(container.Info switch { "tip" => "提示", "warning" => "注意", _ => "详情" });
            return;
        }

        if (container.UnescapedArguments.IsEmpty)
        {
            renderer.WriteEscape(container.Arguments);
            return;
        }

        var title = new ParagraphBlock(null)
        {
            Lines = new StringLineGroup(container.UnescapedArguments.ToString())
        };
        new InlineProcessor(new MarkdownDocument(), TitleParsers, preciseSourcelocation: false, context: null)
            .ProcessInlineLeaf(title);
        if (title.Inline is { } inlines) renderer.WriteChildren(inlines);
    }
}
