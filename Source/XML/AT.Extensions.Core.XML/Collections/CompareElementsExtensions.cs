using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class CompareElementsExtensions
    {
    public static IEnumerable<XElement> CompareElements(this XDocument source)
        {
        return CompareElementsPrivate(source);
    }

    public static IEnumerable<XElement> CompareElements(this XElement source)
        {
        return CompareElementsPrivate(source);
    }

    public static IEnumerable<XElement> CompareElements(this XNode source)
        {
        return CompareElementsPrivate(source);
    }

    public static IEnumerable<XElement> CompareElements(this XContainer source)
        {
        return CompareElementsPrivate(source);
    }

    public static IEnumerable<XElement> CompareElements(this XmlDocument source)
        {
        return CompareElementsPrivate(source);
    }

    public static IEnumerable<XElement> CompareElements(this XmlElement source)
        {
        return CompareElementsPrivate(source);
    }

    public static IEnumerable<XElement> CompareElements(this XmlNode source)
        {
        return CompareElementsPrivate(source);
    }

    public static IEnumerable<XElement> CompareElements(this string source)
        {
        return CompareElementsPrivate(source);
    }

    public static IEnumerable<XElement> CompareElements(this StringBuilder source)
        {
        return CompareElementsPrivate(source);
    }

    public static IEnumerable<XElement> CompareElements(this char[] source)
        {
        return CompareElementsPrivate(source);
    }

    public static IEnumerable<XElement> CompareElements(this byte[] source)
        {
        return CompareElementsPrivate(source);
    }

    public static IEnumerable<XElement> CompareElements(this Stream source)
        {
        return CompareElementsPrivate(source);
    }

    public static IEnumerable<XElement> CompareElements(this MemoryStream source)
        {
        return CompareElementsPrivate(source);
    }

    public static IEnumerable<XElement> CompareElements(this TextReader source)
        {
        return CompareElementsPrivate(source);
    }

    public static IEnumerable<XElement> CompareElements(this FileInfo source)
        {
        return CompareElementsPrivate(source);
    }

    public static IEnumerable<XElement> CompareElements(this Uri source)
        {
        return CompareElementsPrivate(source);
    }

    public static IEnumerable<XElement> CompareElements(this HttpResponseMessage source)
        {
        return CompareElementsPrivate(source);
    }

    public static IEnumerable<XElement> CompareElements(this HttpContent source)
        {
        return CompareElementsPrivate(source);
    }

    public static IEnumerable<XElement> CompareElements(this DirectoryInfo source)
        {
        return CompareElementsPrivate(source);
    }

    public static IEnumerable<XElement> CompareElements(this JsonDocument source)
        {
        return CompareElementsPrivate(source);
    }

    public static IEnumerable<XElement> CompareElements(this object source)
        {
        return CompareElementsPrivate(source);
    }

    private static IEnumerable<XElement> CompareElementsPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for CompareElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to CompareElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for CompareElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for CompareElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during CompareElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before CompareElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by CompareElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation CompareElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("CompareElements could not complete the requested XML operation.", exception);
        }
    }
}