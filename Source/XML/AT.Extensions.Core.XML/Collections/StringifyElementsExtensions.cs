using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class StringifyElementsExtensions
    {
    public static IEnumerable<XElement> StringifyElements(this XDocument source)
        {
        return StringifyElementsPrivate(source);
    }

    public static IEnumerable<XElement> StringifyElements(this XElement source)
        {
        return StringifyElementsPrivate(source);
    }

    public static IEnumerable<XElement> StringifyElements(this XNode source)
        {
        return StringifyElementsPrivate(source);
    }

    public static IEnumerable<XElement> StringifyElements(this XContainer source)
        {
        return StringifyElementsPrivate(source);
    }

    public static IEnumerable<XElement> StringifyElements(this XmlDocument source)
        {
        return StringifyElementsPrivate(source);
    }

    public static IEnumerable<XElement> StringifyElements(this XmlElement source)
        {
        return StringifyElementsPrivate(source);
    }

    public static IEnumerable<XElement> StringifyElements(this XmlNode source)
        {
        return StringifyElementsPrivate(source);
    }

    public static IEnumerable<XElement> StringifyElements(this string source)
        {
        return StringifyElementsPrivate(source);
    }

    public static IEnumerable<XElement> StringifyElements(this StringBuilder source)
        {
        return StringifyElementsPrivate(source);
    }

    public static IEnumerable<XElement> StringifyElements(this char[] source)
        {
        return StringifyElementsPrivate(source);
    }

    public static IEnumerable<XElement> StringifyElements(this byte[] source)
        {
        return StringifyElementsPrivate(source);
    }

    public static IEnumerable<XElement> StringifyElements(this Stream source)
        {
        return StringifyElementsPrivate(source);
    }

    public static IEnumerable<XElement> StringifyElements(this MemoryStream source)
        {
        return StringifyElementsPrivate(source);
    }

    public static IEnumerable<XElement> StringifyElements(this TextReader source)
        {
        return StringifyElementsPrivate(source);
    }

    public static IEnumerable<XElement> StringifyElements(this FileInfo source)
        {
        return StringifyElementsPrivate(source);
    }

    public static IEnumerable<XElement> StringifyElements(this Uri source)
        {
        return StringifyElementsPrivate(source);
    }

    public static IEnumerable<XElement> StringifyElements(this HttpResponseMessage source)
        {
        return StringifyElementsPrivate(source);
    }

    public static IEnumerable<XElement> StringifyElements(this HttpContent source)
        {
        return StringifyElementsPrivate(source);
    }

    public static IEnumerable<XElement> StringifyElements(this DirectoryInfo source)
        {
        return StringifyElementsPrivate(source);
    }

    public static IEnumerable<XElement> StringifyElements(this JsonDocument source)
        {
        return StringifyElementsPrivate(source);
    }

    public static IEnumerable<XElement> StringifyElements(this object source)
        {
        return StringifyElementsPrivate(source);
    }

    private static IEnumerable<XElement> StringifyElementsPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for StringifyElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to StringifyElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for StringifyElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for StringifyElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during StringifyElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before StringifyElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by StringifyElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation StringifyElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("StringifyElements could not complete the requested XML operation.", exception);
        }
    }
}