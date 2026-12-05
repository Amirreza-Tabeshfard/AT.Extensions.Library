using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Merge;

public static class MergeElementsArrayExtensions
    {
    public static XDocument MergeElementsArray(this XDocument source, params XDocument[] documents)
        {
        return MergeElementsArrayPrivate(source, documents);
    }

    public static XDocument MergeElementsArray(this XElement source, params XDocument[] documents)
        {
        return MergeElementsArrayPrivate(source, documents);
    }

    public static XDocument MergeElementsArray(this XNode source, params XDocument[] documents)
        {
        return MergeElementsArrayPrivate(source, documents);
    }

    public static XDocument MergeElementsArray(this XContainer source, params XDocument[] documents)
        {
        return MergeElementsArrayPrivate(source, documents);
    }

    public static XDocument MergeElementsArray(this XmlDocument source, params XDocument[] documents)
        {
        return MergeElementsArrayPrivate(source, documents);
    }

    public static XDocument MergeElementsArray(this XmlElement source, params XDocument[] documents)
        {
        return MergeElementsArrayPrivate(source, documents);
    }

    public static XDocument MergeElementsArray(this XmlNode source, params XDocument[] documents)
        {
        return MergeElementsArrayPrivate(source, documents);
    }

    public static XDocument MergeElementsArray(this string source, params XDocument[] documents)
        {
        return MergeElementsArrayPrivate(source, documents);
    }

    public static XDocument MergeElementsArray(this StringBuilder source, params XDocument[] documents)
        {
        return MergeElementsArrayPrivate(source, documents);
    }

    public static XDocument MergeElementsArray(this char[] source, params XDocument[] documents)
        {
        return MergeElementsArrayPrivate(source, documents);
    }

    public static XDocument MergeElementsArray(this byte[] source, params XDocument[] documents)
        {
        return MergeElementsArrayPrivate(source, documents);
    }

    public static XDocument MergeElementsArray(this Stream source, params XDocument[] documents)
        {
        return MergeElementsArrayPrivate(source, documents);
    }

    public static XDocument MergeElementsArray(this MemoryStream source, params XDocument[] documents)
        {
        return MergeElementsArrayPrivate(source, documents);
    }

    public static XDocument MergeElementsArray(this TextReader source, params XDocument[] documents)
        {
        return MergeElementsArrayPrivate(source, documents);
    }

    public static XDocument MergeElementsArray(this FileInfo source, params XDocument[] documents)
        {
        return MergeElementsArrayPrivate(source, documents);
    }

    public static XDocument MergeElementsArray(this Uri source, params XDocument[] documents)
        {
        return MergeElementsArrayPrivate(source, documents);
    }

    public static XDocument MergeElementsArray(this HttpResponseMessage source, params XDocument[] documents)
        {
        return MergeElementsArrayPrivate(source, documents);
    }

    public static XDocument MergeElementsArray(this HttpContent source, params XDocument[] documents)
        {
        return MergeElementsArrayPrivate(source, documents);
    }

    public static XDocument MergeElementsArray(this DirectoryInfo source, params XDocument[] documents)
        {
        return MergeElementsArrayPrivate(source, documents);
    }

    public static XDocument MergeElementsArray(this JsonDocument source, params XDocument[] documents)
        {
        return MergeElementsArrayPrivate(source, documents);
    }

    public static XDocument MergeElementsArray(this object source, params XDocument[] documents)
        {
        return MergeElementsArrayPrivate(source, documents);
    }

    private static XDocument MergeElementsArrayPrivate(object? __xmlSource, params XDocument[] documents)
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
            throw new InvalidOperationException("A required argument for MergeElementsArray was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to MergeElementsArray is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for MergeElementsArray.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for MergeElementsArray.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during MergeElementsArray.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before MergeElementsArray completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by MergeElementsArray.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation MergeElementsArray could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("MergeElementsArray could not complete the requested XML operation.", exception);
        }
    }
}