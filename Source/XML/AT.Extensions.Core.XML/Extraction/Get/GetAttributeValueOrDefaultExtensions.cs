using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Get;

public static class GetAttributeValueOrDefaultExtensions
    {
    public static string GetAttributeValueOrDefault(this XDocument source, string attributeName, string defaultValue = "")
        {
        return GetAttributeValueOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static string GetAttributeValueOrDefault(this XElement source, string attributeName, string defaultValue = "")
        {
        return GetAttributeValueOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static string GetAttributeValueOrDefault(this XNode source, string attributeName, string defaultValue = "")
        {
        return GetAttributeValueOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static string GetAttributeValueOrDefault(this XContainer source, string attributeName, string defaultValue = "")
        {
        return GetAttributeValueOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static string GetAttributeValueOrDefault(this XmlDocument source, string attributeName, string defaultValue = "")
        {
        return GetAttributeValueOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static string GetAttributeValueOrDefault(this XmlElement source, string attributeName, string defaultValue = "")
        {
        return GetAttributeValueOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static string GetAttributeValueOrDefault(this XmlNode source, string attributeName, string defaultValue = "")
        {
        return GetAttributeValueOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static string GetAttributeValueOrDefault(this string source, string attributeName, string defaultValue = "")
        {
        return GetAttributeValueOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static string GetAttributeValueOrDefault(this StringBuilder source, string attributeName, string defaultValue = "")
        {
        return GetAttributeValueOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static string GetAttributeValueOrDefault(this char[] source, string attributeName, string defaultValue = "")
        {
        return GetAttributeValueOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static string GetAttributeValueOrDefault(this byte[] source, string attributeName, string defaultValue = "")
        {
        return GetAttributeValueOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static string GetAttributeValueOrDefault(this Stream source, string attributeName, string defaultValue = "")
        {
        return GetAttributeValueOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static string GetAttributeValueOrDefault(this MemoryStream source, string attributeName, string defaultValue = "")
        {
        return GetAttributeValueOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static string GetAttributeValueOrDefault(this TextReader source, string attributeName, string defaultValue = "")
        {
        return GetAttributeValueOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static string GetAttributeValueOrDefault(this FileInfo source, string attributeName, string defaultValue = "")
        {
        return GetAttributeValueOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static string GetAttributeValueOrDefault(this Uri source, string attributeName, string defaultValue = "")
        {
        return GetAttributeValueOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static string GetAttributeValueOrDefault(this HttpResponseMessage source, string attributeName, string defaultValue = "")
        {
        return GetAttributeValueOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static string GetAttributeValueOrDefault(this HttpContent source, string attributeName, string defaultValue = "")
        {
        return GetAttributeValueOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static string GetAttributeValueOrDefault(this DirectoryInfo source, string attributeName, string defaultValue = "")
        {
        return GetAttributeValueOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static string GetAttributeValueOrDefault(this JsonDocument source, string attributeName, string defaultValue = "")
        {
        return GetAttributeValueOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static string GetAttributeValueOrDefault(this object source, string attributeName, string defaultValue = "")
        {
        return GetAttributeValueOrDefaultPrivate(source, attributeName, defaultValue);
    }

    private static string GetAttributeValueOrDefaultPrivate(object? __xmlSource, string attributeName, string defaultValue)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XElement;
            if (source is null)
                {
                var __document = XmlExtensionRuntime.ToDocument(__xmlSource);
                source = __document.Root;
                if (source is null) throw new InvalidOperationException("The XML input does not contain a root element.");
            }
            ArgumentNullException.ThrowIfNull(source); if (string.IsNullOrWhiteSpace(attributeName)) throw new ArgumentException("Value cannot be null or whitespace.", nameof(attributeName)); return source.Attribute(attributeName)?.Value ?? defaultValue;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for GetAttributeValueOrDefault was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GetAttributeValueOrDefault is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GetAttributeValueOrDefault.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GetAttributeValueOrDefault.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GetAttributeValueOrDefault.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GetAttributeValueOrDefault completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GetAttributeValueOrDefault.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GetAttributeValueOrDefault could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GetAttributeValueOrDefault could not complete the requested XML operation.", exception);
        }
    }
}