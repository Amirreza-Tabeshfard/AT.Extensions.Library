using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromRestApiExtensions
    {
    public static XDocument LoadFromRestApi(this object source)
        {
        return LoadFromRestApiPrivate(source);
    }

    public static XDocument LoadFromRestApi(this XDocument source)
        {
        return LoadFromRestApiPrivate(source);
    }

    public static XDocument LoadFromRestApi(this XElement source)
        {
        return LoadFromRestApiPrivate(source);
    }

    public static XDocument LoadFromRestApi(this XNode source)
        {
        return LoadFromRestApiPrivate(source);
    }

    public static XDocument LoadFromRestApi(this XContainer source)
        {
        return LoadFromRestApiPrivate(source);
    }

    public static XDocument LoadFromRestApi(this XmlDocument source)
        {
        return LoadFromRestApiPrivate(source);
    }

    public static XDocument LoadFromRestApi(this XmlElement source)
        {
        return LoadFromRestApiPrivate(source);
    }

    public static XDocument LoadFromRestApi(this XmlNode source)
        {
        return LoadFromRestApiPrivate(source);
    }

    public static XDocument LoadFromRestApi(this string source)
        {
        return LoadFromRestApiPrivate(source);
    }

    public static XDocument LoadFromRestApi(this StringBuilder source)
        {
        return LoadFromRestApiPrivate(source);
    }

    public static XDocument LoadFromRestApi(this char[] source)
        {
        return LoadFromRestApiPrivate(source);
    }

    public static XDocument LoadFromRestApi(this byte[] source)
        {
        return LoadFromRestApiPrivate(source);
    }

    public static XDocument LoadFromRestApi(this Stream source)
        {
        return LoadFromRestApiPrivate(source);
    }

    public static XDocument LoadFromRestApi(this MemoryStream source)
        {
        return LoadFromRestApiPrivate(source);
    }

    public static XDocument LoadFromRestApi(this TextReader source)
        {
        return LoadFromRestApiPrivate(source);
    }

    public static XDocument LoadFromRestApi(this FileInfo source)
        {
        return LoadFromRestApiPrivate(source);
    }

    public static XDocument LoadFromRestApi(this DirectoryInfo source)
        {
        return LoadFromRestApiPrivate(source);
    }

    public static XDocument LoadFromRestApi(this Uri source)
        {
        return LoadFromRestApiPrivate(source);
    }

    public static XDocument LoadFromRestApi(this HttpResponseMessage source)
        {
        return LoadFromRestApiPrivate(source);
    }

    public static XDocument LoadFromRestApi(this HttpContent source)
        {
        return LoadFromRestApiPrivate(source);
    }

    public static XDocument LoadFromRestApi(this JsonDocument source)
        {
        return LoadFromRestApiPrivate(source);
    }

    public static XDocument LoadFromRestApi(this IEnumerable<XElement> source)
        {
        return LoadFromRestApiPrivate(source);
    }

    private static XDocument LoadFromRestApiPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromRestApi was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromRestApi is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromRestApi.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromRestApi.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromRestApi.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromRestApi completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromRestApi.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromRestApi could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromRestApi could not complete the requested XML operation.", exception);
        }
    }
}