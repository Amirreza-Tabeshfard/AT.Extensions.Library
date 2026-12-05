using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Verify;

public static class VerifyElementValueInRangeExtensions
    {
    public static bool VerifyElementValueInRange(this XDocument source, double minimum, double maximum)
        {
        return VerifyElementValueInRangePrivate(source, minimum, maximum);
    }

    public static bool VerifyElementValueInRange(this XElement source, double minimum, double maximum)
        {
        return VerifyElementValueInRangePrivate(source, minimum, maximum);
    }

    public static bool VerifyElementValueInRange(this XNode source, double minimum, double maximum)
        {
        return VerifyElementValueInRangePrivate(source, minimum, maximum);
    }

    public static bool VerifyElementValueInRange(this XContainer source, double minimum, double maximum)
        {
        return VerifyElementValueInRangePrivate(source, minimum, maximum);
    }

    public static bool VerifyElementValueInRange(this XmlDocument source, double minimum, double maximum)
        {
        return VerifyElementValueInRangePrivate(source, minimum, maximum);
    }

    public static bool VerifyElementValueInRange(this XmlElement source, double minimum, double maximum)
        {
        return VerifyElementValueInRangePrivate(source, minimum, maximum);
    }

    public static bool VerifyElementValueInRange(this XmlNode source, double minimum, double maximum)
        {
        return VerifyElementValueInRangePrivate(source, minimum, maximum);
    }

    public static bool VerifyElementValueInRange(this string source, double minimum, double maximum)
        {
        return VerifyElementValueInRangePrivate(source, minimum, maximum);
    }

    public static bool VerifyElementValueInRange(this StringBuilder source, double minimum, double maximum)
        {
        return VerifyElementValueInRangePrivate(source, minimum, maximum);
    }

    public static bool VerifyElementValueInRange(this char[] source, double minimum, double maximum)
        {
        return VerifyElementValueInRangePrivate(source, minimum, maximum);
    }

    public static bool VerifyElementValueInRange(this byte[] source, double minimum, double maximum)
        {
        return VerifyElementValueInRangePrivate(source, minimum, maximum);
    }

    public static bool VerifyElementValueInRange(this Stream source, double minimum, double maximum)
        {
        return VerifyElementValueInRangePrivate(source, minimum, maximum);
    }

    public static bool VerifyElementValueInRange(this MemoryStream source, double minimum, double maximum)
        {
        return VerifyElementValueInRangePrivate(source, minimum, maximum);
    }

    public static bool VerifyElementValueInRange(this TextReader source, double minimum, double maximum)
        {
        return VerifyElementValueInRangePrivate(source, minimum, maximum);
    }

    public static bool VerifyElementValueInRange(this FileInfo source, double minimum, double maximum)
        {
        return VerifyElementValueInRangePrivate(source, minimum, maximum);
    }

    public static bool VerifyElementValueInRange(this Uri source, double minimum, double maximum)
        {
        return VerifyElementValueInRangePrivate(source, minimum, maximum);
    }

    public static bool VerifyElementValueInRange(this HttpResponseMessage source, double minimum, double maximum)
        {
        return VerifyElementValueInRangePrivate(source, minimum, maximum);
    }

    public static bool VerifyElementValueInRange(this HttpContent source, double minimum, double maximum)
        {
        return VerifyElementValueInRangePrivate(source, minimum, maximum);
    }

    public static bool VerifyElementValueInRange(this DirectoryInfo source, double minimum, double maximum)
        {
        return VerifyElementValueInRangePrivate(source, minimum, maximum);
    }

    public static bool VerifyElementValueInRange(this JsonDocument source, double minimum, double maximum)
        {
        return VerifyElementValueInRangePrivate(source, minimum, maximum);
    }

    public static bool VerifyElementValueInRange(this object source, double minimum, double maximum)
        {
        return VerifyElementValueInRangePrivate(source, minimum, maximum);
    }

    private static bool VerifyElementValueInRangePrivate(object? __xmlSource, double minimum, double maximum)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            return double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var number) && number >= minimum && number <= maximum;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for VerifyElementValueInRange was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to VerifyElementValueInRange is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for VerifyElementValueInRange.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for VerifyElementValueInRange.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during VerifyElementValueInRange.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before VerifyElementValueInRange completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by VerifyElementValueInRange.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation VerifyElementValueInRange could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("VerifyElementValueInRange could not complete the requested XML operation.", exception);
        }
    }
}