using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromQrCodeExtensions
    {
    public static XDocument LoadFromQrCode(this object source)
        {
        return LoadFromQrCodePrivate(source);
    }

    public static XDocument LoadFromQrCode(this XDocument source)
        {
        return LoadFromQrCodePrivate(source);
    }

    public static XDocument LoadFromQrCode(this XElement source)
        {
        return LoadFromQrCodePrivate(source);
    }

    public static XDocument LoadFromQrCode(this XNode source)
        {
        return LoadFromQrCodePrivate(source);
    }

    public static XDocument LoadFromQrCode(this XContainer source)
        {
        return LoadFromQrCodePrivate(source);
    }

    public static XDocument LoadFromQrCode(this XmlDocument source)
        {
        return LoadFromQrCodePrivate(source);
    }

    public static XDocument LoadFromQrCode(this XmlElement source)
        {
        return LoadFromQrCodePrivate(source);
    }

    public static XDocument LoadFromQrCode(this XmlNode source)
        {
        return LoadFromQrCodePrivate(source);
    }

    public static XDocument LoadFromQrCode(this string source)
        {
        return LoadFromQrCodePrivate(source);
    }

    public static XDocument LoadFromQrCode(this StringBuilder source)
        {
        return LoadFromQrCodePrivate(source);
    }

    public static XDocument LoadFromQrCode(this char[] source)
        {
        return LoadFromQrCodePrivate(source);
    }

    public static XDocument LoadFromQrCode(this byte[] source)
        {
        return LoadFromQrCodePrivate(source);
    }

    public static XDocument LoadFromQrCode(this Stream source)
        {
        return LoadFromQrCodePrivate(source);
    }

    public static XDocument LoadFromQrCode(this MemoryStream source)
        {
        return LoadFromQrCodePrivate(source);
    }

    public static XDocument LoadFromQrCode(this TextReader source)
        {
        return LoadFromQrCodePrivate(source);
    }

    public static XDocument LoadFromQrCode(this FileInfo source)
        {
        return LoadFromQrCodePrivate(source);
    }

    public static XDocument LoadFromQrCode(this DirectoryInfo source)
        {
        return LoadFromQrCodePrivate(source);
    }

    public static XDocument LoadFromQrCode(this Uri source)
        {
        return LoadFromQrCodePrivate(source);
    }

    public static XDocument LoadFromQrCode(this HttpResponseMessage source)
        {
        return LoadFromQrCodePrivate(source);
    }

    public static XDocument LoadFromQrCode(this HttpContent source)
        {
        return LoadFromQrCodePrivate(source);
    }

    public static XDocument LoadFromQrCode(this JsonDocument source)
        {
        return LoadFromQrCodePrivate(source);
    }

    public static XDocument LoadFromQrCode(this IEnumerable<XElement> source)
        {
        return LoadFromQrCodePrivate(source);
    }

    private static XDocument LoadFromQrCodePrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.ToDocument(source);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for LoadFromQrCode was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromQrCode is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromQrCode.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromQrCode.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromQrCode.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromQrCode completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromQrCode.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromQrCode could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromQrCode could not complete the requested XML operation.", exception);
        }
    }
}