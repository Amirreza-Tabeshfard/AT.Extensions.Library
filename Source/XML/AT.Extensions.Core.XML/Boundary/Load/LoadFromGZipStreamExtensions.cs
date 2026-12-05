using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromGZipStreamExtensions
    {
    public static XDocument LoadFromGZipStream(this object source)
        {
        return LoadFromGZipStreamPrivate(source);
    }

    public static XDocument LoadFromGZipStream(this XDocument source)
        {
        return LoadFromGZipStreamPrivate(source);
    }

    public static XDocument LoadFromGZipStream(this XElement source)
        {
        return LoadFromGZipStreamPrivate(source);
    }

    public static XDocument LoadFromGZipStream(this XNode source)
        {
        return LoadFromGZipStreamPrivate(source);
    }

    public static XDocument LoadFromGZipStream(this XContainer source)
        {
        return LoadFromGZipStreamPrivate(source);
    }

    public static XDocument LoadFromGZipStream(this XmlDocument source)
        {
        return LoadFromGZipStreamPrivate(source);
    }

    public static XDocument LoadFromGZipStream(this XmlElement source)
        {
        return LoadFromGZipStreamPrivate(source);
    }

    public static XDocument LoadFromGZipStream(this XmlNode source)
        {
        return LoadFromGZipStreamPrivate(source);
    }

    public static XDocument LoadFromGZipStream(this string source)
        {
        return LoadFromGZipStreamPrivate(source);
    }

    public static XDocument LoadFromGZipStream(this StringBuilder source)
        {
        return LoadFromGZipStreamPrivate(source);
    }

    public static XDocument LoadFromGZipStream(this char[] source)
        {
        return LoadFromGZipStreamPrivate(source);
    }

    public static XDocument LoadFromGZipStream(this byte[] source)
        {
        return LoadFromGZipStreamPrivate(source);
    }

    public static XDocument LoadFromGZipStream(this Stream source)
        {
        return LoadFromGZipStreamPrivate(source);
    }

    public static XDocument LoadFromGZipStream(this MemoryStream source)
        {
        return LoadFromGZipStreamPrivate(source);
    }

    public static XDocument LoadFromGZipStream(this TextReader source)
        {
        return LoadFromGZipStreamPrivate(source);
    }

    public static XDocument LoadFromGZipStream(this FileInfo source)
        {
        return LoadFromGZipStreamPrivate(source);
    }

    public static XDocument LoadFromGZipStream(this DirectoryInfo source)
        {
        return LoadFromGZipStreamPrivate(source);
    }

    public static XDocument LoadFromGZipStream(this Uri source)
        {
        return LoadFromGZipStreamPrivate(source);
    }

    public static XDocument LoadFromGZipStream(this HttpResponseMessage source)
        {
        return LoadFromGZipStreamPrivate(source);
    }

    public static XDocument LoadFromGZipStream(this HttpContent source)
        {
        return LoadFromGZipStreamPrivate(source);
    }

    public static XDocument LoadFromGZipStream(this JsonDocument source)
        {
        return LoadFromGZipStreamPrivate(source);
    }

    public static XDocument LoadFromGZipStream(this IEnumerable<XElement> source)
        {
        return LoadFromGZipStreamPrivate(source);
    }

    private static XDocument LoadFromGZipStreamPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromGZipStream was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromGZipStream is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromGZipStream.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromGZipStream.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromGZipStream.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromGZipStream completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromGZipStream.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromGZipStream could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromGZipStream could not complete the requested XML operation.", exception);
        }
    }
}