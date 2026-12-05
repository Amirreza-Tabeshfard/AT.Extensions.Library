using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class ElementsMaxByValueExtensions
    {
    public static IEnumerable<XElement> ElementsMaxByValue(this XDocument source, string value)
        {
        return ElementsMaxByValuePrivate(source, value);
    }

    public static IEnumerable<XElement> ElementsMaxByValue(this XElement source, string value)
        {
        return ElementsMaxByValuePrivate(source, value);
    }

    public static IEnumerable<XElement> ElementsMaxByValue(this XNode source, string value)
        {
        return ElementsMaxByValuePrivate(source, value);
    }

    public static IEnumerable<XElement> ElementsMaxByValue(this XContainer source, string value)
        {
        return ElementsMaxByValuePrivate(source, value);
    }

    public static IEnumerable<XElement> ElementsMaxByValue(this XmlDocument source, string value)
        {
        return ElementsMaxByValuePrivate(source, value);
    }

    public static IEnumerable<XElement> ElementsMaxByValue(this XmlElement source, string value)
        {
        return ElementsMaxByValuePrivate(source, value);
    }

    public static IEnumerable<XElement> ElementsMaxByValue(this XmlNode source, string value)
        {
        return ElementsMaxByValuePrivate(source, value);
    }

    public static IEnumerable<XElement> ElementsMaxByValue(this string source, string value)
        {
        return ElementsMaxByValuePrivate(source, value);
    }

    public static IEnumerable<XElement> ElementsMaxByValue(this StringBuilder source, string value)
        {
        return ElementsMaxByValuePrivate(source, value);
    }

    public static IEnumerable<XElement> ElementsMaxByValue(this char[] source, string value)
        {
        return ElementsMaxByValuePrivate(source, value);
    }

    public static IEnumerable<XElement> ElementsMaxByValue(this byte[] source, string value)
        {
        return ElementsMaxByValuePrivate(source, value);
    }

    public static IEnumerable<XElement> ElementsMaxByValue(this Stream source, string value)
        {
        return ElementsMaxByValuePrivate(source, value);
    }

    public static IEnumerable<XElement> ElementsMaxByValue(this MemoryStream source, string value)
        {
        return ElementsMaxByValuePrivate(source, value);
    }

    public static IEnumerable<XElement> ElementsMaxByValue(this TextReader source, string value)
        {
        return ElementsMaxByValuePrivate(source, value);
    }

    public static IEnumerable<XElement> ElementsMaxByValue(this FileInfo source, string value)
        {
        return ElementsMaxByValuePrivate(source, value);
    }

    public static IEnumerable<XElement> ElementsMaxByValue(this Uri source, string value)
        {
        return ElementsMaxByValuePrivate(source, value);
    }

    public static IEnumerable<XElement> ElementsMaxByValue(this HttpResponseMessage source, string value)
        {
        return ElementsMaxByValuePrivate(source, value);
    }

    public static IEnumerable<XElement> ElementsMaxByValue(this HttpContent source, string value)
        {
        return ElementsMaxByValuePrivate(source, value);
    }

    public static IEnumerable<XElement> ElementsMaxByValue(this DirectoryInfo source, string value)
        {
        return ElementsMaxByValuePrivate(source, value);
    }

    public static IEnumerable<XElement> ElementsMaxByValue(this JsonDocument source, string value)
        {
        return ElementsMaxByValuePrivate(source, value);
    }

    public static IEnumerable<XElement> ElementsMaxByValue(this object source, string value)
        {
        return ElementsMaxByValuePrivate(source, value);
    }

    private static IEnumerable<XElement> ElementsMaxByValuePrivate(object? __xmlSource, string value)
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
            throw new InvalidOperationException("A required argument for ElementsMaxByValue was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ElementsMaxByValue is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ElementsMaxByValue.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ElementsMaxByValue.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ElementsMaxByValue.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ElementsMaxByValue completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ElementsMaxByValue.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ElementsMaxByValue could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ElementsMaxByValue could not complete the requested XML operation.", exception);
        }
    }
}