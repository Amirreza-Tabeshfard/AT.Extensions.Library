using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromFileExtensions
    {
    public static XDocument LoadFromFile(this object source)
        {
        return LoadFromFilePrivate(source);
    }

    public static XDocument LoadFromFile(this XDocument source)
        {
        return LoadFromFilePrivate(source);
    }

    public static XDocument LoadFromFile(this XElement source)
        {
        return LoadFromFilePrivate(source);
    }

    public static XDocument LoadFromFile(this XNode source)
        {
        return LoadFromFilePrivate(source);
    }

    public static XDocument LoadFromFile(this XContainer source)
        {
        return LoadFromFilePrivate(source);
    }

    public static XDocument LoadFromFile(this XmlDocument source)
        {
        return LoadFromFilePrivate(source);
    }

    public static XDocument LoadFromFile(this XmlElement source)
        {
        return LoadFromFilePrivate(source);
    }

    public static XDocument LoadFromFile(this XmlNode source)
        {
        return LoadFromFilePrivate(source);
    }

    public static XDocument LoadFromFile(this string source)
        {
        return LoadFromFilePrivate(source);
    }

    public static XDocument LoadFromFile(this StringBuilder source)
        {
        return LoadFromFilePrivate(source);
    }

    public static XDocument LoadFromFile(this char[] source)
        {
        return LoadFromFilePrivate(source);
    }

    public static XDocument LoadFromFile(this byte[] source)
        {
        return LoadFromFilePrivate(source);
    }

    public static XDocument LoadFromFile(this Stream source)
        {
        return LoadFromFilePrivate(source);
    }

    public static XDocument LoadFromFile(this MemoryStream source)
        {
        return LoadFromFilePrivate(source);
    }

    public static XDocument LoadFromFile(this TextReader source)
        {
        return LoadFromFilePrivate(source);
    }

    public static XDocument LoadFromFile(this FileInfo source)
        {
        return LoadFromFilePrivate(source);
    }

    public static XDocument LoadFromFile(this DirectoryInfo source)
        {
        return LoadFromFilePrivate(source);
    }

    public static XDocument LoadFromFile(this Uri source)
        {
        return LoadFromFilePrivate(source);
    }

    public static XDocument LoadFromFile(this HttpResponseMessage source)
        {
        return LoadFromFilePrivate(source);
    }

    public static XDocument LoadFromFile(this HttpContent source)
        {
        return LoadFromFilePrivate(source);
    }

    public static XDocument LoadFromFile(this JsonDocument source)
        {
        return LoadFromFilePrivate(source);
    }

    public static XDocument LoadFromFile(this IEnumerable<XElement> source)
        {
        return LoadFromFilePrivate(source);
    }

    private static XDocument LoadFromFilePrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromFile was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromFile is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromFile.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromFile.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromFile.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromFile completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromFile.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromFile could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromFile could not complete the requested XML operation.", exception);
        }
    }
}