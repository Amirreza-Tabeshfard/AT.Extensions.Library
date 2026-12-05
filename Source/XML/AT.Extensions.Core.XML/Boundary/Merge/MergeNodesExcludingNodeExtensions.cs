using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Merge;

public static class MergeNodesExcludingNodeExtensions
    {
    public static XDocument MergeNodesExcludingNode(this XDocument source, params XDocument[] documents)
        {
        return MergeNodesExcludingNodePrivate(source, documents);
    }

    public static XDocument MergeNodesExcludingNode(this XElement source, params XDocument[] documents)
        {
        return MergeNodesExcludingNodePrivate(source, documents);
    }

    public static XDocument MergeNodesExcludingNode(this XNode source, params XDocument[] documents)
        {
        return MergeNodesExcludingNodePrivate(source, documents);
    }

    public static XDocument MergeNodesExcludingNode(this XContainer source, params XDocument[] documents)
        {
        return MergeNodesExcludingNodePrivate(source, documents);
    }

    public static XDocument MergeNodesExcludingNode(this XmlDocument source, params XDocument[] documents)
        {
        return MergeNodesExcludingNodePrivate(source, documents);
    }

    public static XDocument MergeNodesExcludingNode(this XmlElement source, params XDocument[] documents)
        {
        return MergeNodesExcludingNodePrivate(source, documents);
    }

    public static XDocument MergeNodesExcludingNode(this XmlNode source, params XDocument[] documents)
        {
        return MergeNodesExcludingNodePrivate(source, documents);
    }

    public static XDocument MergeNodesExcludingNode(this string source, params XDocument[] documents)
        {
        return MergeNodesExcludingNodePrivate(source, documents);
    }

    public static XDocument MergeNodesExcludingNode(this StringBuilder source, params XDocument[] documents)
        {
        return MergeNodesExcludingNodePrivate(source, documents);
    }

    public static XDocument MergeNodesExcludingNode(this char[] source, params XDocument[] documents)
        {
        return MergeNodesExcludingNodePrivate(source, documents);
    }

    public static XDocument MergeNodesExcludingNode(this byte[] source, params XDocument[] documents)
        {
        return MergeNodesExcludingNodePrivate(source, documents);
    }

    public static XDocument MergeNodesExcludingNode(this Stream source, params XDocument[] documents)
        {
        return MergeNodesExcludingNodePrivate(source, documents);
    }

    public static XDocument MergeNodesExcludingNode(this MemoryStream source, params XDocument[] documents)
        {
        return MergeNodesExcludingNodePrivate(source, documents);
    }

    public static XDocument MergeNodesExcludingNode(this TextReader source, params XDocument[] documents)
        {
        return MergeNodesExcludingNodePrivate(source, documents);
    }

    public static XDocument MergeNodesExcludingNode(this FileInfo source, params XDocument[] documents)
        {
        return MergeNodesExcludingNodePrivate(source, documents);
    }

    public static XDocument MergeNodesExcludingNode(this Uri source, params XDocument[] documents)
        {
        return MergeNodesExcludingNodePrivate(source, documents);
    }

    public static XDocument MergeNodesExcludingNode(this HttpResponseMessage source, params XDocument[] documents)
        {
        return MergeNodesExcludingNodePrivate(source, documents);
    }

    public static XDocument MergeNodesExcludingNode(this HttpContent source, params XDocument[] documents)
        {
        return MergeNodesExcludingNodePrivate(source, documents);
    }

    public static XDocument MergeNodesExcludingNode(this DirectoryInfo source, params XDocument[] documents)
        {
        return MergeNodesExcludingNodePrivate(source, documents);
    }

    public static XDocument MergeNodesExcludingNode(this JsonDocument source, params XDocument[] documents)
        {
        return MergeNodesExcludingNodePrivate(source, documents);
    }

    public static XDocument MergeNodesExcludingNode(this object source, params XDocument[] documents)
        {
        return MergeNodesExcludingNodePrivate(source, documents);
    }

    private static XDocument MergeNodesExcludingNodePrivate(object? __xmlSource, params XDocument[] documents)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XDocument;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            ArgumentNullException.ThrowIfNull(documents);
            return XmlExtensionRuntime.Merge(source, documents, distinct: false, predicate: null);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for MergeNodesExcludingNode was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to MergeNodesExcludingNode is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for MergeNodesExcludingNode.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for MergeNodesExcludingNode.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during MergeNodesExcludingNode.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before MergeNodesExcludingNode completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by MergeNodesExcludingNode.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation MergeNodesExcludingNode could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("MergeNodesExcludingNode could not complete the requested XML operation.", exception);
        }
    }
}