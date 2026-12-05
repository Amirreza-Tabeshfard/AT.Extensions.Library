using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Get;

public static class GetAttributeAsBooleanExtensions
    {
    public static bool? GetAttributeAsBoolean(this XDocument source, string attributeName)
        {
        return GetAttributeAsBooleanPrivate(source, attributeName);
    }

    public static bool? GetAttributeAsBoolean(this XElement source, string attributeName)
        {
        return GetAttributeAsBooleanPrivate(source, attributeName);
    }

    public static bool? GetAttributeAsBoolean(this XNode source, string attributeName)
        {
        return GetAttributeAsBooleanPrivate(source, attributeName);
    }

    public static bool? GetAttributeAsBoolean(this XContainer source, string attributeName)
        {
        return GetAttributeAsBooleanPrivate(source, attributeName);
    }

    public static bool? GetAttributeAsBoolean(this XmlDocument source, string attributeName)
        {
        return GetAttributeAsBooleanPrivate(source, attributeName);
    }

    public static bool? GetAttributeAsBoolean(this XmlElement source, string attributeName)
        {
        return GetAttributeAsBooleanPrivate(source, attributeName);
    }

    public static bool? GetAttributeAsBoolean(this XmlNode source, string attributeName)
        {
        return GetAttributeAsBooleanPrivate(source, attributeName);
    }

    public static bool? GetAttributeAsBoolean(this string source, string attributeName)
        {
        return GetAttributeAsBooleanPrivate(source, attributeName);
    }

    public static bool? GetAttributeAsBoolean(this StringBuilder source, string attributeName)
        {
        return GetAttributeAsBooleanPrivate(source, attributeName);
    }

    public static bool? GetAttributeAsBoolean(this char[] source, string attributeName)
        {
        return GetAttributeAsBooleanPrivate(source, attributeName);
    }

    public static bool? GetAttributeAsBoolean(this byte[] source, string attributeName)
        {
        return GetAttributeAsBooleanPrivate(source, attributeName);
    }

    public static bool? GetAttributeAsBoolean(this Stream source, string attributeName)
        {
        return GetAttributeAsBooleanPrivate(source, attributeName);
    }

    public static bool? GetAttributeAsBoolean(this MemoryStream source, string attributeName)
        {
        return GetAttributeAsBooleanPrivate(source, attributeName);
    }

    public static bool? GetAttributeAsBoolean(this TextReader source, string attributeName)
        {
        return GetAttributeAsBooleanPrivate(source, attributeName);
    }

    public static bool? GetAttributeAsBoolean(this FileInfo source, string attributeName)
        {
        return GetAttributeAsBooleanPrivate(source, attributeName);
    }

    public static bool? GetAttributeAsBoolean(this Uri source, string attributeName)
        {
        return GetAttributeAsBooleanPrivate(source, attributeName);
    }

    public static bool? GetAttributeAsBoolean(this HttpResponseMessage source, string attributeName)
        {
        return GetAttributeAsBooleanPrivate(source, attributeName);
    }

    public static bool? GetAttributeAsBoolean(this HttpContent source, string attributeName)
        {
        return GetAttributeAsBooleanPrivate(source, attributeName);
    }

    public static bool? GetAttributeAsBoolean(this DirectoryInfo source, string attributeName)
        {
        return GetAttributeAsBooleanPrivate(source, attributeName);
    }

    public static bool? GetAttributeAsBoolean(this JsonDocument source, string attributeName)
        {
        return GetAttributeAsBooleanPrivate(source, attributeName);
    }

    public static bool? GetAttributeAsBoolean(this object source, string attributeName)
        {
        return GetAttributeAsBooleanPrivate(source, attributeName);
    }

    private static bool? GetAttributeAsBooleanPrivate(object? __xmlSource, string attributeName)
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
            ArgumentNullException.ThrowIfNull(source); if (string.IsNullOrWhiteSpace(attributeName)) throw new ArgumentException("Value cannot be null or whitespace.", nameof(attributeName)); return bool.TryParse(source.Attribute(attributeName)?.Value, out var result) ? result : null;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for GetAttributeAsBoolean was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GetAttributeAsBoolean is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GetAttributeAsBoolean.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GetAttributeAsBoolean.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GetAttributeAsBoolean.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GetAttributeAsBoolean completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GetAttributeAsBoolean.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GetAttributeAsBoolean could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GetAttributeAsBoolean could not complete the requested XML operation.", exception);
        }
    }
}