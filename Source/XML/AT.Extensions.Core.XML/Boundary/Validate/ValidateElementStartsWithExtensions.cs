using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Validate;

public static class ValidateElementStartsWithExtensions
    {
    public static bool ValidateElementStartsWith(this XDocument source, string expectedValue)
        {
        return ValidateElementStartsWithPrivate(source, expectedValue);
    }

    public static bool ValidateElementStartsWith(this XElement source, string expectedValue)
        {
        return ValidateElementStartsWithPrivate(source, expectedValue);
    }

    public static bool ValidateElementStartsWith(this XNode source, string expectedValue)
        {
        return ValidateElementStartsWithPrivate(source, expectedValue);
    }

    public static bool ValidateElementStartsWith(this XContainer source, string expectedValue)
        {
        return ValidateElementStartsWithPrivate(source, expectedValue);
    }

    public static bool ValidateElementStartsWith(this XmlDocument source, string expectedValue)
        {
        return ValidateElementStartsWithPrivate(source, expectedValue);
    }

    public static bool ValidateElementStartsWith(this XmlElement source, string expectedValue)
        {
        return ValidateElementStartsWithPrivate(source, expectedValue);
    }

    public static bool ValidateElementStartsWith(this XmlNode source, string expectedValue)
        {
        return ValidateElementStartsWithPrivate(source, expectedValue);
    }

    public static bool ValidateElementStartsWith(this string source, string expectedValue)
        {
        return ValidateElementStartsWithPrivate(source, expectedValue);
    }

    public static bool ValidateElementStartsWith(this StringBuilder source, string expectedValue)
        {
        return ValidateElementStartsWithPrivate(source, expectedValue);
    }

    public static bool ValidateElementStartsWith(this char[] source, string expectedValue)
        {
        return ValidateElementStartsWithPrivate(source, expectedValue);
    }

    public static bool ValidateElementStartsWith(this byte[] source, string expectedValue)
        {
        return ValidateElementStartsWithPrivate(source, expectedValue);
    }

    public static bool ValidateElementStartsWith(this Stream source, string expectedValue)
        {
        return ValidateElementStartsWithPrivate(source, expectedValue);
    }

    public static bool ValidateElementStartsWith(this MemoryStream source, string expectedValue)
        {
        return ValidateElementStartsWithPrivate(source, expectedValue);
    }

    public static bool ValidateElementStartsWith(this TextReader source, string expectedValue)
        {
        return ValidateElementStartsWithPrivate(source, expectedValue);
    }

    public static bool ValidateElementStartsWith(this FileInfo source, string expectedValue)
        {
        return ValidateElementStartsWithPrivate(source, expectedValue);
    }

    public static bool ValidateElementStartsWith(this Uri source, string expectedValue)
        {
        return ValidateElementStartsWithPrivate(source, expectedValue);
    }

    public static bool ValidateElementStartsWith(this HttpResponseMessage source, string expectedValue)
        {
        return ValidateElementStartsWithPrivate(source, expectedValue);
    }

    public static bool ValidateElementStartsWith(this HttpContent source, string expectedValue)
        {
        return ValidateElementStartsWithPrivate(source, expectedValue);
    }

    public static bool ValidateElementStartsWith(this DirectoryInfo source, string expectedValue)
        {
        return ValidateElementStartsWithPrivate(source, expectedValue);
    }

    public static bool ValidateElementStartsWith(this JsonDocument source, string expectedValue)
        {
        return ValidateElementStartsWithPrivate(source, expectedValue);
    }

    public static bool ValidateElementStartsWith(this object source, string expectedValue)
        {
        return ValidateElementStartsWithPrivate(source, expectedValue);
    }

    private static bool ValidateElementStartsWithPrivate(object? __xmlSource, string expectedValue)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            var value = source is XElement element ? element.Value : (source as XDocument)?.Root?.Value ?? string.Empty;
            return value.StartsWith(expectedValue, StringComparison.Ordinal);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ValidateElementStartsWith was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ValidateElementStartsWith is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ValidateElementStartsWith.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ValidateElementStartsWith.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ValidateElementStartsWith.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ValidateElementStartsWith completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ValidateElementStartsWith.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ValidateElementStartsWith could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ValidateElementStartsWith could not complete the requested XML operation.", exception);
        }
    }
}