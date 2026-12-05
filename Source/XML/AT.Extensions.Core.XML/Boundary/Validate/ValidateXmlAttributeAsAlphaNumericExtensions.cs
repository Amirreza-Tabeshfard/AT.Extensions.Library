using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Validate;

public static class ValidateXmlAttributeAsAlphaNumericExtensions
    {
    public static bool ValidateXmlAttributeAsAlphaNumeric(this XDocument source, string attributeName)
        {
        return ValidateXmlAttributeAsAlphaNumericPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsAlphaNumeric(this XElement source, string attributeName)
        {
        return ValidateXmlAttributeAsAlphaNumericPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsAlphaNumeric(this XNode source, string attributeName)
        {
        return ValidateXmlAttributeAsAlphaNumericPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsAlphaNumeric(this XContainer source, string attributeName)
        {
        return ValidateXmlAttributeAsAlphaNumericPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsAlphaNumeric(this XmlDocument source, string attributeName)
        {
        return ValidateXmlAttributeAsAlphaNumericPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsAlphaNumeric(this XmlElement source, string attributeName)
        {
        return ValidateXmlAttributeAsAlphaNumericPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsAlphaNumeric(this XmlNode source, string attributeName)
        {
        return ValidateXmlAttributeAsAlphaNumericPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsAlphaNumeric(this string source, string attributeName)
        {
        return ValidateXmlAttributeAsAlphaNumericPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsAlphaNumeric(this StringBuilder source, string attributeName)
        {
        return ValidateXmlAttributeAsAlphaNumericPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsAlphaNumeric(this char[] source, string attributeName)
        {
        return ValidateXmlAttributeAsAlphaNumericPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsAlphaNumeric(this byte[] source, string attributeName)
        {
        return ValidateXmlAttributeAsAlphaNumericPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsAlphaNumeric(this Stream source, string attributeName)
        {
        return ValidateXmlAttributeAsAlphaNumericPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsAlphaNumeric(this MemoryStream source, string attributeName)
        {
        return ValidateXmlAttributeAsAlphaNumericPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsAlphaNumeric(this TextReader source, string attributeName)
        {
        return ValidateXmlAttributeAsAlphaNumericPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsAlphaNumeric(this FileInfo source, string attributeName)
        {
        return ValidateXmlAttributeAsAlphaNumericPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsAlphaNumeric(this Uri source, string attributeName)
        {
        return ValidateXmlAttributeAsAlphaNumericPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsAlphaNumeric(this HttpResponseMessage source, string attributeName)
        {
        return ValidateXmlAttributeAsAlphaNumericPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsAlphaNumeric(this HttpContent source, string attributeName)
        {
        return ValidateXmlAttributeAsAlphaNumericPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsAlphaNumeric(this DirectoryInfo source, string attributeName)
        {
        return ValidateXmlAttributeAsAlphaNumericPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsAlphaNumeric(this JsonDocument source, string attributeName)
        {
        return ValidateXmlAttributeAsAlphaNumericPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsAlphaNumeric(this object source, string attributeName)
        {
        return ValidateXmlAttributeAsAlphaNumericPrivate(source, attributeName);
    }

    private static bool ValidateXmlAttributeAsAlphaNumericPrivate(object? __xmlSource, string attributeName)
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
            return value is not null && Regex.IsMatch(value, "^[a-zA-Z0-9]+$", RegexOptions.CultureInvariant);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ValidateXmlAttributeAsAlphaNumeric was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ValidateXmlAttributeAsAlphaNumeric is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ValidateXmlAttributeAsAlphaNumeric.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ValidateXmlAttributeAsAlphaNumeric.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ValidateXmlAttributeAsAlphaNumeric.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ValidateXmlAttributeAsAlphaNumeric completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ValidateXmlAttributeAsAlphaNumeric.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ValidateXmlAttributeAsAlphaNumeric could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ValidateXmlAttributeAsAlphaNumeric could not complete the requested XML operation.", exception);
        }
    }
}