using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromBytesExtensions
    {
    public static XDocument LoadFromBytes(this object source)
        {
        return LoadFromBytesPrivate(source);
    }

    public static XDocument LoadFromBytes(this XDocument source)
        {
        return LoadFromBytesPrivate(source);
    }

    public static XDocument LoadFromBytes(this XElement source)
        {
        return LoadFromBytesPrivate(source);
    }

    public static XDocument LoadFromBytes(this XNode source)
        {
        return LoadFromBytesPrivate(source);
    }

    public static XDocument LoadFromBytes(this XContainer source)
        {
        return LoadFromBytesPrivate(source);
    }

    public static XDocument LoadFromBytes(this XmlDocument source)
        {
        return LoadFromBytesPrivate(source);
    }

    public static XDocument LoadFromBytes(this XmlElement source)
        {
        return LoadFromBytesPrivate(source);
    }

    public static XDocument LoadFromBytes(this XmlNode source)
        {
        return LoadFromBytesPrivate(source);
    }

    public static XDocument LoadFromBytes(this string source)
        {
        return LoadFromBytesPrivate(source);
    }

    public static XDocument LoadFromBytes(this StringBuilder source)
        {
        return LoadFromBytesPrivate(source);
    }

    public static XDocument LoadFromBytes(this char[] source)
        {
        return LoadFromBytesPrivate(source);
    }

    public static XDocument LoadFromBytes(this byte[] source)
        {
        return LoadFromBytesPrivate(source);
    }

    public static XDocument LoadFromBytes(this Stream source)
        {
        return LoadFromBytesPrivate(source);
    }

    public static XDocument LoadFromBytes(this MemoryStream source)
        {
        return LoadFromBytesPrivate(source);
    }

    public static XDocument LoadFromBytes(this TextReader source)
        {
        return LoadFromBytesPrivate(source);
    }

    public static XDocument LoadFromBytes(this FileInfo source)
        {
        return LoadFromBytesPrivate(source);
    }

    public static XDocument LoadFromBytes(this DirectoryInfo source)
        {
        return LoadFromBytesPrivate(source);
    }

    public static XDocument LoadFromBytes(this Uri source)
        {
        return LoadFromBytesPrivate(source);
    }

    public static XDocument LoadFromBytes(this HttpResponseMessage source)
        {
        return LoadFromBytesPrivate(source);
    }

    public static XDocument LoadFromBytes(this HttpContent source)
        {
        return LoadFromBytesPrivate(source);
    }

    public static XDocument LoadFromBytes(this JsonDocument source)
        {
        return LoadFromBytesPrivate(source);
    }

    public static XDocument LoadFromBytes(this IEnumerable<XElement> source)
        {
        return LoadFromBytesPrivate(source);
    }

    private static XDocument LoadFromBytesPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromBytes was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromBytes is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromBytes.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromBytes.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromBytes.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromBytes completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromBytes.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromBytes could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromBytes could not complete the requested XML operation.", exception);
        }
    }
}