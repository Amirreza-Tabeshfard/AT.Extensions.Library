using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Creation.Append;

public static class AppendDoctypeExtensions
{
    public static XDocument AppendDoctype(this XDocument source, string name)
    {
        return AppendDoctypePrivate(source, name);
    }

    public static XDocument AppendDoctype(this XElement source, string name)
    {
        return AppendDoctypePrivate(source, name);
    }

    public static XDocument AppendDoctype(this XNode source, string name)
    {
        return AppendDoctypePrivate(source, name);
    }

    public static XDocument AppendDoctype(this XContainer source, string name)
    {
        return AppendDoctypePrivate(source, name);
    }

    public static XDocument AppendDoctype(this XmlDocument source, string name)
    {
        return AppendDoctypePrivate(source, name);
    }

    public static XDocument AppendDoctype(this XmlElement source, string name)
    {
        return AppendDoctypePrivate(source, name);
    }

    public static XDocument AppendDoctype(this XmlNode source, string name)
    {
        return AppendDoctypePrivate(source, name);
    }

    public static XDocument AppendDoctype(this string source, string name)
    {
        return AppendDoctypePrivate(source, name);
    }

    public static XDocument AppendDoctype(this StringBuilder source, string name)
    {
        return AppendDoctypePrivate(source, name);
    }

    public static XDocument AppendDoctype(this char[] source, string name)
    {
        return AppendDoctypePrivate(source, name);
    }

    public static XDocument AppendDoctype(this byte[] source, string name)
    {
        return AppendDoctypePrivate(source, name);
    }

    public static XDocument AppendDoctype(this Stream source, string name)
    {
        return AppendDoctypePrivate(source, name);
    }

    public static XDocument AppendDoctype(this MemoryStream source, string name)
    {
        return AppendDoctypePrivate(source, name);
    }

    public static XDocument AppendDoctype(this TextReader source, string name)
    {
        return AppendDoctypePrivate(source, name);
    }

    public static XDocument AppendDoctype(this FileInfo source, string name)
    {
        return AppendDoctypePrivate(source, name);
    }

    public static XDocument AppendDoctype(this Uri source, string name)
    {
        return AppendDoctypePrivate(source, name);
    }

    public static XDocument AppendDoctype(this HttpResponseMessage source, string name)
    {
        return AppendDoctypePrivate(source, name);
    }

    public static XDocument AppendDoctype(this HttpContent source, string name)
    {
        return AppendDoctypePrivate(source, name);
    }

    public static XDocument AppendDoctype(this DirectoryInfo source, string name)
    {
        return AppendDoctypePrivate(source, name);
    }

    public static XDocument AppendDoctype(this JsonDocument source, string name)
    {
        return AppendDoctypePrivate(source, name);
    }

    public static XDocument AppendDoctype(this object source, string name)
    {
        return AppendDoctypePrivate(source, name);
    }

    private static XDocument AppendDoctypePrivate(object? __xmlSource, string name)
    {
        try
        {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XDocument;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("A non-empty value is required.", nameof(name)); if (source.DocumentType is not null) throw new InvalidOperationException("The document already contains a document type declaration."); source.AddFirst(new XDocumentType(name, null, null, null)); return source;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
        {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
        {
            throw new InvalidOperationException("A required argument for AppendDoctype was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
        {
            throw new InvalidOperationException("An argument supplied to AppendDoctype is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
        {
            throw new InvalidOperationException("The XML structure or syntax is invalid for AppendDoctype.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
        {
            throw new InvalidOperationException("The input format is not valid for AppendDoctype.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during AppendDoctype.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
        {
            throw new InvalidOperationException("A stream or reader was disposed before AppendDoctype completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
        {
            throw new InvalidOperationException("The supplied input type is not supported by AppendDoctype.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
        {
            throw new InvalidOperationException("The XML operation AppendDoctype could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
        {
            throw new InvalidOperationException("AppendDoctype could not complete the requested XML operation.", exception);
        }
    }
}