using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Validate;

public static class ValidateElementIsUpperCaseExtensions
    {
    public static bool ValidateElementIsUpperCase(this XDocument source)
        {
        return ValidateElementIsUpperCasePrivate(source);
    }

    public static bool ValidateElementIsUpperCase(this XElement source)
        {
        return ValidateElementIsUpperCasePrivate(source);
    }

    public static bool ValidateElementIsUpperCase(this XNode source)
        {
        return ValidateElementIsUpperCasePrivate(source);
    }

    public static bool ValidateElementIsUpperCase(this XContainer source)
        {
        return ValidateElementIsUpperCasePrivate(source);
    }

    public static bool ValidateElementIsUpperCase(this XmlDocument source)
        {
        return ValidateElementIsUpperCasePrivate(source);
    }

    public static bool ValidateElementIsUpperCase(this XmlElement source)
        {
        return ValidateElementIsUpperCasePrivate(source);
    }

    public static bool ValidateElementIsUpperCase(this XmlNode source)
        {
        return ValidateElementIsUpperCasePrivate(source);
    }

    public static bool ValidateElementIsUpperCase(this string source)
        {
        return ValidateElementIsUpperCasePrivate(source);
    }

    public static bool ValidateElementIsUpperCase(this StringBuilder source)
        {
        return ValidateElementIsUpperCasePrivate(source);
    }

    public static bool ValidateElementIsUpperCase(this char[] source)
        {
        return ValidateElementIsUpperCasePrivate(source);
    }

    public static bool ValidateElementIsUpperCase(this byte[] source)
        {
        return ValidateElementIsUpperCasePrivate(source);
    }

    public static bool ValidateElementIsUpperCase(this Stream source)
        {
        return ValidateElementIsUpperCasePrivate(source);
    }

    public static bool ValidateElementIsUpperCase(this MemoryStream source)
        {
        return ValidateElementIsUpperCasePrivate(source);
    }

    public static bool ValidateElementIsUpperCase(this TextReader source)
        {
        return ValidateElementIsUpperCasePrivate(source);
    }

    public static bool ValidateElementIsUpperCase(this FileInfo source)
        {
        return ValidateElementIsUpperCasePrivate(source);
    }

    public static bool ValidateElementIsUpperCase(this Uri source)
        {
        return ValidateElementIsUpperCasePrivate(source);
    }

    public static bool ValidateElementIsUpperCase(this HttpResponseMessage source)
        {
        return ValidateElementIsUpperCasePrivate(source);
    }

    public static bool ValidateElementIsUpperCase(this HttpContent source)
        {
        return ValidateElementIsUpperCasePrivate(source);
    }

    public static bool ValidateElementIsUpperCase(this DirectoryInfo source)
        {
        return ValidateElementIsUpperCasePrivate(source);
    }

    public static bool ValidateElementIsUpperCase(this JsonDocument source)
        {
        return ValidateElementIsUpperCasePrivate(source);
    }

    public static bool ValidateElementIsUpperCase(this object source)
        {
        return ValidateElementIsUpperCasePrivate(source);
    }

    private static bool ValidateElementIsUpperCasePrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            var value = source is XElement element ? element.Value : (source as XDocument)?.Root?.Value ?? string.Empty;
            return string.Equals(value, value.ToUpperInvariant(), StringComparison.Ordinal);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ValidateElementIsUpperCase was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ValidateElementIsUpperCase is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ValidateElementIsUpperCase.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ValidateElementIsUpperCase.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ValidateElementIsUpperCase.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ValidateElementIsUpperCase completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ValidateElementIsUpperCase.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ValidateElementIsUpperCase could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ValidateElementIsUpperCase could not complete the requested XML operation.", exception);
        }
    }
}