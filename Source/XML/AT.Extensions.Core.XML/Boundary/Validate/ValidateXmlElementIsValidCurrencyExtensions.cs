using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Validate;

public static class ValidateXmlElementIsValidCurrencyExtensions
    {
    public static bool ValidateXmlElementIsValidCurrency(this XDocument source)
        {
        return ValidateXmlElementIsValidCurrencyPrivate(source);
    }

    public static bool ValidateXmlElementIsValidCurrency(this XElement source)
        {
        return ValidateXmlElementIsValidCurrencyPrivate(source);
    }

    public static bool ValidateXmlElementIsValidCurrency(this XNode source)
        {
        return ValidateXmlElementIsValidCurrencyPrivate(source);
    }

    public static bool ValidateXmlElementIsValidCurrency(this XContainer source)
        {
        return ValidateXmlElementIsValidCurrencyPrivate(source);
    }

    public static bool ValidateXmlElementIsValidCurrency(this XmlDocument source)
        {
        return ValidateXmlElementIsValidCurrencyPrivate(source);
    }

    public static bool ValidateXmlElementIsValidCurrency(this XmlElement source)
        {
        return ValidateXmlElementIsValidCurrencyPrivate(source);
    }

    public static bool ValidateXmlElementIsValidCurrency(this XmlNode source)
        {
        return ValidateXmlElementIsValidCurrencyPrivate(source);
    }

    public static bool ValidateXmlElementIsValidCurrency(this string source)
        {
        return ValidateXmlElementIsValidCurrencyPrivate(source);
    }

    public static bool ValidateXmlElementIsValidCurrency(this StringBuilder source)
        {
        return ValidateXmlElementIsValidCurrencyPrivate(source);
    }

    public static bool ValidateXmlElementIsValidCurrency(this char[] source)
        {
        return ValidateXmlElementIsValidCurrencyPrivate(source);
    }

    public static bool ValidateXmlElementIsValidCurrency(this byte[] source)
        {
        return ValidateXmlElementIsValidCurrencyPrivate(source);
    }

    public static bool ValidateXmlElementIsValidCurrency(this Stream source)
        {
        return ValidateXmlElementIsValidCurrencyPrivate(source);
    }

    public static bool ValidateXmlElementIsValidCurrency(this MemoryStream source)
        {
        return ValidateXmlElementIsValidCurrencyPrivate(source);
    }

    public static bool ValidateXmlElementIsValidCurrency(this TextReader source)
        {
        return ValidateXmlElementIsValidCurrencyPrivate(source);
    }

    public static bool ValidateXmlElementIsValidCurrency(this FileInfo source)
        {
        return ValidateXmlElementIsValidCurrencyPrivate(source);
    }

    public static bool ValidateXmlElementIsValidCurrency(this Uri source)
        {
        return ValidateXmlElementIsValidCurrencyPrivate(source);
    }

    public static bool ValidateXmlElementIsValidCurrency(this HttpResponseMessage source)
        {
        return ValidateXmlElementIsValidCurrencyPrivate(source);
    }

    public static bool ValidateXmlElementIsValidCurrency(this HttpContent source)
        {
        return ValidateXmlElementIsValidCurrencyPrivate(source);
    }

    public static bool ValidateXmlElementIsValidCurrency(this DirectoryInfo source)
        {
        return ValidateXmlElementIsValidCurrencyPrivate(source);
    }

    public static bool ValidateXmlElementIsValidCurrency(this JsonDocument source)
        {
        return ValidateXmlElementIsValidCurrencyPrivate(source);
    }

    public static bool ValidateXmlElementIsValidCurrency(this object source)
        {
        return ValidateXmlElementIsValidCurrencyPrivate(source);
    }

    private static bool ValidateXmlElementIsValidCurrencyPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            var value = source is XElement element ? element.Value : (source as XDocument)?.Root?.Value ?? string.Empty;
            return decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out _);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ValidateXmlElementIsValidCurrency was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ValidateXmlElementIsValidCurrency is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ValidateXmlElementIsValidCurrency.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ValidateXmlElementIsValidCurrency.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ValidateXmlElementIsValidCurrency.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ValidateXmlElementIsValidCurrency completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ValidateXmlElementIsValidCurrency.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ValidateXmlElementIsValidCurrency could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ValidateXmlElementIsValidCurrency could not complete the requested XML operation.", exception);
        }
    }
}