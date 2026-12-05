using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromFtpExtensions
    {
    public static XDocument LoadFromFtp(this object source)
        {
        return LoadFromFtpPrivate(source);
    }

    public static XDocument LoadFromFtp(this XDocument source)
        {
        return LoadFromFtpPrivate(source);
    }

    public static XDocument LoadFromFtp(this XElement source)
        {
        return LoadFromFtpPrivate(source);
    }

    public static XDocument LoadFromFtp(this XNode source)
        {
        return LoadFromFtpPrivate(source);
    }

    public static XDocument LoadFromFtp(this XContainer source)
        {
        return LoadFromFtpPrivate(source);
    }

    public static XDocument LoadFromFtp(this XmlDocument source)
        {
        return LoadFromFtpPrivate(source);
    }

    public static XDocument LoadFromFtp(this XmlElement source)
        {
        return LoadFromFtpPrivate(source);
    }

    public static XDocument LoadFromFtp(this XmlNode source)
        {
        return LoadFromFtpPrivate(source);
    }

    public static XDocument LoadFromFtp(this string source)
        {
        return LoadFromFtpPrivate(source);
    }

    public static XDocument LoadFromFtp(this StringBuilder source)
        {
        return LoadFromFtpPrivate(source);
    }

    public static XDocument LoadFromFtp(this char[] source)
        {
        return LoadFromFtpPrivate(source);
    }

    public static XDocument LoadFromFtp(this byte[] source)
        {
        return LoadFromFtpPrivate(source);
    }

    public static XDocument LoadFromFtp(this Stream source)
        {
        return LoadFromFtpPrivate(source);
    }

    public static XDocument LoadFromFtp(this MemoryStream source)
        {
        return LoadFromFtpPrivate(source);
    }

    public static XDocument LoadFromFtp(this TextReader source)
        {
        return LoadFromFtpPrivate(source);
    }

    public static XDocument LoadFromFtp(this FileInfo source)
        {
        return LoadFromFtpPrivate(source);
    }

    public static XDocument LoadFromFtp(this DirectoryInfo source)
        {
        return LoadFromFtpPrivate(source);
    }

    public static XDocument LoadFromFtp(this Uri source)
        {
        return LoadFromFtpPrivate(source);
    }

    public static XDocument LoadFromFtp(this HttpResponseMessage source)
        {
        return LoadFromFtpPrivate(source);
    }

    public static XDocument LoadFromFtp(this HttpContent source)
        {
        return LoadFromFtpPrivate(source);
    }

    public static XDocument LoadFromFtp(this JsonDocument source)
        {
        return LoadFromFtpPrivate(source);
    }

    public static XDocument LoadFromFtp(this IEnumerable<XElement> source)
        {
        return LoadFromFtpPrivate(source);
    }

    private static XDocument LoadFromFtpPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromFtp was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromFtp is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromFtp.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromFtp.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromFtp.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromFtp completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromFtp.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromFtp could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromFtp could not complete the requested XML operation.", exception);
        }
    }
}