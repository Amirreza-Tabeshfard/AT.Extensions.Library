using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromVideoMetadataExtensions
    {
    public static XDocument LoadFromVideoMetadata(this object source)
        {
        return LoadFromVideoMetadataPrivate(source);
    }

    public static XDocument LoadFromVideoMetadata(this XDocument source)
        {
        return LoadFromVideoMetadataPrivate(source);
    }

    public static XDocument LoadFromVideoMetadata(this XElement source)
        {
        return LoadFromVideoMetadataPrivate(source);
    }

    public static XDocument LoadFromVideoMetadata(this XNode source)
        {
        return LoadFromVideoMetadataPrivate(source);
    }

    public static XDocument LoadFromVideoMetadata(this XContainer source)
        {
        return LoadFromVideoMetadataPrivate(source);
    }

    public static XDocument LoadFromVideoMetadata(this XmlDocument source)
        {
        return LoadFromVideoMetadataPrivate(source);
    }

    public static XDocument LoadFromVideoMetadata(this XmlElement source)
        {
        return LoadFromVideoMetadataPrivate(source);
    }

    public static XDocument LoadFromVideoMetadata(this XmlNode source)
        {
        return LoadFromVideoMetadataPrivate(source);
    }

    public static XDocument LoadFromVideoMetadata(this string source)
        {
        return LoadFromVideoMetadataPrivate(source);
    }

    public static XDocument LoadFromVideoMetadata(this StringBuilder source)
        {
        return LoadFromVideoMetadataPrivate(source);
    }

    public static XDocument LoadFromVideoMetadata(this char[] source)
        {
        return LoadFromVideoMetadataPrivate(source);
    }

    public static XDocument LoadFromVideoMetadata(this byte[] source)
        {
        return LoadFromVideoMetadataPrivate(source);
    }

    public static XDocument LoadFromVideoMetadata(this Stream source)
        {
        return LoadFromVideoMetadataPrivate(source);
    }

    public static XDocument LoadFromVideoMetadata(this MemoryStream source)
        {
        return LoadFromVideoMetadataPrivate(source);
    }

    public static XDocument LoadFromVideoMetadata(this TextReader source)
        {
        return LoadFromVideoMetadataPrivate(source);
    }

    public static XDocument LoadFromVideoMetadata(this FileInfo source)
        {
        return LoadFromVideoMetadataPrivate(source);
    }

    public static XDocument LoadFromVideoMetadata(this DirectoryInfo source)
        {
        return LoadFromVideoMetadataPrivate(source);
    }

    public static XDocument LoadFromVideoMetadata(this Uri source)
        {
        return LoadFromVideoMetadataPrivate(source);
    }

    public static XDocument LoadFromVideoMetadata(this HttpResponseMessage source)
        {
        return LoadFromVideoMetadataPrivate(source);
    }

    public static XDocument LoadFromVideoMetadata(this HttpContent source)
        {
        return LoadFromVideoMetadataPrivate(source);
    }

    public static XDocument LoadFromVideoMetadata(this JsonDocument source)
        {
        return LoadFromVideoMetadataPrivate(source);
    }

    public static XDocument LoadFromVideoMetadata(this IEnumerable<XElement> source)
        {
        return LoadFromVideoMetadataPrivate(source);
    }

    private static XDocument LoadFromVideoMetadataPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromVideoMetadata was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromVideoMetadata is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromVideoMetadata.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromVideoMetadata.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromVideoMetadata.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromVideoMetadata completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromVideoMetadata.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromVideoMetadata could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromVideoMetadata could not complete the requested XML operation.", exception);
        }
    }
}