using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromConfigFileExtensions
    {
    public static XDocument LoadFromConfigFile(this object source)
        {
        return LoadFromConfigFilePrivate(source);
    }

    public static XDocument LoadFromConfigFile(this XDocument source)
        {
        return LoadFromConfigFilePrivate(source);
    }

    public static XDocument LoadFromConfigFile(this XElement source)
        {
        return LoadFromConfigFilePrivate(source);
    }

    public static XDocument LoadFromConfigFile(this XNode source)
        {
        return LoadFromConfigFilePrivate(source);
    }

    public static XDocument LoadFromConfigFile(this XContainer source)
        {
        return LoadFromConfigFilePrivate(source);
    }

    public static XDocument LoadFromConfigFile(this XmlDocument source)
        {
        return LoadFromConfigFilePrivate(source);
    }

    public static XDocument LoadFromConfigFile(this XmlElement source)
        {
        return LoadFromConfigFilePrivate(source);
    }

    public static XDocument LoadFromConfigFile(this XmlNode source)
        {
        return LoadFromConfigFilePrivate(source);
    }

    public static XDocument LoadFromConfigFile(this string source)
        {
        return LoadFromConfigFilePrivate(source);
    }

    public static XDocument LoadFromConfigFile(this StringBuilder source)
        {
        return LoadFromConfigFilePrivate(source);
    }

    public static XDocument LoadFromConfigFile(this char[] source)
        {
        return LoadFromConfigFilePrivate(source);
    }

    public static XDocument LoadFromConfigFile(this byte[] source)
        {
        return LoadFromConfigFilePrivate(source);
    }

    public static XDocument LoadFromConfigFile(this Stream source)
        {
        return LoadFromConfigFilePrivate(source);
    }

    public static XDocument LoadFromConfigFile(this MemoryStream source)
        {
        return LoadFromConfigFilePrivate(source);
    }

    public static XDocument LoadFromConfigFile(this TextReader source)
        {
        return LoadFromConfigFilePrivate(source);
    }

    public static XDocument LoadFromConfigFile(this FileInfo source)
        {
        return LoadFromConfigFilePrivate(source);
    }

    public static XDocument LoadFromConfigFile(this DirectoryInfo source)
        {
        return LoadFromConfigFilePrivate(source);
    }

    public static XDocument LoadFromConfigFile(this Uri source)
        {
        return LoadFromConfigFilePrivate(source);
    }

    public static XDocument LoadFromConfigFile(this HttpResponseMessage source)
        {
        return LoadFromConfigFilePrivate(source);
    }

    public static XDocument LoadFromConfigFile(this HttpContent source)
        {
        return LoadFromConfigFilePrivate(source);
    }

    public static XDocument LoadFromConfigFile(this JsonDocument source)
        {
        return LoadFromConfigFilePrivate(source);
    }

    public static XDocument LoadFromConfigFile(this IEnumerable<XElement> source)
        {
        return LoadFromConfigFilePrivate(source);
    }

    private static XDocument LoadFromConfigFilePrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromConfigFile was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromConfigFile is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromConfigFile.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromConfigFile.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromConfigFile.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromConfigFile completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromConfigFile.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromConfigFile could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromConfigFile could not complete the requested XML operation.", exception);
        }
    }
}