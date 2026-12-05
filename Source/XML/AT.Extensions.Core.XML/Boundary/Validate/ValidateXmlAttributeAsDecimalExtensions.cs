using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Validate;

public static class ValidateXmlAttributeAsDecimalExtensions
    {
    public static bool ValidateXmlAttributeAsDecimal(this XDocument source, string attributeName)
        {
        return ValidateXmlAttributeAsDecimalPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsDecimal(this XElement source, string attributeName)
        {
        return ValidateXmlAttributeAsDecimalPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsDecimal(this XNode source, string attributeName)
        {
        return ValidateXmlAttributeAsDecimalPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsDecimal(this XContainer source, string attributeName)
        {
        return ValidateXmlAttributeAsDecimalPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsDecimal(this XmlDocument source, string attributeName)
        {
        return ValidateXmlAttributeAsDecimalPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsDecimal(this XmlElement source, string attributeName)
        {
        return ValidateXmlAttributeAsDecimalPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsDecimal(this XmlNode source, string attributeName)
        {
        return ValidateXmlAttributeAsDecimalPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsDecimal(this string source, string attributeName)
        {
        return ValidateXmlAttributeAsDecimalPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsDecimal(this StringBuilder source, string attributeName)
        {
        return ValidateXmlAttributeAsDecimalPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsDecimal(this char[] source, string attributeName)
        {
        return ValidateXmlAttributeAsDecimalPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsDecimal(this byte[] source, string attributeName)
        {
        return ValidateXmlAttributeAsDecimalPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsDecimal(this Stream source, string attributeName)
        {
        return ValidateXmlAttributeAsDecimalPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsDecimal(this MemoryStream source, string attributeName)
        {
        return ValidateXmlAttributeAsDecimalPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsDecimal(this TextReader source, string attributeName)
        {
        return ValidateXmlAttributeAsDecimalPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsDecimal(this FileInfo source, string attributeName)
        {
        return ValidateXmlAttributeAsDecimalPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsDecimal(this Uri source, string attributeName)
        {
        return ValidateXmlAttributeAsDecimalPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsDecimal(this HttpResponseMessage source, string attributeName)
        {
        return ValidateXmlAttributeAsDecimalPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsDecimal(this HttpContent source, string attributeName)
        {
        return ValidateXmlAttributeAsDecimalPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsDecimal(this DirectoryInfo source, string attributeName)
        {
        return ValidateXmlAttributeAsDecimalPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsDecimal(this JsonDocument source, string attributeName)
        {
        return ValidateXmlAttributeAsDecimalPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsDecimal(this object source, string attributeName)
        {
        return ValidateXmlAttributeAsDecimalPrivate(source, attributeName);
    }

    private static bool ValidateXmlAttributeAsDecimalPrivate(object? __xmlSource, string attributeName)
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
            throw new InvalidOperationException("A required argument for ValidateXmlAttributeAsDecimal was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ValidateXmlAttributeAsDecimal is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ValidateXmlAttributeAsDecimal.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ValidateXmlAttributeAsDecimal.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ValidateXmlAttributeAsDecimal.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ValidateXmlAttributeAsDecimal completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ValidateXmlAttributeAsDecimal.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ValidateXmlAttributeAsDecimal could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ValidateXmlAttributeAsDecimal could not complete the requested XML operation.", exception);
        }
    }
}