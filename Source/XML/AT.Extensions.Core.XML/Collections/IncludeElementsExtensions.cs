using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class IncludeElementsExtensions
    {
    public static IEnumerable<XElement> IncludeElements(this XDocument source)
        {
        return IncludeElementsPrivate(source);
    }

    public static IEnumerable<XElement> IncludeElements(this XElement source)
        {
        return IncludeElementsPrivate(source);
    }

    public static IEnumerable<XElement> IncludeElements(this XNode source)
        {
        return IncludeElementsPrivate(source);
    }

    public static IEnumerable<XElement> IncludeElements(this XContainer source)
        {
        return IncludeElementsPrivate(source);
    }

    public static IEnumerable<XElement> IncludeElements(this XmlDocument source)
        {
        return IncludeElementsPrivate(source);
    }

    public static IEnumerable<XElement> IncludeElements(this XmlElement source)
        {
        return IncludeElementsPrivate(source);
    }

    public static IEnumerable<XElement> IncludeElements(this XmlNode source)
        {
        return IncludeElementsPrivate(source);
    }

    public static IEnumerable<XElement> IncludeElements(this string source)
        {
        return IncludeElementsPrivate(source);
    }

    public static IEnumerable<XElement> IncludeElements(this StringBuilder source)
        {
        return IncludeElementsPrivate(source);
    }

    public static IEnumerable<XElement> IncludeElements(this char[] source)
        {
        return IncludeElementsPrivate(source);
    }

    public static IEnumerable<XElement> IncludeElements(this byte[] source)
        {
        return IncludeElementsPrivate(source);
    }

    public static IEnumerable<XElement> IncludeElements(this Stream source)
        {
        return IncludeElementsPrivate(source);
    }

    public static IEnumerable<XElement> IncludeElements(this MemoryStream source)
        {
        return IncludeElementsPrivate(source);
    }

    public static IEnumerable<XElement> IncludeElements(this TextReader source)
        {
        return IncludeElementsPrivate(source);
    }

    public static IEnumerable<XElement> IncludeElements(this FileInfo source)
        {
        return IncludeElementsPrivate(source);
    }

    public static IEnumerable<XElement> IncludeElements(this Uri source)
        {
        return IncludeElementsPrivate(source);
    }

    public static IEnumerable<XElement> IncludeElements(this HttpResponseMessage source)
        {
        return IncludeElementsPrivate(source);
    }

    public static IEnumerable<XElement> IncludeElements(this HttpContent source)
        {
        return IncludeElementsPrivate(source);
    }

    public static IEnumerable<XElement> IncludeElements(this DirectoryInfo source)
        {
        return IncludeElementsPrivate(source);
    }

    public static IEnumerable<XElement> IncludeElements(this JsonDocument source)
        {
        return IncludeElementsPrivate(source);
    }

    public static IEnumerable<XElement> IncludeElements(this object source)
        {
        return IncludeElementsPrivate(source);
    }

    private static IEnumerable<XElement> IncludeElementsPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for IncludeElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to IncludeElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for IncludeElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for IncludeElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during IncludeElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before IncludeElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by IncludeElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation IncludeElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("IncludeElements could not complete the requested XML operation.", exception);
        }
    }
}