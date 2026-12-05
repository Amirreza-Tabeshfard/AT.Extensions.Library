using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Validate;

public static class ValidateXmlElementIsValidPhoneNumberExtensions
    {
    public static bool ValidateXmlElementIsValidPhoneNumber(this XDocument source)
        {
        return ValidateXmlElementIsValidPhoneNumberPrivate(source);
    }

    public static bool ValidateXmlElementIsValidPhoneNumber(this XElement source)
        {
        return ValidateXmlElementIsValidPhoneNumberPrivate(source);
    }

    public static bool ValidateXmlElementIsValidPhoneNumber(this XNode source)
        {
        return ValidateXmlElementIsValidPhoneNumberPrivate(source);
    }

    public static bool ValidateXmlElementIsValidPhoneNumber(this XContainer source)
        {
        return ValidateXmlElementIsValidPhoneNumberPrivate(source);
    }

    public static bool ValidateXmlElementIsValidPhoneNumber(this XmlDocument source)
        {
        return ValidateXmlElementIsValidPhoneNumberPrivate(source);
    }

    public static bool ValidateXmlElementIsValidPhoneNumber(this XmlElement source)
        {
        return ValidateXmlElementIsValidPhoneNumberPrivate(source);
    }

    public static bool ValidateXmlElementIsValidPhoneNumber(this XmlNode source)
        {
        return ValidateXmlElementIsValidPhoneNumberPrivate(source);
    }

    public static bool ValidateXmlElementIsValidPhoneNumber(this string source)
        {
        return ValidateXmlElementIsValidPhoneNumberPrivate(source);
    }

    public static bool ValidateXmlElementIsValidPhoneNumber(this StringBuilder source)
        {
        return ValidateXmlElementIsValidPhoneNumberPrivate(source);
    }

    public static bool ValidateXmlElementIsValidPhoneNumber(this char[] source)
        {
        return ValidateXmlElementIsValidPhoneNumberPrivate(source);
    }

    public static bool ValidateXmlElementIsValidPhoneNumber(this byte[] source)
        {
        return ValidateXmlElementIsValidPhoneNumberPrivate(source);
    }

    public static bool ValidateXmlElementIsValidPhoneNumber(this Stream source)
        {
        return ValidateXmlElementIsValidPhoneNumberPrivate(source);
    }

    public static bool ValidateXmlElementIsValidPhoneNumber(this MemoryStream source)
        {
        return ValidateXmlElementIsValidPhoneNumberPrivate(source);
    }

    public static bool ValidateXmlElementIsValidPhoneNumber(this TextReader source)
        {
        return ValidateXmlElementIsValidPhoneNumberPrivate(source);
    }

    public static bool ValidateXmlElementIsValidPhoneNumber(this FileInfo source)
        {
        return ValidateXmlElementIsValidPhoneNumberPrivate(source);
    }

    public static bool ValidateXmlElementIsValidPhoneNumber(this Uri source)
        {
        return ValidateXmlElementIsValidPhoneNumberPrivate(source);
    }

    public static bool ValidateXmlElementIsValidPhoneNumber(this HttpResponseMessage source)
        {
        return ValidateXmlElementIsValidPhoneNumberPrivate(source);
    }

    public static bool ValidateXmlElementIsValidPhoneNumber(this HttpContent source)
        {
        return ValidateXmlElementIsValidPhoneNumberPrivate(source);
    }

    public static bool ValidateXmlElementIsValidPhoneNumber(this DirectoryInfo source)
        {
        return ValidateXmlElementIsValidPhoneNumberPrivate(source);
    }

    public static bool ValidateXmlElementIsValidPhoneNumber(this JsonDocument source)
        {
        return ValidateXmlElementIsValidPhoneNumberPrivate(source);
    }

    public static bool ValidateXmlElementIsValidPhoneNumber(this object source)
        {
        return ValidateXmlElementIsValidPhoneNumberPrivate(source);
    }

    private static bool ValidateXmlElementIsValidPhoneNumberPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            var value = source is XElement element ? element.Value : (source as XDocument)?.Root?.Value ?? string.Empty;
            return Regex.IsMatch(value, @"^\+?[0-9 ()-]{7,20}$", RegexOptions.CultureInvariant);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ValidateXmlElementIsValidPhoneNumber was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ValidateXmlElementIsValidPhoneNumber is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ValidateXmlElementIsValidPhoneNumber.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ValidateXmlElementIsValidPhoneNumber.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ValidateXmlElementIsValidPhoneNumber.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ValidateXmlElementIsValidPhoneNumber completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ValidateXmlElementIsValidPhoneNumber.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ValidateXmlElementIsValidPhoneNumber could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ValidateXmlElementIsValidPhoneNumber could not complete the requested XML operation.", exception);
        }
    }
}