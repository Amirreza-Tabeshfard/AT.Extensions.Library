using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class SerializeElementsToXmlExtensions
    {
    public static string SerializeElementsToXml(this XDocument source)
        {
        return SerializeElementsToXmlPrivate(source);
    }

    public static string SerializeElementsToXml(this XElement source)
        {
        return SerializeElementsToXmlPrivate(source);
    }

    public static string SerializeElementsToXml(this XNode source)
        {
        return SerializeElementsToXmlPrivate(source);
    }

    public static string SerializeElementsToXml(this XContainer source)
        {
        return SerializeElementsToXmlPrivate(source);
    }

    public static string SerializeElementsToXml(this XmlDocument source)
        {
        return SerializeElementsToXmlPrivate(source);
    }

    public static string SerializeElementsToXml(this XmlElement source)
        {
        return SerializeElementsToXmlPrivate(source);
    }

    public static string SerializeElementsToXml(this XmlNode source)
        {
        return SerializeElementsToXmlPrivate(source);
    }

    public static string SerializeElementsToXml(this string source)
        {
        return SerializeElementsToXmlPrivate(source);
    }

    public static string SerializeElementsToXml(this StringBuilder source)
        {
        return SerializeElementsToXmlPrivate(source);
    }

    public static string SerializeElementsToXml(this char[] source)
        {
        return SerializeElementsToXmlPrivate(source);
    }

    public static string SerializeElementsToXml(this byte[] source)
        {
        return SerializeElementsToXmlPrivate(source);
    }

    public static string SerializeElementsToXml(this Stream source)
        {
        return SerializeElementsToXmlPrivate(source);
    }

    public static string SerializeElementsToXml(this MemoryStream source)
        {
        return SerializeElementsToXmlPrivate(source);
    }

    public static string SerializeElementsToXml(this TextReader source)
        {
        return SerializeElementsToXmlPrivate(source);
    }

    public static string SerializeElementsToXml(this FileInfo source)
        {
        return SerializeElementsToXmlPrivate(source);
    }

    public static string SerializeElementsToXml(this Uri source)
        {
        return SerializeElementsToXmlPrivate(source);
    }

    public static string SerializeElementsToXml(this HttpResponseMessage source)
        {
        return SerializeElementsToXmlPrivate(source);
    }

    public static string SerializeElementsToXml(this HttpContent source)
        {
        return SerializeElementsToXmlPrivate(source);
    }

    public static string SerializeElementsToXml(this DirectoryInfo source)
        {
        return SerializeElementsToXmlPrivate(source);
    }

    public static string SerializeElementsToXml(this JsonDocument source)
        {
        return SerializeElementsToXmlPrivate(source);
    }

    public static string SerializeElementsToXml(this object source)
        {
        return SerializeElementsToXmlPrivate(source);
    }

    private static string SerializeElementsToXmlPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return string.Concat(XmlExtensionRuntime.AllElements(source).Select(__LocalFunction0));

            String __LocalFunction0(XElement e)
                {
            return e.ToString(SaveOptions.DisableFormatting);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for SerializeElementsToXml was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to SerializeElementsToXml is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for SerializeElementsToXml.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for SerializeElementsToXml.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during SerializeElementsToXml.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before SerializeElementsToXml completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by SerializeElementsToXml.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation SerializeElementsToXml could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("SerializeElementsToXml could not complete the requested XML operation.", exception);
        }
    }
}