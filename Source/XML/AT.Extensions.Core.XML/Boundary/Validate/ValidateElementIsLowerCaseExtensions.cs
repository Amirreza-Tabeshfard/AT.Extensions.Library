using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Validate;

public static class ValidateElementIsLowerCaseExtensions
    {
    public static bool ValidateElementIsLowerCase(this XDocument source)
        {
        return ValidateElementIsLowerCasePrivate(source);
    }

    public static bool ValidateElementIsLowerCase(this XElement source)
        {
        return ValidateElementIsLowerCasePrivate(source);
    }

    public static bool ValidateElementIsLowerCase(this XNode source)
        {
        return ValidateElementIsLowerCasePrivate(source);
    }

    public static bool ValidateElementIsLowerCase(this XContainer source)
        {
        return ValidateElementIsLowerCasePrivate(source);
    }

    public static bool ValidateElementIsLowerCase(this XmlDocument source)
        {
        return ValidateElementIsLowerCasePrivate(source);
    }

    public static bool ValidateElementIsLowerCase(this XmlElement source)
        {
        return ValidateElementIsLowerCasePrivate(source);
    }

    public static bool ValidateElementIsLowerCase(this XmlNode source)
        {
        return ValidateElementIsLowerCasePrivate(source);
    }

    public static bool ValidateElementIsLowerCase(this string source)
        {
        return ValidateElementIsLowerCasePrivate(source);
    }

    public static bool ValidateElementIsLowerCase(this StringBuilder source)
        {
        return ValidateElementIsLowerCasePrivate(source);
    }

    public static bool ValidateElementIsLowerCase(this char[] source)
        {
        return ValidateElementIsLowerCasePrivate(source);
    }

    public static bool ValidateElementIsLowerCase(this byte[] source)
        {
        return ValidateElementIsLowerCasePrivate(source);
    }

    public static bool ValidateElementIsLowerCase(this Stream source)
        {
        return ValidateElementIsLowerCasePrivate(source);
    }

    public static bool ValidateElementIsLowerCase(this MemoryStream source)
        {
        return ValidateElementIsLowerCasePrivate(source);
    }

    public static bool ValidateElementIsLowerCase(this TextReader source)
        {
        return ValidateElementIsLowerCasePrivate(source);
    }

    public static bool ValidateElementIsLowerCase(this FileInfo source)
        {
        return ValidateElementIsLowerCasePrivate(source);
    }

    public static bool ValidateElementIsLowerCase(this Uri source)
        {
        return ValidateElementIsLowerCasePrivate(source);
    }

    public static bool ValidateElementIsLowerCase(this HttpResponseMessage source)
        {
        return ValidateElementIsLowerCasePrivate(source);
    }

    public static bool ValidateElementIsLowerCase(this HttpContent source)
        {
        return ValidateElementIsLowerCasePrivate(source);
    }

    public static bool ValidateElementIsLowerCase(this DirectoryInfo source)
        {
        return ValidateElementIsLowerCasePrivate(source);
    }

    public static bool ValidateElementIsLowerCase(this JsonDocument source)
        {
        return ValidateElementIsLowerCasePrivate(source);
    }

    public static bool ValidateElementIsLowerCase(this object source)
        {
        return ValidateElementIsLowerCasePrivate(source);
    }

    private static bool ValidateElementIsLowerCasePrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            var value = source is XElement element ? element.Value : (source as XDocument)?.Root?.Value ?? string.Empty;
            return string.Equals(value, value.ToLowerInvariant(), StringComparison.Ordinal);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ValidateElementIsLowerCase was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ValidateElementIsLowerCase is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ValidateElementIsLowerCase.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ValidateElementIsLowerCase.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ValidateElementIsLowerCase.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ValidateElementIsLowerCase completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ValidateElementIsLowerCase.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ValidateElementIsLowerCase could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ValidateElementIsLowerCase could not complete the requested XML operation.", exception);
        }
    }
}