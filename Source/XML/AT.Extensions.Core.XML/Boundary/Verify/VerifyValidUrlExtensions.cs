using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Verify;

public static class VerifyValidUrlExtensions
    {
    public static bool VerifyValidUrl(this object source)
        {
        return VerifyValidUrlPrivate(source);
    }

    public static bool VerifyValidUrl(this XDocument source)
        {
        return VerifyValidUrlPrivate(source);
    }

    public static bool VerifyValidUrl(this XElement source)
        {
        return VerifyValidUrlPrivate(source);
    }

    public static bool VerifyValidUrl(this XNode source)
        {
        return VerifyValidUrlPrivate(source);
    }

    public static bool VerifyValidUrl(this XContainer source)
        {
        return VerifyValidUrlPrivate(source);
    }

    public static bool VerifyValidUrl(this XmlDocument source)
        {
        return VerifyValidUrlPrivate(source);
    }

    public static bool VerifyValidUrl(this XmlElement source)
        {
        return VerifyValidUrlPrivate(source);
    }

    public static bool VerifyValidUrl(this XmlNode source)
        {
        return VerifyValidUrlPrivate(source);
    }

    public static bool VerifyValidUrl(this string source)
        {
        return VerifyValidUrlPrivate(source);
    }

    public static bool VerifyValidUrl(this StringBuilder source)
        {
        return VerifyValidUrlPrivate(source);
    }

    public static bool VerifyValidUrl(this char[] source)
        {
        return VerifyValidUrlPrivate(source);
    }

    public static bool VerifyValidUrl(this byte[] source)
        {
        return VerifyValidUrlPrivate(source);
    }

    public static bool VerifyValidUrl(this Stream source)
        {
        return VerifyValidUrlPrivate(source);
    }

    public static bool VerifyValidUrl(this MemoryStream source)
        {
        return VerifyValidUrlPrivate(source);
    }

    public static bool VerifyValidUrl(this TextReader source)
        {
        return VerifyValidUrlPrivate(source);
    }

    public static bool VerifyValidUrl(this FileInfo source)
        {
        return VerifyValidUrlPrivate(source);
    }

    public static bool VerifyValidUrl(this DirectoryInfo source)
        {
        return VerifyValidUrlPrivate(source);
    }

    public static bool VerifyValidUrl(this Uri source)
        {
        return VerifyValidUrlPrivate(source);
    }

    public static bool VerifyValidUrl(this HttpResponseMessage source)
        {
        return VerifyValidUrlPrivate(source);
    }

    public static bool VerifyValidUrl(this HttpContent source)
        {
        return VerifyValidUrlPrivate(source);
    }

    public static bool VerifyValidUrl(this JsonDocument source)
        {
        return VerifyValidUrlPrivate(source);
    }

    public static bool VerifyValidUrl(this IEnumerable<XElement> source)
        {
        return VerifyValidUrlPrivate(source);
    }

    private static bool VerifyValidUrlPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            return Uri.TryCreate(value, UriKind.Absolute, out var uri) && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for VerifyValidUrl was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to VerifyValidUrl is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for VerifyValidUrl.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for VerifyValidUrl.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during VerifyValidUrl.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before VerifyValidUrl completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by VerifyValidUrl.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation VerifyValidUrl could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("VerifyValidUrl could not complete the requested XML operation.", exception);
        }
    }
}