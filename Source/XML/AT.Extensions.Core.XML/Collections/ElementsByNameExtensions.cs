using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class ElementsByNameExtensions
    {
    public static IEnumerable<XElement> ElementsByName(this XDocument source, string elementName)
        {
        return ElementsByNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> ElementsByName(this XElement source, string elementName)
        {
        return ElementsByNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> ElementsByName(this XNode source, string elementName)
        {
        return ElementsByNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> ElementsByName(this XContainer source, string elementName)
        {
        return ElementsByNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> ElementsByName(this XmlDocument source, string elementName)
        {
        return ElementsByNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> ElementsByName(this XmlElement source, string elementName)
        {
        return ElementsByNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> ElementsByName(this XmlNode source, string elementName)
        {
        return ElementsByNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> ElementsByName(this string source, string elementName)
        {
        return ElementsByNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> ElementsByName(this StringBuilder source, string elementName)
        {
        return ElementsByNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> ElementsByName(this char[] source, string elementName)
        {
        return ElementsByNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> ElementsByName(this byte[] source, string elementName)
        {
        return ElementsByNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> ElementsByName(this Stream source, string elementName)
        {
        return ElementsByNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> ElementsByName(this MemoryStream source, string elementName)
        {
        return ElementsByNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> ElementsByName(this TextReader source, string elementName)
        {
        return ElementsByNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> ElementsByName(this FileInfo source, string elementName)
        {
        return ElementsByNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> ElementsByName(this Uri source, string elementName)
        {
        return ElementsByNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> ElementsByName(this HttpResponseMessage source, string elementName)
        {
        return ElementsByNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> ElementsByName(this HttpContent source, string elementName)
        {
        return ElementsByNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> ElementsByName(this DirectoryInfo source, string elementName)
        {
        return ElementsByNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> ElementsByName(this JsonDocument source, string elementName)
        {
        return ElementsByNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> ElementsByName(this object source, string elementName)
        {
        return ElementsByNamePrivate(source, elementName);
    }

    private static IEnumerable<XElement> ElementsByNamePrivate(object? __xmlSource, string elementName)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source) .Where(__LocalFunction0);

            Boolean __LocalFunction0(XElement e)
                {
            return string.Equals(e.Name.LocalName, elementName, StringComparison.OrdinalIgnoreCase);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ElementsByName was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ElementsByName is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ElementsByName.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ElementsByName.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ElementsByName.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ElementsByName completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ElementsByName.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ElementsByName could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ElementsByName could not complete the requested XML operation.", exception);
        }
    }
}