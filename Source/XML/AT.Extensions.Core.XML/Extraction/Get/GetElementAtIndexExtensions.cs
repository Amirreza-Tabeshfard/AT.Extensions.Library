using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Get;

public static class GetElementAtIndexExtensions
    {
    public static XElement? GetElementAtIndex(this XDocument source, int index)
        {
        return GetElementAtIndexPrivate(source, index);
    }

    public static XElement? GetElementAtIndex(this XElement source, int index)
        {
        return GetElementAtIndexPrivate(source, index);
    }

    public static XElement? GetElementAtIndex(this XNode source, int index)
        {
        return GetElementAtIndexPrivate(source, index);
    }

    public static XElement? GetElementAtIndex(this XContainer source, int index)
        {
        return GetElementAtIndexPrivate(source, index);
    }

    public static XElement? GetElementAtIndex(this XmlDocument source, int index)
        {
        return GetElementAtIndexPrivate(source, index);
    }

    public static XElement? GetElementAtIndex(this XmlElement source, int index)
        {
        return GetElementAtIndexPrivate(source, index);
    }

    public static XElement? GetElementAtIndex(this XmlNode source, int index)
        {
        return GetElementAtIndexPrivate(source, index);
    }

    public static XElement? GetElementAtIndex(this string source, int index)
        {
        return GetElementAtIndexPrivate(source, index);
    }

    public static XElement? GetElementAtIndex(this StringBuilder source, int index)
        {
        return GetElementAtIndexPrivate(source, index);
    }

    public static XElement? GetElementAtIndex(this char[] source, int index)
        {
        return GetElementAtIndexPrivate(source, index);
    }

    public static XElement? GetElementAtIndex(this byte[] source, int index)
        {
        return GetElementAtIndexPrivate(source, index);
    }

    public static XElement? GetElementAtIndex(this Stream source, int index)
        {
        return GetElementAtIndexPrivate(source, index);
    }

    public static XElement? GetElementAtIndex(this MemoryStream source, int index)
        {
        return GetElementAtIndexPrivate(source, index);
    }

    public static XElement? GetElementAtIndex(this TextReader source, int index)
        {
        return GetElementAtIndexPrivate(source, index);
    }

    public static XElement? GetElementAtIndex(this FileInfo source, int index)
        {
        return GetElementAtIndexPrivate(source, index);
    }

    public static XElement? GetElementAtIndex(this Uri source, int index)
        {
        return GetElementAtIndexPrivate(source, index);
    }

    public static XElement? GetElementAtIndex(this HttpResponseMessage source, int index)
        {
        return GetElementAtIndexPrivate(source, index);
    }

    public static XElement? GetElementAtIndex(this HttpContent source, int index)
        {
        return GetElementAtIndexPrivate(source, index);
    }

    public static XElement? GetElementAtIndex(this DirectoryInfo source, int index)
        {
        return GetElementAtIndexPrivate(source, index);
    }

    public static XElement? GetElementAtIndex(this JsonDocument source, int index)
        {
        return GetElementAtIndexPrivate(source, index);
    }

    public static XElement? GetElementAtIndex(this object source, int index)
        {
        return GetElementAtIndexPrivate(source, index);
    }

    private static XElement? GetElementAtIndexPrivate(object? __xmlSource, int index)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); return index < 0 ? null : XmlExtensionRuntime.AllElements(source).ElementAtOrDefault(index);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for GetElementAtIndex was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GetElementAtIndex is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GetElementAtIndex.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GetElementAtIndex.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GetElementAtIndex.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GetElementAtIndex completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GetElementAtIndex.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GetElementAtIndex could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GetElementAtIndex could not complete the requested XML operation.", exception);
        }
    }
}