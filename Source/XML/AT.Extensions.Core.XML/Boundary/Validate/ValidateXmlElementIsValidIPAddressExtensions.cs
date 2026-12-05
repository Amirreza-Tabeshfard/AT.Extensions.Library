using System.Net;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Validate;

public static class ValidateXmlElementIsValidIPAddressExtensions
    {
    public static bool ValidateXmlElementIsValidIPAddress(this XDocument source)
        {
        return ValidateXmlElementIsValidIPAddressPrivate(source);
    }

    public static bool ValidateXmlElementIsValidIPAddress(this XElement source)
        {
        return ValidateXmlElementIsValidIPAddressPrivate(source);
    }

    public static bool ValidateXmlElementIsValidIPAddress(this XNode source)
        {
        return ValidateXmlElementIsValidIPAddressPrivate(source);
    }

    public static bool ValidateXmlElementIsValidIPAddress(this XContainer source)
        {
        return ValidateXmlElementIsValidIPAddressPrivate(source);
    }

    public static bool ValidateXmlElementIsValidIPAddress(this XmlDocument source)
        {
        return ValidateXmlElementIsValidIPAddressPrivate(source);
    }

    public static bool ValidateXmlElementIsValidIPAddress(this XmlElement source)
        {
        return ValidateXmlElementIsValidIPAddressPrivate(source);
    }

    public static bool ValidateXmlElementIsValidIPAddress(this XmlNode source)
        {
        return ValidateXmlElementIsValidIPAddressPrivate(source);
    }

    public static bool ValidateXmlElementIsValidIPAddress(this string source)
        {
        return ValidateXmlElementIsValidIPAddressPrivate(source);
    }

    public static bool ValidateXmlElementIsValidIPAddress(this StringBuilder source)
        {
        return ValidateXmlElementIsValidIPAddressPrivate(source);
    }

    public static bool ValidateXmlElementIsValidIPAddress(this char[] source)
        {
        return ValidateXmlElementIsValidIPAddressPrivate(source);
    }

    public static bool ValidateXmlElementIsValidIPAddress(this byte[] source)
        {
        return ValidateXmlElementIsValidIPAddressPrivate(source);
    }

    public static bool ValidateXmlElementIsValidIPAddress(this Stream source)
        {
        return ValidateXmlElementIsValidIPAddressPrivate(source);
    }

    public static bool ValidateXmlElementIsValidIPAddress(this MemoryStream source)
        {
        return ValidateXmlElementIsValidIPAddressPrivate(source);
    }

    public static bool ValidateXmlElementIsValidIPAddress(this TextReader source)
        {
        return ValidateXmlElementIsValidIPAddressPrivate(source);
    }

    public static bool ValidateXmlElementIsValidIPAddress(this FileInfo source)
        {
        return ValidateXmlElementIsValidIPAddressPrivate(source);
    }

    public static bool ValidateXmlElementIsValidIPAddress(this Uri source)
        {
        return ValidateXmlElementIsValidIPAddressPrivate(source);
    }

    public static bool ValidateXmlElementIsValidIPAddress(this HttpResponseMessage source)
        {
        return ValidateXmlElementIsValidIPAddressPrivate(source);
    }

    public static bool ValidateXmlElementIsValidIPAddress(this HttpContent source)
        {
        return ValidateXmlElementIsValidIPAddressPrivate(source);
    }

    public static bool ValidateXmlElementIsValidIPAddress(this DirectoryInfo source)
        {
        return ValidateXmlElementIsValidIPAddressPrivate(source);
    }

    public static bool ValidateXmlElementIsValidIPAddress(this JsonDocument source)
        {
        return ValidateXmlElementIsValidIPAddressPrivate(source);
    }

    public static bool ValidateXmlElementIsValidIPAddress(this object source)
        {
        return ValidateXmlElementIsValidIPAddressPrivate(source);
    }

    private static bool ValidateXmlElementIsValidIPAddressPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            var value = source is XElement element ? element.Value : (source as XDocument)?.Root?.Value ?? string.Empty;
            return IPAddress.TryParse(value, out _);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ValidateXmlElementIsValidIPAddress was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ValidateXmlElementIsValidIPAddress is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ValidateXmlElementIsValidIPAddress.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ValidateXmlElementIsValidIPAddress.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ValidateXmlElementIsValidIPAddress.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ValidateXmlElementIsValidIPAddress completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ValidateXmlElementIsValidIPAddress.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ValidateXmlElementIsValidIPAddress could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ValidateXmlElementIsValidIPAddress could not complete the requested XML operation.", exception);
        }
    }
}