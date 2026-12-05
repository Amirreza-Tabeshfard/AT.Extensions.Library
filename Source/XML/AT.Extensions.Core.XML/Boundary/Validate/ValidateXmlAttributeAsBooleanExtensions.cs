using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Validate;

public static class ValidateXmlAttributeAsBooleanExtensions
    {
    public static bool ValidateXmlAttributeAsBoolean(this XDocument source, string attributeName)
        {
        return ValidateXmlAttributeAsBooleanPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsBoolean(this XElement source, string attributeName)
        {
        return ValidateXmlAttributeAsBooleanPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsBoolean(this XNode source, string attributeName)
        {
        return ValidateXmlAttributeAsBooleanPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsBoolean(this XContainer source, string attributeName)
        {
        return ValidateXmlAttributeAsBooleanPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsBoolean(this XmlDocument source, string attributeName)
        {
        return ValidateXmlAttributeAsBooleanPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsBoolean(this XmlElement source, string attributeName)
        {
        return ValidateXmlAttributeAsBooleanPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsBoolean(this XmlNode source, string attributeName)
        {
        return ValidateXmlAttributeAsBooleanPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsBoolean(this string source, string attributeName)
        {
        return ValidateXmlAttributeAsBooleanPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsBoolean(this StringBuilder source, string attributeName)
        {
        return ValidateXmlAttributeAsBooleanPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsBoolean(this char[] source, string attributeName)
        {
        return ValidateXmlAttributeAsBooleanPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsBoolean(this byte[] source, string attributeName)
        {
        return ValidateXmlAttributeAsBooleanPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsBoolean(this Stream source, string attributeName)
        {
        return ValidateXmlAttributeAsBooleanPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsBoolean(this MemoryStream source, string attributeName)
        {
        return ValidateXmlAttributeAsBooleanPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsBoolean(this TextReader source, string attributeName)
        {
        return ValidateXmlAttributeAsBooleanPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsBoolean(this FileInfo source, string attributeName)
        {
        return ValidateXmlAttributeAsBooleanPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsBoolean(this Uri source, string attributeName)
        {
        return ValidateXmlAttributeAsBooleanPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsBoolean(this HttpResponseMessage source, string attributeName)
        {
        return ValidateXmlAttributeAsBooleanPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsBoolean(this HttpContent source, string attributeName)
        {
        return ValidateXmlAttributeAsBooleanPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsBoolean(this DirectoryInfo source, string attributeName)
        {
        return ValidateXmlAttributeAsBooleanPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsBoolean(this JsonDocument source, string attributeName)
        {
        return ValidateXmlAttributeAsBooleanPrivate(source, attributeName);
    }

    public static bool ValidateXmlAttributeAsBoolean(this object source, string attributeName)
        {
        return ValidateXmlAttributeAsBooleanPrivate(source, attributeName);
    }

    private static bool ValidateXmlAttributeAsBooleanPrivate(object? __xmlSource, string attributeName)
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
            return bool.TryParse(value, out _);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ValidateXmlAttributeAsBoolean was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ValidateXmlAttributeAsBoolean is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ValidateXmlAttributeAsBoolean.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ValidateXmlAttributeAsBoolean.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ValidateXmlAttributeAsBoolean.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ValidateXmlAttributeAsBoolean completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ValidateXmlAttributeAsBoolean.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ValidateXmlAttributeAsBoolean could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ValidateXmlAttributeAsBoolean could not complete the requested XML operation.", exception);
        }
    }
}