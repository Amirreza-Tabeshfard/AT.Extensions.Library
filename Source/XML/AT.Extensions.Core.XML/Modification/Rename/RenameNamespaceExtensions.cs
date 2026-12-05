using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Modification.Rename;

public static class RenameNamespaceExtensions
    {
    public static XDocument RenameNamespace(this XDocument source, XNamespace newNamespace)
        {
        return RenameNamespacePrivate(source, newNamespace);
    }

    public static XDocument RenameNamespace(this XElement source, XNamespace newNamespace)
        {
        return RenameNamespacePrivate(source, newNamespace);
    }

    public static XDocument RenameNamespace(this XNode source, XNamespace newNamespace)
        {
        return RenameNamespacePrivate(source, newNamespace);
    }

    public static XDocument RenameNamespace(this XContainer source, XNamespace newNamespace)
        {
        return RenameNamespacePrivate(source, newNamespace);
    }

    public static XDocument RenameNamespace(this XmlDocument source, XNamespace newNamespace)
        {
        return RenameNamespacePrivate(source, newNamespace);
    }

    public static XDocument RenameNamespace(this XmlElement source, XNamespace newNamespace)
        {
        return RenameNamespacePrivate(source, newNamespace);
    }

    public static XDocument RenameNamespace(this XmlNode source, XNamespace newNamespace)
        {
        return RenameNamespacePrivate(source, newNamespace);
    }

    public static XDocument RenameNamespace(this string source, XNamespace newNamespace)
        {
        return RenameNamespacePrivate(source, newNamespace);
    }

    public static XDocument RenameNamespace(this StringBuilder source, XNamespace newNamespace)
        {
        return RenameNamespacePrivate(source, newNamespace);
    }

    public static XDocument RenameNamespace(this char[] source, XNamespace newNamespace)
        {
        return RenameNamespacePrivate(source, newNamespace);
    }

    public static XDocument RenameNamespace(this byte[] source, XNamespace newNamespace)
        {
        return RenameNamespacePrivate(source, newNamespace);
    }

    public static XDocument RenameNamespace(this Stream source, XNamespace newNamespace)
        {
        return RenameNamespacePrivate(source, newNamespace);
    }

    public static XDocument RenameNamespace(this MemoryStream source, XNamespace newNamespace)
        {
        return RenameNamespacePrivate(source, newNamespace);
    }

    public static XDocument RenameNamespace(this TextReader source, XNamespace newNamespace)
        {
        return RenameNamespacePrivate(source, newNamespace);
    }

    public static XDocument RenameNamespace(this FileInfo source, XNamespace newNamespace)
        {
        return RenameNamespacePrivate(source, newNamespace);
    }

    public static XDocument RenameNamespace(this Uri source, XNamespace newNamespace)
        {
        return RenameNamespacePrivate(source, newNamespace);
    }

    public static XDocument RenameNamespace(this HttpResponseMessage source, XNamespace newNamespace)
        {
        return RenameNamespacePrivate(source, newNamespace);
    }

    public static XDocument RenameNamespace(this HttpContent source, XNamespace newNamespace)
        {
        return RenameNamespacePrivate(source, newNamespace);
    }

    public static XDocument RenameNamespace(this DirectoryInfo source, XNamespace newNamespace)
        {
        return RenameNamespacePrivate(source, newNamespace);
    }

    public static XDocument RenameNamespace(this JsonDocument source, XNamespace newNamespace)
        {
        return RenameNamespacePrivate(source, newNamespace);
    }

    public static XDocument RenameNamespace(this object source, XNamespace newNamespace)
        {
        return RenameNamespacePrivate(source, newNamespace);
    }

    private static XDocument RenameNamespacePrivate(object? __xmlSource, XNamespace newNamespace)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XDocument;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            ArgumentNullException.ThrowIfNull(newNamespace); foreach (var element in XmlExtensionRuntime.AllElements(source).ToList()) element.Name = newNamespace + element.Name.LocalName; return source;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for RenameNamespace was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RenameNamespace is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RenameNamespace.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RenameNamespace.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RenameNamespace.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RenameNamespace completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RenameNamespace.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RenameNamespace could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RenameNamespace could not complete the requested XML operation.", exception);
        }
    }
}