using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Deletion;

public static class RemoveElementsByNamespaceExtensions
    {
    public static XDocument RemoveElementsByNamespace(this XDocument source, XNamespace xmlNamespace)
        {
        return RemoveElementsByNamespacePrivate(source, xmlNamespace);
    }

    public static XDocument RemoveElementsByNamespace(this XElement source, XNamespace xmlNamespace)
        {
        return RemoveElementsByNamespacePrivate(source, xmlNamespace);
    }

    public static XDocument RemoveElementsByNamespace(this XNode source, XNamespace xmlNamespace)
        {
        return RemoveElementsByNamespacePrivate(source, xmlNamespace);
    }

    public static XDocument RemoveElementsByNamespace(this XContainer source, XNamespace xmlNamespace)
        {
        return RemoveElementsByNamespacePrivate(source, xmlNamespace);
    }

    public static XDocument RemoveElementsByNamespace(this XmlDocument source, XNamespace xmlNamespace)
        {
        return RemoveElementsByNamespacePrivate(source, xmlNamespace);
    }

    public static XDocument RemoveElementsByNamespace(this XmlElement source, XNamespace xmlNamespace)
        {
        return RemoveElementsByNamespacePrivate(source, xmlNamespace);
    }

    public static XDocument RemoveElementsByNamespace(this XmlNode source, XNamespace xmlNamespace)
        {
        return RemoveElementsByNamespacePrivate(source, xmlNamespace);
    }

    public static XDocument RemoveElementsByNamespace(this string source, XNamespace xmlNamespace)
        {
        return RemoveElementsByNamespacePrivate(source, xmlNamespace);
    }

    public static XDocument RemoveElementsByNamespace(this StringBuilder source, XNamespace xmlNamespace)
        {
        return RemoveElementsByNamespacePrivate(source, xmlNamespace);
    }

    public static XDocument RemoveElementsByNamespace(this char[] source, XNamespace xmlNamespace)
        {
        return RemoveElementsByNamespacePrivate(source, xmlNamespace);
    }

    public static XDocument RemoveElementsByNamespace(this byte[] source, XNamespace xmlNamespace)
        {
        return RemoveElementsByNamespacePrivate(source, xmlNamespace);
    }

    public static XDocument RemoveElementsByNamespace(this Stream source, XNamespace xmlNamespace)
        {
        return RemoveElementsByNamespacePrivate(source, xmlNamespace);
    }

    public static XDocument RemoveElementsByNamespace(this MemoryStream source, XNamespace xmlNamespace)
        {
        return RemoveElementsByNamespacePrivate(source, xmlNamespace);
    }

    public static XDocument RemoveElementsByNamespace(this TextReader source, XNamespace xmlNamespace)
        {
        return RemoveElementsByNamespacePrivate(source, xmlNamespace);
    }

    public static XDocument RemoveElementsByNamespace(this FileInfo source, XNamespace xmlNamespace)
        {
        return RemoveElementsByNamespacePrivate(source, xmlNamespace);
    }

    public static XDocument RemoveElementsByNamespace(this Uri source, XNamespace xmlNamespace)
        {
        return RemoveElementsByNamespacePrivate(source, xmlNamespace);
    }

    public static XDocument RemoveElementsByNamespace(this HttpResponseMessage source, XNamespace xmlNamespace)
        {
        return RemoveElementsByNamespacePrivate(source, xmlNamespace);
    }

    public static XDocument RemoveElementsByNamespace(this HttpContent source, XNamespace xmlNamespace)
        {
        return RemoveElementsByNamespacePrivate(source, xmlNamespace);
    }

    public static XDocument RemoveElementsByNamespace(this DirectoryInfo source, XNamespace xmlNamespace)
        {
        return RemoveElementsByNamespacePrivate(source, xmlNamespace);
    }

    public static XDocument RemoveElementsByNamespace(this JsonDocument source, XNamespace xmlNamespace)
        {
        return RemoveElementsByNamespacePrivate(source, xmlNamespace);
    }

    public static XDocument RemoveElementsByNamespace(this object source, XNamespace xmlNamespace)
        {
        return RemoveElementsByNamespacePrivate(source, xmlNamespace);
    }

    private static XDocument RemoveElementsByNamespacePrivate(object? __xmlSource, XNamespace xmlNamespace)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XDocument;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            foreach (var element in source.Descendants().Where(__LocalFunction0).ToList()) element.Remove();
            return source;

            Boolean __LocalFunction0(XElement e)
                {
            return e.Name.Namespace == xmlNamespace;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for RemoveElementsByNamespace was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RemoveElementsByNamespace is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RemoveElementsByNamespace.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RemoveElementsByNamespace.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RemoveElementsByNamespace.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RemoveElementsByNamespace completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RemoveElementsByNamespace.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RemoveElementsByNamespace could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RemoveElementsByNamespace could not complete the requested XML operation.", exception);
        }
    }
}