using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Validate;

public static class ValidateXmlAgainstCustomFunctionExtensions
    {
    public static bool ValidateXmlAgainstCustomFunction(this object source, Func<XDocument, bool> validationRule)
        {
        return ValidateXmlAgainstCustomFunctionPrivate(source, validationRule);
    }

    public static bool ValidateXmlAgainstCustomFunction(this XDocument source, Func<XDocument, bool> validationRule)
        {
        return ValidateXmlAgainstCustomFunctionPrivate(source, validationRule);
    }

    public static bool ValidateXmlAgainstCustomFunction(this XElement source, Func<XDocument, bool> validationRule)
        {
        return ValidateXmlAgainstCustomFunctionPrivate(source, validationRule);
    }

    public static bool ValidateXmlAgainstCustomFunction(this XNode source, Func<XDocument, bool> validationRule)
        {
        return ValidateXmlAgainstCustomFunctionPrivate(source, validationRule);
    }

    public static bool ValidateXmlAgainstCustomFunction(this XContainer source, Func<XDocument, bool> validationRule)
        {
        return ValidateXmlAgainstCustomFunctionPrivate(source, validationRule);
    }

    public static bool ValidateXmlAgainstCustomFunction(this XmlDocument source, Func<XDocument, bool> validationRule)
        {
        return ValidateXmlAgainstCustomFunctionPrivate(source, validationRule);
    }

    public static bool ValidateXmlAgainstCustomFunction(this XmlElement source, Func<XDocument, bool> validationRule)
        {
        return ValidateXmlAgainstCustomFunctionPrivate(source, validationRule);
    }

    public static bool ValidateXmlAgainstCustomFunction(this XmlNode source, Func<XDocument, bool> validationRule)
        {
        return ValidateXmlAgainstCustomFunctionPrivate(source, validationRule);
    }

    public static bool ValidateXmlAgainstCustomFunction(this string source, Func<XDocument, bool> validationRule)
        {
        return ValidateXmlAgainstCustomFunctionPrivate(source, validationRule);
    }

    public static bool ValidateXmlAgainstCustomFunction(this StringBuilder source, Func<XDocument, bool> validationRule)
        {
        return ValidateXmlAgainstCustomFunctionPrivate(source, validationRule);
    }

    public static bool ValidateXmlAgainstCustomFunction(this char[] source, Func<XDocument, bool> validationRule)
        {
        return ValidateXmlAgainstCustomFunctionPrivate(source, validationRule);
    }

    public static bool ValidateXmlAgainstCustomFunction(this byte[] source, Func<XDocument, bool> validationRule)
        {
        return ValidateXmlAgainstCustomFunctionPrivate(source, validationRule);
    }

    public static bool ValidateXmlAgainstCustomFunction(this Stream source, Func<XDocument, bool> validationRule)
        {
        return ValidateXmlAgainstCustomFunctionPrivate(source, validationRule);
    }

    public static bool ValidateXmlAgainstCustomFunction(this MemoryStream source, Func<XDocument, bool> validationRule)
        {
        return ValidateXmlAgainstCustomFunctionPrivate(source, validationRule);
    }

    public static bool ValidateXmlAgainstCustomFunction(this TextReader source, Func<XDocument, bool> validationRule)
        {
        return ValidateXmlAgainstCustomFunctionPrivate(source, validationRule);
    }

    public static bool ValidateXmlAgainstCustomFunction(this FileInfo source, Func<XDocument, bool> validationRule)
        {
        return ValidateXmlAgainstCustomFunctionPrivate(source, validationRule);
    }

    public static bool ValidateXmlAgainstCustomFunction(this DirectoryInfo source, Func<XDocument, bool> validationRule)
        {
        return ValidateXmlAgainstCustomFunctionPrivate(source, validationRule);
    }

    public static bool ValidateXmlAgainstCustomFunction(this Uri source, Func<XDocument, bool> validationRule)
        {
        return ValidateXmlAgainstCustomFunctionPrivate(source, validationRule);
    }

    public static bool ValidateXmlAgainstCustomFunction(this HttpResponseMessage source, Func<XDocument, bool> validationRule)
        {
        return ValidateXmlAgainstCustomFunctionPrivate(source, validationRule);
    }

    public static bool ValidateXmlAgainstCustomFunction(this HttpContent source, Func<XDocument, bool> validationRule)
        {
        return ValidateXmlAgainstCustomFunctionPrivate(source, validationRule);
    }

    public static bool ValidateXmlAgainstCustomFunction(this JsonDocument source, Func<XDocument, bool> validationRule)
        {
        return ValidateXmlAgainstCustomFunctionPrivate(source, validationRule);
    }

    public static bool ValidateXmlAgainstCustomFunction(this IEnumerable<XElement> source, Func<XDocument, bool> validationRule)
        {
        return ValidateXmlAgainstCustomFunctionPrivate(source, validationRule);
    }

    private static bool ValidateXmlAgainstCustomFunctionPrivate(object? __xmlSource, Func<XDocument, bool> validationRule)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            var document = XmlExtensionRuntime.ToDocument(source);
            return validationRule(document);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ValidateXmlAgainstCustomFunction was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ValidateXmlAgainstCustomFunction is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ValidateXmlAgainstCustomFunction.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ValidateXmlAgainstCustomFunction.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ValidateXmlAgainstCustomFunction.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ValidateXmlAgainstCustomFunction completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ValidateXmlAgainstCustomFunction.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ValidateXmlAgainstCustomFunction could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ValidateXmlAgainstCustomFunction could not complete the requested XML operation.", exception);
        }
    }
}