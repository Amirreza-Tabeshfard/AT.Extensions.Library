using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Modification.Rename;

public static class RenameChildWithNamespaceExtensions
    {
    public static XDocument RenameChildWithNamespace(this XDocument source, XNamespace newNamespace)
        {
        return RenameChildWithNamespacePrivate(source, newNamespace);
    }

    public static XDocument RenameChildWithNamespace(this XElement source, XNamespace newNamespace)
        {
        return RenameChildWithNamespacePrivate(source, newNamespace);
    }

    public static XDocument RenameChildWithNamespace(this XNode source, XNamespace newNamespace)
        {
        return RenameChildWithNamespacePrivate(source, newNamespace);
    }

    public static XDocument RenameChildWithNamespace(this XContainer source, XNamespace newNamespace)
        {
        return RenameChildWithNamespacePrivate(source, newNamespace);
    }

    public static XDocument RenameChildWithNamespace(this XmlDocument source, XNamespace newNamespace)
        {
        return RenameChildWithNamespacePrivate(source, newNamespace);
    }

    public static XDocument RenameChildWithNamespace(this XmlElement source, XNamespace newNamespace)
        {
        return RenameChildWithNamespacePrivate(source, newNamespace);
    }

    public static XDocument RenameChildWithNamespace(this XmlNode source, XNamespace newNamespace)
        {
        return RenameChildWithNamespacePrivate(source, newNamespace);
    }

    public static XDocument RenameChildWithNamespace(this string source, XNamespace newNamespace)
        {
        return RenameChildWithNamespacePrivate(source, newNamespace);
    }

    public static XDocument RenameChildWithNamespace(this StringBuilder source, XNamespace newNamespace)
        {
        return RenameChildWithNamespacePrivate(source, newNamespace);
    }

    public static XDocument RenameChildWithNamespace(this char[] source, XNamespace newNamespace)
        {
        return RenameChildWithNamespacePrivate(source, newNamespace);
    }

    public static XDocument RenameChildWithNamespace(this byte[] source, XNamespace newNamespace)
        {
        return RenameChildWithNamespacePrivate(source, newNamespace);
    }

    public static XDocument RenameChildWithNamespace(this Stream source, XNamespace newNamespace)
        {
        return RenameChildWithNamespacePrivate(source, newNamespace);
    }

    public static XDocument RenameChildWithNamespace(this MemoryStream source, XNamespace newNamespace)
        {
        return RenameChildWithNamespacePrivate(source, newNamespace);
    }

    public static XDocument RenameChildWithNamespace(this TextReader source, XNamespace newNamespace)
        {
        return RenameChildWithNamespacePrivate(source, newNamespace);
    }

    public static XDocument RenameChildWithNamespace(this FileInfo source, XNamespace newNamespace)
        {
        return RenameChildWithNamespacePrivate(source, newNamespace);
    }

    public static XDocument RenameChildWithNamespace(this Uri source, XNamespace newNamespace)
        {
        return RenameChildWithNamespacePrivate(source, newNamespace);
    }

    public static XDocument RenameChildWithNamespace(this HttpResponseMessage source, XNamespace newNamespace)
        {
        return RenameChildWithNamespacePrivate(source, newNamespace);
    }

    public static XDocument RenameChildWithNamespace(this HttpContent source, XNamespace newNamespace)
        {
        return RenameChildWithNamespacePrivate(source, newNamespace);
    }

    public static XDocument RenameChildWithNamespace(this DirectoryInfo source, XNamespace newNamespace)
        {
        return RenameChildWithNamespacePrivate(source, newNamespace);
    }

    public static XDocument RenameChildWithNamespace(this JsonDocument source, XNamespace newNamespace)
        {
        return RenameChildWithNamespacePrivate(source, newNamespace);
    }

    public static XDocument RenameChildWithNamespace(this object source, XNamespace newNamespace)
        {
        return RenameChildWithNamespacePrivate(source, newNamespace);
    }

    private static XDocument RenameChildWithNamespacePrivate(object? __xmlSource, XNamespace newNamespace)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XDocument;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            ArgumentNullException.ThrowIfNull(newNamespace); foreach (var element in source.Root?.Elements().ToList() ?? new List<XElement>()) element.Name = newNamespace + element.Name.LocalName; return source;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for RenameChildWithNamespace was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RenameChildWithNamespace is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RenameChildWithNamespace.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RenameChildWithNamespace.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RenameChildWithNamespace.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RenameChildWithNamespace completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RenameChildWithNamespace.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RenameChildWithNamespace could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RenameChildWithNamespace could not complete the requested XML operation.", exception);
        }
    }
}