using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class GetCollectionFromXDocumentExtensions
    {
    public static IEnumerable<XElement> GetCollectionFromXDocument(this XDocument source)
        {
        return GetCollectionFromXDocumentPrivate(source);
    }

    public static IEnumerable<XElement> GetCollectionFromXDocument(this XElement source)
        {
        return GetCollectionFromXDocumentPrivate(source);
    }

    public static IEnumerable<XElement> GetCollectionFromXDocument(this XNode source)
        {
        return GetCollectionFromXDocumentPrivate(source);
    }

    public static IEnumerable<XElement> GetCollectionFromXDocument(this XContainer source)
        {
        return GetCollectionFromXDocumentPrivate(source);
    }

    public static IEnumerable<XElement> GetCollectionFromXDocument(this XmlDocument source)
        {
        return GetCollectionFromXDocumentPrivate(source);
    }

    public static IEnumerable<XElement> GetCollectionFromXDocument(this XmlElement source)
        {
        return GetCollectionFromXDocumentPrivate(source);
    }

    public static IEnumerable<XElement> GetCollectionFromXDocument(this XmlNode source)
        {
        return GetCollectionFromXDocumentPrivate(source);
    }

    public static IEnumerable<XElement> GetCollectionFromXDocument(this string source)
        {
        return GetCollectionFromXDocumentPrivate(source);
    }

    public static IEnumerable<XElement> GetCollectionFromXDocument(this StringBuilder source)
        {
        return GetCollectionFromXDocumentPrivate(source);
    }

    public static IEnumerable<XElement> GetCollectionFromXDocument(this char[] source)
        {
        return GetCollectionFromXDocumentPrivate(source);
    }

    public static IEnumerable<XElement> GetCollectionFromXDocument(this byte[] source)
        {
        return GetCollectionFromXDocumentPrivate(source);
    }

    public static IEnumerable<XElement> GetCollectionFromXDocument(this Stream source)
        {
        return GetCollectionFromXDocumentPrivate(source);
    }

    public static IEnumerable<XElement> GetCollectionFromXDocument(this MemoryStream source)
        {
        return GetCollectionFromXDocumentPrivate(source);
    }

    public static IEnumerable<XElement> GetCollectionFromXDocument(this TextReader source)
        {
        return GetCollectionFromXDocumentPrivate(source);
    }

    public static IEnumerable<XElement> GetCollectionFromXDocument(this FileInfo source)
        {
        return GetCollectionFromXDocumentPrivate(source);
    }

    public static IEnumerable<XElement> GetCollectionFromXDocument(this Uri source)
        {
        return GetCollectionFromXDocumentPrivate(source);
    }

    public static IEnumerable<XElement> GetCollectionFromXDocument(this HttpResponseMessage source)
        {
        return GetCollectionFromXDocumentPrivate(source);
    }

    public static IEnumerable<XElement> GetCollectionFromXDocument(this HttpContent source)
        {
        return GetCollectionFromXDocumentPrivate(source);
    }

    public static IEnumerable<XElement> GetCollectionFromXDocument(this DirectoryInfo source)
        {
        return GetCollectionFromXDocumentPrivate(source);
    }

    public static IEnumerable<XElement> GetCollectionFromXDocument(this JsonDocument source)
        {
        return GetCollectionFromXDocumentPrivate(source);
    }

    public static IEnumerable<XElement> GetCollectionFromXDocument(this object source)
        {
        return GetCollectionFromXDocumentPrivate(source);
    }

    private static IEnumerable<XElement> GetCollectionFromXDocumentPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for GetCollectionFromXDocument was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GetCollectionFromXDocument is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GetCollectionFromXDocument.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GetCollectionFromXDocument.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GetCollectionFromXDocument.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GetCollectionFromXDocument completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GetCollectionFromXDocument.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GetCollectionFromXDocument could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GetCollectionFromXDocument could not complete the requested XML operation.", exception);
        }
    }
}