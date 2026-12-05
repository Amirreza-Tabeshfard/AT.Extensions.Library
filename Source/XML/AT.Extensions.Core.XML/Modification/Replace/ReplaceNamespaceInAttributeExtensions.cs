using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Modification.Replace;

public static class ReplaceNamespaceInAttributeExtensions
    {
    public static XDocument ReplaceNamespaceInAttribute(this XDocument source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInAttributePrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInAttribute(this XElement source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInAttributePrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInAttribute(this XNode source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInAttributePrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInAttribute(this XContainer source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInAttributePrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInAttribute(this XmlDocument source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInAttributePrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInAttribute(this XmlElement source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInAttributePrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInAttribute(this XmlNode source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInAttributePrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInAttribute(this string source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInAttributePrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInAttribute(this StringBuilder source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInAttributePrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInAttribute(this char[] source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInAttributePrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInAttribute(this byte[] source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInAttributePrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInAttribute(this Stream source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInAttributePrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInAttribute(this MemoryStream source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInAttributePrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInAttribute(this TextReader source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInAttributePrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInAttribute(this FileInfo source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInAttributePrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInAttribute(this Uri source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInAttributePrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInAttribute(this HttpResponseMessage source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInAttributePrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInAttribute(this HttpContent source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInAttributePrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInAttribute(this DirectoryInfo source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInAttributePrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInAttribute(this JsonDocument source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInAttributePrivate(source, newNamespace);
    }

    public static XDocument ReplaceNamespaceInAttribute(this object source, XNamespace newNamespace)
        {
        return ReplaceNamespaceInAttributePrivate(source, newNamespace);
    }

    private static XDocument ReplaceNamespaceInAttributePrivate(object? __xmlSource, XNamespace newNamespace)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XDocument;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            ArgumentNullException.ThrowIfNull(newNamespace);
            var attributes = source.Descendants().Attributes().Where(__LocalFunction0).ToList();
            foreach (var attribute in attributes)
                    {
                var owner = attribute.Parent;
                var value = attribute.Value;
                var name = newNamespace + attribute.Name.LocalName;
                attribute.Remove();
            owner?.SetAttributeValue(name, value);
            }
            return source;

            Boolean __LocalFunction0(XAttribute a)
                {
            return !a.IsNamespaceDeclaration;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ReplaceNamespaceInAttribute was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ReplaceNamespaceInAttribute is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ReplaceNamespaceInAttribute.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ReplaceNamespaceInAttribute.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ReplaceNamespaceInAttribute.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ReplaceNamespaceInAttribute completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ReplaceNamespaceInAttribute.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ReplaceNamespaceInAttribute could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ReplaceNamespaceInAttribute could not complete the requested XML operation.", exception);
        }
    }
}