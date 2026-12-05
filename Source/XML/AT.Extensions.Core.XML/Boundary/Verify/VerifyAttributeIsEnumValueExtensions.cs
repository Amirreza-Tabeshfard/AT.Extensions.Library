using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Verify;

public static class VerifyAttributeIsEnumValueExtensions
    {
    public static bool VerifyAttributeIsEnumValue(this XDocument source, string attributeName, IEnumerable<string> enumValues)
        {
        return VerifyAttributeIsEnumValuePrivate(source, attributeName, enumValues);
    }

    public static bool VerifyAttributeIsEnumValue(this XElement source, string attributeName, IEnumerable<string> enumValues)
        {
        return VerifyAttributeIsEnumValuePrivate(source, attributeName, enumValues);
    }

    public static bool VerifyAttributeIsEnumValue(this XNode source, string attributeName, IEnumerable<string> enumValues)
        {
        return VerifyAttributeIsEnumValuePrivate(source, attributeName, enumValues);
    }

    public static bool VerifyAttributeIsEnumValue(this XContainer source, string attributeName, IEnumerable<string> enumValues)
        {
        return VerifyAttributeIsEnumValuePrivate(source, attributeName, enumValues);
    }

    public static bool VerifyAttributeIsEnumValue(this XmlDocument source, string attributeName, IEnumerable<string> enumValues)
        {
        return VerifyAttributeIsEnumValuePrivate(source, attributeName, enumValues);
    }

    public static bool VerifyAttributeIsEnumValue(this XmlElement source, string attributeName, IEnumerable<string> enumValues)
        {
        return VerifyAttributeIsEnumValuePrivate(source, attributeName, enumValues);
    }

    public static bool VerifyAttributeIsEnumValue(this XmlNode source, string attributeName, IEnumerable<string> enumValues)
        {
        return VerifyAttributeIsEnumValuePrivate(source, attributeName, enumValues);
    }

    public static bool VerifyAttributeIsEnumValue(this string source, string attributeName, IEnumerable<string> enumValues)
        {
        return VerifyAttributeIsEnumValuePrivate(source, attributeName, enumValues);
    }

    public static bool VerifyAttributeIsEnumValue(this StringBuilder source, string attributeName, IEnumerable<string> enumValues)
        {
        return VerifyAttributeIsEnumValuePrivate(source, attributeName, enumValues);
    }

    public static bool VerifyAttributeIsEnumValue(this char[] source, string attributeName, IEnumerable<string> enumValues)
        {
        return VerifyAttributeIsEnumValuePrivate(source, attributeName, enumValues);
    }

    public static bool VerifyAttributeIsEnumValue(this byte[] source, string attributeName, IEnumerable<string> enumValues)
        {
        return VerifyAttributeIsEnumValuePrivate(source, attributeName, enumValues);
    }

    public static bool VerifyAttributeIsEnumValue(this Stream source, string attributeName, IEnumerable<string> enumValues)
        {
        return VerifyAttributeIsEnumValuePrivate(source, attributeName, enumValues);
    }

    public static bool VerifyAttributeIsEnumValue(this MemoryStream source, string attributeName, IEnumerable<string> enumValues)
        {
        return VerifyAttributeIsEnumValuePrivate(source, attributeName, enumValues);
    }

    public static bool VerifyAttributeIsEnumValue(this TextReader source, string attributeName, IEnumerable<string> enumValues)
        {
        return VerifyAttributeIsEnumValuePrivate(source, attributeName, enumValues);
    }

    public static bool VerifyAttributeIsEnumValue(this FileInfo source, string attributeName, IEnumerable<string> enumValues)
        {
        return VerifyAttributeIsEnumValuePrivate(source, attributeName, enumValues);
    }

    public static bool VerifyAttributeIsEnumValue(this Uri source, string attributeName, IEnumerable<string> enumValues)
        {
        return VerifyAttributeIsEnumValuePrivate(source, attributeName, enumValues);
    }

    public static bool VerifyAttributeIsEnumValue(this HttpResponseMessage source, string attributeName, IEnumerable<string> enumValues)
        {
        return VerifyAttributeIsEnumValuePrivate(source, attributeName, enumValues);
    }

    public static bool VerifyAttributeIsEnumValue(this HttpContent source, string attributeName, IEnumerable<string> enumValues)
        {
        return VerifyAttributeIsEnumValuePrivate(source, attributeName, enumValues);
    }

    public static bool VerifyAttributeIsEnumValue(this DirectoryInfo source, string attributeName, IEnumerable<string> enumValues)
        {
        return VerifyAttributeIsEnumValuePrivate(source, attributeName, enumValues);
    }

    public static bool VerifyAttributeIsEnumValue(this JsonDocument source, string attributeName, IEnumerable<string> enumValues)
        {
        return VerifyAttributeIsEnumValuePrivate(source, attributeName, enumValues);
    }

    public static bool VerifyAttributeIsEnumValue(this object source, string attributeName, IEnumerable<string> enumValues)
        {
        return VerifyAttributeIsEnumValuePrivate(source, attributeName, enumValues);
    }

    private static bool VerifyAttributeIsEnumValuePrivate(object? __xmlSource, string attributeName, IEnumerable<string> enumValues)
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
            ArgumentNullException.ThrowIfNull(source);
            var value = source.Value;
            return source.Attribute(attributeName) is { } a && enumValues.Contains(a.Value, StringComparer.OrdinalIgnoreCase);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for VerifyAttributeIsEnumValue was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to VerifyAttributeIsEnumValue is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for VerifyAttributeIsEnumValue.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for VerifyAttributeIsEnumValue.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during VerifyAttributeIsEnumValue.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before VerifyAttributeIsEnumValue completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by VerifyAttributeIsEnumValue.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation VerifyAttributeIsEnumValue could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("VerifyAttributeIsEnumValue could not complete the requested XML operation.", exception);
        }
    }
}