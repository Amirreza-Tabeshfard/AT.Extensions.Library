using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Get;

public static class GetAttributeAsDoubleOrDefaultExtensions
    {
    public static double GetAttributeAsDoubleOrDefault(this XDocument source, string attributeName, double defaultValue = 0)
        {
        return GetAttributeAsDoubleOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static double GetAttributeAsDoubleOrDefault(this XElement source, string attributeName, double defaultValue = 0)
        {
        return GetAttributeAsDoubleOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static double GetAttributeAsDoubleOrDefault(this XNode source, string attributeName, double defaultValue = 0)
        {
        return GetAttributeAsDoubleOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static double GetAttributeAsDoubleOrDefault(this XContainer source, string attributeName, double defaultValue = 0)
        {
        return GetAttributeAsDoubleOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static double GetAttributeAsDoubleOrDefault(this XmlDocument source, string attributeName, double defaultValue = 0)
        {
        return GetAttributeAsDoubleOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static double GetAttributeAsDoubleOrDefault(this XmlElement source, string attributeName, double defaultValue = 0)
        {
        return GetAttributeAsDoubleOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static double GetAttributeAsDoubleOrDefault(this XmlNode source, string attributeName, double defaultValue = 0)
        {
        return GetAttributeAsDoubleOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static double GetAttributeAsDoubleOrDefault(this string source, string attributeName, double defaultValue = 0)
        {
        return GetAttributeAsDoubleOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static double GetAttributeAsDoubleOrDefault(this StringBuilder source, string attributeName, double defaultValue = 0)
        {
        return GetAttributeAsDoubleOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static double GetAttributeAsDoubleOrDefault(this char[] source, string attributeName, double defaultValue = 0)
        {
        return GetAttributeAsDoubleOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static double GetAttributeAsDoubleOrDefault(this byte[] source, string attributeName, double defaultValue = 0)
        {
        return GetAttributeAsDoubleOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static double GetAttributeAsDoubleOrDefault(this Stream source, string attributeName, double defaultValue = 0)
        {
        return GetAttributeAsDoubleOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static double GetAttributeAsDoubleOrDefault(this MemoryStream source, string attributeName, double defaultValue = 0)
        {
        return GetAttributeAsDoubleOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static double GetAttributeAsDoubleOrDefault(this TextReader source, string attributeName, double defaultValue = 0)
        {
        return GetAttributeAsDoubleOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static double GetAttributeAsDoubleOrDefault(this FileInfo source, string attributeName, double defaultValue = 0)
        {
        return GetAttributeAsDoubleOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static double GetAttributeAsDoubleOrDefault(this Uri source, string attributeName, double defaultValue = 0)
        {
        return GetAttributeAsDoubleOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static double GetAttributeAsDoubleOrDefault(this HttpResponseMessage source, string attributeName, double defaultValue = 0)
        {
        return GetAttributeAsDoubleOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static double GetAttributeAsDoubleOrDefault(this HttpContent source, string attributeName, double defaultValue = 0)
        {
        return GetAttributeAsDoubleOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static double GetAttributeAsDoubleOrDefault(this DirectoryInfo source, string attributeName, double defaultValue = 0)
        {
        return GetAttributeAsDoubleOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static double GetAttributeAsDoubleOrDefault(this JsonDocument source, string attributeName, double defaultValue = 0)
        {
        return GetAttributeAsDoubleOrDefaultPrivate(source, attributeName, defaultValue);
    }

    public static double GetAttributeAsDoubleOrDefault(this object source, string attributeName, double defaultValue = 0)
        {
        return GetAttributeAsDoubleOrDefaultPrivate(source, attributeName, defaultValue);
    }

    private static double GetAttributeAsDoubleOrDefaultPrivate(object? __xmlSource, string attributeName, double defaultValue)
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
            ArgumentNullException.ThrowIfNull(source); if (string.IsNullOrWhiteSpace(attributeName)) throw new ArgumentException("Value cannot be null or whitespace.", nameof(attributeName)); return double.TryParse(source.Attribute(attributeName)?.Value, NumberStyles.Float, CultureInfo.InvariantCulture, out var result) ? result : defaultValue;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for GetAttributeAsDoubleOrDefault was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GetAttributeAsDoubleOrDefault is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GetAttributeAsDoubleOrDefault.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GetAttributeAsDoubleOrDefault.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GetAttributeAsDoubleOrDefault.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GetAttributeAsDoubleOrDefault completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GetAttributeAsDoubleOrDefault.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GetAttributeAsDoubleOrDefault could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GetAttributeAsDoubleOrDefault could not complete the requested XML operation.", exception);
        }
    }
}