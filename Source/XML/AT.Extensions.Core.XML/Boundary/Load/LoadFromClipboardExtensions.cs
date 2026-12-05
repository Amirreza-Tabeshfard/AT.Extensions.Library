using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromClipboardExtensions
    {
    public static XDocument LoadFromClipboard(this object source)
        {
        return LoadFromClipboardPrivate(source);
    }

    public static XDocument LoadFromClipboard(this XDocument source)
        {
        return LoadFromClipboardPrivate(source);
    }

    public static XDocument LoadFromClipboard(this XElement source)
        {
        return LoadFromClipboardPrivate(source);
    }

    public static XDocument LoadFromClipboard(this XNode source)
        {
        return LoadFromClipboardPrivate(source);
    }

    public static XDocument LoadFromClipboard(this XContainer source)
        {
        return LoadFromClipboardPrivate(source);
    }

    public static XDocument LoadFromClipboard(this XmlDocument source)
        {
        return LoadFromClipboardPrivate(source);
    }

    public static XDocument LoadFromClipboard(this XmlElement source)
        {
        return LoadFromClipboardPrivate(source);
    }

    public static XDocument LoadFromClipboard(this XmlNode source)
        {
        return LoadFromClipboardPrivate(source);
    }

    public static XDocument LoadFromClipboard(this string source)
        {
        return LoadFromClipboardPrivate(source);
    }

    public static XDocument LoadFromClipboard(this StringBuilder source)
        {
        return LoadFromClipboardPrivate(source);
    }

    public static XDocument LoadFromClipboard(this char[] source)
        {
        return LoadFromClipboardPrivate(source);
    }

    public static XDocument LoadFromClipboard(this byte[] source)
        {
        return LoadFromClipboardPrivate(source);
    }

    public static XDocument LoadFromClipboard(this Stream source)
        {
        return LoadFromClipboardPrivate(source);
    }

    public static XDocument LoadFromClipboard(this MemoryStream source)
        {
        return LoadFromClipboardPrivate(source);
    }

    public static XDocument LoadFromClipboard(this TextReader source)
        {
        return LoadFromClipboardPrivate(source);
    }

    public static XDocument LoadFromClipboard(this FileInfo source)
        {
        return LoadFromClipboardPrivate(source);
    }

    public static XDocument LoadFromClipboard(this DirectoryInfo source)
        {
        return LoadFromClipboardPrivate(source);
    }

    public static XDocument LoadFromClipboard(this Uri source)
        {
        return LoadFromClipboardPrivate(source);
    }

    public static XDocument LoadFromClipboard(this HttpResponseMessage source)
        {
        return LoadFromClipboardPrivate(source);
    }

    public static XDocument LoadFromClipboard(this HttpContent source)
        {
        return LoadFromClipboardPrivate(source);
    }

    public static XDocument LoadFromClipboard(this JsonDocument source)
        {
        return LoadFromClipboardPrivate(source);
    }

    public static XDocument LoadFromClipboard(this IEnumerable<XElement> source)
        {
        return LoadFromClipboardPrivate(source);
    }

    private static XDocument LoadFromClipboardPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromClipboard was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromClipboard is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromClipboard.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromClipboard.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromClipboard.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromClipboard completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromClipboard.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromClipboard could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromClipboard could not complete the requested XML operation.", exception);
        }
    }
}