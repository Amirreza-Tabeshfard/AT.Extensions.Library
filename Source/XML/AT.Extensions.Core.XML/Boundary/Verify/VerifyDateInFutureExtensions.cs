using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Verify;

public static class VerifyDateInFutureExtensions
    {
    public static bool VerifyDateInFuture(this object source, DateTime? referenceDate = null)
        {
        return VerifyDateInFuturePrivate(source, referenceDate);
    }

    public static bool VerifyDateInFuture(this XDocument source, DateTime? referenceDate = null)
        {
        return VerifyDateInFuturePrivate(source, referenceDate);
    }

    public static bool VerifyDateInFuture(this XElement source, DateTime? referenceDate = null)
        {
        return VerifyDateInFuturePrivate(source, referenceDate);
    }

    public static bool VerifyDateInFuture(this XNode source, DateTime? referenceDate = null)
        {
        return VerifyDateInFuturePrivate(source, referenceDate);
    }

    public static bool VerifyDateInFuture(this XContainer source, DateTime? referenceDate = null)
        {
        return VerifyDateInFuturePrivate(source, referenceDate);
    }

    public static bool VerifyDateInFuture(this XmlDocument source, DateTime? referenceDate = null)
        {
        return VerifyDateInFuturePrivate(source, referenceDate);
    }

    public static bool VerifyDateInFuture(this XmlElement source, DateTime? referenceDate = null)
        {
        return VerifyDateInFuturePrivate(source, referenceDate);
    }

    public static bool VerifyDateInFuture(this XmlNode source, DateTime? referenceDate = null)
        {
        return VerifyDateInFuturePrivate(source, referenceDate);
    }

    public static bool VerifyDateInFuture(this string source, DateTime? referenceDate = null)
        {
        return VerifyDateInFuturePrivate(source, referenceDate);
    }

    public static bool VerifyDateInFuture(this StringBuilder source, DateTime? referenceDate = null)
        {
        return VerifyDateInFuturePrivate(source, referenceDate);
    }

    public static bool VerifyDateInFuture(this char[] source, DateTime? referenceDate = null)
        {
        return VerifyDateInFuturePrivate(source, referenceDate);
    }

    public static bool VerifyDateInFuture(this byte[] source, DateTime? referenceDate = null)
        {
        return VerifyDateInFuturePrivate(source, referenceDate);
    }

    public static bool VerifyDateInFuture(this Stream source, DateTime? referenceDate = null)
        {
        return VerifyDateInFuturePrivate(source, referenceDate);
    }

    public static bool VerifyDateInFuture(this MemoryStream source, DateTime? referenceDate = null)
        {
        return VerifyDateInFuturePrivate(source, referenceDate);
    }

    public static bool VerifyDateInFuture(this TextReader source, DateTime? referenceDate = null)
        {
        return VerifyDateInFuturePrivate(source, referenceDate);
    }

    public static bool VerifyDateInFuture(this FileInfo source, DateTime? referenceDate = null)
        {
        return VerifyDateInFuturePrivate(source, referenceDate);
    }

    public static bool VerifyDateInFuture(this DirectoryInfo source, DateTime? referenceDate = null)
        {
        return VerifyDateInFuturePrivate(source, referenceDate);
    }

    public static bool VerifyDateInFuture(this Uri source, DateTime? referenceDate = null)
        {
        return VerifyDateInFuturePrivate(source, referenceDate);
    }

    public static bool VerifyDateInFuture(this HttpResponseMessage source, DateTime? referenceDate = null)
        {
        return VerifyDateInFuturePrivate(source, referenceDate);
    }

    public static bool VerifyDateInFuture(this HttpContent source, DateTime? referenceDate = null)
        {
        return VerifyDateInFuturePrivate(source, referenceDate);
    }

    public static bool VerifyDateInFuture(this JsonDocument source, DateTime? referenceDate = null)
        {
        return VerifyDateInFuturePrivate(source, referenceDate);
    }

    public static bool VerifyDateInFuture(this IEnumerable<XElement> source, DateTime? referenceDate = null)
        {
        return VerifyDateInFuturePrivate(source, referenceDate);
    }

    private static bool VerifyDateInFuturePrivate(object? __xmlSource, DateTime? referenceDate)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            return DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var parsed) && parsed > (referenceDate ?? DateTime.UtcNow);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for VerifyDateInFuture was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to VerifyDateInFuture is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for VerifyDateInFuture.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for VerifyDateInFuture.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during VerifyDateInFuture.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before VerifyDateInFuture completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by VerifyDateInFuture.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation VerifyDateInFuture could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("VerifyDateInFuture could not complete the requested XML operation.", exception);
        }
    }
}