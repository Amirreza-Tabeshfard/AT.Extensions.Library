using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Verify;

public static class VerifyValidCurrencyFormatExtensions
    {
    public static bool VerifyValidCurrencyFormat(this object source)
        {
        return VerifyValidCurrencyFormatPrivate(source);
    }

    public static bool VerifyValidCurrencyFormat(this XDocument source)
        {
        return VerifyValidCurrencyFormatPrivate(source);
    }

    public static bool VerifyValidCurrencyFormat(this XElement source)
        {
        return VerifyValidCurrencyFormatPrivate(source);
    }

    public static bool VerifyValidCurrencyFormat(this XNode source)
        {
        return VerifyValidCurrencyFormatPrivate(source);
    }

    public static bool VerifyValidCurrencyFormat(this XContainer source)
        {
        return VerifyValidCurrencyFormatPrivate(source);
    }

    public static bool VerifyValidCurrencyFormat(this XmlDocument source)
        {
        return VerifyValidCurrencyFormatPrivate(source);
    }

    public static bool VerifyValidCurrencyFormat(this XmlElement source)
        {
        return VerifyValidCurrencyFormatPrivate(source);
    }

    public static bool VerifyValidCurrencyFormat(this XmlNode source)
        {
        return VerifyValidCurrencyFormatPrivate(source);
    }

    public static bool VerifyValidCurrencyFormat(this string source)
        {
        return VerifyValidCurrencyFormatPrivate(source);
    }

    public static bool VerifyValidCurrencyFormat(this StringBuilder source)
        {
        return VerifyValidCurrencyFormatPrivate(source);
    }

    public static bool VerifyValidCurrencyFormat(this char[] source)
        {
        return VerifyValidCurrencyFormatPrivate(source);
    }

    public static bool VerifyValidCurrencyFormat(this byte[] source)
        {
        return VerifyValidCurrencyFormatPrivate(source);
    }

    public static bool VerifyValidCurrencyFormat(this Stream source)
        {
        return VerifyValidCurrencyFormatPrivate(source);
    }

    public static bool VerifyValidCurrencyFormat(this MemoryStream source)
        {
        return VerifyValidCurrencyFormatPrivate(source);
    }

    public static bool VerifyValidCurrencyFormat(this TextReader source)
        {
        return VerifyValidCurrencyFormatPrivate(source);
    }

    public static bool VerifyValidCurrencyFormat(this FileInfo source)
        {
        return VerifyValidCurrencyFormatPrivate(source);
    }

    public static bool VerifyValidCurrencyFormat(this DirectoryInfo source)
        {
        return VerifyValidCurrencyFormatPrivate(source);
    }

    public static bool VerifyValidCurrencyFormat(this Uri source)
        {
        return VerifyValidCurrencyFormatPrivate(source);
    }

    public static bool VerifyValidCurrencyFormat(this HttpResponseMessage source)
        {
        return VerifyValidCurrencyFormatPrivate(source);
    }

    public static bool VerifyValidCurrencyFormat(this HttpContent source)
        {
        return VerifyValidCurrencyFormatPrivate(source);
    }

    public static bool VerifyValidCurrencyFormat(this JsonDocument source)
        {
        return VerifyValidCurrencyFormatPrivate(source);
    }

    public static bool VerifyValidCurrencyFormat(this IEnumerable<XElement> source)
        {
        return VerifyValidCurrencyFormatPrivate(source);
    }

    private static bool VerifyValidCurrencyFormatPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            return decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out _);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for VerifyValidCurrencyFormat was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to VerifyValidCurrencyFormat is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for VerifyValidCurrencyFormat.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for VerifyValidCurrencyFormat.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during VerifyValidCurrencyFormat.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before VerifyValidCurrencyFormat completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by VerifyValidCurrencyFormat.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation VerifyValidCurrencyFormat could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("VerifyValidCurrencyFormat could not complete the requested XML operation.", exception);
        }
    }
}