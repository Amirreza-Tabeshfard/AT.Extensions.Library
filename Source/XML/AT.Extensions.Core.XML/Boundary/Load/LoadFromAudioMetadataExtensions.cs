using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromAudioMetadataExtensions
    {
    public static XDocument LoadFromAudioMetadata(this object source)
        {
        return LoadFromAudioMetadataPrivate(source);
    }

    public static XDocument LoadFromAudioMetadata(this XDocument source)
        {
        return LoadFromAudioMetadataPrivate(source);
    }

    public static XDocument LoadFromAudioMetadata(this XElement source)
        {
        return LoadFromAudioMetadataPrivate(source);
    }

    public static XDocument LoadFromAudioMetadata(this XNode source)
        {
        return LoadFromAudioMetadataPrivate(source);
    }

    public static XDocument LoadFromAudioMetadata(this XContainer source)
        {
        return LoadFromAudioMetadataPrivate(source);
    }

    public static XDocument LoadFromAudioMetadata(this XmlDocument source)
        {
        return LoadFromAudioMetadataPrivate(source);
    }

    public static XDocument LoadFromAudioMetadata(this XmlElement source)
        {
        return LoadFromAudioMetadataPrivate(source);
    }

    public static XDocument LoadFromAudioMetadata(this XmlNode source)
        {
        return LoadFromAudioMetadataPrivate(source);
    }

    public static XDocument LoadFromAudioMetadata(this string source)
        {
        return LoadFromAudioMetadataPrivate(source);
    }

    public static XDocument LoadFromAudioMetadata(this StringBuilder source)
        {
        return LoadFromAudioMetadataPrivate(source);
    }

    public static XDocument LoadFromAudioMetadata(this char[] source)
        {
        return LoadFromAudioMetadataPrivate(source);
    }

    public static XDocument LoadFromAudioMetadata(this byte[] source)
        {
        return LoadFromAudioMetadataPrivate(source);
    }

    public static XDocument LoadFromAudioMetadata(this Stream source)
        {
        return LoadFromAudioMetadataPrivate(source);
    }

    public static XDocument LoadFromAudioMetadata(this MemoryStream source)
        {
        return LoadFromAudioMetadataPrivate(source);
    }

    public static XDocument LoadFromAudioMetadata(this TextReader source)
        {
        return LoadFromAudioMetadataPrivate(source);
    }

    public static XDocument LoadFromAudioMetadata(this FileInfo source)
        {
        return LoadFromAudioMetadataPrivate(source);
    }

    public static XDocument LoadFromAudioMetadata(this DirectoryInfo source)
        {
        return LoadFromAudioMetadataPrivate(source);
    }

    public static XDocument LoadFromAudioMetadata(this Uri source)
        {
        return LoadFromAudioMetadataPrivate(source);
    }

    public static XDocument LoadFromAudioMetadata(this HttpResponseMessage source)
        {
        return LoadFromAudioMetadataPrivate(source);
    }

    public static XDocument LoadFromAudioMetadata(this HttpContent source)
        {
        return LoadFromAudioMetadataPrivate(source);
    }

    public static XDocument LoadFromAudioMetadata(this JsonDocument source)
        {
        return LoadFromAudioMetadataPrivate(source);
    }

    public static XDocument LoadFromAudioMetadata(this IEnumerable<XElement> source)
        {
        return LoadFromAudioMetadataPrivate(source);
    }

    private static XDocument LoadFromAudioMetadataPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromAudioMetadata was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromAudioMetadata is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromAudioMetadata.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromAudioMetadata.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromAudioMetadata.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromAudioMetadata completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromAudioMetadata.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromAudioMetadata could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromAudioMetadata could not complete the requested XML operation.", exception);
        }
    }
}