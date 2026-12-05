using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromBinaryReaderExtensions
    {
    public static XDocument LoadFromBinaryReader(this object source)
        {
        return LoadFromBinaryReaderPrivate(source);
    }

    public static XDocument LoadFromBinaryReader(this XDocument source)
        {
        return LoadFromBinaryReaderPrivate(source);
    }

    public static XDocument LoadFromBinaryReader(this XElement source)
        {
        return LoadFromBinaryReaderPrivate(source);
    }

    public static XDocument LoadFromBinaryReader(this XNode source)
        {
        return LoadFromBinaryReaderPrivate(source);
    }

    public static XDocument LoadFromBinaryReader(this XContainer source)
        {
        return LoadFromBinaryReaderPrivate(source);
    }

    public static XDocument LoadFromBinaryReader(this XmlDocument source)
        {
        return LoadFromBinaryReaderPrivate(source);
    }

    public static XDocument LoadFromBinaryReader(this XmlElement source)
        {
        return LoadFromBinaryReaderPrivate(source);
    }

    public static XDocument LoadFromBinaryReader(this XmlNode source)
        {
        return LoadFromBinaryReaderPrivate(source);
    }

    public static XDocument LoadFromBinaryReader(this string source)
        {
        return LoadFromBinaryReaderPrivate(source);
    }

    public static XDocument LoadFromBinaryReader(this StringBuilder source)
        {
        return LoadFromBinaryReaderPrivate(source);
    }

    public static XDocument LoadFromBinaryReader(this char[] source)
        {
        return LoadFromBinaryReaderPrivate(source);
    }

    public static XDocument LoadFromBinaryReader(this byte[] source)
        {
        return LoadFromBinaryReaderPrivate(source);
    }

    public static XDocument LoadFromBinaryReader(this Stream source)
        {
        return LoadFromBinaryReaderPrivate(source);
    }

    public static XDocument LoadFromBinaryReader(this MemoryStream source)
        {
        return LoadFromBinaryReaderPrivate(source);
    }

    public static XDocument LoadFromBinaryReader(this TextReader source)
        {
        return LoadFromBinaryReaderPrivate(source);
    }

    public static XDocument LoadFromBinaryReader(this FileInfo source)
        {
        return LoadFromBinaryReaderPrivate(source);
    }

    public static XDocument LoadFromBinaryReader(this DirectoryInfo source)
        {
        return LoadFromBinaryReaderPrivate(source);
    }

    public static XDocument LoadFromBinaryReader(this Uri source)
        {
        return LoadFromBinaryReaderPrivate(source);
    }

    public static XDocument LoadFromBinaryReader(this HttpResponseMessage source)
        {
        return LoadFromBinaryReaderPrivate(source);
    }

    public static XDocument LoadFromBinaryReader(this HttpContent source)
        {
        return LoadFromBinaryReaderPrivate(source);
    }

    public static XDocument LoadFromBinaryReader(this JsonDocument source)
        {
        return LoadFromBinaryReaderPrivate(source);
    }

    public static XDocument LoadFromBinaryReader(this IEnumerable<XElement> source)
        {
        return LoadFromBinaryReaderPrivate(source);
    }

    private static XDocument LoadFromBinaryReaderPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromBinaryReader was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromBinaryReader is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromBinaryReader.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromBinaryReader.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromBinaryReader.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromBinaryReader completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromBinaryReader.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromBinaryReader could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromBinaryReader could not complete the requested XML operation.", exception);
        }
    }
}