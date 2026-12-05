using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromBase64Extensions
    {
    public static XDocument LoadFromBase64(this object source)
        {
        return LoadFromBase64Private(source);
    }

    public static XDocument LoadFromBase64(this XDocument source)
        {
        return LoadFromBase64Private(source);
    }

    public static XDocument LoadFromBase64(this XElement source)
        {
        return LoadFromBase64Private(source);
    }

    public static XDocument LoadFromBase64(this XNode source)
        {
        return LoadFromBase64Private(source);
    }

    public static XDocument LoadFromBase64(this XContainer source)
        {
        return LoadFromBase64Private(source);
    }

    public static XDocument LoadFromBase64(this XmlDocument source)
        {
        return LoadFromBase64Private(source);
    }

    public static XDocument LoadFromBase64(this XmlElement source)
        {
        return LoadFromBase64Private(source);
    }

    public static XDocument LoadFromBase64(this XmlNode source)
        {
        return LoadFromBase64Private(source);
    }

    public static XDocument LoadFromBase64(this string source)
        {
        return LoadFromBase64Private(source);
    }

    public static XDocument LoadFromBase64(this StringBuilder source)
        {
        return LoadFromBase64Private(source);
    }

    public static XDocument LoadFromBase64(this char[] source)
        {
        return LoadFromBase64Private(source);
    }

    public static XDocument LoadFromBase64(this byte[] source)
        {
        return LoadFromBase64Private(source);
    }

    public static XDocument LoadFromBase64(this Stream source)
        {
        return LoadFromBase64Private(source);
    }

    public static XDocument LoadFromBase64(this MemoryStream source)
        {
        return LoadFromBase64Private(source);
    }

    public static XDocument LoadFromBase64(this TextReader source)
        {
        return LoadFromBase64Private(source);
    }

    public static XDocument LoadFromBase64(this FileInfo source)
        {
        return LoadFromBase64Private(source);
    }

    public static XDocument LoadFromBase64(this DirectoryInfo source)
        {
        return LoadFromBase64Private(source);
    }

    public static XDocument LoadFromBase64(this Uri source)
        {
        return LoadFromBase64Private(source);
    }

    public static XDocument LoadFromBase64(this HttpResponseMessage source)
        {
        return LoadFromBase64Private(source);
    }

    public static XDocument LoadFromBase64(this HttpContent source)
        {
        return LoadFromBase64Private(source);
    }

    public static XDocument LoadFromBase64(this JsonDocument source)
        {
        return LoadFromBase64Private(source);
    }

    public static XDocument LoadFromBase64(this IEnumerable<XElement> source)
        {
        return LoadFromBase64Private(source);
    }

    private static XDocument LoadFromBase64Private(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromBase64 was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromBase64 is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromBase64.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromBase64.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromBase64.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromBase64 completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromBase64.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromBase64 could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromBase64 could not complete the requested XML operation.", exception);
        }
    }
}