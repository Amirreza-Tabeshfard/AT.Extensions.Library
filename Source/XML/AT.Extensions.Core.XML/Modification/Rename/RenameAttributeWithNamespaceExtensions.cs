using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Modification.Rename;

public static class RenameAttributeWithNamespaceExtensions
    {
    public static XDocument RenameAttributeWithNamespace(this XDocument source, string oldName, string newName, XNamespace xmlNamespace)
        {
        return RenameAttributeWithNamespacePrivate(source, oldName, newName, xmlNamespace);
    }

    public static XDocument RenameAttributeWithNamespace(this XElement source, string oldName, string newName, XNamespace xmlNamespace)
        {
        return RenameAttributeWithNamespacePrivate(source, oldName, newName, xmlNamespace);
    }

    public static XDocument RenameAttributeWithNamespace(this XNode source, string oldName, string newName, XNamespace xmlNamespace)
        {
        return RenameAttributeWithNamespacePrivate(source, oldName, newName, xmlNamespace);
    }

    public static XDocument RenameAttributeWithNamespace(this XContainer source, string oldName, string newName, XNamespace xmlNamespace)
        {
        return RenameAttributeWithNamespacePrivate(source, oldName, newName, xmlNamespace);
    }

    public static XDocument RenameAttributeWithNamespace(this XmlDocument source, string oldName, string newName, XNamespace xmlNamespace)
        {
        return RenameAttributeWithNamespacePrivate(source, oldName, newName, xmlNamespace);
    }

    public static XDocument RenameAttributeWithNamespace(this XmlElement source, string oldName, string newName, XNamespace xmlNamespace)
        {
        return RenameAttributeWithNamespacePrivate(source, oldName, newName, xmlNamespace);
    }

    public static XDocument RenameAttributeWithNamespace(this XmlNode source, string oldName, string newName, XNamespace xmlNamespace)
        {
        return RenameAttributeWithNamespacePrivate(source, oldName, newName, xmlNamespace);
    }

    public static XDocument RenameAttributeWithNamespace(this string source, string oldName, string newName, XNamespace xmlNamespace)
        {
        return RenameAttributeWithNamespacePrivate(source, oldName, newName, xmlNamespace);
    }

    public static XDocument RenameAttributeWithNamespace(this StringBuilder source, string oldName, string newName, XNamespace xmlNamespace)
        {
        return RenameAttributeWithNamespacePrivate(source, oldName, newName, xmlNamespace);
    }

    public static XDocument RenameAttributeWithNamespace(this char[] source, string oldName, string newName, XNamespace xmlNamespace)
        {
        return RenameAttributeWithNamespacePrivate(source, oldName, newName, xmlNamespace);
    }

    public static XDocument RenameAttributeWithNamespace(this byte[] source, string oldName, string newName, XNamespace xmlNamespace)
        {
        return RenameAttributeWithNamespacePrivate(source, oldName, newName, xmlNamespace);
    }

    public static XDocument RenameAttributeWithNamespace(this Stream source, string oldName, string newName, XNamespace xmlNamespace)
        {
        return RenameAttributeWithNamespacePrivate(source, oldName, newName, xmlNamespace);
    }

    public static XDocument RenameAttributeWithNamespace(this MemoryStream source, string oldName, string newName, XNamespace xmlNamespace)
        {
        return RenameAttributeWithNamespacePrivate(source, oldName, newName, xmlNamespace);
    }

    public static XDocument RenameAttributeWithNamespace(this TextReader source, string oldName, string newName, XNamespace xmlNamespace)
        {
        return RenameAttributeWithNamespacePrivate(source, oldName, newName, xmlNamespace);
    }

    public static XDocument RenameAttributeWithNamespace(this FileInfo source, string oldName, string newName, XNamespace xmlNamespace)
        {
        return RenameAttributeWithNamespacePrivate(source, oldName, newName, xmlNamespace);
    }

    public static XDocument RenameAttributeWithNamespace(this Uri source, string oldName, string newName, XNamespace xmlNamespace)
        {
        return RenameAttributeWithNamespacePrivate(source, oldName, newName, xmlNamespace);
    }

    public static XDocument RenameAttributeWithNamespace(this HttpResponseMessage source, string oldName, string newName, XNamespace xmlNamespace)
        {
        return RenameAttributeWithNamespacePrivate(source, oldName, newName, xmlNamespace);
    }

    public static XDocument RenameAttributeWithNamespace(this HttpContent source, string oldName, string newName, XNamespace xmlNamespace)
        {
        return RenameAttributeWithNamespacePrivate(source, oldName, newName, xmlNamespace);
    }

    public static XDocument RenameAttributeWithNamespace(this DirectoryInfo source, string oldName, string newName, XNamespace xmlNamespace)
        {
        return RenameAttributeWithNamespacePrivate(source, oldName, newName, xmlNamespace);
    }

    public static XDocument RenameAttributeWithNamespace(this JsonDocument source, string oldName, string newName, XNamespace xmlNamespace)
        {
        return RenameAttributeWithNamespacePrivate(source, oldName, newName, xmlNamespace);
    }

    public static XDocument RenameAttributeWithNamespace(this object source, string oldName, string newName, XNamespace xmlNamespace)
        {
        return RenameAttributeWithNamespacePrivate(source, oldName, newName, xmlNamespace);
    }

    private static XDocument RenameAttributeWithNamespacePrivate(object? __xmlSource, string oldName, string newName, XNamespace xmlNamespace)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XDocument;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            if (string.IsNullOrWhiteSpace(oldName)) throw new ArgumentException("Value cannot be null or whitespace.", nameof(oldName)); if (string.IsNullOrWhiteSpace(newName)) throw new ArgumentException("Value cannot be null or whitespace.", nameof(newName)); ArgumentNullException.ThrowIfNull(xmlNamespace); RenameAttributes(source.Root, oldName, newName, StringComparison.Ordinal, firstOnly: false, descendants: true, namespaceFilter: xmlNamespace); return source;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for RenameAttributeWithNamespace was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RenameAttributeWithNamespace is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RenameAttributeWithNamespace.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RenameAttributeWithNamespace.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RenameAttributeWithNamespace.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RenameAttributeWithNamespace completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RenameAttributeWithNamespace.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RenameAttributeWithNamespace could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RenameAttributeWithNamespace could not complete the requested XML operation.", exception);
        }
    }
}