using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromHtmlExtensions
    {
    public static XDocument LoadFromHtml(this object source)
        {
        return LoadFromHtmlPrivate(source);
    }

    public static XDocument LoadFromHtml(this XDocument source)
        {
        return LoadFromHtmlPrivate(source);
    }

    public static XDocument LoadFromHtml(this XElement source)
        {
        return LoadFromHtmlPrivate(source);
    }

    public static XDocument LoadFromHtml(this XNode source)
        {
        return LoadFromHtmlPrivate(source);
    }

    public static XDocument LoadFromHtml(this XContainer source)
        {
        return LoadFromHtmlPrivate(source);
    }

    public static XDocument LoadFromHtml(this XmlDocument source)
        {
        return LoadFromHtmlPrivate(source);
    }

    public static XDocument LoadFromHtml(this XmlElement source)
        {
        return LoadFromHtmlPrivate(source);
    }

    public static XDocument LoadFromHtml(this XmlNode source)
        {
        return LoadFromHtmlPrivate(source);
    }

    public static XDocument LoadFromHtml(this string source)
        {
        return LoadFromHtmlPrivate(source);
    }

    public static XDocument LoadFromHtml(this StringBuilder source)
        {
        return LoadFromHtmlPrivate(source);
    }

    public static XDocument LoadFromHtml(this char[] source)
        {
        return LoadFromHtmlPrivate(source);
    }

    public static XDocument LoadFromHtml(this byte[] source)
        {
        return LoadFromHtmlPrivate(source);
    }

    public static XDocument LoadFromHtml(this Stream source)
        {
        return LoadFromHtmlPrivate(source);
    }

    public static XDocument LoadFromHtml(this MemoryStream source)
        {
        return LoadFromHtmlPrivate(source);
    }

    public static XDocument LoadFromHtml(this TextReader source)
        {
        return LoadFromHtmlPrivate(source);
    }

    public static XDocument LoadFromHtml(this FileInfo source)
        {
        return LoadFromHtmlPrivate(source);
    }

    public static XDocument LoadFromHtml(this DirectoryInfo source)
        {
        return LoadFromHtmlPrivate(source);
    }

    public static XDocument LoadFromHtml(this Uri source)
        {
        return LoadFromHtmlPrivate(source);
    }

    public static XDocument LoadFromHtml(this HttpResponseMessage source)
        {
        return LoadFromHtmlPrivate(source);
    }

    public static XDocument LoadFromHtml(this HttpContent source)
        {
        return LoadFromHtmlPrivate(source);
    }

    public static XDocument LoadFromHtml(this JsonDocument source)
        {
        return LoadFromHtmlPrivate(source);
    }

    public static XDocument LoadFromHtml(this IEnumerable<XElement> source)
        {
        return LoadFromHtmlPrivate(source);
    }

    private static XDocument LoadFromHtmlPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromHtml was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromHtml is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromHtml.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromHtml.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromHtml.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromHtml completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromHtml.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromHtml could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromHtml could not complete the requested XML operation.", exception);
        }
    }
}