using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Decompress;

public static class DecompressXmlForFastProcessingExtensions
    {
    public static XDocument DecompressXmlForFastProcessing(this object source)
        {
        return DecompressXmlForFastProcessingPrivate(source);
    }

    public static XDocument DecompressXmlForFastProcessing(this XDocument source)
        {
        return DecompressXmlForFastProcessingPrivate(source);
    }

    public static XDocument DecompressXmlForFastProcessing(this XElement source)
        {
        return DecompressXmlForFastProcessingPrivate(source);
    }

    public static XDocument DecompressXmlForFastProcessing(this XNode source)
        {
        return DecompressXmlForFastProcessingPrivate(source);
    }

    public static XDocument DecompressXmlForFastProcessing(this XContainer source)
        {
        return DecompressXmlForFastProcessingPrivate(source);
    }

    public static XDocument DecompressXmlForFastProcessing(this XmlDocument source)
        {
        return DecompressXmlForFastProcessingPrivate(source);
    }

    public static XDocument DecompressXmlForFastProcessing(this XmlElement source)
        {
        return DecompressXmlForFastProcessingPrivate(source);
    }

    public static XDocument DecompressXmlForFastProcessing(this XmlNode source)
        {
        return DecompressXmlForFastProcessingPrivate(source);
    }

    public static XDocument DecompressXmlForFastProcessing(this string source)
        {
        return DecompressXmlForFastProcessingPrivate(source);
    }

    public static XDocument DecompressXmlForFastProcessing(this StringBuilder source)
        {
        return DecompressXmlForFastProcessingPrivate(source);
    }

    public static XDocument DecompressXmlForFastProcessing(this char[] source)
        {
        return DecompressXmlForFastProcessingPrivate(source);
    }

    public static XDocument DecompressXmlForFastProcessing(this byte[] source)
        {
        return DecompressXmlForFastProcessingPrivate(source);
    }

    public static XDocument DecompressXmlForFastProcessing(this Stream source)
        {
        return DecompressXmlForFastProcessingPrivate(source);
    }

    public static XDocument DecompressXmlForFastProcessing(this MemoryStream source)
        {
        return DecompressXmlForFastProcessingPrivate(source);
    }

    public static XDocument DecompressXmlForFastProcessing(this TextReader source)
        {
        return DecompressXmlForFastProcessingPrivate(source);
    }

    public static XDocument DecompressXmlForFastProcessing(this FileInfo source)
        {
        return DecompressXmlForFastProcessingPrivate(source);
    }

    public static XDocument DecompressXmlForFastProcessing(this DirectoryInfo source)
        {
        return DecompressXmlForFastProcessingPrivate(source);
    }

    public static XDocument DecompressXmlForFastProcessing(this Uri source)
        {
        return DecompressXmlForFastProcessingPrivate(source);
    }

    public static XDocument DecompressXmlForFastProcessing(this HttpResponseMessage source)
        {
        return DecompressXmlForFastProcessingPrivate(source);
    }

    public static XDocument DecompressXmlForFastProcessing(this HttpContent source)
        {
        return DecompressXmlForFastProcessingPrivate(source);
    }

    public static XDocument DecompressXmlForFastProcessing(this JsonDocument source)
        {
        return DecompressXmlForFastProcessingPrivate(source);
    }

    public static XDocument DecompressXmlForFastProcessing(this IEnumerable<XElement> source)
        {
        return DecompressXmlForFastProcessingPrivate(source);
    }

    private static XDocument DecompressXmlForFastProcessingPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.ToDocument(XmlExtensionRuntime.DecompressAuto(XmlExtensionRuntime.ToBytes(source)));

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for DecompressXmlForFastProcessing was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to DecompressXmlForFastProcessing is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for DecompressXmlForFastProcessing.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for DecompressXmlForFastProcessing.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during DecompressXmlForFastProcessing.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before DecompressXmlForFastProcessing completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by DecompressXmlForFastProcessing.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation DecompressXmlForFastProcessing could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("DecompressXmlForFastProcessing could not complete the requested XML operation.", exception);
        }
    }
}