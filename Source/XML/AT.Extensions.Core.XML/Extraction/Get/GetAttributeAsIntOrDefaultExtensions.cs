using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Get;

public static class GetAttributeAsIntOrDefaultExtensions
    {
    public static int GetAttributeAsIntOrDefault(this XDocument source, string attributeName, int defaultValue = 0)
        {
        return GetAttributeAsIntOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static int GetAttributeAsIntOrDefault(this XElement source, string attributeName, int defaultValue = 0)
        {
        return GetAttributeAsIntOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static int GetAttributeAsIntOrDefault(this XNode source, string attributeName, int defaultValue = 0)
        {
        return GetAttributeAsIntOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static int GetAttributeAsIntOrDefault(this XContainer source, string attributeName, int defaultValue = 0)
        {
        return GetAttributeAsIntOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static int GetAttributeAsIntOrDefault(this XmlDocument source, string attributeName, int defaultValue = 0)
        {
        return GetAttributeAsIntOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static int GetAttributeAsIntOrDefault(this XmlElement source, string attributeName, int defaultValue = 0)
        {
        return GetAttributeAsIntOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static int GetAttributeAsIntOrDefault(this XmlNode source, string attributeName, int defaultValue = 0)
        {
        return GetAttributeAsIntOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static int GetAttributeAsIntOrDefault(this string source, string attributeName, int defaultValue = 0)
        {
        return GetAttributeAsIntOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static int GetAttributeAsIntOrDefault(this StringBuilder source, string attributeName, int defaultValue = 0)
        {
        return GetAttributeAsIntOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static int GetAttributeAsIntOrDefault(this char[] source, string attributeName, int defaultValue = 0)
        {
        return GetAttributeAsIntOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static int GetAttributeAsIntOrDefault(this byte[] source, string attributeName, int defaultValue = 0)
        {
        return GetAttributeAsIntOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static int GetAttributeAsIntOrDefault(this Stream source, string attributeName, int defaultValue = 0)
        {
        return GetAttributeAsIntOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static int GetAttributeAsIntOrDefault(this MemoryStream source, string attributeName, int defaultValue = 0)
        {
        return GetAttributeAsIntOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static int GetAttributeAsIntOrDefault(this TextReader source, string attributeName, int defaultValue = 0)
        {
        return GetAttributeAsIntOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static int GetAttributeAsIntOrDefault(this FileInfo source, string attributeName, int defaultValue = 0)
        {
        return GetAttributeAsIntOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static int GetAttributeAsIntOrDefault(this Uri source, string attributeName, int defaultValue = 0)
        {
        return GetAttributeAsIntOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static int GetAttributeAsIntOrDefault(this HttpResponseMessage source, string attributeName, int defaultValue = 0)
        {
        return GetAttributeAsIntOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static int GetAttributeAsIntOrDefault(this HttpContent source, string attributeName, int defaultValue = 0)
        {
        return GetAttributeAsIntOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static int GetAttributeAsIntOrDefault(this DirectoryInfo source, string attributeName, int defaultValue = 0)
        {
        return GetAttributeAsIntOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static int GetAttributeAsIntOrDefault(this JsonDocument source, string attributeName, int defaultValue = 0)
        {
        return GetAttributeAsIntOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static int GetAttributeAsIntOrDefault(this object source, string attributeName, int defaultValue = 0)
        {
        return GetAttributeAsIntOrDefaultPrivate(source, attributeName, defaultValue);
    }

    private static int GetAttributeAsIntOrDefaultPrivate(object? __xmlSource, string attributeName, int defaultValue)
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
            ArgumentNullException.ThrowIfNull(source); if (string.IsNullOrWhiteSpace(attributeName)) throw new ArgumentException("Value cannot be null or whitespace.", nameof(attributeName)); return int.TryParse(source.Attribute(attributeName)?.Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result) ? result : defaultValue;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for GetAttributeAsIntOrDefault was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GetAttributeAsIntOrDefault is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GetAttributeAsIntOrDefault.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GetAttributeAsIntOrDefault.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GetAttributeAsIntOrDefault.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GetAttributeAsIntOrDefault completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GetAttributeAsIntOrDefault.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GetAttributeAsIntOrDefault could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GetAttributeAsIntOrDefault could not complete the requested XML operation.", exception);
        }
    }
}