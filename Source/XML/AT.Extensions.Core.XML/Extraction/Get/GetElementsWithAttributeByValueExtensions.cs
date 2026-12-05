using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Get;

public static class GetElementsWithAttributeByValueExtensions
    {
    public static IEnumerable<XElement> GetElementsWithAttributeByValue(this XDocument source, string attributeName, string value)
        {
        return GetElementsWithAttributeByValuePrivate(source, attributeName, value);
    }

    public static IEnumerable<XElement> GetElementsWithAttributeByValue(this XElement source, string attributeName, string value)
        {
        return GetElementsWithAttributeByValuePrivate(source, attributeName, value);
    }

    public static IEnumerable<XElement> GetElementsWithAttributeByValue(this XNode source, string attributeName, string value)
        {
        return GetElementsWithAttributeByValuePrivate(source, attributeName, value);
    }

    public static IEnumerable<XElement> GetElementsWithAttributeByValue(this XContainer source, string attributeName, string value)
        {
        return GetElementsWithAttributeByValuePrivate(source, attributeName, value);
    }

    public static IEnumerable<XElement> GetElementsWithAttributeByValue(this XmlDocument source, string attributeName, string value)
        {
        return GetElementsWithAttributeByValuePrivate(source, attributeName, value);
    }

    public static IEnumerable<XElement> GetElementsWithAttributeByValue(this XmlElement source, string attributeName, string value)
        {
        return GetElementsWithAttributeByValuePrivate(source, attributeName, value);
    }

    public static IEnumerable<XElement> GetElementsWithAttributeByValue(this XmlNode source, string attributeName, string value)
        {
        return GetElementsWithAttributeByValuePrivate(source, attributeName, value);
    }

    public static IEnumerable<XElement> GetElementsWithAttributeByValue(this string source, string attributeName, string value)
        {
        return GetElementsWithAttributeByValuePrivate(source, attributeName, value);
    }

    public static IEnumerable<XElement> GetElementsWithAttributeByValue(this StringBuilder source, string attributeName, string value)
        {
        return GetElementsWithAttributeByValuePrivate(source, attributeName, value);
    }

    public static IEnumerable<XElement> GetElementsWithAttributeByValue(this char[] source, string attributeName, string value)
        {
        return GetElementsWithAttributeByValuePrivate(source, attributeName, value);
    }

    public static IEnumerable<XElement> GetElementsWithAttributeByValue(this byte[] source, string attributeName, string value)
        {
        return GetElementsWithAttributeByValuePrivate(source, attributeName, value);
    }

    public static IEnumerable<XElement> GetElementsWithAttributeByValue(this Stream source, string attributeName, string value)
        {
        return GetElementsWithAttributeByValuePrivate(source, attributeName, value);
    }

    public static IEnumerable<XElement> GetElementsWithAttributeByValue(this MemoryStream source, string attributeName, string value)
        {
        return GetElementsWithAttributeByValuePrivate(source, attributeName, value);
    }

    public static IEnumerable<XElement> GetElementsWithAttributeByValue(this TextReader source, string attributeName, string value)
        {
        return GetElementsWithAttributeByValuePrivate(source, attributeName, value);
    }

    public static IEnumerable<XElement> GetElementsWithAttributeByValue(this FileInfo source, string attributeName, string value)
        {
        return GetElementsWithAttributeByValuePrivate(source, attributeName, value);
    }

    public static IEnumerable<XElement> GetElementsWithAttributeByValue(this Uri source, string attributeName, string value)
        {
        return GetElementsWithAttributeByValuePrivate(source, attributeName, value);
    }

    public static IEnumerable<XElement> GetElementsWithAttributeByValue(this HttpResponseMessage source, string attributeName, string value)
        {
        return GetElementsWithAttributeByValuePrivate(source, attributeName, value);
    }

    public static IEnumerable<XElement> GetElementsWithAttributeByValue(this HttpContent source, string attributeName, string value)
        {
        return GetElementsWithAttributeByValuePrivate(source, attributeName, value);
    }

    public static IEnumerable<XElement> GetElementsWithAttributeByValue(this DirectoryInfo source, string attributeName, string value)
        {
        return GetElementsWithAttributeByValuePrivate(source, attributeName, value);
    }

    public static IEnumerable<XElement> GetElementsWithAttributeByValue(this JsonDocument source, string attributeName, string value)
        {
        return GetElementsWithAttributeByValuePrivate(source, attributeName, value);
    }

    public static IEnumerable<XElement> GetElementsWithAttributeByValue(this object source, string attributeName, string value)
        {
        return GetElementsWithAttributeByValuePrivate(source, attributeName, value);
    }

    private static IEnumerable<XElement> GetElementsWithAttributeByValuePrivate(object? __xmlSource, string attributeName, string value)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); if (string.IsNullOrWhiteSpace(attributeName)) throw new ArgumentException("Value cannot be null or whitespace.", nameof(attributeName)); ArgumentNullException.ThrowIfNull(value); return XmlExtensionRuntime.AllElements(source).Where(__LocalFunction0);

            Boolean __LocalFunction0(XElement e)
                {
            return string.Equals(e.Attribute(attributeName)?.Value, value, StringComparison.Ordinal);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for GetElementsWithAttributeByValue was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GetElementsWithAttributeByValue is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GetElementsWithAttributeByValue.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GetElementsWithAttributeByValue.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GetElementsWithAttributeByValue.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GetElementsWithAttributeByValue completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GetElementsWithAttributeByValue.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GetElementsWithAttributeByValue could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GetElementsWithAttributeByValue could not complete the requested XML operation.", exception);
        }
    }
}