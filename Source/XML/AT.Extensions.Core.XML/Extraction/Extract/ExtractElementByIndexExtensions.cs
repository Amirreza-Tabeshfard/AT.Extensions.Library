using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Extract;

public static class ExtractElementByIndexExtensions
    {
    public static XElement? ExtractElementByIndex(this XDocument source, int index)
        {
        return ExtractElementByIndexPrivate(source, index);
    }

    public static XElement? ExtractElementByIndex(this XElement source, int index)
        {
        return ExtractElementByIndexPrivate(source, index);
    }

    public static XElement? ExtractElementByIndex(this XNode source, int index)
        {
        return ExtractElementByIndexPrivate(source, index);
    }

    public static XElement? ExtractElementByIndex(this XContainer source, int index)
        {
        return ExtractElementByIndexPrivate(source, index);
    }

    public static XElement? ExtractElementByIndex(this XmlDocument source, int index)
        {
        return ExtractElementByIndexPrivate(source, index);
    }

    public static XElement? ExtractElementByIndex(this XmlElement source, int index)
        {
        return ExtractElementByIndexPrivate(source, index);
    }

    public static XElement? ExtractElementByIndex(this XmlNode source, int index)
        {
        return ExtractElementByIndexPrivate(source, index);
    }

    public static XElement? ExtractElementByIndex(this string source, int index)
        {
        return ExtractElementByIndexPrivate(source, index);
    }

    public static XElement? ExtractElementByIndex(this StringBuilder source, int index)
        {
        return ExtractElementByIndexPrivate(source, index);
    }

    public static XElement? ExtractElementByIndex(this char[] source, int index)
        {
        return ExtractElementByIndexPrivate(source, index);
    }

    public static XElement? ExtractElementByIndex(this byte[] source, int index)
        {
        return ExtractElementByIndexPrivate(source, index);
    }

    public static XElement? ExtractElementByIndex(this Stream source, int index)
        {
        return ExtractElementByIndexPrivate(source, index);
    }

    public static XElement? ExtractElementByIndex(this MemoryStream source, int index)
        {
        return ExtractElementByIndexPrivate(source, index);
    }

    public static XElement? ExtractElementByIndex(this TextReader source, int index)
        {
        return ExtractElementByIndexPrivate(source, index);
    }

    public static XElement? ExtractElementByIndex(this FileInfo source, int index)
        {
        return ExtractElementByIndexPrivate(source, index);
    }

    public static XElement? ExtractElementByIndex(this Uri source, int index)
        {
        return ExtractElementByIndexPrivate(source, index);
    }

    public static XElement? ExtractElementByIndex(this HttpResponseMessage source, int index)
        {
        return ExtractElementByIndexPrivate(source, index);
    }

    public static XElement? ExtractElementByIndex(this HttpContent source, int index)
        {
        return ExtractElementByIndexPrivate(source, index);
    }

    public static XElement? ExtractElementByIndex(this DirectoryInfo source, int index)
        {
        return ExtractElementByIndexPrivate(source, index);
    }

    public static XElement? ExtractElementByIndex(this JsonDocument source, int index)
        {
        return ExtractElementByIndexPrivate(source, index);
    }

    public static XElement? ExtractElementByIndex(this object source, int index)
        {
        return ExtractElementByIndexPrivate(source, index);
    }

    private static XElement? ExtractElementByIndexPrivate(object? __xmlSource, int index)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).Skip(index).Take(1).FirstOrDefault();

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ExtractElementByIndex was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ExtractElementByIndex is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ExtractElementByIndex.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ExtractElementByIndex.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ExtractElementByIndex.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ExtractElementByIndex completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ExtractElementByIndex.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ExtractElementByIndex could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ExtractElementByIndex could not complete the requested XML operation.", exception);
        }
    }
}