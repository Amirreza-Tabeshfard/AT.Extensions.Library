using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class AsReadOnlyElementsExtensions
    {
    public static IEnumerable<XElement> AsReadOnlyElements(this XDocument source)
        {
        return AsReadOnlyElementsPrivate(source);
    }

    public static IEnumerable<XElement> AsReadOnlyElements(this XElement source)
        {
        return AsReadOnlyElementsPrivate(source);
    }

    public static IEnumerable<XElement> AsReadOnlyElements(this XNode source)
        {
        return AsReadOnlyElementsPrivate(source);
    }

    public static IEnumerable<XElement> AsReadOnlyElements(this XContainer source)
        {
        return AsReadOnlyElementsPrivate(source);
    }

    public static IEnumerable<XElement> AsReadOnlyElements(this XmlDocument source)
        {
        return AsReadOnlyElementsPrivate(source);
    }

    public static IEnumerable<XElement> AsReadOnlyElements(this XmlElement source)
        {
        return AsReadOnlyElementsPrivate(source);
    }

    public static IEnumerable<XElement> AsReadOnlyElements(this XmlNode source)
        {
        return AsReadOnlyElementsPrivate(source);
    }

    public static IEnumerable<XElement> AsReadOnlyElements(this string source)
        {
        return AsReadOnlyElementsPrivate(source);
    }

    public static IEnumerable<XElement> AsReadOnlyElements(this StringBuilder source)
        {
        return AsReadOnlyElementsPrivate(source);
    }

    public static IEnumerable<XElement> AsReadOnlyElements(this char[] source)
        {
        return AsReadOnlyElementsPrivate(source);
    }

    public static IEnumerable<XElement> AsReadOnlyElements(this byte[] source)
        {
        return AsReadOnlyElementsPrivate(source);
    }

    public static IEnumerable<XElement> AsReadOnlyElements(this Stream source)
        {
        return AsReadOnlyElementsPrivate(source);
    }

    public static IEnumerable<XElement> AsReadOnlyElements(this MemoryStream source)
        {
        return AsReadOnlyElementsPrivate(source);
    }

    public static IEnumerable<XElement> AsReadOnlyElements(this TextReader source)
        {
        return AsReadOnlyElementsPrivate(source);
    }

    public static IEnumerable<XElement> AsReadOnlyElements(this FileInfo source)
        {
        return AsReadOnlyElementsPrivate(source);
    }

    public static IEnumerable<XElement> AsReadOnlyElements(this Uri source)
        {
        return AsReadOnlyElementsPrivate(source);
    }

    public static IEnumerable<XElement> AsReadOnlyElements(this HttpResponseMessage source)
        {
        return AsReadOnlyElementsPrivate(source);
    }

    public static IEnumerable<XElement> AsReadOnlyElements(this HttpContent source)
        {
        return AsReadOnlyElementsPrivate(source);
    }

    public static IEnumerable<XElement> AsReadOnlyElements(this DirectoryInfo source)
        {
        return AsReadOnlyElementsPrivate(source);
    }

    public static IEnumerable<XElement> AsReadOnlyElements(this JsonDocument source)
        {
        return AsReadOnlyElementsPrivate(source);
    }

    public static IEnumerable<XElement> AsReadOnlyElements(this object source)
        {
        return AsReadOnlyElementsPrivate(source);
    }

    private static IEnumerable<XElement> AsReadOnlyElementsPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for AsReadOnlyElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to AsReadOnlyElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for AsReadOnlyElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for AsReadOnlyElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during AsReadOnlyElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before AsReadOnlyElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by AsReadOnlyElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation AsReadOnlyElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("AsReadOnlyElements could not complete the requested XML operation.", exception);
        }
    }
}