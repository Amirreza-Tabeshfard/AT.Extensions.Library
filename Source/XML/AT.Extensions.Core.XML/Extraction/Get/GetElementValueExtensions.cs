using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Get;

public static class GetElementValueExtensions
    {
    public static string? GetElementValue(this XDocument source, string? elementName = null)
        {
        return GetElementValuePrivate(source, elementName);
    }

    public static string? GetElementValue(this XElement source, string? elementName = null)
        {
        return GetElementValuePrivate(source, elementName);
    }

    public static string? GetElementValue(this XNode source, string? elementName = null)
        {
        return GetElementValuePrivate(source, elementName);
    }

    public static string? GetElementValue(this XContainer source, string? elementName = null)
        {
        return GetElementValuePrivate(source, elementName);
    }

    public static string? GetElementValue(this XmlDocument source, string? elementName = null)
        {
        return GetElementValuePrivate(source, elementName);
    }

    public static string? GetElementValue(this XmlElement source, string? elementName = null)
        {
        return GetElementValuePrivate(source, elementName);
    }

    public static string? GetElementValue(this XmlNode source, string? elementName = null)
        {
        return GetElementValuePrivate(source, elementName);
    }

    public static string? GetElementValue(this string source, string? elementName = null)
        {
        return GetElementValuePrivate(source, elementName);
    }

    public static string? GetElementValue(this StringBuilder source, string? elementName = null)
        {
        return GetElementValuePrivate(source, elementName);
    }

    public static string? GetElementValue(this char[] source, string? elementName = null)
        {
        return GetElementValuePrivate(source, elementName);
    }

    public static string? GetElementValue(this byte[] source, string? elementName = null)
        {
        return GetElementValuePrivate(source, elementName);
    }

    public static string? GetElementValue(this Stream source, string? elementName = null)
        {
        return GetElementValuePrivate(source, elementName);
    }

    public static string? GetElementValue(this MemoryStream source, string? elementName = null)
        {
        return GetElementValuePrivate(source, elementName);
    }

    public static string? GetElementValue(this TextReader source, string? elementName = null)
        {
        return GetElementValuePrivate(source, elementName);
    }

    public static string? GetElementValue(this FileInfo source, string? elementName = null)
        {
        return GetElementValuePrivate(source, elementName);
    }

    public static string? GetElementValue(this Uri source, string? elementName = null)
        {
        return GetElementValuePrivate(source, elementName);
    }

    public static string? GetElementValue(this HttpResponseMessage source, string? elementName = null)
        {
        return GetElementValuePrivate(source, elementName);
    }

    public static string? GetElementValue(this HttpContent source, string? elementName = null)
        {
        return GetElementValuePrivate(source, elementName);
    }

    public static string? GetElementValue(this DirectoryInfo source, string? elementName = null)
        {
        return GetElementValuePrivate(source, elementName);
    }

    public static string? GetElementValue(this JsonDocument source, string? elementName = null)
        {
        return GetElementValuePrivate(source, elementName);
    }

    public static string? GetElementValue(this object source, string? elementName = null)
        {
        return GetElementValuePrivate(source, elementName);
    }

    private static string? GetElementValuePrivate(object? __xmlSource, string? elementName)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); return string.IsNullOrWhiteSpace(elementName) ? XmlExtensionRuntime.AllElements(source).FirstOrDefault()?.Value : XmlExtensionRuntime.FindElement(source, elementName)?.Value;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for GetElementValue was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GetElementValue is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GetElementValue.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GetElementValue.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GetElementValue.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GetElementValue completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GetElementValue.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GetElementValue could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GetElementValue could not complete the requested XML operation.", exception);
        }
    }
}