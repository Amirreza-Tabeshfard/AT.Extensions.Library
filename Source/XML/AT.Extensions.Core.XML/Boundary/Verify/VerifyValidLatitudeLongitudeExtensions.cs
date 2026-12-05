using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Verify;

public static class VerifyValidLatitudeLongitudeExtensions
    {
    public static bool VerifyValidLatitudeLongitude(this object source)
        {
        return VerifyValidLatitudeLongitudePrivate(source);
    }

    public static bool VerifyValidLatitudeLongitude(this XDocument source)
        {
        return VerifyValidLatitudeLongitudePrivate(source);
    }

    public static bool VerifyValidLatitudeLongitude(this XElement source)
        {
        return VerifyValidLatitudeLongitudePrivate(source);
    }

    public static bool VerifyValidLatitudeLongitude(this XNode source)
        {
        return VerifyValidLatitudeLongitudePrivate(source);
    }

    public static bool VerifyValidLatitudeLongitude(this XContainer source)
        {
        return VerifyValidLatitudeLongitudePrivate(source);
    }

    public static bool VerifyValidLatitudeLongitude(this XmlDocument source)
        {
        return VerifyValidLatitudeLongitudePrivate(source);
    }

    public static bool VerifyValidLatitudeLongitude(this XmlElement source)
        {
        return VerifyValidLatitudeLongitudePrivate(source);
    }

    public static bool VerifyValidLatitudeLongitude(this XmlNode source)
        {
        return VerifyValidLatitudeLongitudePrivate(source);
    }

    public static bool VerifyValidLatitudeLongitude(this string source)
        {
        return VerifyValidLatitudeLongitudePrivate(source);
    }

    public static bool VerifyValidLatitudeLongitude(this StringBuilder source)
        {
        return VerifyValidLatitudeLongitudePrivate(source);
    }

    public static bool VerifyValidLatitudeLongitude(this char[] source)
        {
        return VerifyValidLatitudeLongitudePrivate(source);
    }

    public static bool VerifyValidLatitudeLongitude(this byte[] source)
        {
        return VerifyValidLatitudeLongitudePrivate(source);
    }

    public static bool VerifyValidLatitudeLongitude(this Stream source)
        {
        return VerifyValidLatitudeLongitudePrivate(source);
    }

    public static bool VerifyValidLatitudeLongitude(this MemoryStream source)
        {
        return VerifyValidLatitudeLongitudePrivate(source);
    }

    public static bool VerifyValidLatitudeLongitude(this TextReader source)
        {
        return VerifyValidLatitudeLongitudePrivate(source);
    }

    public static bool VerifyValidLatitudeLongitude(this FileInfo source)
        {
        return VerifyValidLatitudeLongitudePrivate(source);
    }

    public static bool VerifyValidLatitudeLongitude(this DirectoryInfo source)
        {
        return VerifyValidLatitudeLongitudePrivate(source);
    }

    public static bool VerifyValidLatitudeLongitude(this Uri source)
        {
        return VerifyValidLatitudeLongitudePrivate(source);
    }

    public static bool VerifyValidLatitudeLongitude(this HttpResponseMessage source)
        {
        return VerifyValidLatitudeLongitudePrivate(source);
    }

    public static bool VerifyValidLatitudeLongitude(this HttpContent source)
        {
        return VerifyValidLatitudeLongitudePrivate(source);
    }

    public static bool VerifyValidLatitudeLongitude(this JsonDocument source)
        {
        return VerifyValidLatitudeLongitudePrivate(source);
    }

    public static bool VerifyValidLatitudeLongitude(this IEnumerable<XElement> source)
        {
        return VerifyValidLatitudeLongitudePrivate(source);
    }

    private static bool VerifyValidLatitudeLongitudePrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            return TryParseCoordinates(value);

            static bool TryParseCoordinates(string text)
                    {
                var parts = text.Split(",", StringSplitOptions.TrimEntries);
            return parts.Length == 2 && double.TryParse(parts[0], NumberStyles.Float, CultureInfo.InvariantCulture, out var latitude) && double.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out var longitude) && latitude is >= -90 and <= 90 && longitude is >= -180 and <= 180;
            }

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for VerifyValidLatitudeLongitude was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to VerifyValidLatitudeLongitude is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for VerifyValidLatitudeLongitude.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for VerifyValidLatitudeLongitude.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during VerifyValidLatitudeLongitude.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before VerifyValidLatitudeLongitude completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by VerifyValidLatitudeLongitude.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation VerifyValidLatitudeLongitude could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("VerifyValidLatitudeLongitude could not complete the requested XML operation.", exception);
        }
    }
}