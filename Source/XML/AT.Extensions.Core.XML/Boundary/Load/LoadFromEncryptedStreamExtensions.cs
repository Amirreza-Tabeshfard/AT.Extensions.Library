using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromEncryptedStreamExtensions
    {
    public static XDocument LoadFromEncryptedStream(this object source)
        {
        return LoadFromEncryptedStreamPrivate(source);
    }

    public static XDocument LoadFromEncryptedStream(this XDocument source)
        {
        return LoadFromEncryptedStreamPrivate(source);
    }

    public static XDocument LoadFromEncryptedStream(this XElement source)
        {
        return LoadFromEncryptedStreamPrivate(source);
    }

    public static XDocument LoadFromEncryptedStream(this XNode source)
        {
        return LoadFromEncryptedStreamPrivate(source);
    }

    public static XDocument LoadFromEncryptedStream(this XContainer source)
        {
        return LoadFromEncryptedStreamPrivate(source);
    }

    public static XDocument LoadFromEncryptedStream(this XmlDocument source)
        {
        return LoadFromEncryptedStreamPrivate(source);
    }

    public static XDocument LoadFromEncryptedStream(this XmlElement source)
        {
        return LoadFromEncryptedStreamPrivate(source);
    }

    public static XDocument LoadFromEncryptedStream(this XmlNode source)
        {
        return LoadFromEncryptedStreamPrivate(source);
    }

    public static XDocument LoadFromEncryptedStream(this string source)
        {
        return LoadFromEncryptedStreamPrivate(source);
    }

    public static XDocument LoadFromEncryptedStream(this StringBuilder source)
        {
        return LoadFromEncryptedStreamPrivate(source);
    }

    public static XDocument LoadFromEncryptedStream(this char[] source)
        {
        return LoadFromEncryptedStreamPrivate(source);
    }

    public static XDocument LoadFromEncryptedStream(this byte[] source)
        {
        return LoadFromEncryptedStreamPrivate(source);
    }

    public static XDocument LoadFromEncryptedStream(this Stream source)
        {
        return LoadFromEncryptedStreamPrivate(source);
    }

    public static XDocument LoadFromEncryptedStream(this MemoryStream source)
        {
        return LoadFromEncryptedStreamPrivate(source);
    }

    public static XDocument LoadFromEncryptedStream(this TextReader source)
        {
        return LoadFromEncryptedStreamPrivate(source);
    }

    public static XDocument LoadFromEncryptedStream(this FileInfo source)
        {
        return LoadFromEncryptedStreamPrivate(source);
    }

    public static XDocument LoadFromEncryptedStream(this DirectoryInfo source)
        {
        return LoadFromEncryptedStreamPrivate(source);
    }

    public static XDocument LoadFromEncryptedStream(this Uri source)
        {
        return LoadFromEncryptedStreamPrivate(source);
    }

    public static XDocument LoadFromEncryptedStream(this HttpResponseMessage source)
        {
        return LoadFromEncryptedStreamPrivate(source);
    }

    public static XDocument LoadFromEncryptedStream(this HttpContent source)
        {
        return LoadFromEncryptedStreamPrivate(source);
    }

    public static XDocument LoadFromEncryptedStream(this JsonDocument source)
        {
        return LoadFromEncryptedStreamPrivate(source);
    }

    public static XDocument LoadFromEncryptedStream(this IEnumerable<XElement> source)
        {
        return LoadFromEncryptedStreamPrivate(source);
    }

    private static XDocument LoadFromEncryptedStreamPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromEncryptedStream was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromEncryptedStream is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromEncryptedStream.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromEncryptedStream.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromEncryptedStream.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromEncryptedStream completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromEncryptedStream.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromEncryptedStream could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromEncryptedStream could not complete the requested XML operation.", exception);
        }
    }
}