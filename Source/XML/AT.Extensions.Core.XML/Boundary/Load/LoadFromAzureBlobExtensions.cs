using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromAzureBlobExtensions
    {
    public static XDocument LoadFromAzureBlob(this object source)
        {
        return LoadFromAzureBlobPrivate(source);
    }

    public static XDocument LoadFromAzureBlob(this XDocument source)
        {
        return LoadFromAzureBlobPrivate(source);
    }

    public static XDocument LoadFromAzureBlob(this XElement source)
        {
        return LoadFromAzureBlobPrivate(source);
    }

    public static XDocument LoadFromAzureBlob(this XNode source)
        {
        return LoadFromAzureBlobPrivate(source);
    }

    public static XDocument LoadFromAzureBlob(this XContainer source)
        {
        return LoadFromAzureBlobPrivate(source);
    }

    public static XDocument LoadFromAzureBlob(this XmlDocument source)
        {
        return LoadFromAzureBlobPrivate(source);
    }

    public static XDocument LoadFromAzureBlob(this XmlElement source)
        {
        return LoadFromAzureBlobPrivate(source);
    }

    public static XDocument LoadFromAzureBlob(this XmlNode source)
        {
        return LoadFromAzureBlobPrivate(source);
    }

    public static XDocument LoadFromAzureBlob(this string source)
        {
        return LoadFromAzureBlobPrivate(source);
    }

    public static XDocument LoadFromAzureBlob(this StringBuilder source)
        {
        return LoadFromAzureBlobPrivate(source);
    }

    public static XDocument LoadFromAzureBlob(this char[] source)
        {
        return LoadFromAzureBlobPrivate(source);
    }

    public static XDocument LoadFromAzureBlob(this byte[] source)
        {
        return LoadFromAzureBlobPrivate(source);
    }

    public static XDocument LoadFromAzureBlob(this Stream source)
        {
        return LoadFromAzureBlobPrivate(source);
    }

    public static XDocument LoadFromAzureBlob(this MemoryStream source)
        {
        return LoadFromAzureBlobPrivate(source);
    }

    public static XDocument LoadFromAzureBlob(this TextReader source)
        {
        return LoadFromAzureBlobPrivate(source);
    }

    public static XDocument LoadFromAzureBlob(this FileInfo source)
        {
        return LoadFromAzureBlobPrivate(source);
    }

    public static XDocument LoadFromAzureBlob(this DirectoryInfo source)
        {
        return LoadFromAzureBlobPrivate(source);
    }

    public static XDocument LoadFromAzureBlob(this Uri source)
        {
        return LoadFromAzureBlobPrivate(source);
    }

    public static XDocument LoadFromAzureBlob(this HttpResponseMessage source)
        {
        return LoadFromAzureBlobPrivate(source);
    }

    public static XDocument LoadFromAzureBlob(this HttpContent source)
        {
        return LoadFromAzureBlobPrivate(source);
    }

    public static XDocument LoadFromAzureBlob(this JsonDocument source)
        {
        return LoadFromAzureBlobPrivate(source);
    }

    public static XDocument LoadFromAzureBlob(this IEnumerable<XElement> source)
        {
        return LoadFromAzureBlobPrivate(source);
    }

    private static XDocument LoadFromAzureBlobPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromAzureBlob was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromAzureBlob is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromAzureBlob.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromAzureBlob.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromAzureBlob.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromAzureBlob completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromAzureBlob.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromAzureBlob could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromAzureBlob could not complete the requested XML operation.", exception);
        }
    }
}