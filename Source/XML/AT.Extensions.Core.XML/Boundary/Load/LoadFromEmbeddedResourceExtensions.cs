using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromEmbeddedResourceExtensions
    {
    public static XDocument LoadFromEmbeddedResource(this object source)
        {
        return LoadFromEmbeddedResourcePrivate(source);
    }

    public static XDocument LoadFromEmbeddedResource(this XDocument source)
        {
        return LoadFromEmbeddedResourcePrivate(source);
    }

    public static XDocument LoadFromEmbeddedResource(this XElement source)
        {
        return LoadFromEmbeddedResourcePrivate(source);
    }

    public static XDocument LoadFromEmbeddedResource(this XNode source)
        {
        return LoadFromEmbeddedResourcePrivate(source);
    }

    public static XDocument LoadFromEmbeddedResource(this XContainer source)
        {
        return LoadFromEmbeddedResourcePrivate(source);
    }

    public static XDocument LoadFromEmbeddedResource(this XmlDocument source)
        {
        return LoadFromEmbeddedResourcePrivate(source);
    }

    public static XDocument LoadFromEmbeddedResource(this XmlElement source)
        {
        return LoadFromEmbeddedResourcePrivate(source);
    }

    public static XDocument LoadFromEmbeddedResource(this XmlNode source)
        {
        return LoadFromEmbeddedResourcePrivate(source);
    }

    public static XDocument LoadFromEmbeddedResource(this string source)
        {
        return LoadFromEmbeddedResourcePrivate(source);
    }

    public static XDocument LoadFromEmbeddedResource(this StringBuilder source)
        {
        return LoadFromEmbeddedResourcePrivate(source);
    }

    public static XDocument LoadFromEmbeddedResource(this char[] source)
        {
        return LoadFromEmbeddedResourcePrivate(source);
    }

    public static XDocument LoadFromEmbeddedResource(this byte[] source)
        {
        return LoadFromEmbeddedResourcePrivate(source);
    }

    public static XDocument LoadFromEmbeddedResource(this Stream source)
        {
        return LoadFromEmbeddedResourcePrivate(source);
    }

    public static XDocument LoadFromEmbeddedResource(this MemoryStream source)
        {
        return LoadFromEmbeddedResourcePrivate(source);
    }

    public static XDocument LoadFromEmbeddedResource(this TextReader source)
        {
        return LoadFromEmbeddedResourcePrivate(source);
    }

    public static XDocument LoadFromEmbeddedResource(this FileInfo source)
        {
        return LoadFromEmbeddedResourcePrivate(source);
    }

    public static XDocument LoadFromEmbeddedResource(this DirectoryInfo source)
        {
        return LoadFromEmbeddedResourcePrivate(source);
    }

    public static XDocument LoadFromEmbeddedResource(this Uri source)
        {
        return LoadFromEmbeddedResourcePrivate(source);
    }

    public static XDocument LoadFromEmbeddedResource(this HttpResponseMessage source)
        {
        return LoadFromEmbeddedResourcePrivate(source);
    }

    public static XDocument LoadFromEmbeddedResource(this HttpContent source)
        {
        return LoadFromEmbeddedResourcePrivate(source);
    }

    public static XDocument LoadFromEmbeddedResource(this JsonDocument source)
        {
        return LoadFromEmbeddedResourcePrivate(source);
    }

    public static XDocument LoadFromEmbeddedResource(this IEnumerable<XElement> source)
        {
        return LoadFromEmbeddedResourcePrivate(source);
    }

    private static XDocument LoadFromEmbeddedResourcePrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromEmbeddedResource was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromEmbeddedResource is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromEmbeddedResource.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromEmbeddedResource.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromEmbeddedResource.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromEmbeddedResource completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromEmbeddedResource.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromEmbeddedResource could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromEmbeddedResource could not complete the requested XML operation.", exception);
        }
    }
}