using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromRegistryExtensions
    {
    public static XDocument LoadFromRegistry(this object source)
        {
        return LoadFromRegistryPrivate(source);
    }

    public static XDocument LoadFromRegistry(this XDocument source)
        {
        return LoadFromRegistryPrivate(source);
    }

    public static XDocument LoadFromRegistry(this XElement source)
        {
        return LoadFromRegistryPrivate(source);
    }

    public static XDocument LoadFromRegistry(this XNode source)
        {
        return LoadFromRegistryPrivate(source);
    }

    public static XDocument LoadFromRegistry(this XContainer source)
        {
        return LoadFromRegistryPrivate(source);
    }

    public static XDocument LoadFromRegistry(this XmlDocument source)
        {
        return LoadFromRegistryPrivate(source);
    }

    public static XDocument LoadFromRegistry(this XmlElement source)
        {
        return LoadFromRegistryPrivate(source);
    }

    public static XDocument LoadFromRegistry(this XmlNode source)
        {
        return LoadFromRegistryPrivate(source);
    }

    public static XDocument LoadFromRegistry(this string source)
        {
        return LoadFromRegistryPrivate(source);
    }

    public static XDocument LoadFromRegistry(this StringBuilder source)
        {
        return LoadFromRegistryPrivate(source);
    }

    public static XDocument LoadFromRegistry(this char[] source)
        {
        return LoadFromRegistryPrivate(source);
    }

    public static XDocument LoadFromRegistry(this byte[] source)
        {
        return LoadFromRegistryPrivate(source);
    }

    public static XDocument LoadFromRegistry(this Stream source)
        {
        return LoadFromRegistryPrivate(source);
    }

    public static XDocument LoadFromRegistry(this MemoryStream source)
        {
        return LoadFromRegistryPrivate(source);
    }

    public static XDocument LoadFromRegistry(this TextReader source)
        {
        return LoadFromRegistryPrivate(source);
    }

    public static XDocument LoadFromRegistry(this FileInfo source)
        {
        return LoadFromRegistryPrivate(source);
    }

    public static XDocument LoadFromRegistry(this DirectoryInfo source)
        {
        return LoadFromRegistryPrivate(source);
    }

    public static XDocument LoadFromRegistry(this Uri source)
        {
        return LoadFromRegistryPrivate(source);
    }

    public static XDocument LoadFromRegistry(this HttpResponseMessage source)
        {
        return LoadFromRegistryPrivate(source);
    }

    public static XDocument LoadFromRegistry(this HttpContent source)
        {
        return LoadFromRegistryPrivate(source);
    }

    public static XDocument LoadFromRegistry(this JsonDocument source)
        {
        return LoadFromRegistryPrivate(source);
    }

    public static XDocument LoadFromRegistry(this IEnumerable<XElement> source)
        {
        return LoadFromRegistryPrivate(source);
    }

    private static XDocument LoadFromRegistryPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromRegistry was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromRegistry is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromRegistry.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromRegistry.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromRegistry.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromRegistry completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromRegistry.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromRegistry could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromRegistry could not complete the requested XML operation.", exception);
        }
    }
}