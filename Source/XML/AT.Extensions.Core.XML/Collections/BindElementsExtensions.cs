using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class BindElementsExtensions
    {
    public static IEnumerable<XElement> BindElements(this XDocument source)
        {
        return BindElementsPrivate(source);
    }

    public static IEnumerable<XElement> BindElements(this XElement source)
        {
        return BindElementsPrivate(source);
    }

    public static IEnumerable<XElement> BindElements(this XNode source)
        {
        return BindElementsPrivate(source);
    }

    public static IEnumerable<XElement> BindElements(this XContainer source)
        {
        return BindElementsPrivate(source);
    }

    public static IEnumerable<XElement> BindElements(this XmlDocument source)
        {
        return BindElementsPrivate(source);
    }

    public static IEnumerable<XElement> BindElements(this XmlElement source)
        {
        return BindElementsPrivate(source);
    }

    public static IEnumerable<XElement> BindElements(this XmlNode source)
        {
        return BindElementsPrivate(source);
    }

    public static IEnumerable<XElement> BindElements(this string source)
        {
        return BindElementsPrivate(source);
    }

    public static IEnumerable<XElement> BindElements(this StringBuilder source)
        {
        return BindElementsPrivate(source);
    }

    public static IEnumerable<XElement> BindElements(this char[] source)
        {
        return BindElementsPrivate(source);
    }

    public static IEnumerable<XElement> BindElements(this byte[] source)
        {
        return BindElementsPrivate(source);
    }

    public static IEnumerable<XElement> BindElements(this Stream source)
        {
        return BindElementsPrivate(source);
    }

    public static IEnumerable<XElement> BindElements(this MemoryStream source)
        {
        return BindElementsPrivate(source);
    }

    public static IEnumerable<XElement> BindElements(this TextReader source)
        {
        return BindElementsPrivate(source);
    }

    public static IEnumerable<XElement> BindElements(this FileInfo source)
        {
        return BindElementsPrivate(source);
    }

    public static IEnumerable<XElement> BindElements(this Uri source)
        {
        return BindElementsPrivate(source);
    }

    public static IEnumerable<XElement> BindElements(this HttpResponseMessage source)
        {
        return BindElementsPrivate(source);
    }

    public static IEnumerable<XElement> BindElements(this HttpContent source)
        {
        return BindElementsPrivate(source);
    }

    public static IEnumerable<XElement> BindElements(this DirectoryInfo source)
        {
        return BindElementsPrivate(source);
    }

    public static IEnumerable<XElement> BindElements(this JsonDocument source)
        {
        return BindElementsPrivate(source);
    }

    public static IEnumerable<XElement> BindElements(this object source)
        {
        return BindElementsPrivate(source);
    }

    private static IEnumerable<XElement> BindElementsPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for BindElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to BindElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for BindElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for BindElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during BindElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before BindElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by BindElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation BindElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("BindElements could not complete the requested XML operation.", exception);
        }
    }
}