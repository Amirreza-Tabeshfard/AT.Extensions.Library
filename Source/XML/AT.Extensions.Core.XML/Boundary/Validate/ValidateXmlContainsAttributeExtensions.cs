using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Validate;

public static class ValidateXmlContainsAttributeExtensions
    {
    public static bool ValidateXmlContainsAttribute(this object source, string attributeName)
        {
        return ValidateXmlContainsAttributePrivate(source, attributeName);
    }

    public static bool ValidateXmlContainsAttribute(this XDocument source, string attributeName)
        {
        return ValidateXmlContainsAttributePrivate(source, attributeName);
    }

    public static bool ValidateXmlContainsAttribute(this XElement source, string attributeName)
        {
        return ValidateXmlContainsAttributePrivate(source, attributeName);
    }

    public static bool ValidateXmlContainsAttribute(this XNode source, string attributeName)
        {
        return ValidateXmlContainsAttributePrivate(source, attributeName);
    }

    public static bool ValidateXmlContainsAttribute(this XContainer source, string attributeName)
        {
        return ValidateXmlContainsAttributePrivate(source, attributeName);
    }

    public static bool ValidateXmlContainsAttribute(this XmlDocument source, string attributeName)
        {
        return ValidateXmlContainsAttributePrivate(source, attributeName);
    }

    public static bool ValidateXmlContainsAttribute(this XmlElement source, string attributeName)
        {
        return ValidateXmlContainsAttributePrivate(source, attributeName);
    }

    public static bool ValidateXmlContainsAttribute(this XmlNode source, string attributeName)
        {
        return ValidateXmlContainsAttributePrivate(source, attributeName);
    }

    public static bool ValidateXmlContainsAttribute(this string source, string attributeName)
        {
        return ValidateXmlContainsAttributePrivate(source, attributeName);
    }

    public static bool ValidateXmlContainsAttribute(this StringBuilder source, string attributeName)
        {
        return ValidateXmlContainsAttributePrivate(source, attributeName);
    }

    public static bool ValidateXmlContainsAttribute(this char[] source, string attributeName)
        {
        return ValidateXmlContainsAttributePrivate(source, attributeName);
    }

    public static bool ValidateXmlContainsAttribute(this byte[] source, string attributeName)
        {
        return ValidateXmlContainsAttributePrivate(source, attributeName);
    }

    public static bool ValidateXmlContainsAttribute(this Stream source, string attributeName)
        {
        return ValidateXmlContainsAttributePrivate(source, attributeName);
    }

    public static bool ValidateXmlContainsAttribute(this MemoryStream source, string attributeName)
        {
        return ValidateXmlContainsAttributePrivate(source, attributeName);
    }

    public static bool ValidateXmlContainsAttribute(this TextReader source, string attributeName)
        {
        return ValidateXmlContainsAttributePrivate(source, attributeName);
    }

    public static bool ValidateXmlContainsAttribute(this FileInfo source, string attributeName)
        {
        return ValidateXmlContainsAttributePrivate(source, attributeName);
    }

    public static bool ValidateXmlContainsAttribute(this DirectoryInfo source, string attributeName)
        {
        return ValidateXmlContainsAttributePrivate(source, attributeName);
    }

    public static bool ValidateXmlContainsAttribute(this Uri source, string attributeName)
        {
        return ValidateXmlContainsAttributePrivate(source, attributeName);
    }

    public static bool ValidateXmlContainsAttribute(this HttpResponseMessage source, string attributeName)
        {
        return ValidateXmlContainsAttributePrivate(source, attributeName);
    }

    public static bool ValidateXmlContainsAttribute(this HttpContent source, string attributeName)
        {
        return ValidateXmlContainsAttributePrivate(source, attributeName);
    }

    public static bool ValidateXmlContainsAttribute(this JsonDocument source, string attributeName)
        {
        return ValidateXmlContainsAttributePrivate(source, attributeName);
    }

    public static bool ValidateXmlContainsAttribute(this IEnumerable<XElement> source, string attributeName)
        {
        return ValidateXmlContainsAttributePrivate(source, attributeName);
    }

    private static bool ValidateXmlContainsAttributePrivate(object? __xmlSource, string attributeName)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            var document = XmlExtensionRuntime.ToDocument(source);
            return XmlExtensionRuntime.AllElements(document).Any(__LocalFunction0);

            Boolean __LocalFunction0(XElement e)
                {
            return e.Attribute(attributeName) is not null;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ValidateXmlContainsAttribute was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ValidateXmlContainsAttribute is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ValidateXmlContainsAttribute.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ValidateXmlContainsAttribute.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ValidateXmlContainsAttribute.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ValidateXmlContainsAttribute completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ValidateXmlContainsAttribute.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ValidateXmlContainsAttribute could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ValidateXmlContainsAttribute could not complete the requested XML operation.", exception);
        }
    }
}