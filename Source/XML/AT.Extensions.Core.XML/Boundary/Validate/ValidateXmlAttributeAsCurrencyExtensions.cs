using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Validate;

public static class ValidateXmlAttributeAsCurrencyExtensions
    {
    public static bool ValidateXmlAttributeAsCurrency(this XDocument source, string attributeName)
        {
        return ValidateXmlAttributeAsCurrencyPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsCurrency(this XElement source, string attributeName)
        {
        return ValidateXmlAttributeAsCurrencyPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsCurrency(this XNode source, string attributeName)
        {
        return ValidateXmlAttributeAsCurrencyPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsCurrency(this XContainer source, string attributeName)
        {
        return ValidateXmlAttributeAsCurrencyPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsCurrency(this XmlDocument source, string attributeName)
        {
        return ValidateXmlAttributeAsCurrencyPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsCurrency(this XmlElement source, string attributeName)
        {
        return ValidateXmlAttributeAsCurrencyPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsCurrency(this XmlNode source, string attributeName)
        {
        return ValidateXmlAttributeAsCurrencyPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsCurrency(this string source, string attributeName)
        {
        return ValidateXmlAttributeAsCurrencyPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsCurrency(this StringBuilder source, string attributeName)
        {
        return ValidateXmlAttributeAsCurrencyPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsCurrency(this char[] source, string attributeName)
        {
        return ValidateXmlAttributeAsCurrencyPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsCurrency(this byte[] source, string attributeName)
        {
        return ValidateXmlAttributeAsCurrencyPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsCurrency(this Stream source, string attributeName)
        {
        return ValidateXmlAttributeAsCurrencyPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsCurrency(this MemoryStream source, string attributeName)
        {
        return ValidateXmlAttributeAsCurrencyPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsCurrency(this TextReader source, string attributeName)
        {
        return ValidateXmlAttributeAsCurrencyPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsCurrency(this FileInfo source, string attributeName)
        {
        return ValidateXmlAttributeAsCurrencyPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsCurrency(this Uri source, string attributeName)
        {
        return ValidateXmlAttributeAsCurrencyPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsCurrency(this HttpResponseMessage source, string attributeName)
        {
        return ValidateXmlAttributeAsCurrencyPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsCurrency(this HttpContent source, string attributeName)
        {
        return ValidateXmlAttributeAsCurrencyPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsCurrency(this DirectoryInfo source, string attributeName)
        {
        return ValidateXmlAttributeAsCurrencyPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsCurrency(this JsonDocument source, string attributeName)
        {
        return ValidateXmlAttributeAsCurrencyPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsCurrency(this object source, string attributeName)
        {
        return ValidateXmlAttributeAsCurrencyPrivate(source, attributeName);
    }

    private static bool ValidateXmlAttributeAsCurrencyPrivate(object? __xmlSource, string attributeName)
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
            return decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out _);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ValidateXmlAttributeAsCurrency was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ValidateXmlAttributeAsCurrency is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ValidateXmlAttributeAsCurrency.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ValidateXmlAttributeAsCurrency.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ValidateXmlAttributeAsCurrency.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ValidateXmlAttributeAsCurrency completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ValidateXmlAttributeAsCurrency.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ValidateXmlAttributeAsCurrency could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ValidateXmlAttributeAsCurrency could not complete the requested XML operation.", exception);
        }
    }
}