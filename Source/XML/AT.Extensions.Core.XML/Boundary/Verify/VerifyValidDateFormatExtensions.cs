using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Verify;

public static class VerifyValidDateFormatExtensions
    {
    public static bool VerifyValidDateFormat(this object source, string? format = null)
        {
        return VerifyValidDateFormatPrivate(source, format);
    }

    public static bool VerifyValidDateFormat(this XDocument source, string? format = null)
        {
        return VerifyValidDateFormatPrivate(source, format);
    }

    public static bool VerifyValidDateFormat(this XElement source, string? format = null)
        {
        return VerifyValidDateFormatPrivate(source, format);
    }

    public static bool VerifyValidDateFormat(this XNode source, string? format = null)
        {
        return VerifyValidDateFormatPrivate(source, format);
    }

    public static bool VerifyValidDateFormat(this XContainer source, string? format = null)
        {
        return VerifyValidDateFormatPrivate(source, format);
    }

    public static bool VerifyValidDateFormat(this XmlDocument source, string? format = null)
        {
        return VerifyValidDateFormatPrivate(source, format);
    }

    public static bool VerifyValidDateFormat(this XmlElement source, string? format = null)
        {
        return VerifyValidDateFormatPrivate(source, format);
    }

    public static bool VerifyValidDateFormat(this XmlNode source, string? format = null)
        {
        return VerifyValidDateFormatPrivate(source, format);
    }

    public static bool VerifyValidDateFormat(this string source, string? format = null)
        {
        return VerifyValidDateFormatPrivate(source, format);
    }

    public static bool VerifyValidDateFormat(this StringBuilder source, string? format = null)
        {
        return VerifyValidDateFormatPrivate(source, format);
    }

    public static bool VerifyValidDateFormat(this char[] source, string? format = null)
        {
        return VerifyValidDateFormatPrivate(source, format);
    }

    public static bool VerifyValidDateFormat(this byte[] source, string? format = null)
        {
        return VerifyValidDateFormatPrivate(source, format);
    }

    public static bool VerifyValidDateFormat(this Stream source, string? format = null)
        {
        return VerifyValidDateFormatPrivate(source, format);
    }

    public static bool VerifyValidDateFormat(this MemoryStream source, string? format = null)
        {
        return VerifyValidDateFormatPrivate(source, format);
    }

    public static bool VerifyValidDateFormat(this TextReader source, string? format = null)
        {
        return VerifyValidDateFormatPrivate(source, format);
    }

    public static bool VerifyValidDateFormat(this FileInfo source, string? format = null)
        {
        return VerifyValidDateFormatPrivate(source, format);
    }

    public static bool VerifyValidDateFormat(this DirectoryInfo source, string? format = null)
        {
        return VerifyValidDateFormatPrivate(source, format);
    }

    public static bool VerifyValidDateFormat(this Uri source, string? format = null)
        {
        return VerifyValidDateFormatPrivate(source, format);
    }

    public static bool VerifyValidDateFormat(this HttpResponseMessage source, string? format = null)
        {
        return VerifyValidDateFormatPrivate(source, format);
    }

    public static bool VerifyValidDateFormat(this HttpContent source, string? format = null)
        {
        return VerifyValidDateFormatPrivate(source, format);
    }

    public static bool VerifyValidDateFormat(this JsonDocument source, string? format = null)
        {
        return VerifyValidDateFormatPrivate(source, format);
    }

    public static bool VerifyValidDateFormat(this IEnumerable<XElement> source, string? format = null)
        {
        return VerifyValidDateFormatPrivate(source, format);
    }

    private static bool VerifyValidDateFormatPrivate(object? __xmlSource, string? format)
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
            throw new InvalidOperationException("A required argument for VerifyValidDateFormat was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to VerifyValidDateFormat is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for VerifyValidDateFormat.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for VerifyValidDateFormat.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during VerifyValidDateFormat.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before VerifyValidDateFormat completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by VerifyValidDateFormat.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation VerifyValidDateFormat could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("VerifyValidDateFormat could not complete the requested XML operation.", exception);
        }
    }
}