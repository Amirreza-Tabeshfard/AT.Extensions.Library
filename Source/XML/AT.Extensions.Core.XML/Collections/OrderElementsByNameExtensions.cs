using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class OrderElementsByNameExtensions
    {
    public static IEnumerable<XElement> OrderElementsByName(this XDocument source, string elementName)
        {
        return OrderElementsByNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> OrderElementsByName(this XElement source, string elementName)
        {
        return OrderElementsByNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> OrderElementsByName(this XNode source, string elementName)
        {
        return OrderElementsByNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> OrderElementsByName(this XContainer source, string elementName)
        {
        return OrderElementsByNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> OrderElementsByName(this XmlDocument source, string elementName)
        {
        return OrderElementsByNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> OrderElementsByName(this XmlElement source, string elementName)
        {
        return OrderElementsByNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> OrderElementsByName(this XmlNode source, string elementName)
        {
        return OrderElementsByNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> OrderElementsByName(this string source, string elementName)
        {
        return OrderElementsByNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> OrderElementsByName(this StringBuilder source, string elementName)
        {
        return OrderElementsByNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> OrderElementsByName(this char[] source, string elementName)
        {
        return OrderElementsByNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> OrderElementsByName(this byte[] source, string elementName)
        {
        return OrderElementsByNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> OrderElementsByName(this Stream source, string elementName)
        {
        return OrderElementsByNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> OrderElementsByName(this MemoryStream source, string elementName)
        {
        return OrderElementsByNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> OrderElementsByName(this TextReader source, string elementName)
        {
        return OrderElementsByNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> OrderElementsByName(this FileInfo source, string elementName)
        {
        return OrderElementsByNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> OrderElementsByName(this Uri source, string elementName)
        {
        return OrderElementsByNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> OrderElementsByName(this HttpResponseMessage source, string elementName)
        {
        return OrderElementsByNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> OrderElementsByName(this HttpContent source, string elementName)
        {
        return OrderElementsByNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> OrderElementsByName(this DirectoryInfo source, string elementName)
        {
        return OrderElementsByNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> OrderElementsByName(this JsonDocument source, string elementName)
        {
        return OrderElementsByNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> OrderElementsByName(this object source, string elementName)
        {
        return OrderElementsByNamePrivate(source, elementName);
    }

    private static IEnumerable<XElement> OrderElementsByNamePrivate(object? __xmlSource, string elementName)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).OrderBy(__LocalFunction0, StringComparer.OrdinalIgnoreCase);

            String __LocalFunction0(XElement e)
                {
            return e.Name.LocalName;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for OrderElementsByName was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to OrderElementsByName is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for OrderElementsByName.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for OrderElementsByName.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during OrderElementsByName.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before OrderElementsByName completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by OrderElementsByName.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation OrderElementsByName could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("OrderElementsByName could not complete the requested XML operation.", exception);
        }
    }
}