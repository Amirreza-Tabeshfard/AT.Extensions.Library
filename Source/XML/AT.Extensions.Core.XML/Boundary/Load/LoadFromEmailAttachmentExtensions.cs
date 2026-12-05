using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromEmailAttachmentExtensions
    {
    public static XDocument LoadFromEmailAttachment(this object source)
        {
        return LoadFromEmailAttachmentPrivate(source);
    }

    public static XDocument LoadFromEmailAttachment(this XDocument source)
        {
        return LoadFromEmailAttachmentPrivate(source);
    }

    public static XDocument LoadFromEmailAttachment(this XElement source)
        {
        return LoadFromEmailAttachmentPrivate(source);
    }

    public static XDocument LoadFromEmailAttachment(this XNode source)
        {
        return LoadFromEmailAttachmentPrivate(source);
    }

    public static XDocument LoadFromEmailAttachment(this XContainer source)
        {
        return LoadFromEmailAttachmentPrivate(source);
    }

    public static XDocument LoadFromEmailAttachment(this XmlDocument source)
        {
        return LoadFromEmailAttachmentPrivate(source);
    }

    public static XDocument LoadFromEmailAttachment(this XmlElement source)
        {
        return LoadFromEmailAttachmentPrivate(source);
    }

    public static XDocument LoadFromEmailAttachment(this XmlNode source)
        {
        return LoadFromEmailAttachmentPrivate(source);
    }

    public static XDocument LoadFromEmailAttachment(this string source)
        {
        return LoadFromEmailAttachmentPrivate(source);
    }

    public static XDocument LoadFromEmailAttachment(this StringBuilder source)
        {
        return LoadFromEmailAttachmentPrivate(source);
    }

    public static XDocument LoadFromEmailAttachment(this char[] source)
        {
        return LoadFromEmailAttachmentPrivate(source);
    }

    public static XDocument LoadFromEmailAttachment(this byte[] source)
        {
        return LoadFromEmailAttachmentPrivate(source);
    }

    public static XDocument LoadFromEmailAttachment(this Stream source)
        {
        return LoadFromEmailAttachmentPrivate(source);
    }

    public static XDocument LoadFromEmailAttachment(this MemoryStream source)
        {
        return LoadFromEmailAttachmentPrivate(source);
    }

    public static XDocument LoadFromEmailAttachment(this TextReader source)
        {
        return LoadFromEmailAttachmentPrivate(source);
    }

    public static XDocument LoadFromEmailAttachment(this FileInfo source)
        {
        return LoadFromEmailAttachmentPrivate(source);
    }

    public static XDocument LoadFromEmailAttachment(this DirectoryInfo source)
        {
        return LoadFromEmailAttachmentPrivate(source);
    }

    public static XDocument LoadFromEmailAttachment(this Uri source)
        {
        return LoadFromEmailAttachmentPrivate(source);
    }

    public static XDocument LoadFromEmailAttachment(this HttpResponseMessage source)
        {
        return LoadFromEmailAttachmentPrivate(source);
    }

    public static XDocument LoadFromEmailAttachment(this HttpContent source)
        {
        return LoadFromEmailAttachmentPrivate(source);
    }

    public static XDocument LoadFromEmailAttachment(this JsonDocument source)
        {
        return LoadFromEmailAttachmentPrivate(source);
    }

    public static XDocument LoadFromEmailAttachment(this IEnumerable<XElement> source)
        {
        return LoadFromEmailAttachmentPrivate(source);
    }

    private static XDocument LoadFromEmailAttachmentPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromEmailAttachment was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromEmailAttachment is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromEmailAttachment.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromEmailAttachment.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromEmailAttachment.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromEmailAttachment completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromEmailAttachment.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromEmailAttachment could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromEmailAttachment could not complete the requested XML operation.", exception);
        }
    }
}