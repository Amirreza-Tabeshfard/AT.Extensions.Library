using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class ElementsByValueExtensions
    {
    public static IEnumerable<XElement> ElementsByValue(this XDocument source, string value)
        {
        return ElementsByValuePrivate(source, value);
    }

    public static IEnumerable<XElement> ElementsByValue(this XElement source, string value)
        {
        return ElementsByValuePrivate(source, value);
    }

    public static IEnumerable<XElement> ElementsByValue(this XNode source, string value)
        {
        return ElementsByValuePrivate(source, value);
    }

    public static IEnumerable<XElement> ElementsByValue(this XContainer source, string value)
        {
        return ElementsByValuePrivate(source, value);
    }

    public static IEnumerable<XElement> ElementsByValue(this XmlDocument source, string value)
        {
        return ElementsByValuePrivate(source, value);
    }

    public static IEnumerable<XElement> ElementsByValue(this XmlElement source, string value)
        {
        return ElementsByValuePrivate(source, value);
    }

    public static IEnumerable<XElement> ElementsByValue(this XmlNode source, string value)
        {
        return ElementsByValuePrivate(source, value);
    }

    public static IEnumerable<XElement> ElementsByValue(this string source, string value)
        {
        return ElementsByValuePrivate(source, value);
    }

    public static IEnumerable<XElement> ElementsByValue(this StringBuilder source, string value)
        {
        return ElementsByValuePrivate(source, value);
    }

    public static IEnumerable<XElement> ElementsByValue(this char[] source, string value)
        {
        return ElementsByValuePrivate(source, value);
    }

    public static IEnumerable<XElement> ElementsByValue(this byte[] source, string value)
        {
        return ElementsByValuePrivate(source, value);
    }

    public static IEnumerable<XElement> ElementsByValue(this Stream source, string value)
        {
        return ElementsByValuePrivate(source, value);
    }

    public static IEnumerable<XElement> ElementsByValue(this MemoryStream source, string value)
        {
        return ElementsByValuePrivate(source, value);
    }

    public static IEnumerable<XElement> ElementsByValue(this TextReader source, string value)
        {
        return ElementsByValuePrivate(source, value);
    }

    public static IEnumerable<XElement> ElementsByValue(this FileInfo source, string value)
        {
        return ElementsByValuePrivate(source, value);
    }

    public static IEnumerable<XElement> ElementsByValue(this Uri source, string value)
        {
        return ElementsByValuePrivate(source, value);
    }

    public static IEnumerable<XElement> ElementsByValue(this HttpResponseMessage source, string value)
        {
        return ElementsByValuePrivate(source, value);
    }

    public static IEnumerable<XElement> ElementsByValue(this HttpContent source, string value)
        {
        return ElementsByValuePrivate(source, value);
    }

    public static IEnumerable<XElement> ElementsByValue(this DirectoryInfo source, string value)
        {
        return ElementsByValuePrivate(source, value);
    }

    public static IEnumerable<XElement> ElementsByValue(this JsonDocument source, string value)
        {
        return ElementsByValuePrivate(source, value);
    }

    public static IEnumerable<XElement> ElementsByValue(this object source, string value)
        {
        return ElementsByValuePrivate(source, value);
    }

    private static IEnumerable<XElement> ElementsByValuePrivate(object? __xmlSource, string value)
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
            return e.Value.Contains(value, StringComparison.Ordinal);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ElementsByValue was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ElementsByValue is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ElementsByValue.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ElementsByValue.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ElementsByValue.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ElementsByValue completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ElementsByValue.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ElementsByValue could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ElementsByValue could not complete the requested XML operation.", exception);
        }
    }
}