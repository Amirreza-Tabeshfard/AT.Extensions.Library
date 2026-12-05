using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class GetElementsByAttributeValueExtensions
    {
    public static IEnumerable<XAttribute> GetElementsByAttributeValue(this XDocument source)
        {
        return GetElementsByAttributeValuePrivate(source);
    }

    public static IEnumerable<XAttribute> GetElementsByAttributeValue(this XElement source)
        {
        return GetElementsByAttributeValuePrivate(source);
    }

    public static IEnumerable<XAttribute> GetElementsByAttributeValue(this XNode source)
        {
        return GetElementsByAttributeValuePrivate(source);
    }

    public static IEnumerable<XAttribute> GetElementsByAttributeValue(this XContainer source)
        {
        return GetElementsByAttributeValuePrivate(source);
    }

    public static IEnumerable<XAttribute> GetElementsByAttributeValue(this XmlDocument source)
        {
        return GetElementsByAttributeValuePrivate(source);
    }

    public static IEnumerable<XAttribute> GetElementsByAttributeValue(this XmlElement source)
        {
        return GetElementsByAttributeValuePrivate(source);
    }

    public static IEnumerable<XAttribute> GetElementsByAttributeValue(this XmlNode source)
        {
        return GetElementsByAttributeValuePrivate(source);
    }

    public static IEnumerable<XAttribute> GetElementsByAttributeValue(this string source)
        {
        return GetElementsByAttributeValuePrivate(source);
    }

    public static IEnumerable<XAttribute> GetElementsByAttributeValue(this StringBuilder source)
        {
        return GetElementsByAttributeValuePrivate(source);
    }

    public static IEnumerable<XAttribute> GetElementsByAttributeValue(this char[] source)
        {
        return GetElementsByAttributeValuePrivate(source);
    }

    public static IEnumerable<XAttribute> GetElementsByAttributeValue(this byte[] source)
        {
        return GetElementsByAttributeValuePrivate(source);
    }

    public static IEnumerable<XAttribute> GetElementsByAttributeValue(this Stream source)
        {
        return GetElementsByAttributeValuePrivate(source);
    }

    public static IEnumerable<XAttribute> GetElementsByAttributeValue(this MemoryStream source)
        {
        return GetElementsByAttributeValuePrivate(source);
    }

    public static IEnumerable<XAttribute> GetElementsByAttributeValue(this TextReader source)
        {
        return GetElementsByAttributeValuePrivate(source);
    }

    public static IEnumerable<XAttribute> GetElementsByAttributeValue(this FileInfo source)
        {
        return GetElementsByAttributeValuePrivate(source);
    }

    public static IEnumerable<XAttribute> GetElementsByAttributeValue(this Uri source)
        {
        return GetElementsByAttributeValuePrivate(source);
    }

    public static IEnumerable<XAttribute> GetElementsByAttributeValue(this HttpResponseMessage source)
        {
        return GetElementsByAttributeValuePrivate(source);
    }

    public static IEnumerable<XAttribute> GetElementsByAttributeValue(this HttpContent source)
        {
        return GetElementsByAttributeValuePrivate(source);
    }

    public static IEnumerable<XAttribute> GetElementsByAttributeValue(this DirectoryInfo source)
        {
        return GetElementsByAttributeValuePrivate(source);
    }

    public static IEnumerable<XAttribute> GetElementsByAttributeValue(this JsonDocument source)
        {
        return GetElementsByAttributeValuePrivate(source);
    }

    public static IEnumerable<XAttribute> GetElementsByAttributeValue(this object source)
        {
        return GetElementsByAttributeValuePrivate(source);
    }

    private static IEnumerable<XAttribute> GetElementsByAttributeValuePrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).SelectMany(__LocalFunction0);

            IEnumerable<XAttribute> __LocalFunction0(XElement e)
                {
            return e.Attributes();
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for GetElementsByAttributeValue was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GetElementsByAttributeValue is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GetElementsByAttributeValue.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GetElementsByAttributeValue.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GetElementsByAttributeValue.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GetElementsByAttributeValue completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GetElementsByAttributeValue.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GetElementsByAttributeValue could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GetElementsByAttributeValue could not complete the requested XML operation.", exception);
        }
    }
}