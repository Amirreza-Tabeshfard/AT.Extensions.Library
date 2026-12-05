using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromWebSocketExtensions
    {
    public static XDocument LoadFromWebSocket(this object source)
        {
        return LoadFromWebSocketPrivate(source);
    }

    public static XDocument LoadFromWebSocket(this XDocument source)
        {
        return LoadFromWebSocketPrivate(source);
    }

    public static XDocument LoadFromWebSocket(this XElement source)
        {
        return LoadFromWebSocketPrivate(source);
    }

    public static XDocument LoadFromWebSocket(this XNode source)
        {
        return LoadFromWebSocketPrivate(source);
    }

    public static XDocument LoadFromWebSocket(this XContainer source)
        {
        return LoadFromWebSocketPrivate(source);
    }

    public static XDocument LoadFromWebSocket(this XmlDocument source)
        {
        return LoadFromWebSocketPrivate(source);
    }

    public static XDocument LoadFromWebSocket(this XmlElement source)
        {
        return LoadFromWebSocketPrivate(source);
    }

    public static XDocument LoadFromWebSocket(this XmlNode source)
        {
        return LoadFromWebSocketPrivate(source);
    }

    public static XDocument LoadFromWebSocket(this string source)
        {
        return LoadFromWebSocketPrivate(source);
    }

    public static XDocument LoadFromWebSocket(this StringBuilder source)
        {
        return LoadFromWebSocketPrivate(source);
    }

    public static XDocument LoadFromWebSocket(this char[] source)
        {
        return LoadFromWebSocketPrivate(source);
    }

    public static XDocument LoadFromWebSocket(this byte[] source)
        {
        return LoadFromWebSocketPrivate(source);
    }

    public static XDocument LoadFromWebSocket(this Stream source)
        {
        return LoadFromWebSocketPrivate(source);
    }

    public static XDocument LoadFromWebSocket(this MemoryStream source)
        {
        return LoadFromWebSocketPrivate(source);
    }

    public static XDocument LoadFromWebSocket(this TextReader source)
        {
        return LoadFromWebSocketPrivate(source);
    }

    public static XDocument LoadFromWebSocket(this FileInfo source)
        {
        return LoadFromWebSocketPrivate(source);
    }

    public static XDocument LoadFromWebSocket(this DirectoryInfo source)
        {
        return LoadFromWebSocketPrivate(source);
    }

    public static XDocument LoadFromWebSocket(this Uri source)
        {
        return LoadFromWebSocketPrivate(source);
    }

    public static XDocument LoadFromWebSocket(this HttpResponseMessage source)
        {
        return LoadFromWebSocketPrivate(source);
    }

    public static XDocument LoadFromWebSocket(this HttpContent source)
        {
        return LoadFromWebSocketPrivate(source);
    }

    public static XDocument LoadFromWebSocket(this JsonDocument source)
        {
        return LoadFromWebSocketPrivate(source);
    }

    public static XDocument LoadFromWebSocket(this IEnumerable<XElement> source)
        {
        return LoadFromWebSocketPrivate(source);
    }

    private static XDocument LoadFromWebSocketPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromWebSocket was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromWebSocket is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromWebSocket.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromWebSocket.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromWebSocket.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromWebSocket completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromWebSocket.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromWebSocket could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromWebSocket could not complete the requested XML operation.", exception);
        }
    }
}