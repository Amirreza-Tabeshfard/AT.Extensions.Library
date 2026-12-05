using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromNfcTagExtensions
    {
    public static XDocument LoadFromNfcTag(this object source)
        {
        return LoadFromNfcTagPrivate(source);
    }

    public static XDocument LoadFromNfcTag(this XDocument source)
        {
        return LoadFromNfcTagPrivate(source);
    }

    public static XDocument LoadFromNfcTag(this XElement source)
        {
        return LoadFromNfcTagPrivate(source);
    }

    public static XDocument LoadFromNfcTag(this XNode source)
        {
        return LoadFromNfcTagPrivate(source);
    }

    public static XDocument LoadFromNfcTag(this XContainer source)
        {
        return LoadFromNfcTagPrivate(source);
    }

    public static XDocument LoadFromNfcTag(this XmlDocument source)
        {
        return LoadFromNfcTagPrivate(source);
    }

    public static XDocument LoadFromNfcTag(this XmlElement source)
        {
        return LoadFromNfcTagPrivate(source);
    }

    public static XDocument LoadFromNfcTag(this XmlNode source)
        {
        return LoadFromNfcTagPrivate(source);
    }

    public static XDocument LoadFromNfcTag(this string source)
        {
        return LoadFromNfcTagPrivate(source);
    }

    public static XDocument LoadFromNfcTag(this StringBuilder source)
        {
        return LoadFromNfcTagPrivate(source);
    }

    public static XDocument LoadFromNfcTag(this char[] source)
        {
        return LoadFromNfcTagPrivate(source);
    }

    public static XDocument LoadFromNfcTag(this byte[] source)
        {
        return LoadFromNfcTagPrivate(source);
    }

    public static XDocument LoadFromNfcTag(this Stream source)
        {
        return LoadFromNfcTagPrivate(source);
    }

    public static XDocument LoadFromNfcTag(this MemoryStream source)
        {
        return LoadFromNfcTagPrivate(source);
    }

    public static XDocument LoadFromNfcTag(this TextReader source)
        {
        return LoadFromNfcTagPrivate(source);
    }

    public static XDocument LoadFromNfcTag(this FileInfo source)
        {
        return LoadFromNfcTagPrivate(source);
    }

    public static XDocument LoadFromNfcTag(this DirectoryInfo source)
        {
        return LoadFromNfcTagPrivate(source);
    }

    public static XDocument LoadFromNfcTag(this Uri source)
        {
        return LoadFromNfcTagPrivate(source);
    }

    public static XDocument LoadFromNfcTag(this HttpResponseMessage source)
        {
        return LoadFromNfcTagPrivate(source);
    }

    public static XDocument LoadFromNfcTag(this HttpContent source)
        {
        return LoadFromNfcTagPrivate(source);
    }

    public static XDocument LoadFromNfcTag(this JsonDocument source)
        {
        return LoadFromNfcTagPrivate(source);
    }

    public static XDocument LoadFromNfcTag(this IEnumerable<XElement> source)
        {
        return LoadFromNfcTagPrivate(source);
    }

    private static XDocument LoadFromNfcTagPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromNfcTag was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromNfcTag is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromNfcTag.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromNfcTag.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromNfcTag.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromNfcTag completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromNfcTag.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromNfcTag could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromNfcTag could not complete the requested XML operation.", exception);
        }
    }
}