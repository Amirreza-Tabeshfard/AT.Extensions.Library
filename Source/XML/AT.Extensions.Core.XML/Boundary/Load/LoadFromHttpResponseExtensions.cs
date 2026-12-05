using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromHttpResponseExtensions
    {
    public static XDocument LoadFromHttpResponse(this object source)
        {
        return LoadFromHttpResponsePrivate(source);
    }

    public static XDocument LoadFromHttpResponse(this XDocument source)
        {
        return LoadFromHttpResponsePrivate(source);
    }

    public static XDocument LoadFromHttpResponse(this XElement source)
        {
        return LoadFromHttpResponsePrivate(source);
    }

    public static XDocument LoadFromHttpResponse(this XNode source)
        {
        return LoadFromHttpResponsePrivate(source);
    }

    public static XDocument LoadFromHttpResponse(this XContainer source)
        {
        return LoadFromHttpResponsePrivate(source);
    }

    public static XDocument LoadFromHttpResponse(this XmlDocument source)
        {
        return LoadFromHttpResponsePrivate(source);
    }

    public static XDocument LoadFromHttpResponse(this XmlElement source)
        {
        return LoadFromHttpResponsePrivate(source);
    }

    public static XDocument LoadFromHttpResponse(this XmlNode source)
        {
        return LoadFromHttpResponsePrivate(source);
    }

    public static XDocument LoadFromHttpResponse(this string source)
        {
        return LoadFromHttpResponsePrivate(source);
    }

    public static XDocument LoadFromHttpResponse(this StringBuilder source)
        {
        return LoadFromHttpResponsePrivate(source);
    }

    public static XDocument LoadFromHttpResponse(this char[] source)
        {
        return LoadFromHttpResponsePrivate(source);
    }

    public static XDocument LoadFromHttpResponse(this byte[] source)
        {
        return LoadFromHttpResponsePrivate(source);
    }

    public static XDocument LoadFromHttpResponse(this Stream source)
        {
        return LoadFromHttpResponsePrivate(source);
    }

    public static XDocument LoadFromHttpResponse(this MemoryStream source)
        {
        return LoadFromHttpResponsePrivate(source);
    }

    public static XDocument LoadFromHttpResponse(this TextReader source)
        {
        return LoadFromHttpResponsePrivate(source);
    }

    public static XDocument LoadFromHttpResponse(this FileInfo source)
        {
        return LoadFromHttpResponsePrivate(source);
    }

    public static XDocument LoadFromHttpResponse(this DirectoryInfo source)
        {
        return LoadFromHttpResponsePrivate(source);
    }

    public static XDocument LoadFromHttpResponse(this Uri source)
        {
        return LoadFromHttpResponsePrivate(source);
    }

    public static XDocument LoadFromHttpResponse(this HttpResponseMessage source)
        {
        return LoadFromHttpResponsePrivate(source);
    }

    public static XDocument LoadFromHttpResponse(this HttpContent source)
        {
        return LoadFromHttpResponsePrivate(source);
    }

    public static XDocument LoadFromHttpResponse(this JsonDocument source)
        {
        return LoadFromHttpResponsePrivate(source);
    }

    public static XDocument LoadFromHttpResponse(this IEnumerable<XElement> source)
        {
        return LoadFromHttpResponsePrivate(source);
    }

    private static XDocument LoadFromHttpResponsePrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromHttpResponse was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromHttpResponse is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromHttpResponse.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromHttpResponse.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromHttpResponse.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromHttpResponse completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromHttpResponse.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromHttpResponse could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromHttpResponse could not complete the requested XML operation.", exception);
        }
    }
}