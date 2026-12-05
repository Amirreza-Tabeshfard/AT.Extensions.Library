using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromXmlNodeExtensions
    {
    public static XDocument LoadFromXmlNode(this object source)
        {
        return LoadFromXmlNodePrivate(source);
    }

    public static XDocument LoadFromXmlNode(this XDocument source)
        {
        return LoadFromXmlNodePrivate(source);
    }

    public static XDocument LoadFromXmlNode(this XElement source)
        {
        return LoadFromXmlNodePrivate(source);
    }

    public static XDocument LoadFromXmlNode(this XNode source)
        {
        return LoadFromXmlNodePrivate(source);
    }

    public static XDocument LoadFromXmlNode(this XContainer source)
        {
        return LoadFromXmlNodePrivate(source);
    }

    public static XDocument LoadFromXmlNode(this XmlDocument source)
        {
        return LoadFromXmlNodePrivate(source);
    }

    public static XDocument LoadFromXmlNode(this XmlElement source)
        {
        return LoadFromXmlNodePrivate(source);
    }

    public static XDocument LoadFromXmlNode(this XmlNode source)
        {
        return LoadFromXmlNodePrivate(source);
    }

    public static XDocument LoadFromXmlNode(this string source)
        {
        return LoadFromXmlNodePrivate(source);
    }

    public static XDocument LoadFromXmlNode(this StringBuilder source)
        {
        return LoadFromXmlNodePrivate(source);
    }

    public static XDocument LoadFromXmlNode(this char[] source)
        {
        return LoadFromXmlNodePrivate(source);
    }

    public static XDocument LoadFromXmlNode(this byte[] source)
        {
        return LoadFromXmlNodePrivate(source);
    }

    public static XDocument LoadFromXmlNode(this Stream source)
        {
        return LoadFromXmlNodePrivate(source);
    }

    public static XDocument LoadFromXmlNode(this MemoryStream source)
        {
        return LoadFromXmlNodePrivate(source);
    }

    public static XDocument LoadFromXmlNode(this TextReader source)
        {
        return LoadFromXmlNodePrivate(source);
    }

    public static XDocument LoadFromXmlNode(this FileInfo source)
        {
        return LoadFromXmlNodePrivate(source);
    }

    public static XDocument LoadFromXmlNode(this DirectoryInfo source)
        {
        return LoadFromXmlNodePrivate(source);
    }

    public static XDocument LoadFromXmlNode(this Uri source)
        {
        return LoadFromXmlNodePrivate(source);
    }

    public static XDocument LoadFromXmlNode(this HttpResponseMessage source)
        {
        return LoadFromXmlNodePrivate(source);
    }

    public static XDocument LoadFromXmlNode(this HttpContent source)
        {
        return LoadFromXmlNodePrivate(source);
    }

    public static XDocument LoadFromXmlNode(this JsonDocument source)
        {
        return LoadFromXmlNodePrivate(source);
    }

    public static XDocument LoadFromXmlNode(this IEnumerable<XElement> source)
        {
        return LoadFromXmlNodePrivate(source);
    }

    private static XDocument LoadFromXmlNodePrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromXmlNode was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromXmlNode is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromXmlNode.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromXmlNode.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromXmlNode.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromXmlNode completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromXmlNode.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromXmlNode could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromXmlNode could not complete the requested XML operation.", exception);
        }
    }
}