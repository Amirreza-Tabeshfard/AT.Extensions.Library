using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class StreamElementsExtensions
    {
    public static IEnumerable<XElement> StreamElements(this XDocument source)
        {
        return StreamElementsPrivate(source);
    }

    public static IEnumerable<XElement> StreamElements(this XElement source)
        {
        return StreamElementsPrivate(source);
    }

    public static IEnumerable<XElement> StreamElements(this XNode source)
        {
        return StreamElementsPrivate(source);
    }

    public static IEnumerable<XElement> StreamElements(this XContainer source)
        {
        return StreamElementsPrivate(source);
    }

    public static IEnumerable<XElement> StreamElements(this XmlDocument source)
        {
        return StreamElementsPrivate(source);
    }

    public static IEnumerable<XElement> StreamElements(this XmlElement source)
        {
        return StreamElementsPrivate(source);
    }

    public static IEnumerable<XElement> StreamElements(this XmlNode source)
        {
        return StreamElementsPrivate(source);
    }

    public static IEnumerable<XElement> StreamElements(this string source)
        {
        return StreamElementsPrivate(source);
    }

    public static IEnumerable<XElement> StreamElements(this StringBuilder source)
        {
        return StreamElementsPrivate(source);
    }

    public static IEnumerable<XElement> StreamElements(this char[] source)
        {
        return StreamElementsPrivate(source);
    }

    public static IEnumerable<XElement> StreamElements(this byte[] source)
        {
        return StreamElementsPrivate(source);
    }

    public static IEnumerable<XElement> StreamElements(this Stream source)
        {
        return StreamElementsPrivate(source);
    }

    public static IEnumerable<XElement> StreamElements(this MemoryStream source)
        {
        return StreamElementsPrivate(source);
    }

    public static IEnumerable<XElement> StreamElements(this TextReader source)
        {
        return StreamElementsPrivate(source);
    }

    public static IEnumerable<XElement> StreamElements(this FileInfo source)
        {
        return StreamElementsPrivate(source);
    }

    public static IEnumerable<XElement> StreamElements(this Uri source)
        {
        return StreamElementsPrivate(source);
    }

    public static IEnumerable<XElement> StreamElements(this HttpResponseMessage source)
        {
        return StreamElementsPrivate(source);
    }

    public static IEnumerable<XElement> StreamElements(this HttpContent source)
        {
        return StreamElementsPrivate(source);
    }

    public static IEnumerable<XElement> StreamElements(this DirectoryInfo source)
        {
        return StreamElementsPrivate(source);
    }

    public static IEnumerable<XElement> StreamElements(this JsonDocument source)
        {
        return StreamElementsPrivate(source);
    }

    public static IEnumerable<XElement> StreamElements(this object source)
        {
        return StreamElementsPrivate(source);
    }

    private static IEnumerable<XElement> StreamElementsPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for StreamElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to StreamElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for StreamElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for StreamElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during StreamElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before StreamElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by StreamElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation StreamElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("StreamElements could not complete the requested XML operation.", exception);
        }
    }
}