using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Validate;

public static class ValidateXmlAttributeLengthExtensions
    {
    public static bool ValidateXmlAttributeLength(this XDocument source, string attributeName, int maximum)
        {
        return ValidateXmlAttributeLengthPrivate(source, attributeName, maximum);
    }

    public static bool ValidateXmlAttributeLength(this XElement source, string attributeName, int maximum)
        {
        return ValidateXmlAttributeLengthPrivate(source, attributeName, maximum);
    }

    public static bool ValidateXmlAttributeLength(this XNode source, string attributeName, int maximum)
        {
        return ValidateXmlAttributeLengthPrivate(source, attributeName, maximum);
    }

    public static bool ValidateXmlAttributeLength(this XContainer source, string attributeName, int maximum)
        {
        return ValidateXmlAttributeLengthPrivate(source, attributeName, maximum);
    }

    public static bool ValidateXmlAttributeLength(this XmlDocument source, string attributeName, int maximum)
        {
        return ValidateXmlAttributeLengthPrivate(source, attributeName, maximum);
    }

    public static bool ValidateXmlAttributeLength(this XmlElement source, string attributeName, int maximum)
        {
        return ValidateXmlAttributeLengthPrivate(source, attributeName, maximum);
    }

    public static bool ValidateXmlAttributeLength(this XmlNode source, string attributeName, int maximum)
        {
        return ValidateXmlAttributeLengthPrivate(source, attributeName, maximum);
    }

    public static bool ValidateXmlAttributeLength(this string source, string attributeName, int maximum)
        {
        return ValidateXmlAttributeLengthPrivate(source, attributeName, maximum);
    }

    public static bool ValidateXmlAttributeLength(this StringBuilder source, string attributeName, int maximum)
        {
        return ValidateXmlAttributeLengthPrivate(source, attributeName, maximum);
    }

    public static bool ValidateXmlAttributeLength(this char[] source, string attributeName, int maximum)
        {
        return ValidateXmlAttributeLengthPrivate(source, attributeName, maximum);
    }

    public static bool ValidateXmlAttributeLength(this byte[] source, string attributeName, int maximum)
        {
        return ValidateXmlAttributeLengthPrivate(source, attributeName, maximum);
    }

    public static bool ValidateXmlAttributeLength(this Stream source, string attributeName, int maximum)
        {
        return ValidateXmlAttributeLengthPrivate(source, attributeName, maximum);
    }

    public static bool ValidateXmlAttributeLength(this MemoryStream source, string attributeName, int maximum)
        {
        return ValidateXmlAttributeLengthPrivate(source, attributeName, maximum);
    }

    public static bool ValidateXmlAttributeLength(this TextReader source, string attributeName, int maximum)
        {
        return ValidateXmlAttributeLengthPrivate(source, attributeName, maximum);
    }

    public static bool ValidateXmlAttributeLength(this FileInfo source, string attributeName, int maximum)
        {
        return ValidateXmlAttributeLengthPrivate(source, attributeName, maximum);
    }

    public static bool ValidateXmlAttributeLength(this Uri source, string attributeName, int maximum)
        {
        return ValidateXmlAttributeLengthPrivate(source, attributeName, maximum);
    }

    public static bool ValidateXmlAttributeLength(this HttpResponseMessage source, string attributeName, int maximum)
        {
        return ValidateXmlAttributeLengthPrivate(source, attributeName, maximum);
    }

    public static bool ValidateXmlAttributeLength(this HttpContent source, string attributeName, int maximum)
        {
        return ValidateXmlAttributeLengthPrivate(source, attributeName, maximum);
    }

    public static bool ValidateXmlAttributeLength(this DirectoryInfo source, string attributeName, int maximum)
        {
        return ValidateXmlAttributeLengthPrivate(source, attributeName, maximum);
    }

    public static bool ValidateXmlAttributeLength(this JsonDocument source, string attributeName, int maximum)
        {
        return ValidateXmlAttributeLengthPrivate(source, attributeName, maximum);
    }

    public static bool ValidateXmlAttributeLength(this object source, string attributeName, int maximum)
        {
        return ValidateXmlAttributeLengthPrivate(source, attributeName, maximum);
    }

    private static bool ValidateXmlAttributeLengthPrivate(object? __xmlSource, string attributeName, int maximum)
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
            return value is not null && value.Length <= maximum;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ValidateXmlAttributeLength was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ValidateXmlAttributeLength is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ValidateXmlAttributeLength.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ValidateXmlAttributeLength.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ValidateXmlAttributeLength.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ValidateXmlAttributeLength completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ValidateXmlAttributeLength.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ValidateXmlAttributeLength could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ValidateXmlAttributeLength could not complete the requested XML operation.", exception);
        }
    }
}