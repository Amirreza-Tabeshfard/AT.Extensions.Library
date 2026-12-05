using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Validate;

public static class ValidateBooleanValueExtensions
    {
    public static bool ValidateBooleanValue(this object source)
        {
        return ValidateBooleanValuePrivate(source);
    }

    public static bool ValidateBooleanValue(this XDocument source)
        {
        return ValidateBooleanValuePrivate(source);
    }

    public static bool ValidateBooleanValue(this XElement source)
        {
        return ValidateBooleanValuePrivate(source);
    }

    public static bool ValidateBooleanValue(this XNode source)
        {
        return ValidateBooleanValuePrivate(source);
    }

    public static bool ValidateBooleanValue(this XContainer source)
        {
        return ValidateBooleanValuePrivate(source);
    }

    public static bool ValidateBooleanValue(this XmlDocument source)
        {
        return ValidateBooleanValuePrivate(source);
    }

    public static bool ValidateBooleanValue(this XmlElement source)
        {
        return ValidateBooleanValuePrivate(source);
    }

    public static bool ValidateBooleanValue(this XmlNode source)
        {
        return ValidateBooleanValuePrivate(source);
    }

    public static bool ValidateBooleanValue(this string source)
        {
        return ValidateBooleanValuePrivate(source);
    }

    public static bool ValidateBooleanValue(this StringBuilder source)
        {
        return ValidateBooleanValuePrivate(source);
    }

    public static bool ValidateBooleanValue(this char[] source)
        {
        return ValidateBooleanValuePrivate(source);
    }

    public static bool ValidateBooleanValue(this byte[] source)
        {
        return ValidateBooleanValuePrivate(source);
    }

    public static bool ValidateBooleanValue(this Stream source)
        {
        return ValidateBooleanValuePrivate(source);
    }

    public static bool ValidateBooleanValue(this MemoryStream source)
        {
        return ValidateBooleanValuePrivate(source);
    }

    public static bool ValidateBooleanValue(this TextReader source)
        {
        return ValidateBooleanValuePrivate(source);
    }

    public static bool ValidateBooleanValue(this FileInfo source)
        {
        return ValidateBooleanValuePrivate(source);
    }

    public static bool ValidateBooleanValue(this DirectoryInfo source)
        {
        return ValidateBooleanValuePrivate(source);
    }

    public static bool ValidateBooleanValue(this Uri source)
        {
        return ValidateBooleanValuePrivate(source);
    }

    public static bool ValidateBooleanValue(this HttpResponseMessage source)
        {
        return ValidateBooleanValuePrivate(source);
    }

    public static bool ValidateBooleanValue(this HttpContent source)
        {
        return ValidateBooleanValuePrivate(source);
    }

    public static bool ValidateBooleanValue(this JsonDocument source)
        {
        return ValidateBooleanValuePrivate(source);
    }

    public static bool ValidateBooleanValue(this IEnumerable<XElement> source)
        {
        return ValidateBooleanValuePrivate(source);
    }

    private static bool ValidateBooleanValuePrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            return bool.TryParse(value, out _);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ValidateBooleanValue was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ValidateBooleanValue is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ValidateBooleanValue.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ValidateBooleanValue.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ValidateBooleanValue.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ValidateBooleanValue completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ValidateBooleanValue.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ValidateBooleanValue could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ValidateBooleanValue could not complete the requested XML operation.", exception);
        }
    }
}