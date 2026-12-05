using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class ReverseElementsExtensions
    {
    public static IEnumerable<XElement> ReverseElements(this XDocument source)
        {
        return ReverseElementsPrivate(source);
    }

    public static IEnumerable<XElement> ReverseElements(this XElement source)
        {
        return ReverseElementsPrivate(source);
    }

    public static IEnumerable<XElement> ReverseElements(this XNode source)
        {
        return ReverseElementsPrivate(source);
    }

    public static IEnumerable<XElement> ReverseElements(this XContainer source)
        {
        return ReverseElementsPrivate(source);
    }

    public static IEnumerable<XElement> ReverseElements(this XmlDocument source)
        {
        return ReverseElementsPrivate(source);
    }

    public static IEnumerable<XElement> ReverseElements(this XmlElement source)
        {
        return ReverseElementsPrivate(source);
    }

    public static IEnumerable<XElement> ReverseElements(this XmlNode source)
        {
        return ReverseElementsPrivate(source);
    }

    public static IEnumerable<XElement> ReverseElements(this string source)
        {
        return ReverseElementsPrivate(source);
    }

    public static IEnumerable<XElement> ReverseElements(this StringBuilder source)
        {
        return ReverseElementsPrivate(source);
    }

    public static IEnumerable<XElement> ReverseElements(this char[] source)
        {
        return ReverseElementsPrivate(source);
    }

    public static IEnumerable<XElement> ReverseElements(this byte[] source)
        {
        return ReverseElementsPrivate(source);
    }

    public static IEnumerable<XElement> ReverseElements(this Stream source)
        {
        return ReverseElementsPrivate(source);
    }

    public static IEnumerable<XElement> ReverseElements(this MemoryStream source)
        {
        return ReverseElementsPrivate(source);
    }

    public static IEnumerable<XElement> ReverseElements(this TextReader source)
        {
        return ReverseElementsPrivate(source);
    }

    public static IEnumerable<XElement> ReverseElements(this FileInfo source)
        {
        return ReverseElementsPrivate(source);
    }

    public static IEnumerable<XElement> ReverseElements(this Uri source)
        {
        return ReverseElementsPrivate(source);
    }

    public static IEnumerable<XElement> ReverseElements(this HttpResponseMessage source)
        {
        return ReverseElementsPrivate(source);
    }

    public static IEnumerable<XElement> ReverseElements(this HttpContent source)
        {
        return ReverseElementsPrivate(source);
    }

    public static IEnumerable<XElement> ReverseElements(this DirectoryInfo source)
        {
        return ReverseElementsPrivate(source);
    }

    public static IEnumerable<XElement> ReverseElements(this JsonDocument source)
        {
        return ReverseElementsPrivate(source);
    }

    public static IEnumerable<XElement> ReverseElements(this object source)
        {
        return ReverseElementsPrivate(source);
    }

    private static IEnumerable<XElement> ReverseElementsPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).Reverse();

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ReverseElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ReverseElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ReverseElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ReverseElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ReverseElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ReverseElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ReverseElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ReverseElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ReverseElements could not complete the requested XML operation.", exception);
        }
    }
}