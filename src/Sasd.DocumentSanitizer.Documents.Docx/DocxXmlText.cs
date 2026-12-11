using System.Xml.Linq;

namespace Sasd.DocumentSanitizer.Documents.Docx;

internal static class DocxXmlText
{
    private static readonly HashSet<string> WordTextElements =
        new(StringComparer.Ordinal)
        {
            "t",
            "delText",
            "instrText"
        };

    private static readonly HashSet<string> StructuralAttributeNames =
        new(StringComparer.OrdinalIgnoreCase)
        {
            "Id",
            "Type",
            "TargetMode",
            "ContentType",
            "PartName",
            "Extension"
        };

    public static string BuildSearchableText(XDocument document)
    {
        ArgumentNullException.ThrowIfNull(document);

        var lines = new List<string>();
        var paragraphTextNodes = new HashSet<XText>();

        foreach (var paragraph in document
                     .Descendants()
                     .Where(element => element.Name.LocalName == "p"))
        {
            var nodes = paragraph
                .DescendantNodes()
                .OfType<XText>()
                .Where(IsWordTextNode)
                .ToArray();

            if (nodes.Length == 0)
            {
                continue;
            }

            foreach (var node in nodes)
            {
                paragraphTextNodes.Add(node);
            }

            var text = string.Concat(nodes.Select(node => node.Value));

            if (!string.IsNullOrWhiteSpace(text))
            {
                lines.Add(text);
            }
        }

        foreach (var textNode in document
                     .DescendantNodes()
                     .OfType<XText>()
                     .Where(node => !paragraphTextNodes.Contains(node)))
        {
            if (!string.IsNullOrWhiteSpace(textNode.Value))
            {
                lines.Add(textNode.Value);
            }
        }

        lines.AddRange(
            document
                .Descendants()
                .Attributes()
                .Where(ShouldIndexAttribute)
                .Select(attribute => attribute.Value)
                .Where(value => !string.IsNullOrWhiteSpace(value)));

        return string.Join("\n", lines);
    }

    private static bool IsWordTextNode(XText node) =>
        node.Parent is not null &&
        WordTextElements.Contains(node.Parent.Name.LocalName);

    private static bool ShouldIndexAttribute(XAttribute attribute)
    {
        if (attribute.IsNamespaceDeclaration)
        {
            return false;
        }

        if (StructuralAttributeNames.Contains(attribute.Name.LocalName))
        {
            return false;
        }

        return true;
    }
}
