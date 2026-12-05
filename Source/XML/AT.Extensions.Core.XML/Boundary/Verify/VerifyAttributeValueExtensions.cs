using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Verify;

public static class VerifyAttributeValueExtensions
    {
    public static bool VerifyAttributeValue(this XDocument source, string attributeName, string expectedValue)
        {
        return VerifyAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static bool VerifyAttributeValue(this XElement source, string attributeName, string expectedValue)
        {
        return VerifyAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static bool VerifyAttributeValue(this XNode source, string attributeName, string expectedValue)
        {
        return VerifyAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static bool VerifyAttributeValue(this XContainer source, string attributeName, string expectedValue)
        {
        return VerifyAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static bool VerifyAttributeValue(this XmlDocument source, string attributeName, string expectedValue)
        {
        return VerifyAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static bool VerifyAttributeValue(this XmlElement source, string attributeName, string expectedValue)
        {
        return VerifyAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static bool VerifyAttributeValue(this XmlNode source, string attributeName, string expectedValue)
        {
        return VerifyAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static bool VerifyAttributeValue(this string source, string attributeName, string expectedValue)
        {
        return VerifyAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static bool VerifyAttributeValue(this StringBuilder source, string attributeName, string expectedValue)
        {
        return VerifyAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static bool VerifyAttributeValue(this char[] source, string attributeName, string expectedValue)
        {
        return VerifyAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static bool VerifyAttributeValue(this byte[] source, string attributeName, string expectedValue)
        {
        return VerifyAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static bool VerifyAttributeValue(this Stream source, string attributeName, string expectedValue)
        {
        return VerifyAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static bool VerifyAttributeValue(this MemoryStream source, string attributeName, string expectedValue)
        {
        return VerifyAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static bool VerifyAttributeValue(this TextReader source, string attributeName, string expectedValue)
        {
        return VerifyAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static bool VerifyAttributeValue(this FileInfo source, string attributeName, string expectedValue)
        {
        return VerifyAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static bool VerifyAttributeValue(this Uri source, string attributeName, string expectedValue)
        {
        return VerifyAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static bool VerifyAttributeValue(this HttpResponseMessage source, string attributeName, string expectedValue)
        {
        return VerifyAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static bool VerifyAttributeValue(this HttpContent source, string attributeName, string expectedValue)
        {
        return VerifyAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static bool VerifyAttributeValue(this DirectoryInfo source, string attributeName, string expectedValue)
        {
        return VerifyAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static bool VerifyAttributeValue(this JsonDocument source, string attributeName, string expectedValue)
        {
        return VerifyAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static bool VerifyAttributeValue(this object source, string attributeName, string expectedValue)
        {
        return VerifyAttributeValuePrivate(source, attributeName, expectedValue);
    }

    private static bool VerifyAttributeValuePrivate(object? __xmlSource, string attributeName, string expectedValue)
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
            return string.Equals(source.Attribute(attributeName)?.Value, expectedValue, StringComparison.Ordinal);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for VerifyAttributeValue was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to VerifyAttributeValue is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for VerifyAttributeValue.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for VerifyAttributeValue.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during VerifyAttributeValue.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before VerifyAttributeValue completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by VerifyAttributeValue.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation VerifyAttributeValue could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("VerifyAttributeValue could not complete the requested XML operation.", exception);
        }
    }
}