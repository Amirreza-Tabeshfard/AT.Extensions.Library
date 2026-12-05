using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Merge;

public static class MergeNodesWithSpecificChildNodesExtensions
    {
    public static XDocument MergeNodesWithSpecificChildNodes(this XDocument source, params XDocument[] documents)
        {
        return MergeNodesWithSpecificChildNodesPrivate(source, documents);
    }

    public static XDocument MergeNodesWithSpecificChildNodes(this XElement source, params XDocument[] documents)
        {
        return MergeNodesWithSpecificChildNodesPrivate(source, documents);
    }

    public static XDocument MergeNodesWithSpecificChildNodes(this XNode source, params XDocument[] documents)
        {
        return MergeNodesWithSpecificChildNodesPrivate(source, documents);
    }

    public static XDocument MergeNodesWithSpecificChildNodes(this XContainer source, params XDocument[] documents)
        {
        return MergeNodesWithSpecificChildNodesPrivate(source, documents);
    }

    public static XDocument MergeNodesWithSpecificChildNodes(this XmlDocument source, params XDocument[] documents)
        {
        return MergeNodesWithSpecificChildNodesPrivate(source, documents);
    }

    public static XDocument MergeNodesWithSpecificChildNodes(this XmlElement source, params XDocument[] documents)
        {
        return MergeNodesWithSpecificChildNodesPrivate(source, documents);
    }

    public static XDocument MergeNodesWithSpecificChildNodes(this XmlNode source, params XDocument[] documents)
        {
        return MergeNodesWithSpecificChildNodesPrivate(source, documents);
    }

    public static XDocument MergeNodesWithSpecificChildNodes(this string source, params XDocument[] documents)
        {
        return MergeNodesWithSpecificChildNodesPrivate(source, documents);
    }

    public static XDocument MergeNodesWithSpecificChildNodes(this StringBuilder source, params XDocument[] documents)
        {
        return MergeNodesWithSpecificChildNodesPrivate(source, documents);
    }

    public static XDocument MergeNodesWithSpecificChildNodes(this char[] source, params XDocument[] documents)
        {
        return MergeNodesWithSpecificChildNodesPrivate(source, documents);
    }

    public static XDocument MergeNodesWithSpecificChildNodes(this byte[] source, params XDocument[] documents)
        {
        return MergeNodesWithSpecificChildNodesPrivate(source, documents);
    }

    public static XDocument MergeNodesWithSpecificChildNodes(this Stream source, params XDocument[] documents)
        {
        return MergeNodesWithSpecificChildNodesPrivate(source, documents);
    }

    public static XDocument MergeNodesWithSpecificChildNodes(this MemoryStream source, params XDocument[] documents)
        {
        return MergeNodesWithSpecificChildNodesPrivate(source, documents);
    }

    public static XDocument MergeNodesWithSpecificChildNodes(this TextReader source, params XDocument[] documents)
        {
        return MergeNodesWithSpecificChildNodesPrivate(source, documents);
    }

    public static XDocument MergeNodesWithSpecificChildNodes(this FileInfo source, params XDocument[] documents)
        {
        return MergeNodesWithSpecificChildNodesPrivate(source, documents);
    }

    public static XDocument MergeNodesWithSpecificChildNodes(this Uri source, params XDocument[] documents)
        {
        return MergeNodesWithSpecificChildNodesPrivate(source, documents);
    }

    public static XDocument MergeNodesWithSpecificChildNodes(this HttpResponseMessage source, params XDocument[] documents)
        {
        return MergeNodesWithSpecificChildNodesPrivate(source, documents);
    }

    public static XDocument MergeNodesWithSpecificChildNodes(this HttpContent source, params XDocument[] documents)
        {
        return MergeNodesWithSpecificChildNodesPrivate(source, documents);
    }

    public static XDocument MergeNodesWithSpecificChildNodes(this DirectoryInfo source, params XDocument[] documents)
        {
        return MergeNodesWithSpecificChildNodesPrivate(source, documents);
    }

    public static XDocument MergeNodesWithSpecificChildNodes(this JsonDocument source, params XDocument[] documents)
        {
        return MergeNodesWithSpecificChildNodesPrivate(source, documents);
    }

    public static XDocument MergeNodesWithSpecificChildNodes(this object source, params XDocument[] documents)
        {
        return MergeNodesWithSpecificChildNodesPrivate(source, documents);
    }

    private static XDocument MergeNodesWithSpecificChildNodesPrivate(object? __xmlSource, params XDocument[] documents)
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
            throw new InvalidOperationException("A required argument for MergeNodesWithSpecificChildNodes was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to MergeNodesWithSpecificChildNodes is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for MergeNodesWithSpecificChildNodes.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for MergeNodesWithSpecificChildNodes.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during MergeNodesWithSpecificChildNodes.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before MergeNodesWithSpecificChildNodes completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by MergeNodesWithSpecificChildNodes.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation MergeNodesWithSpecificChildNodes could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("MergeNodesWithSpecificChildNodes could not complete the requested XML operation.", exception);
        }
    }
}