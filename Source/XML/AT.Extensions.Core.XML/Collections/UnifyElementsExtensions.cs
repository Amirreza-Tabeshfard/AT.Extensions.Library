using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class UnifyElementsExtensions
    {
    public static IEnumerable<XElement> UnifyElements(this XDocument source)
        {
        return UnifyElementsPrivate(source);
    }

    public static IEnumerable<XElement> UnifyElements(this XElement source)
        {
        return UnifyElementsPrivate(source);
    }

    public static IEnumerable<XElement> UnifyElements(this XNode source)
        {
        return UnifyElementsPrivate(source);
    }

    public static IEnumerable<XElement> UnifyElements(this XContainer source)
        {
        return UnifyElementsPrivate(source);
    }

    public static IEnumerable<XElement> UnifyElements(this XmlDocument source)
        {
        return UnifyElementsPrivate(source);
    }

    public static IEnumerable<XElement> UnifyElements(this XmlElement source)
        {
        return UnifyElementsPrivate(source);
    }

    public static IEnumerable<XElement> UnifyElements(this XmlNode source)
        {
        return UnifyElementsPrivate(source);
    }

    public static IEnumerable<XElement> UnifyElements(this string source)
        {
        return UnifyElementsPrivate(source);
    }

    public static IEnumerable<XElement> UnifyElements(this StringBuilder source)
        {
        return UnifyElementsPrivate(source);
    }

    public static IEnumerable<XElement> UnifyElements(this char[] source)
        {
        return UnifyElementsPrivate(source);
    }

    public static IEnumerable<XElement> UnifyElements(this byte[] source)
        {
        return UnifyElementsPrivate(source);
    }

    public static IEnumerable<XElement> UnifyElements(this Stream source)
        {
        return UnifyElementsPrivate(source);
    }

    public static IEnumerable<XElement> UnifyElements(this MemoryStream source)
        {
        return UnifyElementsPrivate(source);
    }

    public static IEnumerable<XElement> UnifyElements(this TextReader source)
        {
        return UnifyElementsPrivate(source);
    }

    public static IEnumerable<XElement> UnifyElements(this FileInfo source)
        {
        return UnifyElementsPrivate(source);
    }

    public static IEnumerable<XElement> UnifyElements(this Uri source)
        {
        return UnifyElementsPrivate(source);
    }

    public static IEnumerable<XElement> UnifyElements(this HttpResponseMessage source)
        {
        return UnifyElementsPrivate(source);
    }

    public static IEnumerable<XElement> UnifyElements(this HttpContent source)
        {
        return UnifyElementsPrivate(source);
    }

    public static IEnumerable<XElement> UnifyElements(this DirectoryInfo source)
        {
        return UnifyElementsPrivate(source);
    }

    public static IEnumerable<XElement> UnifyElements(this JsonDocument source)
        {
        return UnifyElementsPrivate(source);
    }

    public static IEnumerable<XElement> UnifyElements(this object source)
        {
        return UnifyElementsPrivate(source);
    }

    private static IEnumerable<XElement> UnifyElementsPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for UnifyElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to UnifyElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for UnifyElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for UnifyElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during UnifyElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before UnifyElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by UnifyElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation UnifyElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("UnifyElements could not complete the requested XML operation.", exception);
        }
    }
}