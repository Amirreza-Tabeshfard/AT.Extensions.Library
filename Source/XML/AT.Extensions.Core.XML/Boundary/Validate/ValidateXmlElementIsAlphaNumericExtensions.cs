using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Validate;

public static class ValidateXmlElementIsAlphaNumericExtensions
    {
    public static bool ValidateXmlElementIsAlphaNumeric(this XDocument source)
        {
        return ValidateXmlElementIsAlphaNumericPrivate(source);
    }

    public static bool ValidateXmlElementIsAlphaNumeric(this XElement source)
        {
        return ValidateXmlElementIsAlphaNumericPrivate(source);
    }

    public static bool ValidateXmlElementIsAlphaNumeric(this XNode source)
        {
        return ValidateXmlElementIsAlphaNumericPrivate(source);
    }

    public static bool ValidateXmlElementIsAlphaNumeric(this XContainer source)
        {
        return ValidateXmlElementIsAlphaNumericPrivate(source);
    }

    public static bool ValidateXmlElementIsAlphaNumeric(this XmlDocument source)
        {
        return ValidateXmlElementIsAlphaNumericPrivate(source);
    }

    public static bool ValidateXmlElementIsAlphaNumeric(this XmlElement source)
        {
        return ValidateXmlElementIsAlphaNumericPrivate(source);
    }

    public static bool ValidateXmlElementIsAlphaNumeric(this XmlNode source)
        {
        return ValidateXmlElementIsAlphaNumericPrivate(source);
    }

    public static bool ValidateXmlElementIsAlphaNumeric(this string source)
        {
        return ValidateXmlElementIsAlphaNumericPrivate(source);
    }

    public static bool ValidateXmlElementIsAlphaNumeric(this StringBuilder source)
        {
        return ValidateXmlElementIsAlphaNumericPrivate(source);
    }

    public static bool ValidateXmlElementIsAlphaNumeric(this char[] source)
        {
        return ValidateXmlElementIsAlphaNumericPrivate(source);
    }

    public static bool ValidateXmlElementIsAlphaNumeric(this byte[] source)
        {
        return ValidateXmlElementIsAlphaNumericPrivate(source);
    }

    public static bool ValidateXmlElementIsAlphaNumeric(this Stream source)
        {
        return ValidateXmlElementIsAlphaNumericPrivate(source);
    }

    public static bool ValidateXmlElementIsAlphaNumeric(this MemoryStream source)
        {
        return ValidateXmlElementIsAlphaNumericPrivate(source);
    }

    public static bool ValidateXmlElementIsAlphaNumeric(this TextReader source)
        {
        return ValidateXmlElementIsAlphaNumericPrivate(source);
    }

    public static bool ValidateXmlElementIsAlphaNumeric(this FileInfo source)
        {
        return ValidateXmlElementIsAlphaNumericPrivate(source);
    }

    public static bool ValidateXmlElementIsAlphaNumeric(this Uri source)
        {
        return ValidateXmlElementIsAlphaNumericPrivate(source);
    }

    public static bool ValidateXmlElementIsAlphaNumeric(this HttpResponseMessage source)
        {
        return ValidateXmlElementIsAlphaNumericPrivate(source);
    }

    public static bool ValidateXmlElementIsAlphaNumeric(this HttpContent source)
        {
        return ValidateXmlElementIsAlphaNumericPrivate(source);
    }

    public static bool ValidateXmlElementIsAlphaNumeric(this DirectoryInfo source)
        {
        return ValidateXmlElementIsAlphaNumericPrivate(source);
    }

    public static bool ValidateXmlElementIsAlphaNumeric(this JsonDocument source)
        {
        return ValidateXmlElementIsAlphaNumericPrivate(source);
    }

    public static bool ValidateXmlElementIsAlphaNumeric(this object source)
        {
        return ValidateXmlElementIsAlphaNumericPrivate(source);
    }

    private static bool ValidateXmlElementIsAlphaNumericPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            var value = source is XElement element ? element.Value : (source as XDocument)?.Root?.Value ?? string.Empty;
            return value.Length > 0 && Regex.IsMatch(value, "^[a-zA-Z0-9]+$", RegexOptions.CultureInvariant);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ValidateXmlElementIsAlphaNumeric was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ValidateXmlElementIsAlphaNumeric is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ValidateXmlElementIsAlphaNumeric.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ValidateXmlElementIsAlphaNumeric.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ValidateXmlElementIsAlphaNumeric.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ValidateXmlElementIsAlphaNumeric completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ValidateXmlElementIsAlphaNumeric.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ValidateXmlElementIsAlphaNumeric could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ValidateXmlElementIsAlphaNumeric could not complete the requested XML operation.", exception);
        }
    }
}