using System.Text;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Infrastructure;

internal static class XmlComparisonRuntime
    {
    internal static IEnumerable<XElement> Elements(XNode node)
        {
        if (node is XElement element)
            {
            yield return element;
                foreach (var descendant in element.Descendants())
                yield return descendant;
            yield break;
        }
        if (node is XDocument document)
            {
                foreach (var descendant in document.Descendants())
        yield return descendant;
        }
    }

    internal static IEnumerable<XElement> Children(XNode node)
        {
            if (node is not XContainer container)
            yield break;
            foreach (var element in container.Elements())
    yield return element;
    }

    internal static IEnumerable<XElement> Descendants(XNode node)
        {
            if (node is not XContainer container)
            yield break;
            foreach (var element in container.Descendants())
    yield return element;
    }

    internal static IEnumerable<XAttribute> Attributes(XNode node)
        {
            foreach (var element in Elements(node))
                foreach (var attribute in element.Attributes())
                    if (!attribute.IsNamespaceDeclaration)
                    yield return attribute;
    }

    internal static IEnumerable<XComment> Comments(XNode node)
        {
        if (node is XContainer container)
            {
                foreach (var comment in container.DescendantNodes().OfType<XComment>())
                yield return comment;
            yield break;
        }
            if (node is XComment singleComment)
    yield return singleComment;
    }

    internal static IEnumerable<XProcessingInstruction> ProcessingInstructions(XNode node)
        {
        if (node is XContainer container)
            {
                foreach (var instruction in container.DescendantNodes().OfType<XProcessingInstruction>())
                yield return instruction;
            yield break;
        }
            if (node is XProcessingInstruction singleInstruction)
    yield return singleInstruction;
    }

    internal static IEnumerable<XText> TextNodes(XNode node)
        {
        if (node is XContainer container)
            {
                foreach (var text in container.DescendantNodes().OfType<XText>())
                yield return text;
            yield break;
        }
            if (node is XText singleText)
    yield return singleText;
    }

    internal static IEnumerable<string> NamespaceUris(XNode node)
        {
        var values = new HashSet<string>(StringComparer.Ordinal);
            foreach (var element in Elements(node))
                if (!String.IsNullOrEmpty(element.Name.NamespaceName))
        values.Add(element.Name.NamespaceName);
            foreach (var attribute in Attributes(node))
                if (!String.IsNullOrEmpty(attribute.Name.NamespaceName))
        values.Add(attribute.Name.NamespaceName);
            foreach (var value in values)
    yield return value;
    }

    internal static IEnumerable<string> AttributeEntries(XNode node)
        {
            foreach (var attribute in Attributes(node))
    yield return attribute.Name + "=" + attribute.Value;
    }

    internal static IEnumerable<string> AttributeNames(XNode node)
        {
            foreach (var attribute in Attributes(node))
    yield return attribute.Name.ToString();
    }

    internal static IEnumerable<string> AttributeValues(XNode node)
        {
            foreach (var attribute in Attributes(node))
    yield return attribute.Value;
    }

    internal static IEnumerable<string> ChildEntries(XNode node)
        {
            foreach (var element in Children(node))
    yield return element.ToString(SaveOptions.DisableFormatting);
    }

    internal static IEnumerable<string> ChildNames(XNode node)
        {
            foreach (var element in Children(node))
    yield return element.Name.ToString();
    }

    internal static IEnumerable<string> ChildValues(XNode node)
        {
            foreach (var element in Children(node))
    yield return element.Value;
    }

    internal static IEnumerable<string> CommentValues(XNode node)
        {
            foreach (var comment in Comments(node))
    yield return comment.Value;
    }

    internal static IEnumerable<string> DescendantEntries(XNode node)
        {
            foreach (var element in Descendants(node))
    yield return element.ToString(SaveOptions.DisableFormatting);
    }

    internal static IEnumerable<string> DescendantNames(XNode node)
        {
            foreach (var element in Descendants(node))
    yield return element.Name.ToString();
    }

    internal static IEnumerable<string> DescendantValues(XNode node)
        {
            foreach (var element in Descendants(node))
    yield return element.Value;
    }

    internal static IEnumerable<string> ElementEntries(XNode node)
        {
            foreach (var element in Elements(node))
    yield return element.ToString(SaveOptions.DisableFormatting);
    }

    internal static IEnumerable<string> ElementNames(XNode node)
        {
            foreach (var element in Elements(node))
    yield return element.Name.ToString();
    }

    internal static IEnumerable<string> ElementValues(XNode node)
        {
            foreach (var element in Elements(node))
    yield return element.Value;
    }

    internal static IEnumerable<string> ProcessingInstructionEntries(XNode node)
        {
            foreach (var instruction in ProcessingInstructions(node))
    yield return instruction.Target + " " + instruction.Data;
    }

    internal static IEnumerable<string> ProcessingInstructionNames(XNode node)
        {
            foreach (var instruction in ProcessingInstructions(node))
    yield return instruction.Target;
    }

    internal static IEnumerable<string> ProcessingInstructionValues(XNode node)
        {
            foreach (var instruction in ProcessingInstructions(node))
    yield return instruction.Data;
    }

    internal static IEnumerable<string> TextValues(XNode node)
        {
            foreach (var text in TextNodes(node))
    yield return text.Value;
    }

    internal static IEnumerable<string> SiblingEntries(XNode node)
        {
            if (node is not XElement element || element.Parent is null)
            yield break;
            foreach (var sibling in element.Parent.Elements())
                if (!ReferenceEquals(sibling, element))
    yield return sibling.ToString(SaveOptions.DisableFormatting);
    }

    internal static IEnumerable<string> SiblingNames(XNode node)
        {
            if (node is not XElement element || element.Parent is null)
            yield break;
            foreach (var sibling in element.Parent.Elements())
                if (!ReferenceEquals(sibling, element))
    yield return sibling.Name.ToString();
    }

    internal static IEnumerable<string> SiblingValues(XNode node)
        {
            if (node is not XElement element || element.Parent is null)
            yield break;
            foreach (var sibling in element.Parent.Elements())
                if (!ReferenceEquals(sibling, element))
    yield return sibling.Value;
    }

    internal static string? RootEntry(XNode node)
        {
        var root = node is XDocument document ? document.Root : node as XElement;
        return root?.ToString(SaveOptions.DisableFormatting);
    }

    internal static string? RootNamespace(XNode node)
        {
        var root = node is XDocument document ? document.Root : node as XElement;
        return root?.Name.NamespaceName;
    }

    internal static string? RootValue(XNode node)
        {
        var root = node is XDocument document ? document.Root : node as XElement;
        return root?.Value;
    }

    internal static string? First(IEnumerable<string> values)
        {
            foreach (var value in values)
            return value;
        return null;
    }

    internal static string? Last(IEnumerable<string> values)
        {
        var result = default(string?);
            foreach (var value in values)
            result = value;
        return result;
    }

    internal static bool Same(string? left, string? right)
        {
        return String.Equals(left, right, StringComparison.Ordinal);
    }

    internal static bool SameSequence(IEnumerable<string> left, IEnumerable<string> right)
        {
        using var leftEnumerator = left.GetEnumerator();
        using var rightEnumerator = right.GetEnumerator();
        while (true)
            {
            var hasLeft = leftEnumerator.MoveNext();
            var hasRight = rightEnumerator.MoveNext();
                if (hasLeft != hasRight)
                return false;
                if (!hasLeft)
                return true;
                if (!String.Equals(leftEnumerator.Current, rightEnumerator.Current, StringComparison.Ordinal))
        return false;
        }
    }

    internal static bool SameSortedSequence(IEnumerable<string> left, IEnumerable<string> right)
        {
        var leftValues = new List<string>(left);
        var rightValues = new List<string>(right);
        leftValues.Sort(StringComparer.Ordinal);
        rightValues.Sort(StringComparer.Ordinal);
        return SameSequence(leftValues, rightValues);
    }

    internal static bool HasCommon(IEnumerable<string> left, IEnumerable<string> right)
        {
        var values = new HashSet<string>(left, StringComparer.Ordinal);
            foreach (var value in right)
                if (values.Contains(value))
        return true;
        return false;
    }

    internal static string Structure(XNode node)
        {
            if (node is XElement element)
            return Structure(element);
            if (node is XDocument document && document.Root is not null)
            return Structure(document.Root);
        return String.Empty;
    }

    private static string Structure(XElement element)
        {
        var builder = new StringBuilder();
        AppendStructure(builder, element);
        return builder.ToString();
    }

    private static void AppendStructure(StringBuilder builder, XElement element)
        {
        builder.Append(element.Name);
        builder.Append('[');
        var first = true;
        foreach (var child in element.Elements())
            {
                if (!first)
                builder.Append(',');
            AppendStructure(builder, child);
            first = false;
        }
        builder.Append(']');
    }
}