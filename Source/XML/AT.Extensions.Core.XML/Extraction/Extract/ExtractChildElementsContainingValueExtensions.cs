using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Extract;

public static class ExtractChildElementsContainingValueExtensions
    {
    public static IEnumerable<XElement> ExtractChildElementsContainingValue(this XDocument source, string value)
        {
        return ExtractChildElementsContainingValuePrivate(source, value);
    }

    public static IEnumerable<XElement> ExtractChildElementsContainingValue(this XElement source, string value)
        {
        return ExtractChildElementsContainingValuePrivate(source, value);
    }

    public static IEnumerable<XElement> ExtractChildElementsContainingValue(this XNode source, string value)
        {
        return ExtractChildElementsContainingValuePrivate(source, value);
    }

    public static IEnumerable<XElement> ExtractChildElementsContainingValue(this XContainer source, string value)
        {
        return ExtractChildElementsContainingValuePrivate(source, value);
    }

    public static IEnumerable<XElement> ExtractChildElementsContainingValue(this XmlDocument source, string value)
        {
        return ExtractChildElementsContainingValuePrivate(source, value);
    }

    public static IEnumerable<XElement> ExtractChildElementsContainingValue(this XmlElement source, string value)
        {
        return ExtractChildElementsContainingValuePrivate(source, value);
    }

    public static IEnumerable<XElement> ExtractChildElementsContainingValue(this XmlNode source, string value)
        {
        return ExtractChildElementsContainingValuePrivate(source, value);
    }

    public static IEnumerable<XElement> ExtractChildElementsContainingValue(this string source, string value)
        {
        return ExtractChildElementsContainingValuePrivate(source, value);
    }

    public static IEnumerable<XElement> ExtractChildElementsContainingValue(this StringBuilder source, string value)
        {
        return ExtractChildElementsContainingValuePrivate(source, value);
    }

    public static IEnumerable<XElement> ExtractChildElementsContainingValue(this char[] source, string value)
        {
        return ExtractChildElementsContainingValuePrivate(source, value);
    }

    public static IEnumerable<XElement> ExtractChildElementsContainingValue(this byte[] source, string value)
        {
        return ExtractChildElementsContainingValuePrivate(source, value);
    }

    public static IEnumerable<XElement> ExtractChildElementsContainingValue(this Stream source, string value)
        {
        return ExtractChildElementsContainingValuePrivate(source, value);
    }

    public static IEnumerable<XElement> ExtractChildElementsContainingValue(this MemoryStream source, string value)
        {
        return ExtractChildElementsContainingValuePrivate(source, value);
    }

    public static IEnumerable<XElement> ExtractChildElementsContainingValue(this TextReader source, string value)
        {
        return ExtractChildElementsContainingValuePrivate(source, value);
    }

    public static IEnumerable<XElement> ExtractChildElementsContainingValue(this FileInfo source, string value)
        {
        return ExtractChildElementsContainingValuePrivate(source, value);
    }

    public static IEnumerable<XElement> ExtractChildElementsContainingValue(this Uri source, string value)
        {
        return ExtractChildElementsContainingValuePrivate(source, value);
    }

    public static IEnumerable<XElement> ExtractChildElementsContainingValue(this HttpResponseMessage source, string value)
        {
        return ExtractChildElementsContainingValuePrivate(source, value);
    }

    public static IEnumerable<XElement> ExtractChildElementsContainingValue(this HttpContent source, string value)
        {
        return ExtractChildElementsContainingValuePrivate(source, value);
    }

    public static IEnumerable<XElement> ExtractChildElementsContainingValue(this DirectoryInfo source, string value)
        {
        return ExtractChildElementsContainingValuePrivate(source, value);
    }

    public static IEnumerable<XElement> ExtractChildElementsContainingValue(this JsonDocument source, string value)
        {
        return ExtractChildElementsContainingValuePrivate(source, value);
    }

    public static IEnumerable<XElement> ExtractChildElementsContainingValue(this object source, string value)
        {
        return ExtractChildElementsContainingValuePrivate(source, value);
    }

    private static IEnumerable<XElement> ExtractChildElementsContainingValuePrivate(object? __xmlSource, string value)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).Where(__LocalFunction0);

            Boolean __LocalFunction0(XElement e)
                {
            return e.Value.Contains(value, StringComparison.Ordinal);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ExtractChildElementsContainingValue was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ExtractChildElementsContainingValue is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ExtractChildElementsContainingValue.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ExtractChildElementsContainingValue.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ExtractChildElementsContainingValue.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ExtractChildElementsContainingValue completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ExtractChildElementsContainingValue.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ExtractChildElementsContainingValue could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ExtractChildElementsContainingValue could not complete the requested XML operation.", exception);
        }
    }
}