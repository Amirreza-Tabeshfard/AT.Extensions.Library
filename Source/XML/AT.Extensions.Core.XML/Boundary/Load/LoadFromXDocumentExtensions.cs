using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromXDocumentExtensions
    {
    public static XDocument LoadFromXDocument(this object source)
        {
        return LoadFromXDocumentPrivate(source);
    }

    public static XDocument LoadFromXDocument(this XDocument source)
        {
        return LoadFromXDocumentPrivate(source);
    }

    public static XDocument LoadFromXDocument(this XElement source)
        {
        return LoadFromXDocumentPrivate(source);
    }

    public static XDocument LoadFromXDocument(this XNode source)
        {
        return LoadFromXDocumentPrivate(source);
    }

    public static XDocument LoadFromXDocument(this XContainer source)
        {
        return LoadFromXDocumentPrivate(source);
    }

    public static XDocument LoadFromXDocument(this XmlDocument source)
        {
        return LoadFromXDocumentPrivate(source);
    }

    public static XDocument LoadFromXDocument(this XmlElement source)
        {
        return LoadFromXDocumentPrivate(source);
    }

    public static XDocument LoadFromXDocument(this XmlNode source)
        {
        return LoadFromXDocumentPrivate(source);
    }

    public static XDocument LoadFromXDocument(this string source)
        {
        return LoadFromXDocumentPrivate(source);
    }

    public static XDocument LoadFromXDocument(this StringBuilder source)
        {
        return LoadFromXDocumentPrivate(source);
    }

    public static XDocument LoadFromXDocument(this char[] source)
        {
        return LoadFromXDocumentPrivate(source);
    }

    public static XDocument LoadFromXDocument(this byte[] source)
        {
        return LoadFromXDocumentPrivate(source);
    }

    public static XDocument LoadFromXDocument(this Stream source)
        {
        return LoadFromXDocumentPrivate(source);
    }

    public static XDocument LoadFromXDocument(this MemoryStream source)
        {
        return LoadFromXDocumentPrivate(source);
    }

    public static XDocument LoadFromXDocument(this TextReader source)
        {
        return LoadFromXDocumentPrivate(source);
    }

    public static XDocument LoadFromXDocument(this FileInfo source)
        {
        return LoadFromXDocumentPrivate(source);
    }

    public static XDocument LoadFromXDocument(this DirectoryInfo source)
        {
        return LoadFromXDocumentPrivate(source);
    }

    public static XDocument LoadFromXDocument(this Uri source)
        {
        return LoadFromXDocumentPrivate(source);
    }

    public static XDocument LoadFromXDocument(this HttpResponseMessage source)
        {
        return LoadFromXDocumentPrivate(source);
    }

    public static XDocument LoadFromXDocument(this HttpContent source)
        {
        return LoadFromXDocumentPrivate(source);
    }

    public static XDocument LoadFromXDocument(this JsonDocument source)
        {
        return LoadFromXDocumentPrivate(source);
    }

    public static XDocument LoadFromXDocument(this IEnumerable<XElement> source)
        {
        return LoadFromXDocumentPrivate(source);
    }

    private static XDocument LoadFromXDocumentPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.ToDocument(source);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for LoadFromXDocument was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromXDocument is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromXDocument.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromXDocument.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromXDocument.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromXDocument completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromXDocument.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromXDocument could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromXDocument could not complete the requested XML operation.", exception);
        }
    }
}