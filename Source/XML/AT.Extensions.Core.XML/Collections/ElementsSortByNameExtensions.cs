using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class ElementsSortByNameExtensions
    {
    public static IEnumerable<XElement> ElementsSortByName(this XDocument source, string elementName)
        {
        return ElementsSortByNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> ElementsSortByName(this XElement source, string elementName)
        {
        return ElementsSortByNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> ElementsSortByName(this XNode source, string elementName)
        {
        return ElementsSortByNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> ElementsSortByName(this XContainer source, string elementName)
        {
        return ElementsSortByNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> ElementsSortByName(this XmlDocument source, string elementName)
        {
        return ElementsSortByNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> ElementsSortByName(this XmlElement source, string elementName)
        {
        return ElementsSortByNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> ElementsSortByName(this XmlNode source, string elementName)
        {
        return ElementsSortByNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> ElementsSortByName(this string source, string elementName)
        {
        return ElementsSortByNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> ElementsSortByName(this StringBuilder source, string elementName)
        {
        return ElementsSortByNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> ElementsSortByName(this char[] source, string elementName)
        {
        return ElementsSortByNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> ElementsSortByName(this byte[] source, string elementName)
        {
        return ElementsSortByNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> ElementsSortByName(this Stream source, string elementName)
        {
        return ElementsSortByNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> ElementsSortByName(this MemoryStream source, string elementName)
        {
        return ElementsSortByNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> ElementsSortByName(this TextReader source, string elementName)
        {
        return ElementsSortByNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> ElementsSortByName(this FileInfo source, string elementName)
        {
        return ElementsSortByNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> ElementsSortByName(this Uri source, string elementName)
        {
        return ElementsSortByNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> ElementsSortByName(this HttpResponseMessage source, string elementName)
        {
        return ElementsSortByNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> ElementsSortByName(this HttpContent source, string elementName)
        {
        return ElementsSortByNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> ElementsSortByName(this DirectoryInfo source, string elementName)
        {
        return ElementsSortByNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> ElementsSortByName(this JsonDocument source, string elementName)
        {
        return ElementsSortByNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> ElementsSortByName(this object source, string elementName)
        {
        return ElementsSortByNamePrivate(source, elementName);
    }

    private static IEnumerable<XElement> ElementsSortByNamePrivate(object? __xmlSource, string elementName)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source) .Where(__LocalFunction0) .OrderBy(__LocalFunction1, StringComparer.OrdinalIgnoreCase);

            Boolean __LocalFunction0(XElement e)
                {
            return string.Equals(e.Name.LocalName, elementName, StringComparison.OrdinalIgnoreCase);
            }
            String __LocalFunction1(XElement e)
                {
            return e.Value;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ElementsSortByName was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ElementsSortByName is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ElementsSortByName.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ElementsSortByName.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ElementsSortByName.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ElementsSortByName completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ElementsSortByName.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ElementsSortByName could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ElementsSortByName could not complete the requested XML operation.", exception);
        }
    }
}