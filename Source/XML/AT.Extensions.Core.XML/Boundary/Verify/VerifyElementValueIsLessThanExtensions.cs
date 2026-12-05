using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Verify;

public static class VerifyElementValueIsLessThanExtensions
    {
    public static bool VerifyElementValueIsLessThan(this XDocument source, double threshold)
        {
        return VerifyElementValueIsLessThanPrivate(source, threshold);
    }

    public static bool VerifyElementValueIsLessThan(this XElement source, double threshold)
        {
        return VerifyElementValueIsLessThanPrivate(source, threshold);
    }

    public static bool VerifyElementValueIsLessThan(this XNode source, double threshold)
        {
        return VerifyElementValueIsLessThanPrivate(source, threshold);
    }

    public static bool VerifyElementValueIsLessThan(this XContainer source, double threshold)
        {
        return VerifyElementValueIsLessThanPrivate(source, threshold);
    }

    public static bool VerifyElementValueIsLessThan(this XmlDocument source, double threshold)
        {
        return VerifyElementValueIsLessThanPrivate(source, threshold);
    }

    public static bool VerifyElementValueIsLessThan(this XmlElement source, double threshold)
        {
        return VerifyElementValueIsLessThanPrivate(source, threshold);
    }

    public static bool VerifyElementValueIsLessThan(this XmlNode source, double threshold)
        {
        return VerifyElementValueIsLessThanPrivate(source, threshold);
    }

    public static bool VerifyElementValueIsLessThan(this string source, double threshold)
        {
        return VerifyElementValueIsLessThanPrivate(source, threshold);
    }

    public static bool VerifyElementValueIsLessThan(this StringBuilder source, double threshold)
        {
        return VerifyElementValueIsLessThanPrivate(source, threshold);
    }

    public static bool VerifyElementValueIsLessThan(this char[] source, double threshold)
        {
        return VerifyElementValueIsLessThanPrivate(source, threshold);
    }

    public static bool VerifyElementValueIsLessThan(this byte[] source, double threshold)
        {
        return VerifyElementValueIsLessThanPrivate(source, threshold);
    }

    public static bool VerifyElementValueIsLessThan(this Stream source, double threshold)
        {
        return VerifyElementValueIsLessThanPrivate(source, threshold);
    }

    public static bool VerifyElementValueIsLessThan(this MemoryStream source, double threshold)
        {
        return VerifyElementValueIsLessThanPrivate(source, threshold);
    }

    public static bool VerifyElementValueIsLessThan(this TextReader source, double threshold)
        {
        return VerifyElementValueIsLessThanPrivate(source, threshold);
    }

    public static bool VerifyElementValueIsLessThan(this FileInfo source, double threshold)
        {
        return VerifyElementValueIsLessThanPrivate(source, threshold);
    }

    public static bool VerifyElementValueIsLessThan(this Uri source, double threshold)
        {
        return VerifyElementValueIsLessThanPrivate(source, threshold);
    }

    public static bool VerifyElementValueIsLessThan(this HttpResponseMessage source, double threshold)
        {
        return VerifyElementValueIsLessThanPrivate(source, threshold);
    }

    public static bool VerifyElementValueIsLessThan(this HttpContent source, double threshold)
        {
        return VerifyElementValueIsLessThanPrivate(source, threshold);
    }

    public static bool VerifyElementValueIsLessThan(this DirectoryInfo source, double threshold)
        {
        return VerifyElementValueIsLessThanPrivate(source, threshold);
    }

    public static bool VerifyElementValueIsLessThan(this JsonDocument source, double threshold)
        {
        return VerifyElementValueIsLessThanPrivate(source, threshold);
    }

    public static bool VerifyElementValueIsLessThan(this object source, double threshold)
        {
        return VerifyElementValueIsLessThanPrivate(source, threshold);
    }

    private static bool VerifyElementValueIsLessThanPrivate(object? __xmlSource, double threshold)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            return double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var number) && number < threshold;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for VerifyElementValueIsLessThan was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to VerifyElementValueIsLessThan is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for VerifyElementValueIsLessThan.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for VerifyElementValueIsLessThan.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during VerifyElementValueIsLessThan.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before VerifyElementValueIsLessThan completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by VerifyElementValueIsLessThan.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation VerifyElementValueIsLessThan could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("VerifyElementValueIsLessThan could not complete the requested XML operation.", exception);
        }
    }
}