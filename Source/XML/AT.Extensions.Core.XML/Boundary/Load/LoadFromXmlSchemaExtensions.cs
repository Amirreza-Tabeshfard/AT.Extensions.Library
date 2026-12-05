using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromXmlSchemaExtensions
    {
    public static XDocument LoadFromXmlSchema(this object source)
        {
        return LoadFromXmlSchemaPrivate(source);
    }

    public static XDocument LoadFromXmlSchema(this XDocument source)
        {
        return LoadFromXmlSchemaPrivate(source);
    }

    public static XDocument LoadFromXmlSchema(this XElement source)
        {
        return LoadFromXmlSchemaPrivate(source);
    }

    public static XDocument LoadFromXmlSchema(this XNode source)
        {
        return LoadFromXmlSchemaPrivate(source);
    }

    public static XDocument LoadFromXmlSchema(this XContainer source)
        {
        return LoadFromXmlSchemaPrivate(source);
    }

    public static XDocument LoadFromXmlSchema(this XmlDocument source)
        {
        return LoadFromXmlSchemaPrivate(source);
    }

    public static XDocument LoadFromXmlSchema(this XmlElement source)
        {
        return LoadFromXmlSchemaPrivate(source);
    }

    public static XDocument LoadFromXmlSchema(this XmlNode source)
        {
        return LoadFromXmlSchemaPrivate(source);
    }

    public static XDocument LoadFromXmlSchema(this string source)
        {
        return LoadFromXmlSchemaPrivate(source);
    }

    public static XDocument LoadFromXmlSchema(this StringBuilder source)
        {
        return LoadFromXmlSchemaPrivate(source);
    }

    public static XDocument LoadFromXmlSchema(this char[] source)
        {
        return LoadFromXmlSchemaPrivate(source);
    }

    public static XDocument LoadFromXmlSchema(this byte[] source)
        {
        return LoadFromXmlSchemaPrivate(source);
    }

    public static XDocument LoadFromXmlSchema(this Stream source)
        {
        return LoadFromXmlSchemaPrivate(source);
    }

    public static XDocument LoadFromXmlSchema(this MemoryStream source)
        {
        return LoadFromXmlSchemaPrivate(source);
    }

    public static XDocument LoadFromXmlSchema(this TextReader source)
        {
        return LoadFromXmlSchemaPrivate(source);
    }

    public static XDocument LoadFromXmlSchema(this FileInfo source)
        {
        return LoadFromXmlSchemaPrivate(source);
    }

    public static XDocument LoadFromXmlSchema(this DirectoryInfo source)
        {
        return LoadFromXmlSchemaPrivate(source);
    }

    public static XDocument LoadFromXmlSchema(this Uri source)
        {
        return LoadFromXmlSchemaPrivate(source);
    }

    public static XDocument LoadFromXmlSchema(this HttpResponseMessage source)
        {
        return LoadFromXmlSchemaPrivate(source);
    }

    public static XDocument LoadFromXmlSchema(this HttpContent source)
        {
        return LoadFromXmlSchemaPrivate(source);
    }

    public static XDocument LoadFromXmlSchema(this JsonDocument source)
        {
        return LoadFromXmlSchemaPrivate(source);
    }

    public static XDocument LoadFromXmlSchema(this IEnumerable<XElement> source)
        {
        return LoadFromXmlSchemaPrivate(source);
    }

    private static XDocument LoadFromXmlSchemaPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromXmlSchema was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromXmlSchema is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromXmlSchema.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromXmlSchema.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromXmlSchema.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromXmlSchema completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromXmlSchema.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromXmlSchema could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromXmlSchema could not complete the requested XML operation.", exception);
        }
    }
}