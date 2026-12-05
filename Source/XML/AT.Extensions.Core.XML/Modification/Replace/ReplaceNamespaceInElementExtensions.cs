using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Modification.Replace;

public static class ReplaceNamespaceInElementExtensions
    {
    public static XDocument ReplaceNamespaceInElement(this XDocument source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInElementPrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInElement(this XElement source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInElementPrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInElement(this XNode source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInElementPrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInElement(this XContainer source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInElementPrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInElement(this XmlDocument source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInElementPrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInElement(this XmlElement source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInElementPrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInElement(this XmlNode source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInElementPrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInElement(this string source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInElementPrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInElement(this StringBuilder source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInElementPrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInElement(this char[] source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInElementPrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInElement(this byte[] source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInElementPrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInElement(this Stream source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInElementPrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInElement(this MemoryStream source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInElementPrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInElement(this TextReader source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInElementPrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInElement(this FileInfo source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInElementPrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInElement(this Uri source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInElementPrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInElement(this HttpResponseMessage source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInElementPrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInElement(this HttpContent source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInElementPrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInElement(this DirectoryInfo source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInElementPrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInElement(this JsonDocument source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInElementPrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInElement(this object source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInElementPrivate(source, newNamespace);
    }

    private static XDocument ReplaceNamespaceInElementPrivate(object? __xmlSource, XNamespace newNamespace)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XDocument;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            ArgumentNullException.ThrowIfNull(newNamespace);
            foreach (var element in source.Descendants().ToList()) element.Name = newNamespace + element.Name.LocalName;
            return source;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ReplaceNamespaceInElement was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ReplaceNamespaceInElement is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ReplaceNamespaceInElement.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ReplaceNamespaceInElement.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ReplaceNamespaceInElement.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ReplaceNamespaceInElement completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ReplaceNamespaceInElement.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ReplaceNamespaceInElement could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ReplaceNamespaceInElement could not complete the requested XML operation.", exception);
        }
    }
}