using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Validate;

public static class ValidateElementEndsWithExtensions
    {
    public static bool ValidateElementEndsWith(this XDocument source, string expectedValue)
        {
        return ValidateElementEndsWithPrivate(source, expectedValue);
    }

    public static bool ValidateElementEndsWith(this XElement source, string expectedValue)
        {
        return ValidateElementEndsWithPrivate(source, expectedValue);
    }

    public static bool ValidateElementEndsWith(this XNode source, string expectedValue)
        {
        return ValidateElementEndsWithPrivate(source, expectedValue);
    }

    public static bool ValidateElementEndsWith(this XContainer source, string expectedValue)
        {
        return ValidateElementEndsWithPrivate(source, expectedValue);
    }

    public static bool ValidateElementEndsWith(this XmlDocument source, string expectedValue)
        {
        return ValidateElementEndsWithPrivate(source, expectedValue);
    }

    public static bool ValidateElementEndsWith(this XmlElement source, string expectedValue)
        {
        return ValidateElementEndsWithPrivate(source, expectedValue);
    }

    public static bool ValidateElementEndsWith(this XmlNode source, string expectedValue)
        {
        return ValidateElementEndsWithPrivate(source, expectedValue);
    }

    public static bool ValidateElementEndsWith(this string source, string expectedValue)
        {
        return ValidateElementEndsWithPrivate(source, expectedValue);
    }

    public static bool ValidateElementEndsWith(this StringBuilder source, string expectedValue)
        {
        return ValidateElementEndsWithPrivate(source, expectedValue);
    }

    public static bool ValidateElementEndsWith(this char[] source, string expectedValue)
        {
        return ValidateElementEndsWithPrivate(source, expectedValue);
    }

    public static bool ValidateElementEndsWith(this byte[] source, string expectedValue)
        {
        return ValidateElementEndsWithPrivate(source, expectedValue);
    }

    public static bool ValidateElementEndsWith(this Stream source, string expectedValue)
        {
        return ValidateElementEndsWithPrivate(source, expectedValue);
    }

    public static bool ValidateElementEndsWith(this MemoryStream source, string expectedValue)
        {
        return ValidateElementEndsWithPrivate(source, expectedValue);
    }

    public static bool ValidateElementEndsWith(this TextReader source, string expectedValue)
        {
        return ValidateElementEndsWithPrivate(source, expectedValue);
    }

    public static bool ValidateElementEndsWith(this FileInfo source, string expectedValue)
        {
        return ValidateElementEndsWithPrivate(source, expectedValue);
    }

    public static bool ValidateElementEndsWith(this Uri source, string expectedValue)
        {
        return ValidateElementEndsWithPrivate(source, expectedValue);
    }

    public static bool ValidateElementEndsWith(this HttpResponseMessage source, string expectedValue)
        {
        return ValidateElementEndsWithPrivate(source, expectedValue);
    }

    public static bool ValidateElementEndsWith(this HttpContent source, string expectedValue)
        {
        return ValidateElementEndsWithPrivate(source, expectedValue);
    }

    public static bool ValidateElementEndsWith(this DirectoryInfo source, string expectedValue)
        {
        return ValidateElementEndsWithPrivate(source, expectedValue);
    }

    public static bool ValidateElementEndsWith(this JsonDocument source, string expectedValue)
        {
        return ValidateElementEndsWithPrivate(source, expectedValue);
    }

    public static bool ValidateElementEndsWith(this object source, string expectedValue)
        {
        return ValidateElementEndsWithPrivate(source, expectedValue);
    }

    private static bool ValidateElementEndsWithPrivate(object? __xmlSource, string expectedValue)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            var value = source is XElement element ? element.Value : (source as XDocument)?.Root?.Value ?? string.Empty;
            return value.EndsWith(expectedValue, StringComparison.Ordinal);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ValidateElementEndsWith was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ValidateElementEndsWith is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ValidateElementEndsWith.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ValidateElementEndsWith.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ValidateElementEndsWith.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ValidateElementEndsWith completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ValidateElementEndsWith.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ValidateElementEndsWith could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ValidateElementEndsWith could not complete the requested XML operation.", exception);
        }
    }
}