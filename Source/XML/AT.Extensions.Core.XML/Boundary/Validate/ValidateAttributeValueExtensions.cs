using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Validate;

public static class ValidateAttributeValueExtensions
    {
    public static bool ValidateAttributeValue(this XDocument source, string attributeName, string expectedValue)
        {
        return ValidateAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static bool ValidateAttributeValue(this XElement source, string attributeName, string expectedValue)
        {
        return ValidateAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static bool ValidateAttributeValue(this XNode source, string attributeName, string expectedValue)
        {
        return ValidateAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static bool ValidateAttributeValue(this XContainer source, string attributeName, string expectedValue)
        {
        return ValidateAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static bool ValidateAttributeValue(this XmlDocument source, string attributeName, string expectedValue)
        {
        return ValidateAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static bool ValidateAttributeValue(this XmlElement source, string attributeName, string expectedValue)
        {
        return ValidateAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static bool ValidateAttributeValue(this XmlNode source, string attributeName, string expectedValue)
        {
        return ValidateAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static bool ValidateAttributeValue(this string source, string attributeName, string expectedValue)
        {
        return ValidateAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static bool ValidateAttributeValue(this StringBuilder source, string attributeName, string expectedValue)
        {
        return ValidateAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static bool ValidateAttributeValue(this char[] source, string attributeName, string expectedValue)
        {
        return ValidateAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static bool ValidateAttributeValue(this byte[] source, string attributeName, string expectedValue)
        {
        return ValidateAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static bool ValidateAttributeValue(this Stream source, string attributeName, string expectedValue)
        {
        return ValidateAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static bool ValidateAttributeValue(this MemoryStream source, string attributeName, string expectedValue)
        {
        return ValidateAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static bool ValidateAttributeValue(this TextReader source, string attributeName, string expectedValue)
        {
        return ValidateAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static bool ValidateAttributeValue(this FileInfo source, string attributeName, string expectedValue)
        {
        return ValidateAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static bool ValidateAttributeValue(this Uri source, string attributeName, string expectedValue)
        {
        return ValidateAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static bool ValidateAttributeValue(this HttpResponseMessage source, string attributeName, string expectedValue)
        {
        return ValidateAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static bool ValidateAttributeValue(this HttpContent source, string attributeName, string expectedValue)
        {
        return ValidateAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static bool ValidateAttributeValue(this DirectoryInfo source, string attributeName, string expectedValue)
        {
        return ValidateAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static bool ValidateAttributeValue(this JsonDocument source, string attributeName, string expectedValue)
        {
        return ValidateAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static bool ValidateAttributeValue(this object source, string attributeName, string expectedValue)
        {
        return ValidateAttributeValuePrivate(source, attributeName, expectedValue);
    }

    private static bool ValidateAttributeValuePrivate(object? __xmlSource, string attributeName, string expectedValue)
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
            var value = source.Attribute(attributeName)?.Value;
            return string.Equals(value, expectedValue, StringComparison.Ordinal);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ValidateAttributeValue was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ValidateAttributeValue is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ValidateAttributeValue.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ValidateAttributeValue.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ValidateAttributeValue.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ValidateAttributeValue completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ValidateAttributeValue.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ValidateAttributeValue could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ValidateAttributeValue could not complete the requested XML operation.", exception);
        }
    }
}