using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromXmpMetadataExtensions
    {
    public static XDocument LoadFromXmpMetadata(this object source)
        {
        return LoadFromXmpMetadataPrivate(source);
    }

    public static XDocument LoadFromXmpMetadata(this XDocument source)
        {
        return LoadFromXmpMetadataPrivate(source);
    }

    public static XDocument LoadFromXmpMetadata(this XElement source)
        {
        return LoadFromXmpMetadataPrivate(source);
    }

    public static XDocument LoadFromXmpMetadata(this XNode source)
        {
        return LoadFromXmpMetadataPrivate(source);
    }

    public static XDocument LoadFromXmpMetadata(this XContainer source)
        {
        return LoadFromXmpMetadataPrivate(source);
    }

    public static XDocument LoadFromXmpMetadata(this XmlDocument source)
        {
        return LoadFromXmpMetadataPrivate(source);
    }

    public static XDocument LoadFromXmpMetadata(this XmlElement source)
        {
        return LoadFromXmpMetadataPrivate(source);
    }

    public static XDocument LoadFromXmpMetadata(this XmlNode source)
        {
        return LoadFromXmpMetadataPrivate(source);
    }

    public static XDocument LoadFromXmpMetadata(this string source)
        {
        return LoadFromXmpMetadataPrivate(source);
    }

    public static XDocument LoadFromXmpMetadata(this StringBuilder source)
        {
        return LoadFromXmpMetadataPrivate(source);
    }

    public static XDocument LoadFromXmpMetadata(this char[] source)
        {
        return LoadFromXmpMetadataPrivate(source);
    }

    public static XDocument LoadFromXmpMetadata(this byte[] source)
        {
        return LoadFromXmpMetadataPrivate(source);
    }

    public static XDocument LoadFromXmpMetadata(this Stream source)
        {
        return LoadFromXmpMetadataPrivate(source);
    }

    public static XDocument LoadFromXmpMetadata(this MemoryStream source)
        {
        return LoadFromXmpMetadataPrivate(source);
    }

    public static XDocument LoadFromXmpMetadata(this TextReader source)
        {
        return LoadFromXmpMetadataPrivate(source);
    }

    public static XDocument LoadFromXmpMetadata(this FileInfo source)
        {
        return LoadFromXmpMetadataPrivate(source);
    }

    public static XDocument LoadFromXmpMetadata(this DirectoryInfo source)
        {
        return LoadFromXmpMetadataPrivate(source);
    }

    public static XDocument LoadFromXmpMetadata(this Uri source)
        {
        return LoadFromXmpMetadataPrivate(source);
    }

    public static XDocument LoadFromXmpMetadata(this HttpResponseMessage source)
        {
        return LoadFromXmpMetadataPrivate(source);
    }

    public static XDocument LoadFromXmpMetadata(this HttpContent source)
        {
        return LoadFromXmpMetadataPrivate(source);
    }

    public static XDocument LoadFromXmpMetadata(this JsonDocument source)
        {
        return LoadFromXmpMetadataPrivate(source);
    }

    public static XDocument LoadFromXmpMetadata(this IEnumerable<XElement> source)
        {
        return LoadFromXmpMetadataPrivate(source);
    }

    private static XDocument LoadFromXmpMetadataPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromXmpMetadata was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromXmpMetadata is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromXmpMetadata.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromXmpMetadata.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromXmpMetadata.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromXmpMetadata completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromXmpMetadata.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromXmpMetadata could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromXmpMetadata could not complete the requested XML operation.", exception);
        }
    }
}