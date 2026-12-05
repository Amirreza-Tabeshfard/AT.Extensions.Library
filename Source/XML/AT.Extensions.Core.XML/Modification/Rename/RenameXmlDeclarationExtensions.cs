using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Modification.Rename;

public static class RenameXmlDeclarationExtensions
    {
    public static XDocument RenameXmlDeclaration(this XDocument source, string oldEncoding, string newEncoding)
        {
        return RenameXmlDeclarationPrivate(source, oldEncoding, newEncoding);
    }

    public static XDocument RenameXmlDeclaration(this XElement source, string oldEncoding, string newEncoding)
        {
        return RenameXmlDeclarationPrivate(source, oldEncoding, newEncoding);
    }

    public static XDocument RenameXmlDeclaration(this XNode source, string oldEncoding, string newEncoding)
        {
        return RenameXmlDeclarationPrivate(source, oldEncoding, newEncoding);
    }

    public static XDocument RenameXmlDeclaration(this XContainer source, string oldEncoding, string newEncoding)
        {
        return RenameXmlDeclarationPrivate(source, oldEncoding, newEncoding);
    }

    public static XDocument RenameXmlDeclaration(this XmlDocument source, string oldEncoding, string newEncoding)
        {
        return RenameXmlDeclarationPrivate(source, oldEncoding, newEncoding);
    }

    public static XDocument RenameXmlDeclaration(this XmlElement source, string oldEncoding, string newEncoding)
        {
        return RenameXmlDeclarationPrivate(source, oldEncoding, newEncoding);
    }

    public static XDocument RenameXmlDeclaration(this XmlNode source, string oldEncoding, string newEncoding)
        {
        return RenameXmlDeclarationPrivate(source, oldEncoding, newEncoding);
    }

    public static XDocument RenameXmlDeclaration(this string source, string oldEncoding, string newEncoding)
        {
        return RenameXmlDeclarationPrivate(source, oldEncoding, newEncoding);
    }

    public static XDocument RenameXmlDeclaration(this StringBuilder source, string oldEncoding, string newEncoding)
        {
        return RenameXmlDeclarationPrivate(source, oldEncoding, newEncoding);
    }

    public static XDocument RenameXmlDeclaration(this char[] source, string oldEncoding, string newEncoding)
        {
        return RenameXmlDeclarationPrivate(source, oldEncoding, newEncoding);
    }

    public static XDocument RenameXmlDeclaration(this byte[] source, string oldEncoding, string newEncoding)
        {
        return RenameXmlDeclarationPrivate(source, oldEncoding, newEncoding);
    }

    public static XDocument RenameXmlDeclaration(this Stream source, string oldEncoding, string newEncoding)
        {
        return RenameXmlDeclarationPrivate(source, oldEncoding, newEncoding);
    }

    public static XDocument RenameXmlDeclaration(this MemoryStream source, string oldEncoding, string newEncoding)
        {
        return RenameXmlDeclarationPrivate(source, oldEncoding, newEncoding);
    }

    public static XDocument RenameXmlDeclaration(this TextReader source, string oldEncoding, string newEncoding)
        {
        return RenameXmlDeclarationPrivate(source, oldEncoding, newEncoding);
    }

    public static XDocument RenameXmlDeclaration(this FileInfo source, string oldEncoding, string newEncoding)
        {
        return RenameXmlDeclarationPrivate(source, oldEncoding, newEncoding);
    }

    public static XDocument RenameXmlDeclaration(this Uri source, string oldEncoding, string newEncoding)
        {
        return RenameXmlDeclarationPrivate(source, oldEncoding, newEncoding);
    }

    public static XDocument RenameXmlDeclaration(this HttpResponseMessage source, string oldEncoding, string newEncoding)
        {
        return RenameXmlDeclarationPrivate(source, oldEncoding, newEncoding);
    }

    public static XDocument RenameXmlDeclaration(this HttpContent source, string oldEncoding, string newEncoding)
        {
        return RenameXmlDeclarationPrivate(source, oldEncoding, newEncoding);
    }

    public static XDocument RenameXmlDeclaration(this DirectoryInfo source, string oldEncoding, string newEncoding)
        {
        return RenameXmlDeclarationPrivate(source, oldEncoding, newEncoding);
    }

    public static XDocument RenameXmlDeclaration(this JsonDocument source, string oldEncoding, string newEncoding)
        {
        return RenameXmlDeclarationPrivate(source, oldEncoding, newEncoding);
    }

    public static XDocument RenameXmlDeclaration(this object source, string oldEncoding, string newEncoding)
        {
        return RenameXmlDeclarationPrivate(source, oldEncoding, newEncoding);
    }

    private static XDocument RenameXmlDeclarationPrivate(object? __xmlSource, string oldEncoding, string newEncoding)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XDocument;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            if (string.IsNullOrWhiteSpace(oldEncoding)) throw new ArgumentException("Value cannot be null or whitespace.", nameof(oldEncoding)); if (string.IsNullOrWhiteSpace(newEncoding)) throw new ArgumentException("Value cannot be null or whitespace.", nameof(newEncoding)); if (source.Declaration is { } declaration && string.Equals(declaration.Encoding, oldEncoding, StringComparison.OrdinalIgnoreCase)) source.Declaration = new XDeclaration(declaration.Version, newEncoding, declaration.Standalone); return source;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for RenameXmlDeclaration was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RenameXmlDeclaration is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RenameXmlDeclaration.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RenameXmlDeclaration.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RenameXmlDeclaration.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RenameXmlDeclaration completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RenameXmlDeclaration.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RenameXmlDeclaration could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RenameXmlDeclaration could not complete the requested XML operation.", exception);
        }
    }
}