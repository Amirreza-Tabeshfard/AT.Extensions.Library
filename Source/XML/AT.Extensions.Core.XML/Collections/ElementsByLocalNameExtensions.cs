using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class ElementsByLocalNameExtensions
    {
    public static IEnumerable<XElement> ElementsByLocalName(this XDocument source)
        {
        return ElementsByLocalNamePrivate(source);
    }

    public static IEnumerable<XElement> ElementsByLocalName(this XElement source)
        {
        return ElementsByLocalNamePrivate(source);
    }

    public static IEnumerable<XElement> ElementsByLocalName(this XNode source)
        {
        return ElementsByLocalNamePrivate(source);
    }

    public static IEnumerable<XElement> ElementsByLocalName(this XContainer source)
        {
        return ElementsByLocalNamePrivate(source);
    }

    public static IEnumerable<XElement> ElementsByLocalName(this XmlDocument source)
        {
        return ElementsByLocalNamePrivate(source);
    }

    public static IEnumerable<XElement> ElementsByLocalName(this XmlElement source)
        {
        return ElementsByLocalNamePrivate(source);
    }

    public static IEnumerable<XElement> ElementsByLocalName(this XmlNode source)
        {
        return ElementsByLocalNamePrivate(source);
    }

    public static IEnumerable<XElement> ElementsByLocalName(this string source)
        {
        return ElementsByLocalNamePrivate(source);
    }

    public static IEnumerable<XElement> ElementsByLocalName(this StringBuilder source)
        {
        return ElementsByLocalNamePrivate(source);
    }

    public static IEnumerable<XElement> ElementsByLocalName(this char[] source)
        {
        return ElementsByLocalNamePrivate(source);
    }

    public static IEnumerable<XElement> ElementsByLocalName(this byte[] source)
        {
        return ElementsByLocalNamePrivate(source);
    }

    public static IEnumerable<XElement> ElementsByLocalName(this Stream source)
        {
        return ElementsByLocalNamePrivate(source);
    }

    public static IEnumerable<XElement> ElementsByLocalName(this MemoryStream source)
        {
        return ElementsByLocalNamePrivate(source);
    }

    public static IEnumerable<XElement> ElementsByLocalName(this TextReader source)
        {
        return ElementsByLocalNamePrivate(source);
    }

    public static IEnumerable<XElement> ElementsByLocalName(this FileInfo source)
        {
        return ElementsByLocalNamePrivate(source);
    }

    public static IEnumerable<XElement> ElementsByLocalName(this Uri source)
        {
        return ElementsByLocalNamePrivate(source);
    }

    public static IEnumerable<XElement> ElementsByLocalName(this HttpResponseMessage source)
        {
        return ElementsByLocalNamePrivate(source);
    }

    public static IEnumerable<XElement> ElementsByLocalName(this HttpContent source)
        {
        return ElementsByLocalNamePrivate(source);
    }

    public static IEnumerable<XElement> ElementsByLocalName(this DirectoryInfo source)
        {
        return ElementsByLocalNamePrivate(source);
    }

    public static IEnumerable<XElement> ElementsByLocalName(this JsonDocument source)
        {
        return ElementsByLocalNamePrivate(source);
    }

    public static IEnumerable<XElement> ElementsByLocalName(this object source)
        {
        return ElementsByLocalNamePrivate(source);
    }

    private static IEnumerable<XElement> ElementsByLocalNamePrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for ElementsByLocalName was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ElementsByLocalName is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ElementsByLocalName.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ElementsByLocalName.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ElementsByLocalName.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ElementsByLocalName completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ElementsByLocalName.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ElementsByLocalName could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ElementsByLocalName could not complete the requested XML operation.", exception);
        }
    }
}