using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Verify;

public static class VerifyElementValueMatchesDateTimeFormatExtensions
    {
    public static bool VerifyElementValueMatchesDateTimeFormat(this XDocument source, string? format = null)
        {
        return VerifyElementValueMatchesDateTimeFormatPrivate(source, format);
    }

    public static bool VerifyElementValueMatchesDateTimeFormat(this XElement source, string? format = null)
        {
        return VerifyElementValueMatchesDateTimeFormatPrivate(source, format);
    }

    public static bool VerifyElementValueMatchesDateTimeFormat(this XNode source, string? format = null)
        {
        return VerifyElementValueMatchesDateTimeFormatPrivate(source, format);
    }

    public static bool VerifyElementValueMatchesDateTimeFormat(this XContainer source, string? format = null)
        {
        return VerifyElementValueMatchesDateTimeFormatPrivate(source, format);
    }

    public static bool VerifyElementValueMatchesDateTimeFormat(this XmlDocument source, string? format = null)
        {
        return VerifyElementValueMatchesDateTimeFormatPrivate(source, format);
    }

    public static bool VerifyElementValueMatchesDateTimeFormat(this XmlElement source, string? format = null)
        {
        return VerifyElementValueMatchesDateTimeFormatPrivate(source, format);
    }

    public static bool VerifyElementValueMatchesDateTimeFormat(this XmlNode source, string? format = null)
        {
        return VerifyElementValueMatchesDateTimeFormatPrivate(source, format);
    }

    public static bool VerifyElementValueMatchesDateTimeFormat(this string source, string? format = null)
        {
        return VerifyElementValueMatchesDateTimeFormatPrivate(source, format);
    }

    public static bool VerifyElementValueMatchesDateTimeFormat(this StringBuilder source, string? format = null)
        {
        return VerifyElementValueMatchesDateTimeFormatPrivate(source, format);
    }

    public static bool VerifyElementValueMatchesDateTimeFormat(this char[] source, string? format = null)
        {
        return VerifyElementValueMatchesDateTimeFormatPrivate(source, format);
    }

    public static bool VerifyElementValueMatchesDateTimeFormat(this byte[] source, string? format = null)
        {
        return VerifyElementValueMatchesDateTimeFormatPrivate(source, format);
    }

    public static bool VerifyElementValueMatchesDateTimeFormat(this Stream source, string? format = null)
        {
        return VerifyElementValueMatchesDateTimeFormatPrivate(source, format);
    }

    public static bool VerifyElementValueMatchesDateTimeFormat(this MemoryStream source, string? format = null)
        {
        return VerifyElementValueMatchesDateTimeFormatPrivate(source, format);
    }

    public static bool VerifyElementValueMatchesDateTimeFormat(this TextReader source, string? format = null)
        {
        return VerifyElementValueMatchesDateTimeFormatPrivate(source, format);
    }

    public static bool VerifyElementValueMatchesDateTimeFormat(this FileInfo source, string? format = null)
        {
        return VerifyElementValueMatchesDateTimeFormatPrivate(source, format);
    }

    public static bool VerifyElementValueMatchesDateTimeFormat(this Uri source, string? format = null)
        {
        return VerifyElementValueMatchesDateTimeFormatPrivate(source, format);
    }

    public static bool VerifyElementValueMatchesDateTimeFormat(this HttpResponseMessage source, string? format = null)
        {
        return VerifyElementValueMatchesDateTimeFormatPrivate(source, format);
    }

    public static bool VerifyElementValueMatchesDateTimeFormat(this HttpContent source, string? format = null)
        {
        return VerifyElementValueMatchesDateTimeFormatPrivate(source, format);
    }

    public static bool VerifyElementValueMatchesDateTimeFormat(this DirectoryInfo source, string? format = null)
        {
        return VerifyElementValueMatchesDateTimeFormatPrivate(source, format);
    }

    public static bool VerifyElementValueMatchesDateTimeFormat(this JsonDocument source, string? format = null)
        {
        return VerifyElementValueMatchesDateTimeFormatPrivate(source, format);
    }

    public static bool VerifyElementValueMatchesDateTimeFormat(this object source, string? format = null)
        {
        return VerifyElementValueMatchesDateTimeFormatPrivate(source, format);
    }

    private static bool VerifyElementValueMatchesDateTimeFormatPrivate(object? __xmlSource, string? format)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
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
            throw new InvalidOperationException("A required argument for VerifyElementValueMatchesDateTimeFormat was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to VerifyElementValueMatchesDateTimeFormat is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for VerifyElementValueMatchesDateTimeFormat.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for VerifyElementValueMatchesDateTimeFormat.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during VerifyElementValueMatchesDateTimeFormat.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before VerifyElementValueMatchesDateTimeFormat completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by VerifyElementValueMatchesDateTimeFormat.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation VerifyElementValueMatchesDateTimeFormat could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("VerifyElementValueMatchesDateTimeFormat could not complete the requested XML operation.", exception);
        }
    }
}