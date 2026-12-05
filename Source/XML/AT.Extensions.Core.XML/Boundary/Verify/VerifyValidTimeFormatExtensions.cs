using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Verify;

public static class VerifyValidTimeFormatExtensions
    {
    public static bool VerifyValidTimeFormat(this object source)
        {
        return VerifyValidTimeFormatPrivate(source);
    }

    public static bool VerifyValidTimeFormat(this XDocument source)
        {
        return VerifyValidTimeFormatPrivate(source);
    }

    public static bool VerifyValidTimeFormat(this XElement source)
        {
        return VerifyValidTimeFormatPrivate(source);
    }

    public static bool VerifyValidTimeFormat(this XNode source)
        {
        return VerifyValidTimeFormatPrivate(source);
    }

    public static bool VerifyValidTimeFormat(this XContainer source)
        {
        return VerifyValidTimeFormatPrivate(source);
    }

    public static bool VerifyValidTimeFormat(this XmlDocument source)
        {
        return VerifyValidTimeFormatPrivate(source);
    }

    public static bool VerifyValidTimeFormat(this XmlElement source)
        {
        return VerifyValidTimeFormatPrivate(source);
    }

    public static bool VerifyValidTimeFormat(this XmlNode source)
        {
        return VerifyValidTimeFormatPrivate(source);
    }

    public static bool VerifyValidTimeFormat(this string source)
        {
        return VerifyValidTimeFormatPrivate(source);
    }

    public static bool VerifyValidTimeFormat(this StringBuilder source)
        {
        return VerifyValidTimeFormatPrivate(source);
    }

    public static bool VerifyValidTimeFormat(this char[] source)
        {
        return VerifyValidTimeFormatPrivate(source);
    }

    public static bool VerifyValidTimeFormat(this byte[] source)
        {
        return VerifyValidTimeFormatPrivate(source);
    }

    public static bool VerifyValidTimeFormat(this Stream source)
        {
        return VerifyValidTimeFormatPrivate(source);
    }

    public static bool VerifyValidTimeFormat(this MemoryStream source)
        {
        return VerifyValidTimeFormatPrivate(source);
    }

    public static bool VerifyValidTimeFormat(this TextReader source)
        {
        return VerifyValidTimeFormatPrivate(source);
    }

    public static bool VerifyValidTimeFormat(this FileInfo source)
        {
        return VerifyValidTimeFormatPrivate(source);
    }

    public static bool VerifyValidTimeFormat(this DirectoryInfo source)
        {
        return VerifyValidTimeFormatPrivate(source);
    }

    public static bool VerifyValidTimeFormat(this Uri source)
        {
        return VerifyValidTimeFormatPrivate(source);
    }

    public static bool VerifyValidTimeFormat(this HttpResponseMessage source)
        {
        return VerifyValidTimeFormatPrivate(source);
    }

    public static bool VerifyValidTimeFormat(this HttpContent source)
        {
        return VerifyValidTimeFormatPrivate(source);
    }

    public static bool VerifyValidTimeFormat(this JsonDocument source)
        {
        return VerifyValidTimeFormatPrivate(source);
    }

    public static bool VerifyValidTimeFormat(this IEnumerable<XElement> source)
        {
        return VerifyValidTimeFormatPrivate(source);
    }

    private static bool VerifyValidTimeFormatPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            return Regex.IsMatch(value, @"^(?:[01]\d|2[0-3]):[0-5]\d(?::[0-5]\d)?$", RegexOptions.CultureInvariant);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for VerifyValidTimeFormat was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to VerifyValidTimeFormat is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for VerifyValidTimeFormat.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for VerifyValidTimeFormat.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during VerifyValidTimeFormat.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before VerifyValidTimeFormat completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by VerifyValidTimeFormat.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation VerifyValidTimeFormat could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("VerifyValidTimeFormat could not complete the requested XML operation.", exception);
        }
    }
}