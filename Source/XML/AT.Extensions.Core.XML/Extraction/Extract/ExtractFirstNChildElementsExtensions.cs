using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Extract;

public static class ExtractFirstNChildElementsExtensions
    {
    public static IEnumerable<XElement> ExtractFirstNChildElements(this XDocument source, int count)
        {
        return ExtractFirstNChildElementsPrivate(source, count);
    }

    public static IEnumerable<XElement> ExtractFirstNChildElements(this XElement source, int count)
        {
        return ExtractFirstNChildElementsPrivate(source, count);
    }

    public static IEnumerable<XElement> ExtractFirstNChildElements(this XNode source, int count)
        {
        return ExtractFirstNChildElementsPrivate(source, count);
    }

    public static IEnumerable<XElement> ExtractFirstNChildElements(this XContainer source, int count)
        {
        return ExtractFirstNChildElementsPrivate(source, count);
    }

    public static IEnumerable<XElement> ExtractFirstNChildElements(this XmlDocument source, int count)
        {
        return ExtractFirstNChildElementsPrivate(source, count);
    }

    public static IEnumerable<XElement> ExtractFirstNChildElements(this XmlElement source, int count)
        {
        return ExtractFirstNChildElementsPrivate(source, count);
    }

    public static IEnumerable<XElement> ExtractFirstNChildElements(this XmlNode source, int count)
        {
        return ExtractFirstNChildElementsPrivate(source, count);
    }

    public static IEnumerable<XElement> ExtractFirstNChildElements(this string source, int count)
        {
        return ExtractFirstNChildElementsPrivate(source, count);
    }

    public static IEnumerable<XElement> ExtractFirstNChildElements(this StringBuilder source, int count)
        {
        return ExtractFirstNChildElementsPrivate(source, count);
    }

    public static IEnumerable<XElement> ExtractFirstNChildElements(this char[] source, int count)
        {
        return ExtractFirstNChildElementsPrivate(source, count);
    }

    public static IEnumerable<XElement> ExtractFirstNChildElements(this byte[] source, int count)
        {
        return ExtractFirstNChildElementsPrivate(source, count);
    }

    public static IEnumerable<XElement> ExtractFirstNChildElements(this Stream source, int count)
        {
        return ExtractFirstNChildElementsPrivate(source, count);
    }

    public static IEnumerable<XElement> ExtractFirstNChildElements(this MemoryStream source, int count)
        {
        return ExtractFirstNChildElementsPrivate(source, count);
    }

    public static IEnumerable<XElement> ExtractFirstNChildElements(this TextReader source, int count)
        {
        return ExtractFirstNChildElementsPrivate(source, count);
    }

    public static IEnumerable<XElement> ExtractFirstNChildElements(this FileInfo source, int count)
        {
        return ExtractFirstNChildElementsPrivate(source, count);
    }

    public static IEnumerable<XElement> ExtractFirstNChildElements(this Uri source, int count)
        {
        return ExtractFirstNChildElementsPrivate(source, count);
    }

    public static IEnumerable<XElement> ExtractFirstNChildElements(this HttpResponseMessage source, int count)
        {
        return ExtractFirstNChildElementsPrivate(source, count);
    }

    public static IEnumerable<XElement> ExtractFirstNChildElements(this HttpContent source, int count)
        {
        return ExtractFirstNChildElementsPrivate(source, count);
    }

    public static IEnumerable<XElement> ExtractFirstNChildElements(this DirectoryInfo source, int count)
        {
        return ExtractFirstNChildElementsPrivate(source, count);
    }

    public static IEnumerable<XElement> ExtractFirstNChildElements(this JsonDocument source, int count)
        {
        return ExtractFirstNChildElementsPrivate(source, count);
    }

    public static IEnumerable<XElement> ExtractFirstNChildElements(this object source, int count)
        {
        return ExtractFirstNChildElementsPrivate(source, count);
    }

    private static IEnumerable<XElement> ExtractFirstNChildElementsPrivate(object? __xmlSource, int count)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).Take(count);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ExtractFirstNChildElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ExtractFirstNChildElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ExtractFirstNChildElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ExtractFirstNChildElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ExtractFirstNChildElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ExtractFirstNChildElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ExtractFirstNChildElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ExtractFirstNChildElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ExtractFirstNChildElements could not complete the requested XML operation.", exception);
        }
    }
}