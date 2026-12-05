using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class ZipElementsExtensions
    {
    public static IEnumerable<XElement> ZipElements(this XDocument source)
        {
        return ZipElementsPrivate(source);
    }

    public static IEnumerable<XElement> ZipElements(this XElement source)
        {
        return ZipElementsPrivate(source);
    }

    public static IEnumerable<XElement> ZipElements(this XNode source)
        {
        return ZipElementsPrivate(source);
    }

    public static IEnumerable<XElement> ZipElements(this XContainer source)
        {
        return ZipElementsPrivate(source);
    }

    public static IEnumerable<XElement> ZipElements(this XmlDocument source)
        {
        return ZipElementsPrivate(source);
    }

    public static IEnumerable<XElement> ZipElements(this XmlElement source)
        {
        return ZipElementsPrivate(source);
    }

    public static IEnumerable<XElement> ZipElements(this XmlNode source)
        {
        return ZipElementsPrivate(source);
    }

    public static IEnumerable<XElement> ZipElements(this string source)
        {
        return ZipElementsPrivate(source);
    }

    public static IEnumerable<XElement> ZipElements(this StringBuilder source)
        {
        return ZipElementsPrivate(source);
    }

    public static IEnumerable<XElement> ZipElements(this char[] source)
        {
        return ZipElementsPrivate(source);
    }

    public static IEnumerable<XElement> ZipElements(this byte[] source)
        {
        return ZipElementsPrivate(source);
    }

    public static IEnumerable<XElement> ZipElements(this Stream source)
        {
        return ZipElementsPrivate(source);
    }

    public static IEnumerable<XElement> ZipElements(this MemoryStream source)
        {
        return ZipElementsPrivate(source);
    }

    public static IEnumerable<XElement> ZipElements(this TextReader source)
        {
        return ZipElementsPrivate(source);
    }

    public static IEnumerable<XElement> ZipElements(this FileInfo source)
        {
        return ZipElementsPrivate(source);
    }

    public static IEnumerable<XElement> ZipElements(this Uri source)
        {
        return ZipElementsPrivate(source);
    }

    public static IEnumerable<XElement> ZipElements(this HttpResponseMessage source)
        {
        return ZipElementsPrivate(source);
    }

    public static IEnumerable<XElement> ZipElements(this HttpContent source)
        {
        return ZipElementsPrivate(source);
    }

    public static IEnumerable<XElement> ZipElements(this DirectoryInfo source)
        {
        return ZipElementsPrivate(source);
    }

    public static IEnumerable<XElement> ZipElements(this JsonDocument source)
        {
        return ZipElementsPrivate(source);
    }

    public static IEnumerable<XElement> ZipElements(this object source)
        {
        return ZipElementsPrivate(source);
    }

    private static IEnumerable<XElement> ZipElementsPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for ZipElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ZipElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ZipElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ZipElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ZipElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ZipElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ZipElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ZipElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ZipElements could not complete the requested XML operation.", exception);
        }
    }
}