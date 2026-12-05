using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Validate;

public static class ValidateXmlAttributeAsHexColorExtensions
    {
    public static bool ValidateXmlAttributeAsHexColor(this XDocument source, string attributeName)
        {
        return ValidateXmlAttributeAsHexColorPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsHexColor(this XElement source, string attributeName)
        {
        return ValidateXmlAttributeAsHexColorPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsHexColor(this XNode source, string attributeName)
        {
        return ValidateXmlAttributeAsHexColorPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsHexColor(this XContainer source, string attributeName)
        {
        return ValidateXmlAttributeAsHexColorPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsHexColor(this XmlDocument source, string attributeName)
        {
        return ValidateXmlAttributeAsHexColorPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsHexColor(this XmlElement source, string attributeName)
        {
        return ValidateXmlAttributeAsHexColorPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsHexColor(this XmlNode source, string attributeName)
        {
        return ValidateXmlAttributeAsHexColorPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsHexColor(this string source, string attributeName)
        {
        return ValidateXmlAttributeAsHexColorPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsHexColor(this StringBuilder source, string attributeName)
        {
        return ValidateXmlAttributeAsHexColorPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsHexColor(this char[] source, string attributeName)
        {
        return ValidateXmlAttributeAsHexColorPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsHexColor(this byte[] source, string attributeName)
        {
        return ValidateXmlAttributeAsHexColorPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsHexColor(this Stream source, string attributeName)
        {
        return ValidateXmlAttributeAsHexColorPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsHexColor(this MemoryStream source, string attributeName)
        {
        return ValidateXmlAttributeAsHexColorPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsHexColor(this TextReader source, string attributeName)
        {
        return ValidateXmlAttributeAsHexColorPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsHexColor(this FileInfo source, string attributeName)
        {
        return ValidateXmlAttributeAsHexColorPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsHexColor(this Uri source, string attributeName)
        {
        return ValidateXmlAttributeAsHexColorPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsHexColor(this HttpResponseMessage source, string attributeName)
        {
        return ValidateXmlAttributeAsHexColorPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsHexColor(this HttpContent source, string attributeName)
        {
        return ValidateXmlAttributeAsHexColorPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsHexColor(this DirectoryInfo source, string attributeName)
        {
        return ValidateXmlAttributeAsHexColorPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsHexColor(this JsonDocument source, string attributeName)
        {
        return ValidateXmlAttributeAsHexColorPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsHexColor(this object source, string attributeName)
        {
        return ValidateXmlAttributeAsHexColorPrivate(source, attributeName);
    }

    private static bool ValidateXmlAttributeAsHexColorPrivate(object? __xmlSource, string attributeName)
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
            return value is not null && Regex.IsMatch(value, @"^#?(?:[0-9a-fA-F]{3}|[0-9a-fA-F]{6})$", RegexOptions.CultureInvariant);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ValidateXmlAttributeAsHexColor was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ValidateXmlAttributeAsHexColor is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ValidateXmlAttributeAsHexColor.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ValidateXmlAttributeAsHexColor.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ValidateXmlAttributeAsHexColor.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ValidateXmlAttributeAsHexColor completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ValidateXmlAttributeAsHexColor.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ValidateXmlAttributeAsHexColor could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ValidateXmlAttributeAsHexColor could not complete the requested XML operation.", exception);
        }
    }
}