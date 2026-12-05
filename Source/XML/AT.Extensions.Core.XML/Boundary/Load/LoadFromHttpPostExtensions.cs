using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromHttpPostExtensions
    {
    public static XDocument LoadFromHttpPost(this object source)
        {
        return LoadFromHttpPostPrivate(source);
    }

    public static XDocument LoadFromHttpPost(this XDocument source)
        {
        return LoadFromHttpPostPrivate(source);
    }

    public static XDocument LoadFromHttpPost(this XElement source)
        {
        return LoadFromHttpPostPrivate(source);
    }

    public static XDocument LoadFromHttpPost(this XNode source)
        {
        return LoadFromHttpPostPrivate(source);
    }

    public static XDocument LoadFromHttpPost(this XContainer source)
        {
        return LoadFromHttpPostPrivate(source);
    }

    public static XDocument LoadFromHttpPost(this XmlDocument source)
        {
        return LoadFromHttpPostPrivate(source);
    }

    public static XDocument LoadFromHttpPost(this XmlElement source)
        {
        return LoadFromHttpPostPrivate(source);
    }

    public static XDocument LoadFromHttpPost(this XmlNode source)
        {
        return LoadFromHttpPostPrivate(source);
    }

    public static XDocument LoadFromHttpPost(this string source)
        {
        return LoadFromHttpPostPrivate(source);
    }

    public static XDocument LoadFromHttpPost(this StringBuilder source)
        {
        return LoadFromHttpPostPrivate(source);
    }

    public static XDocument LoadFromHttpPost(this char[] source)
        {
        return LoadFromHttpPostPrivate(source);
    }

    public static XDocument LoadFromHttpPost(this byte[] source)
        {
        return LoadFromHttpPostPrivate(source);
    }

    public static XDocument LoadFromHttpPost(this Stream source)
        {
        return LoadFromHttpPostPrivate(source);
    }

    public static XDocument LoadFromHttpPost(this MemoryStream source)
        {
        return LoadFromHttpPostPrivate(source);
    }

    public static XDocument LoadFromHttpPost(this TextReader source)
        {
        return LoadFromHttpPostPrivate(source);
    }

    public static XDocument LoadFromHttpPost(this FileInfo source)
        {
        return LoadFromHttpPostPrivate(source);
    }

    public static XDocument LoadFromHttpPost(this DirectoryInfo source)
        {
        return LoadFromHttpPostPrivate(source);
    }

    public static XDocument LoadFromHttpPost(this Uri source)
        {
        return LoadFromHttpPostPrivate(source);
    }

    public static XDocument LoadFromHttpPost(this HttpResponseMessage source)
        {
        return LoadFromHttpPostPrivate(source);
    }

    public static XDocument LoadFromHttpPost(this HttpContent source)
        {
        return LoadFromHttpPostPrivate(source);
    }

    public static XDocument LoadFromHttpPost(this JsonDocument source)
        {
        return LoadFromHttpPostPrivate(source);
    }

    public static XDocument LoadFromHttpPost(this IEnumerable<XElement> source)
        {
        return LoadFromHttpPostPrivate(source);
    }

    private static XDocument LoadFromHttpPostPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromHttpPost was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromHttpPost is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromHttpPost.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromHttpPost.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromHttpPost.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromHttpPost completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromHttpPost.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromHttpPost could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromHttpPost could not complete the requested XML operation.", exception);
        }
    }
}