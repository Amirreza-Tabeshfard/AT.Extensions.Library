using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Verify;

public static class VerifyAttributeTypeExtensions
    {
    public static bool VerifyAttributeType(this XDocument source, string attributeName, string expectedType)
        {
        return VerifyAttributeTypePrivate(source, attributeName, expectedType);
    }

    public static bool VerifyAttributeType(this XElement source, string attributeName, string expectedType)
        {
        return VerifyAttributeTypePrivate(source, attributeName, expectedType);
    }

    public static bool VerifyAttributeType(this XNode source, string attributeName, string expectedType)
        {
        return VerifyAttributeTypePrivate(source, attributeName, expectedType);
    }

    public static bool VerifyAttributeType(this XContainer source, string attributeName, string expectedType)
        {
        return VerifyAttributeTypePrivate(source, attributeName, expectedType);
    }

    public static bool VerifyAttributeType(this XmlDocument source, string attributeName, string expectedType)
        {
        return VerifyAttributeTypePrivate(source, attributeName, expectedType);
    }

    public static bool VerifyAttributeType(this XmlElement source, string attributeName, string expectedType)
        {
        return VerifyAttributeTypePrivate(source, attributeName, expectedType);
    }

    public static bool VerifyAttributeType(this XmlNode source, string attributeName, string expectedType)
        {
        return VerifyAttributeTypePrivate(source, attributeName, expectedType);
    }

    public static bool VerifyAttributeType(this string source, string attributeName, string expectedType)
        {
        return VerifyAttributeTypePrivate(source, attributeName, expectedType);
    }

    public static bool VerifyAttributeType(this StringBuilder source, string attributeName, string expectedType)
        {
        return VerifyAttributeTypePrivate(source, attributeName, expectedType);
    }

    public static bool VerifyAttributeType(this char[] source, string attributeName, string expectedType)
        {
        return VerifyAttributeTypePrivate(source, attributeName, expectedType);
    }

    public static bool VerifyAttributeType(this byte[] source, string attributeName, string expectedType)
        {
        return VerifyAttributeTypePrivate(source, attributeName, expectedType);
    }

    public static bool VerifyAttributeType(this Stream source, string attributeName, string expectedType)
        {
        return VerifyAttributeTypePrivate(source, attributeName, expectedType);
    }

    public static bool VerifyAttributeType(this MemoryStream source, string attributeName, string expectedType)
        {
        return VerifyAttributeTypePrivate(source, attributeName, expectedType);
    }

    public static bool VerifyAttributeType(this TextReader source, string attributeName, string expectedType)
        {
        return VerifyAttributeTypePrivate(source, attributeName, expectedType);
    }

    public static bool VerifyAttributeType(this FileInfo source, string attributeName, string expectedType)
        {
        return VerifyAttributeTypePrivate(source, attributeName, expectedType);
    }

    public static bool VerifyAttributeType(this Uri source, string attributeName, string expectedType)
        {
        return VerifyAttributeTypePrivate(source, attributeName, expectedType);
    }

    public static bool VerifyAttributeType(this HttpResponseMessage source, string attributeName, string expectedType)
        {
        return VerifyAttributeTypePrivate(source, attributeName, expectedType);
    }

    public static bool VerifyAttributeType(this HttpContent source, string attributeName, string expectedType)
        {
        return VerifyAttributeTypePrivate(source, attributeName, expectedType);
    }

    public static bool VerifyAttributeType(this DirectoryInfo source, string attributeName, string expectedType)
        {
        return VerifyAttributeTypePrivate(source, attributeName, expectedType);
    }

    public static bool VerifyAttributeType(this JsonDocument source, string attributeName, string expectedType)
        {
        return VerifyAttributeTypePrivate(source, attributeName, expectedType);
    }

    public static bool VerifyAttributeType(this object source, string attributeName, string expectedType)
        {
        return VerifyAttributeTypePrivate(source, attributeName, expectedType);
    }

    private static bool VerifyAttributeTypePrivate(object? __xmlSource, string attributeName, string expectedType)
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
            return source.Attribute(attributeName) is { } a && IsValueOfType(a.Value, expectedType);

            static bool IsValueOfType(string text, string type)
                    {
                var normalizedType = type.ToLowerInvariant();
                if (normalizedType == "string") return true;
                if (normalizedType == "integer" || normalizedType == "int") return int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out _);
                if (normalizedType == "long") return long.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out _);
                if (normalizedType == "decimal") return decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out _);
                if (normalizedType == "double" || normalizedType == "float") return double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out _);
                if (normalizedType == "boolean" || normalizedType == "bool") return bool.TryParse(text, out _);
                if (normalizedType == "datetime" || normalizedType == "date") return DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out _);
                if (normalizedType == "guid" || normalizedType == "uuid") return Guid.TryParse(text, out _);
            return false;
            }

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for VerifyAttributeType was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to VerifyAttributeType is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for VerifyAttributeType.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for VerifyAttributeType.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during VerifyAttributeType.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before VerifyAttributeType completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by VerifyAttributeType.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation VerifyAttributeType could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("VerifyAttributeType could not complete the requested XML operation.", exception);
        }
    }
}