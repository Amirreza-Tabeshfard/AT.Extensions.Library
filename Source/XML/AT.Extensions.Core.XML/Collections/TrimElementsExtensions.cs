using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class TrimElementsExtensions
    {
    public static IEnumerable<XElement> TrimElements(this XDocument source)
        {
        return TrimElementsPrivate(source);
    }

    public static IEnumerable<XElement> TrimElements(this XElement source)
        {
        return TrimElementsPrivate(source);
    }

    public static IEnumerable<XElement> TrimElements(this XNode source)
        {
        return TrimElementsPrivate(source);
    }

    public static IEnumerable<XElement> TrimElements(this XContainer source)
        {
        return TrimElementsPrivate(source);
    }

    public static IEnumerable<XElement> TrimElements(this XmlDocument source)
        {
        return TrimElementsPrivate(source);
    }

    public static IEnumerable<XElement> TrimElements(this XmlElement source)
        {
        return TrimElementsPrivate(source);
    }

    public static IEnumerable<XElement> TrimElements(this XmlNode source)
        {
        return TrimElementsPrivate(source);
    }

    public static IEnumerable<XElement> TrimElements(this string source)
        {
        return TrimElementsPrivate(source);
    }

    public static IEnumerable<XElement> TrimElements(this StringBuilder source)
        {
        return TrimElementsPrivate(source);
    }

    public static IEnumerable<XElement> TrimElements(this char[] source)
        {
        return TrimElementsPrivate(source);
    }

    public static IEnumerable<XElement> TrimElements(this byte[] source)
        {
        return TrimElementsPrivate(source);
    }

    public static IEnumerable<XElement> TrimElements(this Stream source)
        {
        return TrimElementsPrivate(source);
    }

    public static IEnumerable<XElement> TrimElements(this MemoryStream source)
        {
        return TrimElementsPrivate(source);
    }

    public static IEnumerable<XElement> TrimElements(this TextReader source)
        {
        return TrimElementsPrivate(source);
    }

    public static IEnumerable<XElement> TrimElements(this FileInfo source)
        {
        return TrimElementsPrivate(source);
    }

    public static IEnumerable<XElement> TrimElements(this Uri source)
        {
        return TrimElementsPrivate(source);
    }

    public static IEnumerable<XElement> TrimElements(this HttpResponseMessage source)
        {
        return TrimElementsPrivate(source);
    }

    public static IEnumerable<XElement> TrimElements(this HttpContent source)
        {
        return TrimElementsPrivate(source);
    }

    public static IEnumerable<XElement> TrimElements(this DirectoryInfo source)
        {
        return TrimElementsPrivate(source);
    }

    public static IEnumerable<XElement> TrimElements(this JsonDocument source)
        {
        return TrimElementsPrivate(source);
    }

    public static IEnumerable<XElement> TrimElements(this object source)
        {
        return TrimElementsPrivate(source);
    }

    private static IEnumerable<XElement> TrimElementsPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for TrimElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to TrimElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for TrimElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for TrimElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during TrimElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before TrimElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by TrimElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation TrimElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("TrimElements could not complete the requested XML operation.", exception);
        }
    }
}