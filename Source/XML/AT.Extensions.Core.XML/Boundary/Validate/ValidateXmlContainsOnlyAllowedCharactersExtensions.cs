using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Validate;

public static class ValidateXmlContainsOnlyAllowedCharactersExtensions
    {
    public static bool ValidateXmlContainsOnlyAllowedCharacters(this object source, string allowedCharacters)
        {
        return ValidateXmlContainsOnlyAllowedCharactersPrivate(source, allowedCharacters);
    }

    public static bool ValidateXmlContainsOnlyAllowedCharacters(this XDocument source, string allowedCharacters)
        {
        return ValidateXmlContainsOnlyAllowedCharactersPrivate(source, allowedCharacters);
    }

    public static bool ValidateXmlContainsOnlyAllowedCharacters(this XElement source, string allowedCharacters)
        {
        return ValidateXmlContainsOnlyAllowedCharactersPrivate(source, allowedCharacters);
    }

    public static bool ValidateXmlContainsOnlyAllowedCharacters(this XNode source, string allowedCharacters)
        {
        return ValidateXmlContainsOnlyAllowedCharactersPrivate(source, allowedCharacters);
    }

    public static bool ValidateXmlContainsOnlyAllowedCharacters(this XContainer source, string allowedCharacters)
        {
        return ValidateXmlContainsOnlyAllowedCharactersPrivate(source, allowedCharacters);
    }

    public static bool ValidateXmlContainsOnlyAllowedCharacters(this XmlDocument source, string allowedCharacters)
        {
        return ValidateXmlContainsOnlyAllowedCharactersPrivate(source, allowedCharacters);
    }

    public static bool ValidateXmlContainsOnlyAllowedCharacters(this XmlElement source, string allowedCharacters)
        {
        return ValidateXmlContainsOnlyAllowedCharactersPrivate(source, allowedCharacters);
    }

    public static bool ValidateXmlContainsOnlyAllowedCharacters(this XmlNode source, string allowedCharacters)
        {
        return ValidateXmlContainsOnlyAllowedCharactersPrivate(source, allowedCharacters);
    }

    public static bool ValidateXmlContainsOnlyAllowedCharacters(this string source, string allowedCharacters)
        {
        return ValidateXmlContainsOnlyAllowedCharactersPrivate(source, allowedCharacters);
    }

    public static bool ValidateXmlContainsOnlyAllowedCharacters(this StringBuilder source, string allowedCharacters)
        {
        return ValidateXmlContainsOnlyAllowedCharactersPrivate(source, allowedCharacters);
    }

    public static bool ValidateXmlContainsOnlyAllowedCharacters(this char[] source, string allowedCharacters)
        {
        return ValidateXmlContainsOnlyAllowedCharactersPrivate(source, allowedCharacters);
    }

    public static bool ValidateXmlContainsOnlyAllowedCharacters(this byte[] source, string allowedCharacters)
        {
        return ValidateXmlContainsOnlyAllowedCharactersPrivate(source, allowedCharacters);
    }

    public static bool ValidateXmlContainsOnlyAllowedCharacters(this Stream source, string allowedCharacters)
        {
        return ValidateXmlContainsOnlyAllowedCharactersPrivate(source, allowedCharacters);
    }

    public static bool ValidateXmlContainsOnlyAllowedCharacters(this MemoryStream source, string allowedCharacters)
        {
        return ValidateXmlContainsOnlyAllowedCharactersPrivate(source, allowedCharacters);
    }

    public static bool ValidateXmlContainsOnlyAllowedCharacters(this TextReader source, string allowedCharacters)
        {
        return ValidateXmlContainsOnlyAllowedCharactersPrivate(source, allowedCharacters);
    }

    public static bool ValidateXmlContainsOnlyAllowedCharacters(this FileInfo source, string allowedCharacters)
        {
        return ValidateXmlContainsOnlyAllowedCharactersPrivate(source, allowedCharacters);
    }

    public static bool ValidateXmlContainsOnlyAllowedCharacters(this DirectoryInfo source, string allowedCharacters)
        {
        return ValidateXmlContainsOnlyAllowedCharactersPrivate(source, allowedCharacters);
    }

    public static bool ValidateXmlContainsOnlyAllowedCharacters(this Uri source, string allowedCharacters)
        {
        return ValidateXmlContainsOnlyAllowedCharactersPrivate(source, allowedCharacters);
    }

    public static bool ValidateXmlContainsOnlyAllowedCharacters(this HttpResponseMessage source, string allowedCharacters)
        {
        return ValidateXmlContainsOnlyAllowedCharactersPrivate(source, allowedCharacters);
    }

    public static bool ValidateXmlContainsOnlyAllowedCharacters(this HttpContent source, string allowedCharacters)
        {
        return ValidateXmlContainsOnlyAllowedCharactersPrivate(source, allowedCharacters);
    }

    public static bool ValidateXmlContainsOnlyAllowedCharacters(this JsonDocument source, string allowedCharacters)
        {
        return ValidateXmlContainsOnlyAllowedCharactersPrivate(source, allowedCharacters);
    }

    public static bool ValidateXmlContainsOnlyAllowedCharacters(this IEnumerable<XElement> source, string allowedCharacters)
        {
        return ValidateXmlContainsOnlyAllowedCharactersPrivate(source, allowedCharacters);
    }

    private static bool ValidateXmlContainsOnlyAllowedCharactersPrivate(object? __xmlSource, string allowedCharacters)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            return value.All(allowedCharacters.Contains);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ValidateXmlContainsOnlyAllowedCharacters was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ValidateXmlContainsOnlyAllowedCharacters is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ValidateXmlContainsOnlyAllowedCharacters.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ValidateXmlContainsOnlyAllowedCharacters.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ValidateXmlContainsOnlyAllowedCharacters.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ValidateXmlContainsOnlyAllowedCharacters completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ValidateXmlContainsOnlyAllowedCharacters.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ValidateXmlContainsOnlyAllowedCharacters could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ValidateXmlContainsOnlyAllowedCharacters could not complete the requested XML operation.", exception);
        }
    }
}