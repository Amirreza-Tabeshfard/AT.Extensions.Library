using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Verify;

public static class VerifyDateInPastExtensions
    {
    public static bool VerifyDateInPast(this object source, DateTime? referenceDate = null)
        {
        return VerifyDateInPastPrivate(source, referenceDate);
    }

    public static bool VerifyDateInPast(this XDocument source, DateTime? referenceDate = null)
        {
        return VerifyDateInPastPrivate(source, referenceDate);
    }

    public static bool VerifyDateInPast(this XElement source, DateTime? referenceDate = null)
        {
        return VerifyDateInPastPrivate(source, referenceDate);
    }

    public static bool VerifyDateInPast(this XNode source, DateTime? referenceDate = null)
        {
        return VerifyDateInPastPrivate(source, referenceDate);
    }

    public static bool VerifyDateInPast(this XContainer source, DateTime? referenceDate = null)
        {
        return VerifyDateInPastPrivate(source, referenceDate);
    }

    public static bool VerifyDateInPast(this XmlDocument source, DateTime? referenceDate = null)
        {
        return VerifyDateInPastPrivate(source, referenceDate);
    }

    public static bool VerifyDateInPast(this XmlElement source, DateTime? referenceDate = null)
        {
        return VerifyDateInPastPrivate(source, referenceDate);
    }

    public static bool VerifyDateInPast(this XmlNode source, DateTime? referenceDate = null)
        {
        return VerifyDateInPastPrivate(source, referenceDate);
    }

    public static bool VerifyDateInPast(this string source, DateTime? referenceDate = null)
        {
        return VerifyDateInPastPrivate(source, referenceDate);
    }

    public static bool VerifyDateInPast(this StringBuilder source, DateTime? referenceDate = null)
        {
        return VerifyDateInPastPrivate(source, referenceDate);
    }

    public static bool VerifyDateInPast(this char[] source, DateTime? referenceDate = null)
        {
        return VerifyDateInPastPrivate(source, referenceDate);
    }

    public static bool VerifyDateInPast(this byte[] source, DateTime? referenceDate = null)
        {
        return VerifyDateInPastPrivate(source, referenceDate);
    }

    public static bool VerifyDateInPast(this Stream source, DateTime? referenceDate = null)
        {
        return VerifyDateInPastPrivate(source, referenceDate);
    }

    public static bool VerifyDateInPast(this MemoryStream source, DateTime? referenceDate = null)
        {
        return VerifyDateInPastPrivate(source, referenceDate);
    }

    public static bool VerifyDateInPast(this TextReader source, DateTime? referenceDate = null)
        {
        return VerifyDateInPastPrivate(source, referenceDate);
    }

    public static bool VerifyDateInPast(this FileInfo source, DateTime? referenceDate = null)
        {
        return VerifyDateInPastPrivate(source, referenceDate);
    }

    public static bool VerifyDateInPast(this DirectoryInfo source, DateTime? referenceDate = null)
        {
        return VerifyDateInPastPrivate(source, referenceDate);
    }

    public static bool VerifyDateInPast(this Uri source, DateTime? referenceDate = null)
        {
        return VerifyDateInPastPrivate(source, referenceDate);
    }

    public static bool VerifyDateInPast(this HttpResponseMessage source, DateTime? referenceDate = null)
        {
        return VerifyDateInPastPrivate(source, referenceDate);
    }

    public static bool VerifyDateInPast(this HttpContent source, DateTime? referenceDate = null)
        {
        return VerifyDateInPastPrivate(source, referenceDate);
    }

    public static bool VerifyDateInPast(this JsonDocument source, DateTime? referenceDate = null)
        {
        return VerifyDateInPastPrivate(source, referenceDate);
    }

    public static bool VerifyDateInPast(this IEnumerable<XElement> source, DateTime? referenceDate = null)
        {
        return VerifyDateInPastPrivate(source, referenceDate);
    }

    private static bool VerifyDateInPastPrivate(object? __xmlSource, DateTime? referenceDate)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            return DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var parsed) && parsed < (referenceDate ?? DateTime.UtcNow);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for VerifyDateInPast was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to VerifyDateInPast is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for VerifyDateInPast.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for VerifyDateInPast.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during VerifyDateInPast.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before VerifyDateInPast completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by VerifyDateInPast.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation VerifyDateInPast could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("VerifyDateInPast could not complete the requested XML operation.", exception);
        }
    }
}