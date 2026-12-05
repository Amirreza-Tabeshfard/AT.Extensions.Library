using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Get;

public static class GetChildElementByIndexExtensions
    {
    public static XElement? GetChildElementByIndex(this XDocument source, int index)
        {
        return GetChildElementByIndexPrivate(source, index);
    }

    public static XElement? GetChildElementByIndex(this XElement source, int index)
        {
        return GetChildElementByIndexPrivate(source, index);
    }

    public static XElement? GetChildElementByIndex(this XNode source, int index)
        {
        return GetChildElementByIndexPrivate(source, index);
    }

    public static XElement? GetChildElementByIndex(this XContainer source, int index)
        {
        return GetChildElementByIndexPrivate(source, index);
    }

    public static XElement? GetChildElementByIndex(this XmlDocument source, int index)
        {
        return GetChildElementByIndexPrivate(source, index);
    }

    public static XElement? GetChildElementByIndex(this XmlElement source, int index)
        {
        return GetChildElementByIndexPrivate(source, index);
    }

    public static XElement? GetChildElementByIndex(this XmlNode source, int index)
        {
        return GetChildElementByIndexPrivate(source, index);
    }

    public static XElement? GetChildElementByIndex(this string source, int index)
        {
        return GetChildElementByIndexPrivate(source, index);
    }

    public static XElement? GetChildElementByIndex(this StringBuilder source, int index)
        {
        return GetChildElementByIndexPrivate(source, index);
    }

    public static XElement? GetChildElementByIndex(this char[] source, int index)
        {
        return GetChildElementByIndexPrivate(source, index);
    }

    public static XElement? GetChildElementByIndex(this byte[] source, int index)
        {
        return GetChildElementByIndexPrivate(source, index);
    }

    public static XElement? GetChildElementByIndex(this Stream source, int index)
        {
        return GetChildElementByIndexPrivate(source, index);
    }

    public static XElement? GetChildElementByIndex(this MemoryStream source, int index)
        {
        return GetChildElementByIndexPrivate(source, index);
    }

    public static XElement? GetChildElementByIndex(this TextReader source, int index)
        {
        return GetChildElementByIndexPrivate(source, index);
    }

    public static XElement? GetChildElementByIndex(this FileInfo source, int index)
        {
        return GetChildElementByIndexPrivate(source, index);
    }

    public static XElement? GetChildElementByIndex(this Uri source, int index)
        {
        return GetChildElementByIndexPrivate(source, index);
    }

    public static XElement? GetChildElementByIndex(this HttpResponseMessage source, int index)
        {
        return GetChildElementByIndexPrivate(source, index);
    }

    public static XElement? GetChildElementByIndex(this HttpContent source, int index)
        {
        return GetChildElementByIndexPrivate(source, index);
    }

    public static XElement? GetChildElementByIndex(this DirectoryInfo source, int index)
        {
        return GetChildElementByIndexPrivate(source, index);
    }

    public static XElement? GetChildElementByIndex(this JsonDocument source, int index)
        {
        return GetChildElementByIndexPrivate(source, index);
    }

    public static XElement? GetChildElementByIndex(this object source, int index)
        {
        return GetChildElementByIndexPrivate(source, index);
    }

    private static XElement? GetChildElementByIndexPrivate(object? __xmlSource, int index)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); if (index < 0) return null; return source.Elements().ElementAtOrDefault(index);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for GetChildElementByIndex was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GetChildElementByIndex is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GetChildElementByIndex.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GetChildElementByIndex.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GetChildElementByIndex.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GetChildElementByIndex completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GetChildElementByIndex.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GetChildElementByIndex could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GetChildElementByIndex could not complete the requested XML operation.", exception);
        }
    }
}