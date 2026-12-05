using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Validate;

public static class ValidateAttributeIsUpperCaseExtensions
    {
    public static bool ValidateAttributeIsUpperCase(this XDocument source, string attributeName)
        {
        return ValidateAttributeIsUpperCasePrivate(source, attributeName);
    }

    public static bool ValidateAttributeIsUpperCase(this XElement source, string attributeName)
        {
        return ValidateAttributeIsUpperCasePrivate(source, attributeName);
    }

    public static bool ValidateAttributeIsUpperCase(this XNode source, string attributeName)
        {
        return ValidateAttributeIsUpperCasePrivate(source, attributeName);
    }

    public static bool ValidateAttributeIsUpperCase(this XContainer source, string attributeName)
        {
        return ValidateAttributeIsUpperCasePrivate(source, attributeName);
    }

    public static bool ValidateAttributeIsUpperCase(this XmlDocument source, string attributeName)
        {
        return ValidateAttributeIsUpperCasePrivate(source, attributeName);
    }

    public static bool ValidateAttributeIsUpperCase(this XmlElement source, string attributeName)
        {
        return ValidateAttributeIsUpperCasePrivate(source, attributeName);
    }

    public static bool ValidateAttributeIsUpperCase(this XmlNode source, string attributeName)
        {
        return ValidateAttributeIsUpperCasePrivate(source, attributeName);
    }

    public static bool ValidateAttributeIsUpperCase(this string source, string attributeName)
        {
        return ValidateAttributeIsUpperCasePrivate(source, attributeName);
    }

    public static bool ValidateAttributeIsUpperCase(this StringBuilder source, string attributeName)
        {
        return ValidateAttributeIsUpperCasePrivate(source, attributeName);
    }

    public static bool ValidateAttributeIsUpperCase(this char[] source, string attributeName)
        {
        return ValidateAttributeIsUpperCasePrivate(source, attributeName);
    }

    public static bool ValidateAttributeIsUpperCase(this byte[] source, string attributeName)
        {
        return ValidateAttributeIsUpperCasePrivate(source, attributeName);
    }

    public static bool ValidateAttributeIsUpperCase(this Stream source, string attributeName)
        {
        return ValidateAttributeIsUpperCasePrivate(source, attributeName);
    }

    public static bool ValidateAttributeIsUpperCase(this MemoryStream source, string attributeName)
        {
        return ValidateAttributeIsUpperCasePrivate(source, attributeName);
    }

    public static bool ValidateAttributeIsUpperCase(this TextReader source, string attributeName)
        {
        return ValidateAttributeIsUpperCasePrivate(source, attributeName);
    }

    public static bool ValidateAttributeIsUpperCase(this FileInfo source, string attributeName)
        {
        return ValidateAttributeIsUpperCasePrivate(source, attributeName);
    }

    public static bool ValidateAttributeIsUpperCase(this Uri source, string attributeName)
        {
        return ValidateAttributeIsUpperCasePrivate(source, attributeName);
    }

    public static bool ValidateAttributeIsUpperCase(this HttpResponseMessage source, string attributeName)
        {
        return ValidateAttributeIsUpperCasePrivate(source, attributeName);
    }

    public static bool ValidateAttributeIsUpperCase(this HttpContent source, string attributeName)
        {
        return ValidateAttributeIsUpperCasePrivate(source, attributeName);
    }

    public static bool ValidateAttributeIsUpperCase(this DirectoryInfo source, string attributeName)
        {
        return ValidateAttributeIsUpperCasePrivate(source, attributeName);
    }

    public static bool ValidateAttributeIsUpperCase(this JsonDocument source, string attributeName)
        {
        return ValidateAttributeIsUpperCasePrivate(source, attributeName);
    }

    public static bool ValidateAttributeIsUpperCase(this object source, string attributeName)
        {
        return ValidateAttributeIsUpperCasePrivate(source, attributeName);
    }

    private static bool ValidateAttributeIsUpperCasePrivate(object? __xmlSource, string attributeName)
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
            return value is not null && string.Equals(value, value.ToUpperInvariant(), StringComparison.Ordinal);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ValidateAttributeIsUpperCase was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ValidateAttributeIsUpperCase is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ValidateAttributeIsUpperCase.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ValidateAttributeIsUpperCase.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ValidateAttributeIsUpperCase.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ValidateAttributeIsUpperCase completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ValidateAttributeIsUpperCase.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ValidateAttributeIsUpperCase could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ValidateAttributeIsUpperCase could not complete the requested XML operation.", exception);
        }
    }
}