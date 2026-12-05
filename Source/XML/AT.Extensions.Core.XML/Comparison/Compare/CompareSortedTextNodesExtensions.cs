using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Compare;

public static class CompareSortedTextNodesExtensions
    {
    public static bool CompareSortedTextNodes(this XDocument left, XNode right)
        {
        return CompareSortedTextNodesPrivate(left, right);
    }

    public static bool CompareSortedTextNodes(this XElement left, XNode right)
        {
        return CompareSortedTextNodesPrivate(left, right);
    }

    public static bool CompareSortedTextNodes(this XNode left, XNode right)
        {
        return CompareSortedTextNodesPrivate(left, right);
    }

    public static bool CompareSortedTextNodes(this XContainer left, XNode right)
        {
        return CompareSortedTextNodesPrivate(left, right);
    }

    public static bool CompareSortedTextNodes(this XmlDocument left, XNode right)
        {
        return CompareSortedTextNodesPrivate(left, right);
    }

    public static bool CompareSortedTextNodes(this XmlElement left, XNode right)
        {
        return CompareSortedTextNodesPrivate(left, right);
    }

    public static bool CompareSortedTextNodes(this XmlNode left, XNode right)
        {
        return CompareSortedTextNodesPrivate(left, right);
    }

    public static bool CompareSortedTextNodes(this string left, XNode right)
        {
        return CompareSortedTextNodesPrivate(left, right);
    }

    public static bool CompareSortedTextNodes(this StringBuilder left, XNode right)
        {
        return CompareSortedTextNodesPrivate(left, right);
    }

    public static bool CompareSortedTextNodes(this char[] left, XNode right)
        {
        return CompareSortedTextNodesPrivate(left, right);
    }

    public static bool CompareSortedTextNodes(this byte[] left, XNode right)
        {
        return CompareSortedTextNodesPrivate(left, right);
    }

    public static bool CompareSortedTextNodes(this Stream left, XNode right)
        {
        return CompareSortedTextNodesPrivate(left, right);
    }

    public static bool CompareSortedTextNodes(this MemoryStream left, XNode right)
        {
        return CompareSortedTextNodesPrivate(left, right);
    }

    public static bool CompareSortedTextNodes(this TextReader left, XNode right)
        {
        return CompareSortedTextNodesPrivate(left, right);
    }

    public static bool CompareSortedTextNodes(this FileInfo left, XNode right)
        {
        return CompareSortedTextNodesPrivate(left, right);
    }

    public static bool CompareSortedTextNodes(this Uri left, XNode right)
        {
        return CompareSortedTextNodesPrivate(left, right);
    }

    public static bool CompareSortedTextNodes(this HttpResponseMessage left, XNode right)
        {
        return CompareSortedTextNodesPrivate(left, right);
    }

    public static bool CompareSortedTextNodes(this HttpContent left, XNode right)
        {
        return CompareSortedTextNodesPrivate(left, right);
    }

    public static bool CompareSortedTextNodes(this DirectoryInfo left, XNode right)
        {
        return CompareSortedTextNodesPrivate(left, right);
    }

    public static bool CompareSortedTextNodes(this JsonDocument left, XNode right)
        {
        return CompareSortedTextNodesPrivate(left, right);
    }

    public static bool CompareSortedTextNodes(this object left, XNode right)
        {
        return CompareSortedTextNodesPrivate(left, right);
    }

    private static bool CompareSortedTextNodesPrivate(object? __xmlSource, XNode right)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var left = __xmlSource as XNode;
            if (left is null) left = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(left);
            ArgumentNullException.ThrowIfNull(right);
            return XmlComparisonRuntime.SameSortedSequence(XmlComparisonRuntime.TextValues(left), XmlComparisonRuntime.TextValues(right));

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for CompareSortedTextNodes was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to CompareSortedTextNodes is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for CompareSortedTextNodes.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for CompareSortedTextNodes.", exception);
        }
        catch (UnauthorizedAccessException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("Access to a required XML resource was denied.", exception);
        }
        catch (FileNotFoundException exception) when (!String.IsNullOrWhiteSpace(exception.FileName))
            {
            throw new InvalidOperationException("A required XML source file could not be found.", exception);
        }
        catch (IOException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("An input or output operation failed during CompareSortedTextNodes.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before CompareSortedTextNodes completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by CompareSortedTextNodes.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation CompareSortedTextNodes could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("CompareSortedTextNodes could not complete the requested XML operation.", exception);
        }
    }
}