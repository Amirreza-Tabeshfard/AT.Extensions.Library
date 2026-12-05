using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromMemoryStreamExtensions
    {
    public static XDocument LoadFromMemoryStream(this object source)
        {
        return LoadFromMemoryStreamPrivate(source);
    }

    public static XDocument LoadFromMemoryStream(this XDocument source)
        {
        return LoadFromMemoryStreamPrivate(source);
    }

    public static XDocument LoadFromMemoryStream(this XElement source)
        {
        return LoadFromMemoryStreamPrivate(source);
    }

    public static XDocument LoadFromMemoryStream(this XNode source)
        {
        return LoadFromMemoryStreamPrivate(source);
    }

    public static XDocument LoadFromMemoryStream(this XContainer source)
        {
        return LoadFromMemoryStreamPrivate(source);
    }

    public static XDocument LoadFromMemoryStream(this XmlDocument source)
        {
        return LoadFromMemoryStreamPrivate(source);
    }

    public static XDocument LoadFromMemoryStream(this XmlElement source)
        {
        return LoadFromMemoryStreamPrivate(source);
    }

    public static XDocument LoadFromMemoryStream(this XmlNode source)
        {
        return LoadFromMemoryStreamPrivate(source);
    }

    public static XDocument LoadFromMemoryStream(this string source)
        {
        return LoadFromMemoryStreamPrivate(source);
    }

    public static XDocument LoadFromMemoryStream(this StringBuilder source)
        {
        return LoadFromMemoryStreamPrivate(source);
    }

    public static XDocument LoadFromMemoryStream(this char[] source)
        {
        return LoadFromMemoryStreamPrivate(source);
    }

    public static XDocument LoadFromMemoryStream(this byte[] source)
        {
        return LoadFromMemoryStreamPrivate(source);
    }

    public static XDocument LoadFromMemoryStream(this Stream source)
        {
        return LoadFromMemoryStreamPrivate(source);
    }

    public static XDocument LoadFromMemoryStream(this MemoryStream source)
        {
        return LoadFromMemoryStreamPrivate(source);
    }

    public static XDocument LoadFromMemoryStream(this TextReader source)
        {
        return LoadFromMemoryStreamPrivate(source);
    }

    public static XDocument LoadFromMemoryStream(this FileInfo source)
        {
        return LoadFromMemoryStreamPrivate(source);
    }

    public static XDocument LoadFromMemoryStream(this DirectoryInfo source)
        {
        return LoadFromMemoryStreamPrivate(source);
    }

    public static XDocument LoadFromMemoryStream(this Uri source)
        {
        return LoadFromMemoryStreamPrivate(source);
    }

    public static XDocument LoadFromMemoryStream(this HttpResponseMessage source)
        {
        return LoadFromMemoryStreamPrivate(source);
    }

    public static XDocument LoadFromMemoryStream(this HttpContent source)
        {
        return LoadFromMemoryStreamPrivate(source);
    }

    public static XDocument LoadFromMemoryStream(this JsonDocument source)
        {
        return LoadFromMemoryStreamPrivate(source);
    }

    public static XDocument LoadFromMemoryStream(this IEnumerable<XElement> source)
        {
        return LoadFromMemoryStreamPrivate(source);
    }

    private static XDocument LoadFromMemoryStreamPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromMemoryStream was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromMemoryStream is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromMemoryStream.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromMemoryStream.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromMemoryStream.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromMemoryStream completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromMemoryStream.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromMemoryStream could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromMemoryStream could not complete the requested XML operation.", exception);
        }
    }
}