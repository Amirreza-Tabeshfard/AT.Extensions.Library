using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromXmlReaderExtensions
    {
    public static XDocument LoadFromXmlReader(this object source)
        {
        return LoadFromXmlReaderPrivate(source);
    }

    public static XDocument LoadFromXmlReader(this XDocument source)
        {
        return LoadFromXmlReaderPrivate(source);
    }

    public static XDocument LoadFromXmlReader(this XElement source)
        {
        return LoadFromXmlReaderPrivate(source);
    }

    public static XDocument LoadFromXmlReader(this XNode source)
        {
        return LoadFromXmlReaderPrivate(source);
    }

    public static XDocument LoadFromXmlReader(this XContainer source)
        {
        return LoadFromXmlReaderPrivate(source);
    }

    public static XDocument LoadFromXmlReader(this XmlDocument source)
        {
        return LoadFromXmlReaderPrivate(source);
    }

    public static XDocument LoadFromXmlReader(this XmlElement source)
        {
        return LoadFromXmlReaderPrivate(source);
    }

    public static XDocument LoadFromXmlReader(this XmlNode source)
        {
        return LoadFromXmlReaderPrivate(source);
    }

    public static XDocument LoadFromXmlReader(this string source)
        {
        return LoadFromXmlReaderPrivate(source);
    }

    public static XDocument LoadFromXmlReader(this StringBuilder source)
        {
        return LoadFromXmlReaderPrivate(source);
    }

    public static XDocument LoadFromXmlReader(this char[] source)
        {
        return LoadFromXmlReaderPrivate(source);
    }

    public static XDocument LoadFromXmlReader(this byte[] source)
        {
        return LoadFromXmlReaderPrivate(source);
    }

    public static XDocument LoadFromXmlReader(this Stream source)
        {
        return LoadFromXmlReaderPrivate(source);
    }

    public static XDocument LoadFromXmlReader(this MemoryStream source)
        {
        return LoadFromXmlReaderPrivate(source);
    }

    public static XDocument LoadFromXmlReader(this TextReader source)
        {
        return LoadFromXmlReaderPrivate(source);
    }

    public static XDocument LoadFromXmlReader(this FileInfo source)
        {
        return LoadFromXmlReaderPrivate(source);
    }

    public static XDocument LoadFromXmlReader(this DirectoryInfo source)
        {
        return LoadFromXmlReaderPrivate(source);
    }

    public static XDocument LoadFromXmlReader(this Uri source)
        {
        return LoadFromXmlReaderPrivate(source);
    }

    public static XDocument LoadFromXmlReader(this HttpResponseMessage source)
        {
        return LoadFromXmlReaderPrivate(source);
    }

    public static XDocument LoadFromXmlReader(this HttpContent source)
        {
        return LoadFromXmlReaderPrivate(source);
    }

    public static XDocument LoadFromXmlReader(this JsonDocument source)
        {
        return LoadFromXmlReaderPrivate(source);
    }

    public static XDocument LoadFromXmlReader(this IEnumerable<XElement> source)
        {
        return LoadFromXmlReaderPrivate(source);
    }

    private static XDocument LoadFromXmlReaderPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromXmlReader was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromXmlReader is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromXmlReader.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromXmlReader.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromXmlReader.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromXmlReader completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromXmlReader.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromXmlReader could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromXmlReader could not complete the requested XML operation.", exception);
        }
    }
}