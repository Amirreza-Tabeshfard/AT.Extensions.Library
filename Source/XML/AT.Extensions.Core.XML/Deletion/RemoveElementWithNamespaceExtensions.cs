using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Deletion;

public static class RemoveElementWithNamespaceExtensions
    {
    public static XDocument RemoveElementWithNamespace(this XDocument source, XNamespace xmlNamespace)
        {
        return RemoveElementWithNamespacePrivate(source, xmlNamespace);
    }

    public static XDocument RemoveElementWithNamespace(this XElement source, XNamespace xmlNamespace)
        {
        return RemoveElementWithNamespacePrivate(source, xmlNamespace);
    }

    public static XDocument RemoveElementWithNamespace(this XNode source, XNamespace xmlNamespace)
        {
        return RemoveElementWithNamespacePrivate(source, xmlNamespace);
    }

    public static XDocument RemoveElementWithNamespace(this XContainer source, XNamespace xmlNamespace)
        {
        return RemoveElementWithNamespacePrivate(source, xmlNamespace);
    }

    public static XDocument RemoveElementWithNamespace(this XmlDocument source, XNamespace xmlNamespace)
        {
        return RemoveElementWithNamespacePrivate(source, xmlNamespace);
    }

    public static XDocument RemoveElementWithNamespace(this XmlElement source, XNamespace xmlNamespace)
        {
        return RemoveElementWithNamespacePrivate(source, xmlNamespace);
    }

    public static XDocument RemoveElementWithNamespace(this XmlNode source, XNamespace xmlNamespace)
        {
        return RemoveElementWithNamespacePrivate(source, xmlNamespace);
    }

    public static XDocument RemoveElementWithNamespace(this string source, XNamespace xmlNamespace)
        {
        return RemoveElementWithNamespacePrivate(source, xmlNamespace);
    }

    public static XDocument RemoveElementWithNamespace(this StringBuilder source, XNamespace xmlNamespace)
        {
        return RemoveElementWithNamespacePrivate(source, xmlNamespace);
    }

    public static XDocument RemoveElementWithNamespace(this char[] source, XNamespace xmlNamespace)
        {
        return RemoveElementWithNamespacePrivate(source, xmlNamespace);
    }

    public static XDocument RemoveElementWithNamespace(this byte[] source, XNamespace xmlNamespace)
        {
        return RemoveElementWithNamespacePrivate(source, xmlNamespace);
    }

    public static XDocument RemoveElementWithNamespace(this Stream source, XNamespace xmlNamespace)
        {
        return RemoveElementWithNamespacePrivate(source, xmlNamespace);
    }

    public static XDocument RemoveElementWithNamespace(this MemoryStream source, XNamespace xmlNamespace)
        {
        return RemoveElementWithNamespacePrivate(source, xmlNamespace);
    }

    public static XDocument RemoveElementWithNamespace(this TextReader source, XNamespace xmlNamespace)
        {
        return RemoveElementWithNamespacePrivate(source, xmlNamespace);
    }

    public static XDocument RemoveElementWithNamespace(this FileInfo source, XNamespace xmlNamespace)
        {
        return RemoveElementWithNamespacePrivate(source, xmlNamespace);
    }

    public static XDocument RemoveElementWithNamespace(this Uri source, XNamespace xmlNamespace)
        {
        return RemoveElementWithNamespacePrivate(source, xmlNamespace);
    }

    public static XDocument RemoveElementWithNamespace(this HttpResponseMessage source, XNamespace xmlNamespace)
        {
        return RemoveElementWithNamespacePrivate(source, xmlNamespace);
    }

    public static XDocument RemoveElementWithNamespace(this HttpContent source, XNamespace xmlNamespace)
        {
        return RemoveElementWithNamespacePrivate(source, xmlNamespace);
    }

    public static XDocument RemoveElementWithNamespace(this DirectoryInfo source, XNamespace xmlNamespace)
        {
        return RemoveElementWithNamespacePrivate(source, xmlNamespace);
    }

    public static XDocument RemoveElementWithNamespace(this JsonDocument source, XNamespace xmlNamespace)
        {
        return RemoveElementWithNamespacePrivate(source, xmlNamespace);
    }

    public static XDocument RemoveElementWithNamespace(this object source, XNamespace xmlNamespace)
        {
        return RemoveElementWithNamespacePrivate(source, xmlNamespace);
    }

    private static XDocument RemoveElementWithNamespacePrivate(object? __xmlSource, XNamespace xmlNamespace)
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
            throw new InvalidOperationException("A required argument for RemoveElementWithNamespace was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RemoveElementWithNamespace is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RemoveElementWithNamespace.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RemoveElementWithNamespace.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RemoveElementWithNamespace.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RemoveElementWithNamespace completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RemoveElementWithNamespace.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RemoveElementWithNamespace could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RemoveElementWithNamespace could not complete the requested XML operation.", exception);
        }
    }
}