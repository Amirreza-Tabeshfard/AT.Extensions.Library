using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Modification.Rename;

public static class RenameRootWithNamespaceExtensions
    {
    public static XDocument RenameRootWithNamespace(this XDocument source, XNamespace newNamespace)
        {
        return RenameRootWithNamespacePrivate(source, newNamespace);
    }

    public static XDocument RenameRootWithNamespace(this XElement source, XNamespace newNamespace)
        {
        return RenameRootWithNamespacePrivate(source, newNamespace);
    }

    public static XDocument RenameRootWithNamespace(this XNode source, XNamespace newNamespace)
        {
        return RenameRootWithNamespacePrivate(source, newNamespace);
    }

    public static XDocument RenameRootWithNamespace(this XContainer source, XNamespace newNamespace)
        {
        return RenameRootWithNamespacePrivate(source, newNamespace);
    }

    public static XDocument RenameRootWithNamespace(this XmlDocument source, XNamespace newNamespace)
        {
        return RenameRootWithNamespacePrivate(source, newNamespace);
    }

    public static XDocument RenameRootWithNamespace(this XmlElement source, XNamespace newNamespace)
        {
        return RenameRootWithNamespacePrivate(source, newNamespace);
    }

    public static XDocument RenameRootWithNamespace(this XmlNode source, XNamespace newNamespace)
        {
        return RenameRootWithNamespacePrivate(source, newNamespace);
    }

    public static XDocument RenameRootWithNamespace(this string source, XNamespace newNamespace)
        {
        return RenameRootWithNamespacePrivate(source, newNamespace);
    }

    public static XDocument RenameRootWithNamespace(this StringBuilder source, XNamespace newNamespace)
        {
        return RenameRootWithNamespacePrivate(source, newNamespace);
    }

    public static XDocument RenameRootWithNamespace(this char[] source, XNamespace newNamespace)
        {
        return RenameRootWithNamespacePrivate(source, newNamespace);
    }

    public static XDocument RenameRootWithNamespace(this byte[] source, XNamespace newNamespace)
        {
        return RenameRootWithNamespacePrivate(source, newNamespace);
    }

    public static XDocument RenameRootWithNamespace(this Stream source, XNamespace newNamespace)
        {
        return RenameRootWithNamespacePrivate(source, newNamespace);
    }

    public static XDocument RenameRootWithNamespace(this MemoryStream source, XNamespace newNamespace)
        {
        return RenameRootWithNamespacePrivate(source, newNamespace);
    }

    public static XDocument RenameRootWithNamespace(this TextReader source, XNamespace newNamespace)
        {
        return RenameRootWithNamespacePrivate(source, newNamespace);
    }

    public static XDocument RenameRootWithNamespace(this FileInfo source, XNamespace newNamespace)
        {
        return RenameRootWithNamespacePrivate(source, newNamespace);
    }

    public static XDocument RenameRootWithNamespace(this Uri source, XNamespace newNamespace)
        {
        return RenameRootWithNamespacePrivate(source, newNamespace);
    }

    public static XDocument RenameRootWithNamespace(this HttpResponseMessage source, XNamespace newNamespace)
        {
        return RenameRootWithNamespacePrivate(source, newNamespace);
    }

    public static XDocument RenameRootWithNamespace(this HttpContent source, XNamespace newNamespace)
        {
        return RenameRootWithNamespacePrivate(source, newNamespace);
    }

    public static XDocument RenameRootWithNamespace(this DirectoryInfo source, XNamespace newNamespace)
        {
        return RenameRootWithNamespacePrivate(source, newNamespace);
    }

    public static XDocument RenameRootWithNamespace(this JsonDocument source, XNamespace newNamespace)
        {
        return RenameRootWithNamespacePrivate(source, newNamespace);
    }

    public static XDocument RenameRootWithNamespace(this object source, XNamespace newNamespace)
        {
        return RenameRootWithNamespacePrivate(source, newNamespace);
    }

    private static XDocument RenameRootWithNamespacePrivate(object? __xmlSource, XNamespace newNamespace)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XDocument;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            ArgumentNullException.ThrowIfNull(newNamespace); if (source.Root is { } root) root.Name = newNamespace + root.Name.LocalName; return source;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for RenameRootWithNamespace was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RenameRootWithNamespace is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RenameRootWithNamespace.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RenameRootWithNamespace.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RenameRootWithNamespace.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RenameRootWithNamespace completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RenameRootWithNamespace.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RenameRootWithNamespace could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RenameRootWithNamespace could not complete the requested XML operation.", exception);
        }
    }
}