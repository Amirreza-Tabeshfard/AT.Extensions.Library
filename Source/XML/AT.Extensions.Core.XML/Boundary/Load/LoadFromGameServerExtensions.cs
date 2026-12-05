using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromGameServerExtensions
    {
    public static XDocument LoadFromGameServer(this object source)
        {
        return LoadFromGameServerPrivate(source);
    }

    public static XDocument LoadFromGameServer(this XDocument source)
        {
        return LoadFromGameServerPrivate(source);
    }

    public static XDocument LoadFromGameServer(this XElement source)
        {
        return LoadFromGameServerPrivate(source);
    }

    public static XDocument LoadFromGameServer(this XNode source)
        {
        return LoadFromGameServerPrivate(source);
    }

    public static XDocument LoadFromGameServer(this XContainer source)
        {
        return LoadFromGameServerPrivate(source);
    }

    public static XDocument LoadFromGameServer(this XmlDocument source)
        {
        return LoadFromGameServerPrivate(source);
    }

    public static XDocument LoadFromGameServer(this XmlElement source)
        {
        return LoadFromGameServerPrivate(source);
    }

    public static XDocument LoadFromGameServer(this XmlNode source)
        {
        return LoadFromGameServerPrivate(source);
    }

    public static XDocument LoadFromGameServer(this string source)
        {
        return LoadFromGameServerPrivate(source);
    }

    public static XDocument LoadFromGameServer(this StringBuilder source)
        {
        return LoadFromGameServerPrivate(source);
    }

    public static XDocument LoadFromGameServer(this char[] source)
        {
        return LoadFromGameServerPrivate(source);
    }

    public static XDocument LoadFromGameServer(this byte[] source)
        {
        return LoadFromGameServerPrivate(source);
    }

    public static XDocument LoadFromGameServer(this Stream source)
        {
        return LoadFromGameServerPrivate(source);
    }

    public static XDocument LoadFromGameServer(this MemoryStream source)
        {
        return LoadFromGameServerPrivate(source);
    }

    public static XDocument LoadFromGameServer(this TextReader source)
        {
        return LoadFromGameServerPrivate(source);
    }

    public static XDocument LoadFromGameServer(this FileInfo source)
        {
        return LoadFromGameServerPrivate(source);
    }

    public static XDocument LoadFromGameServer(this DirectoryInfo source)
        {
        return LoadFromGameServerPrivate(source);
    }

    public static XDocument LoadFromGameServer(this Uri source)
        {
        return LoadFromGameServerPrivate(source);
    }

    public static XDocument LoadFromGameServer(this HttpResponseMessage source)
        {
        return LoadFromGameServerPrivate(source);
    }

    public static XDocument LoadFromGameServer(this HttpContent source)
        {
        return LoadFromGameServerPrivate(source);
    }

    public static XDocument LoadFromGameServer(this JsonDocument source)
        {
        return LoadFromGameServerPrivate(source);
    }

    public static XDocument LoadFromGameServer(this IEnumerable<XElement> source)
        {
        return LoadFromGameServerPrivate(source);
    }

    private static XDocument LoadFromGameServerPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromGameServer was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromGameServer is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromGameServer.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromGameServer.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromGameServer.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromGameServer completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromGameServer.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromGameServer could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromGameServer could not complete the requested XML operation.", exception);
        }
    }
}