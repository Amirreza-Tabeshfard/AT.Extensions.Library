using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class ConcatElementsExtensions
    {
    public static IEnumerable<XElement> ConcatElements(this XDocument source)
        {
        return ConcatElementsPrivate(source);
    }

    public static IEnumerable<XElement> ConcatElements(this XElement source)
        {
        return ConcatElementsPrivate(source);
    }

    public static IEnumerable<XElement> ConcatElements(this XNode source)
        {
        return ConcatElementsPrivate(source);
    }

    public static IEnumerable<XElement> ConcatElements(this XContainer source)
        {
        return ConcatElementsPrivate(source);
    }

    public static IEnumerable<XElement> ConcatElements(this XmlDocument source)
        {
        return ConcatElementsPrivate(source);
    }

    public static IEnumerable<XElement> ConcatElements(this XmlElement source)
        {
        return ConcatElementsPrivate(source);
    }

    public static IEnumerable<XElement> ConcatElements(this XmlNode source)
        {
        return ConcatElementsPrivate(source);
    }

    public static IEnumerable<XElement> ConcatElements(this string source)
        {
        return ConcatElementsPrivate(source);
    }

    public static IEnumerable<XElement> ConcatElements(this StringBuilder source)
        {
        return ConcatElementsPrivate(source);
    }

    public static IEnumerable<XElement> ConcatElements(this char[] source)
        {
        return ConcatElementsPrivate(source);
    }

    public static IEnumerable<XElement> ConcatElements(this byte[] source)
        {
        return ConcatElementsPrivate(source);
    }

    public static IEnumerable<XElement> ConcatElements(this Stream source)
        {
        return ConcatElementsPrivate(source);
    }

    public static IEnumerable<XElement> ConcatElements(this MemoryStream source)
        {
        return ConcatElementsPrivate(source);
    }

    public static IEnumerable<XElement> ConcatElements(this TextReader source)
        {
        return ConcatElementsPrivate(source);
    }

    public static IEnumerable<XElement> ConcatElements(this FileInfo source)
        {
        return ConcatElementsPrivate(source);
    }

    public static IEnumerable<XElement> ConcatElements(this Uri source)
        {
        return ConcatElementsPrivate(source);
    }

    public static IEnumerable<XElement> ConcatElements(this HttpResponseMessage source)
        {
        return ConcatElementsPrivate(source);
    }

    public static IEnumerable<XElement> ConcatElements(this HttpContent source)
        {
        return ConcatElementsPrivate(source);
    }

    public static IEnumerable<XElement> ConcatElements(this DirectoryInfo source)
        {
        return ConcatElementsPrivate(source);
    }

    public static IEnumerable<XElement> ConcatElements(this JsonDocument source)
        {
        return ConcatElementsPrivate(source);
    }

    public static IEnumerable<XElement> ConcatElements(this object source)
        {
        return ConcatElementsPrivate(source);
    }

    private static IEnumerable<XElement> ConcatElementsPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for ConcatElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ConcatElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ConcatElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ConcatElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ConcatElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ConcatElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ConcatElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ConcatElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ConcatElements could not complete the requested XML operation.", exception);
        }
    }
}