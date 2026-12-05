using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Validate;

public static class ValidateNumericValueExtensions
    {
    public static bool ValidateNumericValue(this object source)
        {
        return ValidateNumericValuePrivate(source);
    }

    public static bool ValidateNumericValue(this XDocument source)
        {
        return ValidateNumericValuePrivate(source);
    }

    public static bool ValidateNumericValue(this XElement source)
        {
        return ValidateNumericValuePrivate(source);
    }

    public static bool ValidateNumericValue(this XNode source)
        {
        return ValidateNumericValuePrivate(source);
    }

    public static bool ValidateNumericValue(this XContainer source)
        {
        return ValidateNumericValuePrivate(source);
    }

    public static bool ValidateNumericValue(this XmlDocument source)
        {
        return ValidateNumericValuePrivate(source);
    }

    public static bool ValidateNumericValue(this XmlElement source)
        {
        return ValidateNumericValuePrivate(source);
    }

    public static bool ValidateNumericValue(this XmlNode source)
        {
        return ValidateNumericValuePrivate(source);
    }

    public static bool ValidateNumericValue(this string source)
        {
        return ValidateNumericValuePrivate(source);
    }

    public static bool ValidateNumericValue(this StringBuilder source)
        {
        return ValidateNumericValuePrivate(source);
    }

    public static bool ValidateNumericValue(this char[] source)
        {
        return ValidateNumericValuePrivate(source);
    }

    public static bool ValidateNumericValue(this byte[] source)
        {
        return ValidateNumericValuePrivate(source);
    }

    public static bool ValidateNumericValue(this Stream source)
        {
        return ValidateNumericValuePrivate(source);
    }

    public static bool ValidateNumericValue(this MemoryStream source)
        {
        return ValidateNumericValuePrivate(source);
    }

    public static bool ValidateNumericValue(this TextReader source)
        {
        return ValidateNumericValuePrivate(source);
    }

    public static bool ValidateNumericValue(this FileInfo source)
        {
        return ValidateNumericValuePrivate(source);
    }

    public static bool ValidateNumericValue(this DirectoryInfo source)
        {
        return ValidateNumericValuePrivate(source);
    }

    public static bool ValidateNumericValue(this Uri source)
        {
        return ValidateNumericValuePrivate(source);
    }

    public static bool ValidateNumericValue(this HttpResponseMessage source)
        {
        return ValidateNumericValuePrivate(source);
    }

    public static bool ValidateNumericValue(this HttpContent source)
        {
        return ValidateNumericValuePrivate(source);
    }

    public static bool ValidateNumericValue(this JsonDocument source)
        {
        return ValidateNumericValuePrivate(source);
    }

    public static bool ValidateNumericValue(this IEnumerable<XElement> source)
        {
        return ValidateNumericValuePrivate(source);
    }

    private static bool ValidateNumericValuePrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            return double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out _);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ValidateNumericValue was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ValidateNumericValue is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ValidateNumericValue.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ValidateNumericValue.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ValidateNumericValue.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ValidateNumericValue completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ValidateNumericValue.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ValidateNumericValue could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ValidateNumericValue could not complete the requested XML operation.", exception);
        }
    }
}