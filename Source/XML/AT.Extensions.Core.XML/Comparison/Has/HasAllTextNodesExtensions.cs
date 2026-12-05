using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Has;

public static class HasAllTextNodesExtensions
    {
    public static bool HasAllTextNodes(this XDocument source)
        {
        return HasAllTextNodesPrivate(source);
    }

    public static bool HasAllTextNodes(this XElement source)
        {
        return HasAllTextNodesPrivate(source);
    }

    public static bool HasAllTextNodes(this XNode source)
        {
        return HasAllTextNodesPrivate(source);
    }

    public static bool HasAllTextNodes(this XContainer source)
        {
        return HasAllTextNodesPrivate(source);
    }

    public static bool HasAllTextNodes(this XmlDocument source)
        {
        return HasAllTextNodesPrivate(source);
    }

    public static bool HasAllTextNodes(this XmlElement source)
        {
        return HasAllTextNodesPrivate(source);
    }

    public static bool HasAllTextNodes(this XmlNode source)
        {
        return HasAllTextNodesPrivate(source);
    }

    public static bool HasAllTextNodes(this string source)
        {
        return HasAllTextNodesPrivate(source);
    }

    public static bool HasAllTextNodes(this StringBuilder source)
        {
        return HasAllTextNodesPrivate(source);
    }

    public static bool HasAllTextNodes(this char[] source)
        {
        return HasAllTextNodesPrivate(source);
    }

    public static bool HasAllTextNodes(this byte[] source)
        {
        return HasAllTextNodesPrivate(source);
    }

    public static bool HasAllTextNodes(this Stream source)
        {
        return HasAllTextNodesPrivate(source);
    }

    public static bool HasAllTextNodes(this MemoryStream source)
        {
        return HasAllTextNodesPrivate(source);
    }

    public static bool HasAllTextNodes(this TextReader source)
        {
        return HasAllTextNodesPrivate(source);
    }

    public static bool HasAllTextNodes(this FileInfo source)
        {
        return HasAllTextNodesPrivate(source);
    }

    public static bool HasAllTextNodes(this Uri source)
        {
        return HasAllTextNodesPrivate(source);
    }

    public static bool HasAllTextNodes(this HttpResponseMessage source)
        {
        return HasAllTextNodesPrivate(source);
    }

    public static bool HasAllTextNodes(this HttpContent source)
        {
        return HasAllTextNodesPrivate(source);
    }

    public static bool HasAllTextNodes(this DirectoryInfo source)
        {
        return HasAllTextNodesPrivate(source);
    }

    public static bool HasAllTextNodes(this JsonDocument source)
        {
        return HasAllTextNodesPrivate(source);
    }

    public static bool HasAllTextNodes(this object source)
        {
        return HasAllTextNodesPrivate(source);
    }

    private static bool HasAllTextNodesPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); var nodes = source.DescendantNodes().OfType<XText>().ToList(); return nodes.Count > 0 && nodes.All(__LocalFunction0);

            Boolean __LocalFunction0(XText n)
                {
            return !string.IsNullOrWhiteSpace(n.Value);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for HasAllTextNodes was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to HasAllTextNodes is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for HasAllTextNodes.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for HasAllTextNodes.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during HasAllTextNodes.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before HasAllTextNodes completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by HasAllTextNodes.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation HasAllTextNodes could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("HasAllTextNodes could not complete the requested XML operation.", exception);
        }
    }
}