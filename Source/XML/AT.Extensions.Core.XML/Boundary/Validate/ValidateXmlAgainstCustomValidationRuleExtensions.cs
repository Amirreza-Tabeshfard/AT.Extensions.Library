using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Validate;

public static class ValidateXmlAgainstCustomValidationRuleExtensions
    {
    public static bool ValidateXmlAgainstCustomValidationRule(this object source, Func<XDocument, bool> validationRule)
        {
        return ValidateXmlAgainstCustomValidationRulePrivate(source, validationRule);
    }

    public static bool ValidateXmlAgainstCustomValidationRule(this XDocument source, Func<XDocument, bool> validationRule)
        {
        return ValidateXmlAgainstCustomValidationRulePrivate(source, validationRule);
    }

    public static bool ValidateXmlAgainstCustomValidationRule(this XElement source, Func<XDocument, bool> validationRule)
        {
        return ValidateXmlAgainstCustomValidationRulePrivate(source, validationRule);
    }

    public static bool ValidateXmlAgainstCustomValidationRule(this XNode source, Func<XDocument, bool> validationRule)
        {
        return ValidateXmlAgainstCustomValidationRulePrivate(source, validationRule);
    }

    public static bool ValidateXmlAgainstCustomValidationRule(this XContainer source, Func<XDocument, bool> validationRule)
        {
        return ValidateXmlAgainstCustomValidationRulePrivate(source, validationRule);
    }

    public static bool ValidateXmlAgainstCustomValidationRule(this XmlDocument source, Func<XDocument, bool> validationRule)
        {
        return ValidateXmlAgainstCustomValidationRulePrivate(source, validationRule);
    }

    public static bool ValidateXmlAgainstCustomValidationRule(this XmlElement source, Func<XDocument, bool> validationRule)
        {
        return ValidateXmlAgainstCustomValidationRulePrivate(source, validationRule);
    }

    public static bool ValidateXmlAgainstCustomValidationRule(this XmlNode source, Func<XDocument, bool> validationRule)
        {
        return ValidateXmlAgainstCustomValidationRulePrivate(source, validationRule);
    }

    public static bool ValidateXmlAgainstCustomValidationRule(this string source, Func<XDocument, bool> validationRule)
        {
        return ValidateXmlAgainstCustomValidationRulePrivate(source, validationRule);
    }

    public static bool ValidateXmlAgainstCustomValidationRule(this StringBuilder source, Func<XDocument, bool> validationRule)
        {
        return ValidateXmlAgainstCustomValidationRulePrivate(source, validationRule);
    }

    public static bool ValidateXmlAgainstCustomValidationRule(this char[] source, Func<XDocument, bool> validationRule)
        {
        return ValidateXmlAgainstCustomValidationRulePrivate(source, validationRule);
    }

    public static bool ValidateXmlAgainstCustomValidationRule(this byte[] source, Func<XDocument, bool> validationRule)
        {
        return ValidateXmlAgainstCustomValidationRulePrivate(source, validationRule);
    }

    public static bool ValidateXmlAgainstCustomValidationRule(this Stream source, Func<XDocument, bool> validationRule)
        {
        return ValidateXmlAgainstCustomValidationRulePrivate(source, validationRule);
    }

    public static bool ValidateXmlAgainstCustomValidationRule(this MemoryStream source, Func<XDocument, bool> validationRule)
        {
        return ValidateXmlAgainstCustomValidationRulePrivate(source, validationRule);
    }

    public static bool ValidateXmlAgainstCustomValidationRule(this TextReader source, Func<XDocument, bool> validationRule)
        {
        return ValidateXmlAgainstCustomValidationRulePrivate(source, validationRule);
    }

    public static bool ValidateXmlAgainstCustomValidationRule(this FileInfo source, Func<XDocument, bool> validationRule)
        {
        return ValidateXmlAgainstCustomValidationRulePrivate(source, validationRule);
    }

    public static bool ValidateXmlAgainstCustomValidationRule(this DirectoryInfo source, Func<XDocument, bool> validationRule)
        {
        return ValidateXmlAgainstCustomValidationRulePrivate(source, validationRule);
    }

    public static bool ValidateXmlAgainstCustomValidationRule(this Uri source, Func<XDocument, bool> validationRule)
        {
        return ValidateXmlAgainstCustomValidationRulePrivate(source, validationRule);
    }

    public static bool ValidateXmlAgainstCustomValidationRule(this HttpResponseMessage source, Func<XDocument, bool> validationRule)
        {
        return ValidateXmlAgainstCustomValidationRulePrivate(source, validationRule);
    }

    public static bool ValidateXmlAgainstCustomValidationRule(this HttpContent source, Func<XDocument, bool> validationRule)
        {
        return ValidateXmlAgainstCustomValidationRulePrivate(source, validationRule);
    }

    public static bool ValidateXmlAgainstCustomValidationRule(this JsonDocument source, Func<XDocument, bool> validationRule)
        {
        return ValidateXmlAgainstCustomValidationRulePrivate(source, validationRule);
    }

    public static bool ValidateXmlAgainstCustomValidationRule(this IEnumerable<XElement> source, Func<XDocument, bool> validationRule)
        {
        return ValidateXmlAgainstCustomValidationRulePrivate(source, validationRule);
    }

    private static bool ValidateXmlAgainstCustomValidationRulePrivate(object? __xmlSource, Func<XDocument, bool> validationRule)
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
            throw new InvalidOperationException("A required argument for ValidateXmlAgainstCustomValidationRule was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ValidateXmlAgainstCustomValidationRule is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ValidateXmlAgainstCustomValidationRule.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ValidateXmlAgainstCustomValidationRule.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ValidateXmlAgainstCustomValidationRule.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ValidateXmlAgainstCustomValidationRule completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ValidateXmlAgainstCustomValidationRule.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ValidateXmlAgainstCustomValidationRule could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ValidateXmlAgainstCustomValidationRule could not complete the requested XML operation.", exception);
        }
    }
}