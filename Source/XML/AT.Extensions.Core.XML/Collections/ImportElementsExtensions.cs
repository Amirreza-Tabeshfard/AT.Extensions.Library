using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class ImportElementsExtensions
    {
    public static IEnumerable<XElement> ImportElements(this XDocument source)
        {
        return ImportElementsPrivate(source);
    }

    public static IEnumerable<XElement> ImportElements(this XElement source)
        {
        return ImportElementsPrivate(source);
    }

    public static IEnumerable<XElement> ImportElements(this XNode source)
        {
        return ImportElementsPrivate(source);
    }

    public static IEnumerable<XElement> ImportElements(this XContainer source)
        {
        return ImportElementsPrivate(source);
    }

    public static IEnumerable<XElement> ImportElements(this XmlDocument source)
        {
        return ImportElementsPrivate(source);
    }

    public static IEnumerable<XElement> ImportElements(this XmlElement source)
        {
        return ImportElementsPrivate(source);
    }

    public static IEnumerable<XElement> ImportElements(this XmlNode source)
        {
        return ImportElementsPrivate(source);
    }

    public static IEnumerable<XElement> ImportElements(this string source)
        {
        return ImportElementsPrivate(source);
    }

    public static IEnumerable<XElement> ImportElements(this StringBuilder source)
        {
        return ImportElementsPrivate(source);
    }

    public static IEnumerable<XElement> ImportElements(this char[] source)
        {
        return ImportElementsPrivate(source);
    }

    public static IEnumerable<XElement> ImportElements(this byte[] source)
        {
        return ImportElementsPrivate(source);
    }

    public static IEnumerable<XElement> ImportElements(this Stream source)
        {
        return ImportElementsPrivate(source);
    }

    public static IEnumerable<XElement> ImportElements(this MemoryStream source)
        {
        return ImportElementsPrivate(source);
    }

    public static IEnumerable<XElement> ImportElements(this TextReader source)
        {
        return ImportElementsPrivate(source);
    }

    public static IEnumerable<XElement> ImportElements(this FileInfo source)
        {
        return ImportElementsPrivate(source);
    }

    public static IEnumerable<XElement> ImportElements(this Uri source)
        {
        return ImportElementsPrivate(source);
    }

    public static IEnumerable<XElement> ImportElements(this HttpResponseMessage source)
        {
        return ImportElementsPrivate(source);
    }

    public static IEnumerable<XElement> ImportElements(this HttpContent source)
        {
        return ImportElementsPrivate(source);
    }

    public static IEnumerable<XElement> ImportElements(this DirectoryInfo source)
        {
        return ImportElementsPrivate(source);
    }

    public static IEnumerable<XElement> ImportElements(this JsonDocument source)
        {
        return ImportElementsPrivate(source);
    }

    public static IEnumerable<XElement> ImportElements(this object source)
        {
        return ImportElementsPrivate(source);
    }

    private static IEnumerable<XElement> ImportElementsPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for ImportElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ImportElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ImportElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ImportElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ImportElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ImportElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ImportElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ImportElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ImportElements could not complete the requested XML operation.", exception);
        }
    }
}