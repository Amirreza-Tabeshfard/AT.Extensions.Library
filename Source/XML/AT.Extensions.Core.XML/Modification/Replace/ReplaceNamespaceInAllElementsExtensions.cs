using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Modification.Replace;

public static class ReplaceNamespaceInAllElementsExtensions
    {
    public static XDocument ReplaceNamespaceInAllElements(this XDocument source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInAllElementsPrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInAllElements(this XElement source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInAllElementsPrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInAllElements(this XNode source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInAllElementsPrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInAllElements(this XContainer source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInAllElementsPrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInAllElements(this XmlDocument source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInAllElementsPrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInAllElements(this XmlElement source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInAllElementsPrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInAllElements(this XmlNode source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInAllElementsPrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInAllElements(this string source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInAllElementsPrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInAllElements(this StringBuilder source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInAllElementsPrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInAllElements(this char[] source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInAllElementsPrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInAllElements(this byte[] source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInAllElementsPrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInAllElements(this Stream source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInAllElementsPrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInAllElements(this MemoryStream source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInAllElementsPrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInAllElements(this TextReader source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInAllElementsPrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInAllElements(this FileInfo source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInAllElementsPrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInAllElements(this Uri source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInAllElementsPrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInAllElements(this HttpResponseMessage source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInAllElementsPrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInAllElements(this HttpContent source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInAllElementsPrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInAllElements(this DirectoryInfo source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInAllElementsPrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInAllElements(this JsonDocument source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInAllElementsPrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInAllElements(this object source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInAllElementsPrivate(source, newNamespace);
    }

    private static XDocument ReplaceNamespaceInAllElementsPrivate(object? __xmlSource, XNamespace newNamespace)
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
            throw new InvalidOperationException("A required argument for ReplaceNamespaceInAllElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ReplaceNamespaceInAllElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ReplaceNamespaceInAllElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ReplaceNamespaceInAllElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ReplaceNamespaceInAllElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ReplaceNamespaceInAllElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ReplaceNamespaceInAllElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ReplaceNamespaceInAllElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ReplaceNamespaceInAllElements could not complete the requested XML operation.", exception);
        }
    }
}