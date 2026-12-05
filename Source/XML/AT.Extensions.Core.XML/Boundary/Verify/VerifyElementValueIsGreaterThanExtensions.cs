using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Verify;

public static class VerifyElementValueIsGreaterThanExtensions
    {
    public static bool VerifyElementValueIsGreaterThan(this XDocument source, double threshold)
        {
        return VerifyElementValueIsGreaterThanPrivate(source, threshold);
    }

    public static bool VerifyElementValueIsGreaterThan(this XElement source, double threshold)
        {
        return VerifyElementValueIsGreaterThanPrivate(source, threshold);
    }

    public static bool VerifyElementValueIsGreaterThan(this XNode source, double threshold)
        {
        return VerifyElementValueIsGreaterThanPrivate(source, threshold);
    }

    public static bool VerifyElementValueIsGreaterThan(this XContainer source, double threshold)
        {
        return VerifyElementValueIsGreaterThanPrivate(source, threshold);
    }

    public static bool VerifyElementValueIsGreaterThan(this XmlDocument source, double threshold)
        {
        return VerifyElementValueIsGreaterThanPrivate(source, threshold);
    }

    public static bool VerifyElementValueIsGreaterThan(this XmlElement source, double threshold)
        {
        return VerifyElementValueIsGreaterThanPrivate(source, threshold);
    }

    public static bool VerifyElementValueIsGreaterThan(this XmlNode source, double threshold)
        {
        return VerifyElementValueIsGreaterThanPrivate(source, threshold);
    }

    public static bool VerifyElementValueIsGreaterThan(this string source, double threshold)
        {
        return VerifyElementValueIsGreaterThanPrivate(source, threshold);
    }

    public static bool VerifyElementValueIsGreaterThan(this StringBuilder source, double threshold)
        {
        return VerifyElementValueIsGreaterThanPrivate(source, threshold);
    }

    public static bool VerifyElementValueIsGreaterThan(this char[] source, double threshold)
        {
        return VerifyElementValueIsGreaterThanPrivate(source, threshold);
    }

    public static bool VerifyElementValueIsGreaterThan(this byte[] source, double threshold)
        {
        return VerifyElementValueIsGreaterThanPrivate(source, threshold);
    }

    public static bool VerifyElementValueIsGreaterThan(this Stream source, double threshold)
        {
        return VerifyElementValueIsGreaterThanPrivate(source, threshold);
    }

    public static bool VerifyElementValueIsGreaterThan(this MemoryStream source, double threshold)
        {
        return VerifyElementValueIsGreaterThanPrivate(source, threshold);
    }

    public static bool VerifyElementValueIsGreaterThan(this TextReader source, double threshold)
        {
        return VerifyElementValueIsGreaterThanPrivate(source, threshold);
    }

    public static bool VerifyElementValueIsGreaterThan(this FileInfo source, double threshold)
        {
        return VerifyElementValueIsGreaterThanPrivate(source, threshold);
    }

    public static bool VerifyElementValueIsGreaterThan(this Uri source, double threshold)
        {
        return VerifyElementValueIsGreaterThanPrivate(source, threshold);
    }

    public static bool VerifyElementValueIsGreaterThan(this HttpResponseMessage source, double threshold)
        {
        return VerifyElementValueIsGreaterThanPrivate(source, threshold);
    }

    public static bool VerifyElementValueIsGreaterThan(this HttpContent source, double threshold)
        {
        return VerifyElementValueIsGreaterThanPrivate(source, threshold);
    }

    public static bool VerifyElementValueIsGreaterThan(this DirectoryInfo source, double threshold)
        {
        return VerifyElementValueIsGreaterThanPrivate(source, threshold);
    }

    public static bool VerifyElementValueIsGreaterThan(this JsonDocument source, double threshold)
        {
        return VerifyElementValueIsGreaterThanPrivate(source, threshold);
    }

    public static bool VerifyElementValueIsGreaterThan(this object source, double threshold)
        {
        return VerifyElementValueIsGreaterThanPrivate(source, threshold);
    }

    private static bool VerifyElementValueIsGreaterThanPrivate(object? __xmlSource, double threshold)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            return double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var number) && number > threshold;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for VerifyElementValueIsGreaterThan was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to VerifyElementValueIsGreaterThan is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for VerifyElementValueIsGreaterThan.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for VerifyElementValueIsGreaterThan.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during VerifyElementValueIsGreaterThan.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before VerifyElementValueIsGreaterThan completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by VerifyElementValueIsGreaterThan.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation VerifyElementValueIsGreaterThan could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("VerifyElementValueIsGreaterThan could not complete the requested XML operation.", exception);
        }
    }
}