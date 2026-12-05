using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromYamlExtensions
    {
    public static XDocument LoadFromYaml(this object source)
        {
        return LoadFromYamlPrivate(source);
    }

    public static XDocument LoadFromYaml(this XDocument source)
        {
        return LoadFromYamlPrivate(source);
    }

    public static XDocument LoadFromYaml(this XElement source)
        {
        return LoadFromYamlPrivate(source);
    }

    public static XDocument LoadFromYaml(this XNode source)
        {
        return LoadFromYamlPrivate(source);
    }

    public static XDocument LoadFromYaml(this XContainer source)
        {
        return LoadFromYamlPrivate(source);
    }

    public static XDocument LoadFromYaml(this XmlDocument source)
        {
        return LoadFromYamlPrivate(source);
    }

    public static XDocument LoadFromYaml(this XmlElement source)
        {
        return LoadFromYamlPrivate(source);
    }

    public static XDocument LoadFromYaml(this XmlNode source)
        {
        return LoadFromYamlPrivate(source);
    }

    public static XDocument LoadFromYaml(this string source)
        {
        return LoadFromYamlPrivate(source);
    }

    public static XDocument LoadFromYaml(this StringBuilder source)
        {
        return LoadFromYamlPrivate(source);
    }

    public static XDocument LoadFromYaml(this char[] source)
        {
        return LoadFromYamlPrivate(source);
    }

    public static XDocument LoadFromYaml(this byte[] source)
        {
        return LoadFromYamlPrivate(source);
    }

    public static XDocument LoadFromYaml(this Stream source)
        {
        return LoadFromYamlPrivate(source);
    }

    public static XDocument LoadFromYaml(this MemoryStream source)
        {
        return LoadFromYamlPrivate(source);
    }

    public static XDocument LoadFromYaml(this TextReader source)
        {
        return LoadFromYamlPrivate(source);
    }

    public static XDocument LoadFromYaml(this FileInfo source)
        {
        return LoadFromYamlPrivate(source);
    }

    public static XDocument LoadFromYaml(this DirectoryInfo source)
        {
        return LoadFromYamlPrivate(source);
    }

    public static XDocument LoadFromYaml(this Uri source)
        {
        return LoadFromYamlPrivate(source);
    }

    public static XDocument LoadFromYaml(this HttpResponseMessage source)
        {
        return LoadFromYamlPrivate(source);
    }

    public static XDocument LoadFromYaml(this HttpContent source)
        {
        return LoadFromYamlPrivate(source);
    }

    public static XDocument LoadFromYaml(this JsonDocument source)
        {
        return LoadFromYamlPrivate(source);
    }

    public static XDocument LoadFromYaml(this IEnumerable<XElement> source)
        {
        return LoadFromYamlPrivate(source);
    }

    private static XDocument LoadFromYamlPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromYaml was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromYaml is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromYaml.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromYaml.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromYaml.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromYaml completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromYaml.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromYaml could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromYaml could not complete the requested XML operation.", exception);
        }
    }
}