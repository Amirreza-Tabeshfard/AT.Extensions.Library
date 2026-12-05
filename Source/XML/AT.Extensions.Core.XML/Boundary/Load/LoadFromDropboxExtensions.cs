using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromDropboxExtensions
    {
    public static XDocument LoadFromDropbox(this object source)
        {
        return LoadFromDropboxPrivate(source);
    }

    public static XDocument LoadFromDropbox(this XDocument source)
        {
        return LoadFromDropboxPrivate(source);
    }

    public static XDocument LoadFromDropbox(this XElement source)
        {
        return LoadFromDropboxPrivate(source);
    }

    public static XDocument LoadFromDropbox(this XNode source)
        {
        return LoadFromDropboxPrivate(source);
    }

    public static XDocument LoadFromDropbox(this XContainer source)
        {
        return LoadFromDropboxPrivate(source);
    }

    public static XDocument LoadFromDropbox(this XmlDocument source)
        {
        return LoadFromDropboxPrivate(source);
    }

    public static XDocument LoadFromDropbox(this XmlElement source)
        {
        return LoadFromDropboxPrivate(source);
    }

    public static XDocument LoadFromDropbox(this XmlNode source)
        {
        return LoadFromDropboxPrivate(source);
    }

    public static XDocument LoadFromDropbox(this string source)
        {
        return LoadFromDropboxPrivate(source);
    }

    public static XDocument LoadFromDropbox(this StringBuilder source)
        {
        return LoadFromDropboxPrivate(source);
    }

    public static XDocument LoadFromDropbox(this char[] source)
        {
        return LoadFromDropboxPrivate(source);
    }

    public static XDocument LoadFromDropbox(this byte[] source)
        {
        return LoadFromDropboxPrivate(source);
    }

    public static XDocument LoadFromDropbox(this Stream source)
        {
        return LoadFromDropboxPrivate(source);
    }

    public static XDocument LoadFromDropbox(this MemoryStream source)
        {
        return LoadFromDropboxPrivate(source);
    }

    public static XDocument LoadFromDropbox(this TextReader source)
        {
        return LoadFromDropboxPrivate(source);
    }

    public static XDocument LoadFromDropbox(this FileInfo source)
        {
        return LoadFromDropboxPrivate(source);
    }

    public static XDocument LoadFromDropbox(this DirectoryInfo source)
        {
        return LoadFromDropboxPrivate(source);
    }

    public static XDocument LoadFromDropbox(this Uri source)
        {
        return LoadFromDropboxPrivate(source);
    }

    public static XDocument LoadFromDropbox(this HttpResponseMessage source)
        {
        return LoadFromDropboxPrivate(source);
    }

    public static XDocument LoadFromDropbox(this HttpContent source)
        {
        return LoadFromDropboxPrivate(source);
    }

    public static XDocument LoadFromDropbox(this JsonDocument source)
        {
        return LoadFromDropboxPrivate(source);
    }

    public static XDocument LoadFromDropbox(this IEnumerable<XElement> source)
        {
        return LoadFromDropboxPrivate(source);
    }

    private static XDocument LoadFromDropboxPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromDropbox was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromDropbox is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromDropbox.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromDropbox.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromDropbox.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromDropbox completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromDropbox.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromDropbox could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromDropbox could not complete the requested XML operation.", exception);
        }
    }
}