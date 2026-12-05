using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Get;

public static class GetNestedElementValueExtensions
    {
    public static string? GetNestedElementValue(this XDocument source, string elementName)
        {
        return GetNestedElementValuePrivate(source, elementName);
    }

    public static string? GetNestedElementValue(this XElement source, string elementName)
        {
        return GetNestedElementValuePrivate(source, elementName);
    }

    public static string? GetNestedElementValue(this XNode source, string elementName)
        {
        return GetNestedElementValuePrivate(source, elementName);
    }

    public static string? GetNestedElementValue(this XContainer source, string elementName)
        {
        return GetNestedElementValuePrivate(source, elementName);
    }

    public static string? GetNestedElementValue(this XmlDocument source, string elementName)
        {
        return GetNestedElementValuePrivate(source, elementName);
    }

    public static string? GetNestedElementValue(this XmlElement source, string elementName)
        {
        return GetNestedElementValuePrivate(source, elementName);
    }

    public static string? GetNestedElementValue(this XmlNode source, string elementName)
        {
        return GetNestedElementValuePrivate(source, elementName);
    }

    public static string? GetNestedElementValue(this string source, string elementName)
        {
        return GetNestedElementValuePrivate(source, elementName);
    }

    public static string? GetNestedElementValue(this StringBuilder source, string elementName)
        {
        return GetNestedElementValuePrivate(source, elementName);
    }

    public static string? GetNestedElementValue(this char[] source, string elementName)
        {
        return GetNestedElementValuePrivate(source, elementName);
    }

    public static string? GetNestedElementValue(this byte[] source, string elementName)
        {
        return GetNestedElementValuePrivate(source, elementName);
    }

    public static string? GetNestedElementValue(this Stream source, string elementName)
        {
        return GetNestedElementValuePrivate(source, elementName);
    }

    public static string? GetNestedElementValue(this MemoryStream source, string elementName)
        {
        return GetNestedElementValuePrivate(source, elementName);
    }

    public static string? GetNestedElementValue(this TextReader source, string elementName)
        {
        return GetNestedElementValuePrivate(source, elementName);
    }

    public static string? GetNestedElementValue(this FileInfo source, string elementName)
        {
        return GetNestedElementValuePrivate(source, elementName);
    }

    public static string? GetNestedElementValue(this Uri source, string elementName)
        {
        return GetNestedElementValuePrivate(source, elementName);
    }

    public static string? GetNestedElementValue(this HttpResponseMessage source, string elementName)
        {
        return GetNestedElementValuePrivate(source, elementName);
    }

    public static string? GetNestedElementValue(this HttpContent source, string elementName)
        {
        return GetNestedElementValuePrivate(source, elementName);
    }

    public static string? GetNestedElementValue(this DirectoryInfo source, string elementName)
        {
        return GetNestedElementValuePrivate(source, elementName);
    }

    public static string? GetNestedElementValue(this JsonDocument source, string elementName)
        {
        return GetNestedElementValuePrivate(source, elementName);
    }

    public static string? GetNestedElementValue(this object source, string elementName)
        {
        return GetNestedElementValuePrivate(source, elementName);
    }

    private static string? GetNestedElementValuePrivate(object? __xmlSource, string elementName)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); return XmlExtensionRuntime.FindElement(source, elementName)?.Value;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for GetNestedElementValue was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GetNestedElementValue is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GetNestedElementValue.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GetNestedElementValue.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GetNestedElementValue.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GetNestedElementValue completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GetNestedElementValue.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GetNestedElementValue could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GetNestedElementValue could not complete the requested XML operation.", exception);
        }
    }
}