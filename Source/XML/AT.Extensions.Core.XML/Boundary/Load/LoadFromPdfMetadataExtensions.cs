using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromPdfMetadataExtensions
    {
    public static XDocument LoadFromPdfMetadata(this object source)
        {
        return LoadFromPdfMetadataPrivate(source);
    }

    public static XDocument LoadFromPdfMetadata(this XDocument source)
        {
        return LoadFromPdfMetadataPrivate(source);
    }

    public static XDocument LoadFromPdfMetadata(this XElement source)
        {
        return LoadFromPdfMetadataPrivate(source);
    }

    public static XDocument LoadFromPdfMetadata(this XNode source)
        {
        return LoadFromPdfMetadataPrivate(source);
    }

    public static XDocument LoadFromPdfMetadata(this XContainer source)
        {
        return LoadFromPdfMetadataPrivate(source);
    }

    public static XDocument LoadFromPdfMetadata(this XmlDocument source)
        {
        return LoadFromPdfMetadataPrivate(source);
    }

    public static XDocument LoadFromPdfMetadata(this XmlElement source)
        {
        return LoadFromPdfMetadataPrivate(source);
    }

    public static XDocument LoadFromPdfMetadata(this XmlNode source)
        {
        return LoadFromPdfMetadataPrivate(source);
    }

    public static XDocument LoadFromPdfMetadata(this string source)
        {
        return LoadFromPdfMetadataPrivate(source);
    }

    public static XDocument LoadFromPdfMetadata(this StringBuilder source)
        {
        return LoadFromPdfMetadataPrivate(source);
    }

    public static XDocument LoadFromPdfMetadata(this char[] source)
        {
        return LoadFromPdfMetadataPrivate(source);
    }

    public static XDocument LoadFromPdfMetadata(this byte[] source)
        {
        return LoadFromPdfMetadataPrivate(source);
    }

    public static XDocument LoadFromPdfMetadata(this Stream source)
        {
        return LoadFromPdfMetadataPrivate(source);
    }

    public static XDocument LoadFromPdfMetadata(this MemoryStream source)
        {
        return LoadFromPdfMetadataPrivate(source);
    }

    public static XDocument LoadFromPdfMetadata(this TextReader source)
        {
        return LoadFromPdfMetadataPrivate(source);
    }

    public static XDocument LoadFromPdfMetadata(this FileInfo source)
        {
        return LoadFromPdfMetadataPrivate(source);
    }

    public static XDocument LoadFromPdfMetadata(this DirectoryInfo source)
        {
        return LoadFromPdfMetadataPrivate(source);
    }

    public static XDocument LoadFromPdfMetadata(this Uri source)
        {
        return LoadFromPdfMetadataPrivate(source);
    }

    public static XDocument LoadFromPdfMetadata(this HttpResponseMessage source)
        {
        return LoadFromPdfMetadataPrivate(source);
    }

    public static XDocument LoadFromPdfMetadata(this HttpContent source)
        {
        return LoadFromPdfMetadataPrivate(source);
    }

    public static XDocument LoadFromPdfMetadata(this JsonDocument source)
        {
        return LoadFromPdfMetadataPrivate(source);
    }

    public static XDocument LoadFromPdfMetadata(this IEnumerable<XElement> source)
        {
        return LoadFromPdfMetadataPrivate(source);
    }

    private static XDocument LoadFromPdfMetadataPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromPdfMetadata was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromPdfMetadata is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromPdfMetadata.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromPdfMetadata.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromPdfMetadata.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromPdfMetadata completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromPdfMetadata.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromPdfMetadata could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromPdfMetadata could not complete the requested XML operation.", exception);
        }
    }
}