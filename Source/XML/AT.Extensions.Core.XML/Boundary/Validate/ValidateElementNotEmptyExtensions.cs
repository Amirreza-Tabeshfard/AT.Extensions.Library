using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Validate;

public static class ValidateElementNotEmptyExtensions
    {
    public static bool ValidateElementNotEmpty(this XDocument source)
        {
        return ValidateElementNotEmptyPrivate(source);
    }

    public static bool ValidateElementNotEmpty(this XElement source)
        {
        return ValidateElementNotEmptyPrivate(source);
    }

    public static bool ValidateElementNotEmpty(this XNode source)
        {
        return ValidateElementNotEmptyPrivate(source);
    }

    public static bool ValidateElementNotEmpty(this XContainer source)
        {
        return ValidateElementNotEmptyPrivate(source);
    }

    public static bool ValidateElementNotEmpty(this XmlDocument source)
        {
        return ValidateElementNotEmptyPrivate(source);
    }

    public static bool ValidateElementNotEmpty(this XmlElement source)
        {
        return ValidateElementNotEmptyPrivate(source);
    }

    public static bool ValidateElementNotEmpty(this XmlNode source)
        {
        return ValidateElementNotEmptyPrivate(source);
    }

    public static bool ValidateElementNotEmpty(this string source)
        {
        return ValidateElementNotEmptyPrivate(source);
    }

    public static bool ValidateElementNotEmpty(this StringBuilder source)
        {
        return ValidateElementNotEmptyPrivate(source);
    }

    public static bool ValidateElementNotEmpty(this char[] source)
        {
        return ValidateElementNotEmptyPrivate(source);
    }

    public static bool ValidateElementNotEmpty(this byte[] source)
        {
        return ValidateElementNotEmptyPrivate(source);
    }

    public static bool ValidateElementNotEmpty(this Stream source)
        {
        return ValidateElementNotEmptyPrivate(source);
    }

    public static bool ValidateElementNotEmpty(this MemoryStream source)
        {
        return ValidateElementNotEmptyPrivate(source);
    }

    public static bool ValidateElementNotEmpty(this TextReader source)
        {
        return ValidateElementNotEmptyPrivate(source);
    }

    public static bool ValidateElementNotEmpty(this FileInfo source)
        {
        return ValidateElementNotEmptyPrivate(source);
    }

    public static bool ValidateElementNotEmpty(this Uri source)
        {
        return ValidateElementNotEmptyPrivate(source);
    }

    public static bool ValidateElementNotEmpty(this HttpResponseMessage source)
        {
        return ValidateElementNotEmptyPrivate(source);
    }

    public static bool ValidateElementNotEmpty(this HttpContent source)
        {
        return ValidateElementNotEmptyPrivate(source);
    }

    public static bool ValidateElementNotEmpty(this DirectoryInfo source)
        {
        return ValidateElementNotEmptyPrivate(source);
    }

    public static bool ValidateElementNotEmpty(this JsonDocument source)
        {
        return ValidateElementNotEmptyPrivate(source);
    }

    public static bool ValidateElementNotEmpty(this object source)
        {
        return ValidateElementNotEmptyPrivate(source);
    }

    private static bool ValidateElementNotEmptyPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            var value = source is XElement element ? element.Value : (source as XDocument)?.Root?.Value ?? string.Empty;
            return !string.IsNullOrWhiteSpace(value);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ValidateElementNotEmpty was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ValidateElementNotEmpty is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ValidateElementNotEmpty.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ValidateElementNotEmpty.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ValidateElementNotEmpty.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ValidateElementNotEmpty completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ValidateElementNotEmpty.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ValidateElementNotEmpty could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ValidateElementNotEmpty could not complete the requested XML operation.", exception);
        }
    }
}