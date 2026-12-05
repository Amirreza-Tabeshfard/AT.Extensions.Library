using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Decompress;

public static class DecompressXmlForTransmissionExtensions
    {
    public static XDocument DecompressXmlForTransmission(this object source)
        {
        return DecompressXmlForTransmissionPrivate(source);
    }

    public static XDocument DecompressXmlForTransmission(this XDocument source)
        {
        return DecompressXmlForTransmissionPrivate(source);
    }

    public static XDocument DecompressXmlForTransmission(this XElement source)
        {
        return DecompressXmlForTransmissionPrivate(source);
    }

    public static XDocument DecompressXmlForTransmission(this XNode source)
        {
        return DecompressXmlForTransmissionPrivate(source);
    }

    public static XDocument DecompressXmlForTransmission(this XContainer source)
        {
        return DecompressXmlForTransmissionPrivate(source);
    }

    public static XDocument DecompressXmlForTransmission(this XmlDocument source)
        {
        return DecompressXmlForTransmissionPrivate(source);
    }

    public static XDocument DecompressXmlForTransmission(this XmlElement source)
        {
        return DecompressXmlForTransmissionPrivate(source);
    }

    public static XDocument DecompressXmlForTransmission(this XmlNode source)
        {
        return DecompressXmlForTransmissionPrivate(source);
    }

    public static XDocument DecompressXmlForTransmission(this string source)
        {
        return DecompressXmlForTransmissionPrivate(source);
    }

    public static XDocument DecompressXmlForTransmission(this StringBuilder source)
        {
        return DecompressXmlForTransmissionPrivate(source);
    }

    public static XDocument DecompressXmlForTransmission(this char[] source)
        {
        return DecompressXmlForTransmissionPrivate(source);
    }

    public static XDocument DecompressXmlForTransmission(this byte[] source)
        {
        return DecompressXmlForTransmissionPrivate(source);
    }

    public static XDocument DecompressXmlForTransmission(this Stream source)
        {
        return DecompressXmlForTransmissionPrivate(source);
    }

    public static XDocument DecompressXmlForTransmission(this MemoryStream source)
        {
        return DecompressXmlForTransmissionPrivate(source);
    }

    public static XDocument DecompressXmlForTransmission(this TextReader source)
        {
        return DecompressXmlForTransmissionPrivate(source);
    }

    public static XDocument DecompressXmlForTransmission(this FileInfo source)
        {
        return DecompressXmlForTransmissionPrivate(source);
    }

    public static XDocument DecompressXmlForTransmission(this DirectoryInfo source)
        {
        return DecompressXmlForTransmissionPrivate(source);
    }

    public static XDocument DecompressXmlForTransmission(this Uri source)
        {
        return DecompressXmlForTransmissionPrivate(source);
    }

    public static XDocument DecompressXmlForTransmission(this HttpResponseMessage source)
        {
        return DecompressXmlForTransmissionPrivate(source);
    }

    public static XDocument DecompressXmlForTransmission(this HttpContent source)
        {
        return DecompressXmlForTransmissionPrivate(source);
    }

    public static XDocument DecompressXmlForTransmission(this JsonDocument source)
        {
        return DecompressXmlForTransmissionPrivate(source);
    }

    public static XDocument DecompressXmlForTransmission(this IEnumerable<XElement> source)
        {
        return DecompressXmlForTransmissionPrivate(source);
    }

    private static XDocument DecompressXmlForTransmissionPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for DecompressXmlForTransmission was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to DecompressXmlForTransmission is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for DecompressXmlForTransmission.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for DecompressXmlForTransmission.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during DecompressXmlForTransmission.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before DecompressXmlForTransmission completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by DecompressXmlForTransmission.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation DecompressXmlForTransmission could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("DecompressXmlForTransmission could not complete the requested XML operation.", exception);
        }
    }
}