using System.Net;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Verify;

public static class VerifyValidIPAddressExtensions
    {
    public static bool VerifyValidIPAddress(this object source)
        {
        return VerifyValidIPAddressPrivate(source);
    }

    public static bool VerifyValidIPAddress(this XDocument source)
        {
        return VerifyValidIPAddressPrivate(source);
    }

    public static bool VerifyValidIPAddress(this XElement source)
        {
        return VerifyValidIPAddressPrivate(source);
    }

    public static bool VerifyValidIPAddress(this XNode source)
        {
        return VerifyValidIPAddressPrivate(source);
    }

    public static bool VerifyValidIPAddress(this XContainer source)
        {
        return VerifyValidIPAddressPrivate(source);
    }

    public static bool VerifyValidIPAddress(this XmlDocument source)
        {
        return VerifyValidIPAddressPrivate(source);
    }

    public static bool VerifyValidIPAddress(this XmlElement source)
        {
        return VerifyValidIPAddressPrivate(source);
    }

    public static bool VerifyValidIPAddress(this XmlNode source)
        {
        return VerifyValidIPAddressPrivate(source);
    }

    public static bool VerifyValidIPAddress(this string source)
        {
        return VerifyValidIPAddressPrivate(source);
    }

    public static bool VerifyValidIPAddress(this StringBuilder source)
        {
        return VerifyValidIPAddressPrivate(source);
    }

    public static bool VerifyValidIPAddress(this char[] source)
        {
        return VerifyValidIPAddressPrivate(source);
    }

    public static bool VerifyValidIPAddress(this byte[] source)
        {
        return VerifyValidIPAddressPrivate(source);
    }

    public static bool VerifyValidIPAddress(this Stream source)
        {
        return VerifyValidIPAddressPrivate(source);
    }

    public static bool VerifyValidIPAddress(this MemoryStream source)
        {
        return VerifyValidIPAddressPrivate(source);
    }

    public static bool VerifyValidIPAddress(this TextReader source)
        {
        return VerifyValidIPAddressPrivate(source);
    }

    public static bool VerifyValidIPAddress(this FileInfo source)
        {
        return VerifyValidIPAddressPrivate(source);
    }

    public static bool VerifyValidIPAddress(this DirectoryInfo source)
        {
        return VerifyValidIPAddressPrivate(source);
    }

    public static bool VerifyValidIPAddress(this Uri source)
        {
        return VerifyValidIPAddressPrivate(source);
    }

    public static bool VerifyValidIPAddress(this HttpResponseMessage source)
        {
        return VerifyValidIPAddressPrivate(source);
    }

    public static bool VerifyValidIPAddress(this HttpContent source)
        {
        return VerifyValidIPAddressPrivate(source);
    }

    public static bool VerifyValidIPAddress(this JsonDocument source)
        {
        return VerifyValidIPAddressPrivate(source);
    }

    public static bool VerifyValidIPAddress(this IEnumerable<XElement> source)
        {
        return VerifyValidIPAddressPrivate(source);
    }

    private static bool VerifyValidIPAddressPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            return IPAddress.TryParse(value, out _);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for VerifyValidIPAddress was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to VerifyValidIPAddress is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for VerifyValidIPAddress.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for VerifyValidIPAddress.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during VerifyValidIPAddress.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before VerifyValidIPAddress completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by VerifyValidIPAddress.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation VerifyValidIPAddress could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("VerifyValidIPAddress could not complete the requested XML operation.", exception);
        }
    }
}