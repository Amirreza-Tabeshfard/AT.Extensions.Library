using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class OrderElementsByValueExtensions
    {
    public static IEnumerable<XElement> OrderElementsByValue(this XDocument source, string value)
        {
        return OrderElementsByValuePrivate(source, value);
    }

    public static IEnumerable<XElement> OrderElementsByValue(this XElement source, string value)
        {
        return OrderElementsByValuePrivate(source, value);
    }

    public static IEnumerable<XElement> OrderElementsByValue(this XNode source, string value)
        {
        return OrderElementsByValuePrivate(source, value);
    }

    public static IEnumerable<XElement> OrderElementsByValue(this XContainer source, string value)
        {
        return OrderElementsByValuePrivate(source, value);
    }

    public static IEnumerable<XElement> OrderElementsByValue(this XmlDocument source, string value)
        {
        return OrderElementsByValuePrivate(source, value);
    }

    public static IEnumerable<XElement> OrderElementsByValue(this XmlElement source, string value)
        {
        return OrderElementsByValuePrivate(source, value);
    }

    public static IEnumerable<XElement> OrderElementsByValue(this XmlNode source, string value)
        {
        return OrderElementsByValuePrivate(source, value);
    }

    public static IEnumerable<XElement> OrderElementsByValue(this string source, string value)
        {
        return OrderElementsByValuePrivate(source, value);
    }

    public static IEnumerable<XElement> OrderElementsByValue(this StringBuilder source, string value)
        {
        return OrderElementsByValuePrivate(source, value);
    }

    public static IEnumerable<XElement> OrderElementsByValue(this char[] source, string value)
        {
        return OrderElementsByValuePrivate(source, value);
    }

    public static IEnumerable<XElement> OrderElementsByValue(this byte[] source, string value)
        {
        return OrderElementsByValuePrivate(source, value);
    }

    public static IEnumerable<XElement> OrderElementsByValue(this Stream source, string value)
        {
        return OrderElementsByValuePrivate(source, value);
    }

    public static IEnumerable<XElement> OrderElementsByValue(this MemoryStream source, string value)
        {
        return OrderElementsByValuePrivate(source, value);
    }

    public static IEnumerable<XElement> OrderElementsByValue(this TextReader source, string value)
        {
        return OrderElementsByValuePrivate(source, value);
    }

    public static IEnumerable<XElement> OrderElementsByValue(this FileInfo source, string value)
        {
        return OrderElementsByValuePrivate(source, value);
    }

    public static IEnumerable<XElement> OrderElementsByValue(this Uri source, string value)
        {
        return OrderElementsByValuePrivate(source, value);
    }

    public static IEnumerable<XElement> OrderElementsByValue(this HttpResponseMessage source, string value)
        {
        return OrderElementsByValuePrivate(source, value);
    }

    public static IEnumerable<XElement> OrderElementsByValue(this HttpContent source, string value)
        {
        return OrderElementsByValuePrivate(source, value);
    }

    public static IEnumerable<XElement> OrderElementsByValue(this DirectoryInfo source, string value)
        {
        return OrderElementsByValuePrivate(source, value);
    }

    public static IEnumerable<XElement> OrderElementsByValue(this JsonDocument source, string value)
        {
        return OrderElementsByValuePrivate(source, value);
    }

    public static IEnumerable<XElement> OrderElementsByValue(this object source, string value)
        {
        return OrderElementsByValuePrivate(source, value);
    }

    private static IEnumerable<XElement> OrderElementsByValuePrivate(object? __xmlSource, string value)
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
            return e.Value;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for OrderElementsByValue was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to OrderElementsByValue is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for OrderElementsByValue.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for OrderElementsByValue.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during OrderElementsByValue.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before OrderElementsByValue completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by OrderElementsByValue.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation OrderElementsByValue could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("OrderElementsByValue could not complete the requested XML operation.", exception);
        }
    }
}