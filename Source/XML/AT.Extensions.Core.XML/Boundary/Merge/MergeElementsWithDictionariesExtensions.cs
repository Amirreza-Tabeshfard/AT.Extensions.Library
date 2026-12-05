using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Merge;

public static class MergeElementsWithDictionariesExtensions
    {
    public static XDocument MergeElementsWithDictionaries(this XDocument source, params XDocument[] documents)
        {
        return MergeElementsWithDictionariesPrivate(source, documents);
    }

    public static XDocument MergeElementsWithDictionaries(this XElement source, params XDocument[] documents)
        {
        return MergeElementsWithDictionariesPrivate(source, documents);
    }

    public static XDocument MergeElementsWithDictionaries(this XNode source, params XDocument[] documents)
        {
        return MergeElementsWithDictionariesPrivate(source, documents);
    }

    public static XDocument MergeElementsWithDictionaries(this XContainer source, params XDocument[] documents)
        {
        return MergeElementsWithDictionariesPrivate(source, documents);
    }

    public static XDocument MergeElementsWithDictionaries(this XmlDocument source, params XDocument[] documents)
        {
        return MergeElementsWithDictionariesPrivate(source, documents);
    }

    public static XDocument MergeElementsWithDictionaries(this XmlElement source, params XDocument[] documents)
        {
        return MergeElementsWithDictionariesPrivate(source, documents);
    }

    public static XDocument MergeElementsWithDictionaries(this XmlNode source, params XDocument[] documents)
        {
        return MergeElementsWithDictionariesPrivate(source, documents);
    }

    public static XDocument MergeElementsWithDictionaries(this string source, params XDocument[] documents)
        {
        return MergeElementsWithDictionariesPrivate(source, documents);
    }

    public static XDocument MergeElementsWithDictionaries(this StringBuilder source, params XDocument[] documents)
        {
        return MergeElementsWithDictionariesPrivate(source, documents);
    }

    public static XDocument MergeElementsWithDictionaries(this char[] source, params XDocument[] documents)
        {
        return MergeElementsWithDictionariesPrivate(source, documents);
    }

    public static XDocument MergeElementsWithDictionaries(this byte[] source, params XDocument[] documents)
        {
        return MergeElementsWithDictionariesPrivate(source, documents);
    }

    public static XDocument MergeElementsWithDictionaries(this Stream source, params XDocument[] documents)
        {
        return MergeElementsWithDictionariesPrivate(source, documents);
    }

    public static XDocument MergeElementsWithDictionaries(this MemoryStream source, params XDocument[] documents)
        {
        return MergeElementsWithDictionariesPrivate(source, documents);
    }

    public static XDocument MergeElementsWithDictionaries(this TextReader source, params XDocument[] documents)
        {
        return MergeElementsWithDictionariesPrivate(source, documents);
    }

    public static XDocument MergeElementsWithDictionaries(this FileInfo source, params XDocument[] documents)
        {
        return MergeElementsWithDictionariesPrivate(source, documents);
    }

    public static XDocument MergeElementsWithDictionaries(this Uri source, params XDocument[] documents)
        {
        return MergeElementsWithDictionariesPrivate(source, documents);
    }

    public static XDocument MergeElementsWithDictionaries(this HttpResponseMessage source, params XDocument[] documents)
        {
        return MergeElementsWithDictionariesPrivate(source, documents);
    }

    public static XDocument MergeElementsWithDictionaries(this HttpContent source, params XDocument[] documents)
        {
        return MergeElementsWithDictionariesPrivate(source, documents);
    }

    public static XDocument MergeElementsWithDictionaries(this DirectoryInfo source, params XDocument[] documents)
        {
        return MergeElementsWithDictionariesPrivate(source, documents);
    }

    public static XDocument MergeElementsWithDictionaries(this JsonDocument source, params XDocument[] documents)
        {
        return MergeElementsWithDictionariesPrivate(source, documents);
    }

    public static XDocument MergeElementsWithDictionaries(this object source, params XDocument[] documents)
        {
        return MergeElementsWithDictionariesPrivate(source, documents);
    }

    private static XDocument MergeElementsWithDictionariesPrivate(object? __xmlSource, params XDocument[] documents)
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
            throw new InvalidOperationException("A required argument for MergeElementsWithDictionaries was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to MergeElementsWithDictionaries is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for MergeElementsWithDictionaries.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for MergeElementsWithDictionaries.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during MergeElementsWithDictionaries.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before MergeElementsWithDictionaries completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by MergeElementsWithDictionaries.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation MergeElementsWithDictionaries could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("MergeElementsWithDictionaries could not complete the requested XML operation.", exception);
        }
    }
}