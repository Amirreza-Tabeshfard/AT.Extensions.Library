using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Get;

public static class GetAttributeAsBooleanOrDefaultExtensions
    {
    public static bool GetAttributeAsBooleanOrDefault(this XDocument source, string attributeName, bool defaultValue = false)
        {
        return GetAttributeAsBooleanOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static bool GetAttributeAsBooleanOrDefault(this XElement source, string attributeName, bool defaultValue = false)
        {
        return GetAttributeAsBooleanOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static bool GetAttributeAsBooleanOrDefault(this XNode source, string attributeName, bool defaultValue = false)
        {
        return GetAttributeAsBooleanOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static bool GetAttributeAsBooleanOrDefault(this XContainer source, string attributeName, bool defaultValue = false)
        {
        return GetAttributeAsBooleanOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static bool GetAttributeAsBooleanOrDefault(this XmlDocument source, string attributeName, bool defaultValue = false)
        {
        return GetAttributeAsBooleanOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static bool GetAttributeAsBooleanOrDefault(this XmlElement source, string attributeName, bool defaultValue = false)
        {
        return GetAttributeAsBooleanOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static bool GetAttributeAsBooleanOrDefault(this XmlNode source, string attributeName, bool defaultValue = false)
        {
        return GetAttributeAsBooleanOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static bool GetAttributeAsBooleanOrDefault(this string source, string attributeName, bool defaultValue = false)
        {
        return GetAttributeAsBooleanOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static bool GetAttributeAsBooleanOrDefault(this StringBuilder source, string attributeName, bool defaultValue = false)
        {
        return GetAttributeAsBooleanOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static bool GetAttributeAsBooleanOrDefault(this char[] source, string attributeName, bool defaultValue = false)
        {
        return GetAttributeAsBooleanOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static bool GetAttributeAsBooleanOrDefault(this byte[] source, string attributeName, bool defaultValue = false)
        {
        return GetAttributeAsBooleanOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static bool GetAttributeAsBooleanOrDefault(this Stream source, string attributeName, bool defaultValue = false)
        {
        return GetAttributeAsBooleanOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static bool GetAttributeAsBooleanOrDefault(this MemoryStream source, string attributeName, bool defaultValue = false)
        {
        return GetAttributeAsBooleanOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static bool GetAttributeAsBooleanOrDefault(this TextReader source, string attributeName, bool defaultValue = false)
        {
        return GetAttributeAsBooleanOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static bool GetAttributeAsBooleanOrDefault(this FileInfo source, string attributeName, bool defaultValue = false)
        {
        return GetAttributeAsBooleanOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static bool GetAttributeAsBooleanOrDefault(this Uri source, string attributeName, bool defaultValue = false)
        {
        return GetAttributeAsBooleanOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static bool GetAttributeAsBooleanOrDefault(this HttpResponseMessage source, string attributeName, bool defaultValue = false)
        {
        return GetAttributeAsBooleanOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static bool GetAttributeAsBooleanOrDefault(this HttpContent source, string attributeName, bool defaultValue = false)
        {
        return GetAttributeAsBooleanOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static bool GetAttributeAsBooleanOrDefault(this DirectoryInfo source, string attributeName, bool defaultValue = false)
        {
        return GetAttributeAsBooleanOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static bool GetAttributeAsBooleanOrDefault(this JsonDocument source, string attributeName, bool defaultValue = false)
        {
        return GetAttributeAsBooleanOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static bool GetAttributeAsBooleanOrDefault(this object source, string attributeName, bool defaultValue = false)
        {
        return GetAttributeAsBooleanOrDefaultPrivate(source, attributeName, defaultValue);
    }

    private static bool GetAttributeAsBooleanOrDefaultPrivate(object? __xmlSource, string attributeName, bool defaultValue)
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
            ArgumentNullException.ThrowIfNull(source); if (string.IsNullOrWhiteSpace(attributeName)) throw new ArgumentException("Value cannot be null or whitespace.", nameof(attributeName)); return bool.TryParse(source.Attribute(attributeName)?.Value, out var result) ? result : defaultValue;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for GetAttributeAsBooleanOrDefault was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GetAttributeAsBooleanOrDefault is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GetAttributeAsBooleanOrDefault.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GetAttributeAsBooleanOrDefault.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GetAttributeAsBooleanOrDefault.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GetAttributeAsBooleanOrDefault completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GetAttributeAsBooleanOrDefault.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GetAttributeAsBooleanOrDefault could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GetAttributeAsBooleanOrDefault could not complete the requested XML operation.", exception);
        }
    }
}