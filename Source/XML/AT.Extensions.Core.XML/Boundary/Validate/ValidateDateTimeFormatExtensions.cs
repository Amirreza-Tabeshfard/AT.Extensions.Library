using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Validate;

public static class ValidateDateTimeFormatExtensions
    {
    public static bool ValidateDateTimeFormat(this object source, string? format = null)
        {
        return ValidateDateTimeFormatPrivate(source, format);
    }

    public static bool ValidateDateTimeFormat(this XDocument source, string? format = null)
        {
        return ValidateDateTimeFormatPrivate(source, format);
    }

    public static bool ValidateDateTimeFormat(this XElement source, string? format = null)
        {
        return ValidateDateTimeFormatPrivate(source, format);
    }

    public static bool ValidateDateTimeFormat(this XNode source, string? format = null)
        {
        return ValidateDateTimeFormatPrivate(source, format);
    }

    public static bool ValidateDateTimeFormat(this XContainer source, string? format = null)
        {
        return ValidateDateTimeFormatPrivate(source, format);
    }

    public static bool ValidateDateTimeFormat(this XmlDocument source, string? format = null)
        {
        return ValidateDateTimeFormatPrivate(source, format);
    }

    public static bool ValidateDateTimeFormat(this XmlElement source, string? format = null)
        {
        return ValidateDateTimeFormatPrivate(source, format);
    }

    public static bool ValidateDateTimeFormat(this XmlNode source, string? format = null)
        {
        return ValidateDateTimeFormatPrivate(source, format);
    }

    public static bool ValidateDateTimeFormat(this string source, string? format = null)
        {
        return ValidateDateTimeFormatPrivate(source, format);
    }

    public static bool ValidateDateTimeFormat(this StringBuilder source, string? format = null)
        {
        return ValidateDateTimeFormatPrivate(source, format);
    }

    public static bool ValidateDateTimeFormat(this char[] source, string? format = null)
        {
        return ValidateDateTimeFormatPrivate(source, format);
    }

    public static bool ValidateDateTimeFormat(this byte[] source, string? format = null)
        {
        return ValidateDateTimeFormatPrivate(source, format);
    }

    public static bool ValidateDateTimeFormat(this Stream source, string? format = null)
        {
        return ValidateDateTimeFormatPrivate(source, format);
    }

    public static bool ValidateDateTimeFormat(this MemoryStream source, string? format = null)
        {
        return ValidateDateTimeFormatPrivate(source, format);
    }

    public static bool ValidateDateTimeFormat(this TextReader source, string? format = null)
        {
        return ValidateDateTimeFormatPrivate(source, format);
    }

    public static bool ValidateDateTimeFormat(this FileInfo source, string? format = null)
        {
        return ValidateDateTimeFormatPrivate(source, format);
    }

    public static bool ValidateDateTimeFormat(this DirectoryInfo source, string? format = null)
        {
        return ValidateDateTimeFormatPrivate(source, format);
    }

    public static bool ValidateDateTimeFormat(this Uri source, string? format = null)
        {
        return ValidateDateTimeFormatPrivate(source, format);
    }

    public static bool ValidateDateTimeFormat(this HttpResponseMessage source, string? format = null)
        {
        return ValidateDateTimeFormatPrivate(source, format);
    }

    public static bool ValidateDateTimeFormat(this HttpContent source, string? format = null)
        {
        return ValidateDateTimeFormatPrivate(source, format);
    }

    public static bool ValidateDateTimeFormat(this JsonDocument source, string? format = null)
        {
        return ValidateDateTimeFormatPrivate(source, format);
    }

    public static bool ValidateDateTimeFormat(this IEnumerable<XElement> source, string? format = null)
        {
        return ValidateDateTimeFormatPrivate(source, format);
    }

    private static bool ValidateDateTimeFormatPrivate(object? __xmlSource, string? format)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            return string.IsNullOrWhiteSpace(format) ? DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out _) : DateTime.TryParseExact(value, format, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out _);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ValidateDateTimeFormat was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ValidateDateTimeFormat is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ValidateDateTimeFormat.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ValidateDateTimeFormat.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ValidateDateTimeFormat.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ValidateDateTimeFormat completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ValidateDateTimeFormat.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ValidateDateTimeFormat could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ValidateDateTimeFormat could not complete the requested XML operation.", exception);
        }
    }
}