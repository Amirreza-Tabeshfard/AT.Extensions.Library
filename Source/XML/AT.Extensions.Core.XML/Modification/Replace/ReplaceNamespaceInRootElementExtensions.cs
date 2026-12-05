using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Modification.Replace;

public static class ReplaceNamespaceInRootElementExtensions
    {
    public static XDocument ReplaceNamespaceInRootElement(this XDocument source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInRootElementPrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInRootElement(this XElement source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInRootElementPrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInRootElement(this XNode source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInRootElementPrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInRootElement(this XContainer source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInRootElementPrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInRootElement(this XmlDocument source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInRootElementPrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInRootElement(this XmlElement source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInRootElementPrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInRootElement(this XmlNode source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInRootElementPrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInRootElement(this string source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInRootElementPrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInRootElement(this StringBuilder source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInRootElementPrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInRootElement(this char[] source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInRootElementPrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInRootElement(this byte[] source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInRootElementPrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInRootElement(this Stream source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInRootElementPrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInRootElement(this MemoryStream source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInRootElementPrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInRootElement(this TextReader source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInRootElementPrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInRootElement(this FileInfo source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInRootElementPrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInRootElement(this Uri source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInRootElementPrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInRootElement(this HttpResponseMessage source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInRootElementPrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInRootElement(this HttpContent source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInRootElementPrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInRootElement(this DirectoryInfo source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInRootElementPrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInRootElement(this JsonDocument source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInRootElementPrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInRootElement(this object source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInRootElementPrivate(source, newNamespace);
    }

    private static XDocument ReplaceNamespaceInRootElementPrivate(object? __xmlSource, XNamespace newNamespace)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XDocument;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            ArgumentNullException.ThrowIfNull(newNamespace);
            if (source.Root is not null) source.Root.Name = newNamespace + source.Root.Name.LocalName;
            return source;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ReplaceNamespaceInRootElement was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ReplaceNamespaceInRootElement is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ReplaceNamespaceInRootElement.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ReplaceNamespaceInRootElement.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ReplaceNamespaceInRootElement.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ReplaceNamespaceInRootElement completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ReplaceNamespaceInRootElement.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ReplaceNamespaceInRootElement could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ReplaceNamespaceInRootElement could not complete the requested XML operation.", exception);
        }
    }
}