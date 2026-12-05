using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Merge;

public static class MergeNodesWithEntityReferencesExtensions
    {
    public static XDocument MergeNodesWithEntityReferences(this XDocument source, params XDocument[] documents)
        {
        return MergeNodesWithEntityReferencesPrivate(source, documents);
    }

    public static XDocument MergeNodesWithEntityReferences(this XElement source, params XDocument[] documents)
        {
        return MergeNodesWithEntityReferencesPrivate(source, documents);
    }

    public static XDocument MergeNodesWithEntityReferences(this XNode source, params XDocument[] documents)
        {
        return MergeNodesWithEntityReferencesPrivate(source, documents);
    }

    public static XDocument MergeNodesWithEntityReferences(this XContainer source, params XDocument[] documents)
        {
        return MergeNodesWithEntityReferencesPrivate(source, documents);
    }

    public static XDocument MergeNodesWithEntityReferences(this XmlDocument source, params XDocument[] documents)
        {
        return MergeNodesWithEntityReferencesPrivate(source, documents);
    }

    public static XDocument MergeNodesWithEntityReferences(this XmlElement source, params XDocument[] documents)
        {
        return MergeNodesWithEntityReferencesPrivate(source, documents);
    }

    public static XDocument MergeNodesWithEntityReferences(this XmlNode source, params XDocument[] documents)
        {
        return MergeNodesWithEntityReferencesPrivate(source, documents);
    }

    public static XDocument MergeNodesWithEntityReferences(this string source, params XDocument[] documents)
        {
        return MergeNodesWithEntityReferencesPrivate(source, documents);
    }

    public static XDocument MergeNodesWithEntityReferences(this StringBuilder source, params XDocument[] documents)
        {
        return MergeNodesWithEntityReferencesPrivate(source, documents);
    }

    public static XDocument MergeNodesWithEntityReferences(this char[] source, params XDocument[] documents)
        {
        return MergeNodesWithEntityReferencesPrivate(source, documents);
    }

    public static XDocument MergeNodesWithEntityReferences(this byte[] source, params XDocument[] documents)
        {
        return MergeNodesWithEntityReferencesPrivate(source, documents);
    }

    public static XDocument MergeNodesWithEntityReferences(this Stream source, params XDocument[] documents)
        {
        return MergeNodesWithEntityReferencesPrivate(source, documents);
    }

    public static XDocument MergeNodesWithEntityReferences(this MemoryStream source, params XDocument[] documents)
        {
        return MergeNodesWithEntityReferencesPrivate(source, documents);
    }

    public static XDocument MergeNodesWithEntityReferences(this TextReader source, params XDocument[] documents)
        {
        return MergeNodesWithEntityReferencesPrivate(source, documents);
    }

    public static XDocument MergeNodesWithEntityReferences(this FileInfo source, params XDocument[] documents)
        {
        return MergeNodesWithEntityReferencesPrivate(source, documents);
    }

    public static XDocument MergeNodesWithEntityReferences(this Uri source, params XDocument[] documents)
        {
        return MergeNodesWithEntityReferencesPrivate(source, documents);
    }

    public static XDocument MergeNodesWithEntityReferences(this HttpResponseMessage source, params XDocument[] documents)
        {
        return MergeNodesWithEntityReferencesPrivate(source, documents);
    }

    public static XDocument MergeNodesWithEntityReferences(this HttpContent source, params XDocument[] documents)
        {
        return MergeNodesWithEntityReferencesPrivate(source, documents);
    }

    public static XDocument MergeNodesWithEntityReferences(this DirectoryInfo source, params XDocument[] documents)
        {
        return MergeNodesWithEntityReferencesPrivate(source, documents);
    }

    public static XDocument MergeNodesWithEntityReferences(this JsonDocument source, params XDocument[] documents)
        {
        return MergeNodesWithEntityReferencesPrivate(source, documents);
    }

    public static XDocument MergeNodesWithEntityReferences(this object source, params XDocument[] documents)
        {
        return MergeNodesWithEntityReferencesPrivate(source, documents);
    }

    private static XDocument MergeNodesWithEntityReferencesPrivate(object? __xmlSource, params XDocument[] documents)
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
            throw new InvalidOperationException("A required argument for MergeNodesWithEntityReferences was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to MergeNodesWithEntityReferences is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for MergeNodesWithEntityReferences.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for MergeNodesWithEntityReferences.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during MergeNodesWithEntityReferences.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before MergeNodesWithEntityReferences completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by MergeNodesWithEntityReferences.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation MergeNodesWithEntityReferences could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("MergeNodesWithEntityReferences could not complete the requested XML operation.", exception);
        }
    }
}