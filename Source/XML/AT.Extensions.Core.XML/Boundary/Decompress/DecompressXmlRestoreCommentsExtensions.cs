using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Decompress;

public static class DecompressXmlRestoreCommentsExtensions
    {
    public static XDocument DecompressXmlRestoreComments(this object source)
        {
        return DecompressXmlRestoreCommentsPrivate(source);
    }

    public static XDocument DecompressXmlRestoreComments(this XDocument source)
        {
        return DecompressXmlRestoreCommentsPrivate(source);
    }

    public static XDocument DecompressXmlRestoreComments(this XElement source)
        {
        return DecompressXmlRestoreCommentsPrivate(source);
    }

    public static XDocument DecompressXmlRestoreComments(this XNode source)
        {
        return DecompressXmlRestoreCommentsPrivate(source);
    }

    public static XDocument DecompressXmlRestoreComments(this XContainer source)
        {
        return DecompressXmlRestoreCommentsPrivate(source);
    }

    public static XDocument DecompressXmlRestoreComments(this XmlDocument source)
        {
        return DecompressXmlRestoreCommentsPrivate(source);
    }

    public static XDocument DecompressXmlRestoreComments(this XmlElement source)
        {
        return DecompressXmlRestoreCommentsPrivate(source);
    }

    public static XDocument DecompressXmlRestoreComments(this XmlNode source)
        {
        return DecompressXmlRestoreCommentsPrivate(source);
    }

    public static XDocument DecompressXmlRestoreComments(this string source)
        {
        return DecompressXmlRestoreCommentsPrivate(source);
    }

    public static XDocument DecompressXmlRestoreComments(this StringBuilder source)
        {
        return DecompressXmlRestoreCommentsPrivate(source);
    }

    public static XDocument DecompressXmlRestoreComments(this char[] source)
        {
        return DecompressXmlRestoreCommentsPrivate(source);
    }

    public static XDocument DecompressXmlRestoreComments(this byte[] source)
        {
        return DecompressXmlRestoreCommentsPrivate(source);
    }

    public static XDocument DecompressXmlRestoreComments(this Stream source)
        {
        return DecompressXmlRestoreCommentsPrivate(source);
    }

    public static XDocument DecompressXmlRestoreComments(this MemoryStream source)
        {
        return DecompressXmlRestoreCommentsPrivate(source);
    }

    public static XDocument DecompressXmlRestoreComments(this TextReader source)
        {
        return DecompressXmlRestoreCommentsPrivate(source);
    }

    public static XDocument DecompressXmlRestoreComments(this FileInfo source)
        {
        return DecompressXmlRestoreCommentsPrivate(source);
    }

    public static XDocument DecompressXmlRestoreComments(this DirectoryInfo source)
        {
        return DecompressXmlRestoreCommentsPrivate(source);
    }

    public static XDocument DecompressXmlRestoreComments(this Uri source)
        {
        return DecompressXmlRestoreCommentsPrivate(source);
    }

    public static XDocument DecompressXmlRestoreComments(this HttpResponseMessage source)
        {
        return DecompressXmlRestoreCommentsPrivate(source);
    }

    public static XDocument DecompressXmlRestoreComments(this HttpContent source)
        {
        return DecompressXmlRestoreCommentsPrivate(source);
    }

    public static XDocument DecompressXmlRestoreComments(this JsonDocument source)
        {
        return DecompressXmlRestoreCommentsPrivate(source);
    }

    public static XDocument DecompressXmlRestoreComments(this IEnumerable<XElement> source)
        {
        return DecompressXmlRestoreCommentsPrivate(source);
    }

    private static XDocument DecompressXmlRestoreCommentsPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.Normalize(XmlExtensionRuntime.ToDocument(source), removeWhitespace: false, removeComments: true);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for DecompressXmlRestoreComments was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to DecompressXmlRestoreComments is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for DecompressXmlRestoreComments.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for DecompressXmlRestoreComments.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during DecompressXmlRestoreComments.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before DecompressXmlRestoreComments completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by DecompressXmlRestoreComments.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation DecompressXmlRestoreComments could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("DecompressXmlRestoreComments could not complete the requested XML operation.", exception);
        }
    }
}