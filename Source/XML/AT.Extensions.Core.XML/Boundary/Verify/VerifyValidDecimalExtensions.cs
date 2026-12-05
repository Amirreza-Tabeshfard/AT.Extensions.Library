using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Verify;

public static class VerifyValidDecimalExtensions
    {
    public static bool VerifyValidDecimal(this object source)
        {
        return VerifyValidDecimalPrivate(source);
    }

    public static bool VerifyValidDecimal(this XDocument source)
        {
        return VerifyValidDecimalPrivate(source);
    }

    public static bool VerifyValidDecimal(this XElement source)
        {
        return VerifyValidDecimalPrivate(source);
    }

    public static bool VerifyValidDecimal(this XNode source)
        {
        return VerifyValidDecimalPrivate(source);
    }

    public static bool VerifyValidDecimal(this XContainer source)
        {
        return VerifyValidDecimalPrivate(source);
    }

    public static bool VerifyValidDecimal(this XmlDocument source)
        {
        return VerifyValidDecimalPrivate(source);
    }

    public static bool VerifyValidDecimal(this XmlElement source)
        {
        return VerifyValidDecimalPrivate(source);
    }

    public static bool VerifyValidDecimal(this XmlNode source)
        {
        return VerifyValidDecimalPrivate(source);
    }

    public static bool VerifyValidDecimal(this string source)
        {
        return VerifyValidDecimalPrivate(source);
    }

    public static bool VerifyValidDecimal(this StringBuilder source)
        {
        return VerifyValidDecimalPrivate(source);
    }

    public static bool VerifyValidDecimal(this char[] source)
        {
        return VerifyValidDecimalPrivate(source);
    }

    public static bool VerifyValidDecimal(this byte[] source)
        {
        return VerifyValidDecimalPrivate(source);
    }

    public static bool VerifyValidDecimal(this Stream source)
        {
        return VerifyValidDecimalPrivate(source);
    }

    public static bool VerifyValidDecimal(this MemoryStream source)
        {
        return VerifyValidDecimalPrivate(source);
    }

    public static bool VerifyValidDecimal(this TextReader source)
        {
        return VerifyValidDecimalPrivate(source);
    }

    public static bool VerifyValidDecimal(this FileInfo source)
        {
        return VerifyValidDecimalPrivate(source);
    }

    public static bool VerifyValidDecimal(this DirectoryInfo source)
        {
        return VerifyValidDecimalPrivate(source);
    }

    public static bool VerifyValidDecimal(this Uri source)
        {
        return VerifyValidDecimalPrivate(source);
    }

    public static bool VerifyValidDecimal(this HttpResponseMessage source)
        {
        return VerifyValidDecimalPrivate(source);
    }

    public static bool VerifyValidDecimal(this HttpContent source)
        {
        return VerifyValidDecimalPrivate(source);
    }

    public static bool VerifyValidDecimal(this JsonDocument source)
        {
        return VerifyValidDecimalPrivate(source);
    }

    public static bool VerifyValidDecimal(this IEnumerable<XElement> source)
        {
        return VerifyValidDecimalPrivate(source);
    }

    private static bool VerifyValidDecimalPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for VerifyValidDecimal was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to VerifyValidDecimal is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for VerifyValidDecimal.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for VerifyValidDecimal.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during VerifyValidDecimal.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before VerifyValidDecimal completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by VerifyValidDecimal.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation VerifyValidDecimal could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("VerifyValidDecimal could not complete the requested XML operation.", exception);
        }
    }
}