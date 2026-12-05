using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromUrlExtensions
    {
    public static XDocument LoadFromUrl(this object source)
        {
        return LoadFromUrlPrivate(source);
    }

    public static XDocument LoadFromUrl(this XDocument source)
        {
        return LoadFromUrlPrivate(source);
    }

    public static XDocument LoadFromUrl(this XElement source)
        {
        return LoadFromUrlPrivate(source);
    }

    public static XDocument LoadFromUrl(this XNode source)
        {
        return LoadFromUrlPrivate(source);
    }

    public static XDocument LoadFromUrl(this XContainer source)
        {
        return LoadFromUrlPrivate(source);
    }

    public static XDocument LoadFromUrl(this XmlDocument source)
        {
        return LoadFromUrlPrivate(source);
    }

    public static XDocument LoadFromUrl(this XmlElement source)
        {
        return LoadFromUrlPrivate(source);
    }

    public static XDocument LoadFromUrl(this XmlNode source)
        {
        return LoadFromUrlPrivate(source);
    }

    public static XDocument LoadFromUrl(this string source)
        {
        return LoadFromUrlPrivate(source);
    }

    public static XDocument LoadFromUrl(this StringBuilder source)
        {
        return LoadFromUrlPrivate(source);
    }

    public static XDocument LoadFromUrl(this char[] source)
        {
        return LoadFromUrlPrivate(source);
    }

    public static XDocument LoadFromUrl(this byte[] source)
        {
        return LoadFromUrlPrivate(source);
    }

    public static XDocument LoadFromUrl(this Stream source)
        {
        return LoadFromUrlPrivate(source);
    }

    public static XDocument LoadFromUrl(this MemoryStream source)
        {
        return LoadFromUrlPrivate(source);
    }

    public static XDocument LoadFromUrl(this TextReader source)
        {
        return LoadFromUrlPrivate(source);
    }

    public static XDocument LoadFromUrl(this FileInfo source)
        {
        return LoadFromUrlPrivate(source);
    }

    public static XDocument LoadFromUrl(this DirectoryInfo source)
        {
        return LoadFromUrlPrivate(source);
    }

    public static XDocument LoadFromUrl(this Uri source)
        {
        return LoadFromUrlPrivate(source);
    }

    public static XDocument LoadFromUrl(this HttpResponseMessage source)
        {
        return LoadFromUrlPrivate(source);
    }

    public static XDocument LoadFromUrl(this HttpContent source)
        {
        return LoadFromUrlPrivate(source);
    }

    public static XDocument LoadFromUrl(this JsonDocument source)
        {
        return LoadFromUrlPrivate(source);
    }

    public static XDocument LoadFromUrl(this IEnumerable<XElement> source)
        {
        return LoadFromUrlPrivate(source);
    }

    private static XDocument LoadFromUrlPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromUrl was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromUrl is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromUrl.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromUrl.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromUrl.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromUrl completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromUrl.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromUrl could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromUrl could not complete the requested XML operation.", exception);
        }
    }
}