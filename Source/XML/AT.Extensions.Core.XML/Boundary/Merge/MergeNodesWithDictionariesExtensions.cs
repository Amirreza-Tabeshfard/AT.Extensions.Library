using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Merge;

public static class MergeNodesWithDictionariesExtensions
    {
    public static XDocument MergeNodesWithDictionaries(this XDocument source, params XDocument[] documents)
        {
        return MergeNodesWithDictionariesPrivate(source, documents);
    }

    public static XDocument MergeNodesWithDictionaries(this XElement source, params XDocument[] documents)
        {
        return MergeNodesWithDictionariesPrivate(source, documents);
    }

    public static XDocument MergeNodesWithDictionaries(this XNode source, params XDocument[] documents)
        {
        return MergeNodesWithDictionariesPrivate(source, documents);
    }

    public static XDocument MergeNodesWithDictionaries(this XContainer source, params XDocument[] documents)
        {
        return MergeNodesWithDictionariesPrivate(source, documents);
    }

    public static XDocument MergeNodesWithDictionaries(this XmlDocument source, params XDocument[] documents)
        {
        return MergeNodesWithDictionariesPrivate(source, documents);
    }

    public static XDocument MergeNodesWithDictionaries(this XmlElement source, params XDocument[] documents)
        {
        return MergeNodesWithDictionariesPrivate(source, documents);
    }

    public static XDocument MergeNodesWithDictionaries(this XmlNode source, params XDocument[] documents)
        {
        return MergeNodesWithDictionariesPrivate(source, documents);
    }

    public static XDocument MergeNodesWithDictionaries(this string source, params XDocument[] documents)
        {
        return MergeNodesWithDictionariesPrivate(source, documents);
    }

    public static XDocument MergeNodesWithDictionaries(this StringBuilder source, params XDocument[] documents)
        {
        return MergeNodesWithDictionariesPrivate(source, documents);
    }

    public static XDocument MergeNodesWithDictionaries(this char[] source, params XDocument[] documents)
        {
        return MergeNodesWithDictionariesPrivate(source, documents);
    }

    public static XDocument MergeNodesWithDictionaries(this byte[] source, params XDocument[] documents)
        {
        return MergeNodesWithDictionariesPrivate(source, documents);
    }

    public static XDocument MergeNodesWithDictionaries(this Stream source, params XDocument[] documents)
        {
        return MergeNodesWithDictionariesPrivate(source, documents);
    }

    public static XDocument MergeNodesWithDictionaries(this MemoryStream source, params XDocument[] documents)
        {
        return MergeNodesWithDictionariesPrivate(source, documents);
    }

    public static XDocument MergeNodesWithDictionaries(this TextReader source, params XDocument[] documents)
        {
        return MergeNodesWithDictionariesPrivate(source, documents);
    }

    public static XDocument MergeNodesWithDictionaries(this FileInfo source, params XDocument[] documents)
        {
        return MergeNodesWithDictionariesPrivate(source, documents);
    }

    public static XDocument MergeNodesWithDictionaries(this Uri source, params XDocument[] documents)
        {
        return MergeNodesWithDictionariesPrivate(source, documents);
    }

    public static XDocument MergeNodesWithDictionaries(this HttpResponseMessage source, params XDocument[] documents)
        {
        return MergeNodesWithDictionariesPrivate(source, documents);
    }

    public static XDocument MergeNodesWithDictionaries(this HttpContent source, params XDocument[] documents)
        {
        return MergeNodesWithDictionariesPrivate(source, documents);
    }

    public static XDocument MergeNodesWithDictionaries(this DirectoryInfo source, params XDocument[] documents)
        {
        return MergeNodesWithDictionariesPrivate(source, documents);
    }

    public static XDocument MergeNodesWithDictionaries(this JsonDocument source, params XDocument[] documents)
        {
        return MergeNodesWithDictionariesPrivate(source, documents);
    }

    public static XDocument MergeNodesWithDictionaries(this object source, params XDocument[] documents)
        {
        return MergeNodesWithDictionariesPrivate(source, documents);
    }

    private static XDocument MergeNodesWithDictionariesPrivate(object? __xmlSource, params XDocument[] documents)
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
            throw new InvalidOperationException("A required argument for MergeNodesWithDictionaries was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to MergeNodesWithDictionaries is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for MergeNodesWithDictionaries.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for MergeNodesWithDictionaries.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during MergeNodesWithDictionaries.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before MergeNodesWithDictionaries completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by MergeNodesWithDictionaries.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation MergeNodesWithDictionaries could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("MergeNodesWithDictionaries could not complete the requested XML operation.", exception);
        }
    }
}