using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromImageMetadataExtensions
    {
    public static XDocument LoadFromImageMetadata(this object source)
        {
        return LoadFromImageMetadataPrivate(source);
    }

    public static XDocument LoadFromImageMetadata(this XDocument source)
        {
        return LoadFromImageMetadataPrivate(source);
    }

    public static XDocument LoadFromImageMetadata(this XElement source)
        {
        return LoadFromImageMetadataPrivate(source);
    }

    public static XDocument LoadFromImageMetadata(this XNode source)
        {
        return LoadFromImageMetadataPrivate(source);
    }

    public static XDocument LoadFromImageMetadata(this XContainer source)
        {
        return LoadFromImageMetadataPrivate(source);
    }

    public static XDocument LoadFromImageMetadata(this XmlDocument source)
        {
        return LoadFromImageMetadataPrivate(source);
    }

    public static XDocument LoadFromImageMetadata(this XmlElement source)
        {
        return LoadFromImageMetadataPrivate(source);
    }

    public static XDocument LoadFromImageMetadata(this XmlNode source)
        {
        return LoadFromImageMetadataPrivate(source);
    }

    public static XDocument LoadFromImageMetadata(this string source)
        {
        return LoadFromImageMetadataPrivate(source);
    }

    public static XDocument LoadFromImageMetadata(this StringBuilder source)
        {
        return LoadFromImageMetadataPrivate(source);
    }

    public static XDocument LoadFromImageMetadata(this char[] source)
        {
        return LoadFromImageMetadataPrivate(source);
    }

    public static XDocument LoadFromImageMetadata(this byte[] source)
        {
        return LoadFromImageMetadataPrivate(source);
    }

    public static XDocument LoadFromImageMetadata(this Stream source)
        {
        return LoadFromImageMetadataPrivate(source);
    }

    public static XDocument LoadFromImageMetadata(this MemoryStream source)
        {
        return LoadFromImageMetadataPrivate(source);
    }

    public static XDocument LoadFromImageMetadata(this TextReader source)
        {
        return LoadFromImageMetadataPrivate(source);
    }

    public static XDocument LoadFromImageMetadata(this FileInfo source)
        {
        return LoadFromImageMetadataPrivate(source);
    }

    public static XDocument LoadFromImageMetadata(this DirectoryInfo source)
        {
        return LoadFromImageMetadataPrivate(source);
    }

    public static XDocument LoadFromImageMetadata(this Uri source)
        {
        return LoadFromImageMetadataPrivate(source);
    }

    public static XDocument LoadFromImageMetadata(this HttpResponseMessage source)
        {
        return LoadFromImageMetadataPrivate(source);
    }

    public static XDocument LoadFromImageMetadata(this HttpContent source)
        {
        return LoadFromImageMetadataPrivate(source);
    }

    public static XDocument LoadFromImageMetadata(this JsonDocument source)
        {
        return LoadFromImageMetadataPrivate(source);
    }

    public static XDocument LoadFromImageMetadata(this IEnumerable<XElement> source)
        {
        return LoadFromImageMetadataPrivate(source);
    }

    private static XDocument LoadFromImageMetadataPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromImageMetadata was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromImageMetadata is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromImageMetadata.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromImageMetadata.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromImageMetadata.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromImageMetadata completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromImageMetadata.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromImageMetadata could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromImageMetadata could not complete the requested XML operation.", exception);
        }
    }
}