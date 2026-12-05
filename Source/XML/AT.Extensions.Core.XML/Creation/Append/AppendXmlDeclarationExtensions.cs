using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Creation.Append;

public static class AppendXmlDeclarationExtensions
    {
    public static XDocument AppendXmlDeclaration(this XDocument source, string version = "1.0", string? encoding = "utf-8", string? standalone = null)
        {
        return AppendXmlDeclarationPrivate(source, version, encoding, standalone);
    }

    public static XDocument AppendXmlDeclaration(this XElement source, string version = "1.0", string? encoding = "utf-8", string? standalone = null)
        {
        return AppendXmlDeclarationPrivate(source, version, encoding, standalone);
    }

    public static XDocument AppendXmlDeclaration(this XNode source, string version = "1.0", string? encoding = "utf-8", string? standalone = null)
        {
        return AppendXmlDeclarationPrivate(source, version, encoding, standalone);
    }

    public static XDocument AppendXmlDeclaration(this XContainer source, string version = "1.0", string? encoding = "utf-8", string? standalone = null)
        {
        return AppendXmlDeclarationPrivate(source, version, encoding, standalone);
    }

    public static XDocument AppendXmlDeclaration(this XmlDocument source, string version = "1.0", string? encoding = "utf-8", string? standalone = null)
        {
        return AppendXmlDeclarationPrivate(source, version, encoding, standalone);
    }

    public static XDocument AppendXmlDeclaration(this XmlElement source, string version = "1.0", string? encoding = "utf-8", string? standalone = null)
        {
        return AppendXmlDeclarationPrivate(source, version, encoding, standalone);
    }

    public static XDocument AppendXmlDeclaration(this XmlNode source, string version = "1.0", string? encoding = "utf-8", string? standalone = null)
        {
        return AppendXmlDeclarationPrivate(source, version, encoding, standalone);
    }

    public static XDocument AppendXmlDeclaration(this string source, string version = "1.0", string? encoding = "utf-8", string? standalone = null)
        {
        return AppendXmlDeclarationPrivate(source, version, encoding, standalone);
    }

    public static XDocument AppendXmlDeclaration(this StringBuilder source, string version = "1.0", string? encoding = "utf-8", string? standalone = null)
        {
        return AppendXmlDeclarationPrivate(source, version, encoding, standalone);
    }

    public static XDocument AppendXmlDeclaration(this char[] source, string version = "1.0", string? encoding = "utf-8", string? standalone = null)
        {
        return AppendXmlDeclarationPrivate(source, version, encoding, standalone);
    }

    public static XDocument AppendXmlDeclaration(this byte[] source, string version = "1.0", string? encoding = "utf-8", string? standalone = null)
        {
        return AppendXmlDeclarationPrivate(source, version, encoding, standalone);
    }

    public static XDocument AppendXmlDeclaration(this Stream source, string version = "1.0", string? encoding = "utf-8", string? standalone = null)
        {
        return AppendXmlDeclarationPrivate(source, version, encoding, standalone);
    }

    public static XDocument AppendXmlDeclaration(this MemoryStream source, string version = "1.0", string? encoding = "utf-8", string? standalone = null)
        {
        return AppendXmlDeclarationPrivate(source, version, encoding, standalone);
    }

    public static XDocument AppendXmlDeclaration(this TextReader source, string version = "1.0", string? encoding = "utf-8", string? standalone = null)
        {
        return AppendXmlDeclarationPrivate(source, version, encoding, standalone);
    }

    public static XDocument AppendXmlDeclaration(this FileInfo source, string version = "1.0", string? encoding = "utf-8", string? standalone = null)
        {
        return AppendXmlDeclarationPrivate(source, version, encoding, standalone);
    }

    public static XDocument AppendXmlDeclaration(this Uri source, string version = "1.0", string? encoding = "utf-8", string? standalone = null)
        {
        return AppendXmlDeclarationPrivate(source, version, encoding, standalone);
    }

    public static XDocument AppendXmlDeclaration(this HttpResponseMessage source, string version = "1.0", string? encoding = "utf-8", string? standalone = null)
        {
        return AppendXmlDeclarationPrivate(source, version, encoding, standalone);
    }

    public static XDocument AppendXmlDeclaration(this HttpContent source, string version = "1.0", string? encoding = "utf-8", string? standalone = null)
        {
        return AppendXmlDeclarationPrivate(source, version, encoding, standalone);
    }

    public static XDocument AppendXmlDeclaration(this DirectoryInfo source, string version = "1.0", string? encoding = "utf-8", string? standalone = null)
        {
        return AppendXmlDeclarationPrivate(source, version, encoding, standalone);
    }

    public static XDocument AppendXmlDeclaration(this JsonDocument source, string version = "1.0", string? encoding = "utf-8", string? standalone = null)
        {
        return AppendXmlDeclarationPrivate(source, version, encoding, standalone);
    }

    public static XDocument AppendXmlDeclaration(this object source, string version = "1.0", string? encoding = "utf-8", string? standalone = null)
        {
        return AppendXmlDeclarationPrivate(source, version, encoding, standalone);
    }

    private static XDocument AppendXmlDeclarationPrivate(object? __xmlSource, string version, string? encoding, string? standalone)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XDocument;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            if (source.Declaration is not null) throw new InvalidOperationException("The document already has an XML declaration."); source.Declaration = new XDeclaration(version, encoding, standalone); return source;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for AppendXmlDeclaration was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to AppendXmlDeclaration is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for AppendXmlDeclaration.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for AppendXmlDeclaration.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during AppendXmlDeclaration.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before AppendXmlDeclaration completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by AppendXmlDeclaration.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation AppendXmlDeclaration could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("AppendXmlDeclaration could not complete the requested XML operation.", exception);
        }
    }
}