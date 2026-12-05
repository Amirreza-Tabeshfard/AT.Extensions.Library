using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromSftpExtensions
    {
    public static XDocument LoadFromSftp(this object source)
        {
        return LoadFromSftpPrivate(source);
    }

    public static XDocument LoadFromSftp(this XDocument source)
        {
        return LoadFromSftpPrivate(source);
    }

    public static XDocument LoadFromSftp(this XElement source)
        {
        return LoadFromSftpPrivate(source);
    }

    public static XDocument LoadFromSftp(this XNode source)
        {
        return LoadFromSftpPrivate(source);
    }

    public static XDocument LoadFromSftp(this XContainer source)
        {
        return LoadFromSftpPrivate(source);
    }

    public static XDocument LoadFromSftp(this XmlDocument source)
        {
        return LoadFromSftpPrivate(source);
    }

    public static XDocument LoadFromSftp(this XmlElement source)
        {
        return LoadFromSftpPrivate(source);
    }

    public static XDocument LoadFromSftp(this XmlNode source)
        {
        return LoadFromSftpPrivate(source);
    }

    public static XDocument LoadFromSftp(this string source)
        {
        return LoadFromSftpPrivate(source);
    }

    public static XDocument LoadFromSftp(this StringBuilder source)
        {
        return LoadFromSftpPrivate(source);
    }

    public static XDocument LoadFromSftp(this char[] source)
        {
        return LoadFromSftpPrivate(source);
    }

    public static XDocument LoadFromSftp(this byte[] source)
        {
        return LoadFromSftpPrivate(source);
    }

    public static XDocument LoadFromSftp(this Stream source)
        {
        return LoadFromSftpPrivate(source);
    }

    public static XDocument LoadFromSftp(this MemoryStream source)
        {
        return LoadFromSftpPrivate(source);
    }

    public static XDocument LoadFromSftp(this TextReader source)
        {
        return LoadFromSftpPrivate(source);
    }

    public static XDocument LoadFromSftp(this FileInfo source)
        {
        return LoadFromSftpPrivate(source);
    }

    public static XDocument LoadFromSftp(this DirectoryInfo source)
        {
        return LoadFromSftpPrivate(source);
    }

    public static XDocument LoadFromSftp(this Uri source)
        {
        return LoadFromSftpPrivate(source);
    }

    public static XDocument LoadFromSftp(this HttpResponseMessage source)
        {
        return LoadFromSftpPrivate(source);
    }

    public static XDocument LoadFromSftp(this HttpContent source)
        {
        return LoadFromSftpPrivate(source);
    }

    public static XDocument LoadFromSftp(this JsonDocument source)
        {
        return LoadFromSftpPrivate(source);
    }

    public static XDocument LoadFromSftp(this IEnumerable<XElement> source)
        {
        return LoadFromSftpPrivate(source);
    }

    private static XDocument LoadFromSftpPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromSftp was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromSftp is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromSftp.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromSftp.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromSftp.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromSftp completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromSftp.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromSftp could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromSftp could not complete the requested XML operation.", exception);
        }
    }
}