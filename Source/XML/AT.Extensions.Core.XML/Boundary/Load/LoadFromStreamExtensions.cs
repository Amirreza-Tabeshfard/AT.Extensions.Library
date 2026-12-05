using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromStreamExtensions
    {
    public static XDocument LoadFromStream(this object source)
        {
        return LoadFromStreamPrivate(source);
    }

    public static XDocument LoadFromStream(this XDocument source)
        {
        return LoadFromStreamPrivate(source);
    }

    public static XDocument LoadFromStream(this XElement source)
        {
        return LoadFromStreamPrivate(source);
    }

    public static XDocument LoadFromStream(this XNode source)
        {
        return LoadFromStreamPrivate(source);
    }

    public static XDocument LoadFromStream(this XContainer source)
        {
        return LoadFromStreamPrivate(source);
    }

    public static XDocument LoadFromStream(this XmlDocument source)
        {
        return LoadFromStreamPrivate(source);
    }

    public static XDocument LoadFromStream(this XmlElement source)
        {
        return LoadFromStreamPrivate(source);
    }

    public static XDocument LoadFromStream(this XmlNode source)
        {
        return LoadFromStreamPrivate(source);
    }

    public static XDocument LoadFromStream(this string source)
        {
        return LoadFromStreamPrivate(source);
    }

    public static XDocument LoadFromStream(this StringBuilder source)
        {
        return LoadFromStreamPrivate(source);
    }

    public static XDocument LoadFromStream(this char[] source)
        {
        return LoadFromStreamPrivate(source);
    }

    public static XDocument LoadFromStream(this byte[] source)
        {
        return LoadFromStreamPrivate(source);
    }

    public static XDocument LoadFromStream(this Stream source)
        {
        return LoadFromStreamPrivate(source);
    }

    public static XDocument LoadFromStream(this MemoryStream source)
        {
        return LoadFromStreamPrivate(source);
    }

    public static XDocument LoadFromStream(this TextReader source)
        {
        return LoadFromStreamPrivate(source);
    }

    public static XDocument LoadFromStream(this FileInfo source)
        {
        return LoadFromStreamPrivate(source);
    }

    public static XDocument LoadFromStream(this DirectoryInfo source)
        {
        return LoadFromStreamPrivate(source);
    }

    public static XDocument LoadFromStream(this Uri source)
        {
        return LoadFromStreamPrivate(source);
    }

    public static XDocument LoadFromStream(this HttpResponseMessage source)
        {
        return LoadFromStreamPrivate(source);
    }

    public static XDocument LoadFromStream(this HttpContent source)
        {
        return LoadFromStreamPrivate(source);
    }

    public static XDocument LoadFromStream(this JsonDocument source)
        {
        return LoadFromStreamPrivate(source);
    }

    public static XDocument LoadFromStream(this IEnumerable<XElement> source)
        {
        return LoadFromStreamPrivate(source);
    }

    private static XDocument LoadFromStreamPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromStream was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromStream is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromStream.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromStream.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromStream.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromStream completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromStream.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromStream could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromStream could not complete the requested XML operation.", exception);
        }
    }
}