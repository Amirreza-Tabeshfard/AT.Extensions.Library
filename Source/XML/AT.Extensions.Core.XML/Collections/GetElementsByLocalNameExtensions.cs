using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class GetElementsByLocalNameExtensions
    {
    public static IEnumerable<XElement> GetElementsByLocalName(this XDocument source)
        {
        return GetElementsByLocalNamePrivate(source);
    }

    public static IEnumerable<XElement> GetElementsByLocalName(this XElement source)
        {
        return GetElementsByLocalNamePrivate(source);
    }

    public static IEnumerable<XElement> GetElementsByLocalName(this XNode source)
        {
        return GetElementsByLocalNamePrivate(source);
    }

    public static IEnumerable<XElement> GetElementsByLocalName(this XContainer source)
        {
        return GetElementsByLocalNamePrivate(source);
    }

    public static IEnumerable<XElement> GetElementsByLocalName(this XmlDocument source)
        {
        return GetElementsByLocalNamePrivate(source);
    }

    public static IEnumerable<XElement> GetElementsByLocalName(this XmlElement source)
        {
        return GetElementsByLocalNamePrivate(source);
    }

    public static IEnumerable<XElement> GetElementsByLocalName(this XmlNode source)
        {
        return GetElementsByLocalNamePrivate(source);
    }

    public static IEnumerable<XElement> GetElementsByLocalName(this string source)
        {
        return GetElementsByLocalNamePrivate(source);
    }

    public static IEnumerable<XElement> GetElementsByLocalName(this StringBuilder source)
        {
        return GetElementsByLocalNamePrivate(source);
    }

    public static IEnumerable<XElement> GetElementsByLocalName(this char[] source)
        {
        return GetElementsByLocalNamePrivate(source);
    }

    public static IEnumerable<XElement> GetElementsByLocalName(this byte[] source)
        {
        return GetElementsByLocalNamePrivate(source);
    }

    public static IEnumerable<XElement> GetElementsByLocalName(this Stream source)
        {
        return GetElementsByLocalNamePrivate(source);
    }

    public static IEnumerable<XElement> GetElementsByLocalName(this MemoryStream source)
        {
        return GetElementsByLocalNamePrivate(source);
    }

    public static IEnumerable<XElement> GetElementsByLocalName(this TextReader source)
        {
        return GetElementsByLocalNamePrivate(source);
    }

    public static IEnumerable<XElement> GetElementsByLocalName(this FileInfo source)
        {
        return GetElementsByLocalNamePrivate(source);
    }

    public static IEnumerable<XElement> GetElementsByLocalName(this Uri source)
        {
        return GetElementsByLocalNamePrivate(source);
    }

    public static IEnumerable<XElement> GetElementsByLocalName(this HttpResponseMessage source)
        {
        return GetElementsByLocalNamePrivate(source);
    }

    public static IEnumerable<XElement> GetElementsByLocalName(this HttpContent source)
        {
        return GetElementsByLocalNamePrivate(source);
    }

    public static IEnumerable<XElement> GetElementsByLocalName(this DirectoryInfo source)
        {
        return GetElementsByLocalNamePrivate(source);
    }

    public static IEnumerable<XElement> GetElementsByLocalName(this JsonDocument source)
        {
        return GetElementsByLocalNamePrivate(source);
    }

    public static IEnumerable<XElement> GetElementsByLocalName(this object source)
        {
        return GetElementsByLocalNamePrivate(source);
    }

    private static IEnumerable<XElement> GetElementsByLocalNamePrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for GetElementsByLocalName was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GetElementsByLocalName is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GetElementsByLocalName.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GetElementsByLocalName.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GetElementsByLocalName.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GetElementsByLocalName completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GetElementsByLocalName.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GetElementsByLocalName could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GetElementsByLocalName could not complete the requested XML operation.", exception);
        }
    }
}