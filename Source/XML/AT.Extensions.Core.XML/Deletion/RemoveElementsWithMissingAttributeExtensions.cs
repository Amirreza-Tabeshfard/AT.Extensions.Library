using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Deletion;

public static class RemoveElementsWithMissingAttributeExtensions
    {
    public static XDocument RemoveElementsWithMissingAttribute(this XDocument source, string attributeName)
        {
        return RemoveElementsWithMissingAttributePrivate(source, attributeName);
    }

    public static XDocument RemoveElementsWithMissingAttribute(this XElement source, string attributeName)
        {
        return RemoveElementsWithMissingAttributePrivate(source, attributeName);
    }

    public static XDocument RemoveElementsWithMissingAttribute(this XNode source, string attributeName)
        {
        return RemoveElementsWithMissingAttributePrivate(source, attributeName);
    }

    public static XDocument RemoveElementsWithMissingAttribute(this XContainer source, string attributeName)
        {
        return RemoveElementsWithMissingAttributePrivate(source, attributeName);
    }

    public static XDocument RemoveElementsWithMissingAttribute(this XmlDocument source, string attributeName)
        {
        return RemoveElementsWithMissingAttributePrivate(source, attributeName);
    }

    public static XDocument RemoveElementsWithMissingAttribute(this XmlElement source, string attributeName)
        {
        return RemoveElementsWithMissingAttributePrivate(source, attributeName);
    }

    public static XDocument RemoveElementsWithMissingAttribute(this XmlNode source, string attributeName)
        {
        return RemoveElementsWithMissingAttributePrivate(source, attributeName);
    }

    public static XDocument RemoveElementsWithMissingAttribute(this string source, string attributeName)
        {
        return RemoveElementsWithMissingAttributePrivate(source, attributeName);
    }

    public static XDocument RemoveElementsWithMissingAttribute(this StringBuilder source, string attributeName)
        {
        return RemoveElementsWithMissingAttributePrivate(source, attributeName);
    }

    public static XDocument RemoveElementsWithMissingAttribute(this char[] source, string attributeName)
        {
        return RemoveElementsWithMissingAttributePrivate(source, attributeName);
    }

    public static XDocument RemoveElementsWithMissingAttribute(this byte[] source, string attributeName)
        {
        return RemoveElementsWithMissingAttributePrivate(source, attributeName);
    }

    public static XDocument RemoveElementsWithMissingAttribute(this Stream source, string attributeName)
        {
        return RemoveElementsWithMissingAttributePrivate(source, attributeName);
    }

    public static XDocument RemoveElementsWithMissingAttribute(this MemoryStream source, string attributeName)
        {
        return RemoveElementsWithMissingAttributePrivate(source, attributeName);
    }

    public static XDocument RemoveElementsWithMissingAttribute(this TextReader source, string attributeName)
        {
        return RemoveElementsWithMissingAttributePrivate(source, attributeName);
    }

    public static XDocument RemoveElementsWithMissingAttribute(this FileInfo source, string attributeName)
        {
        return RemoveElementsWithMissingAttributePrivate(source, attributeName);
    }

    public static XDocument RemoveElementsWithMissingAttribute(this Uri source, string attributeName)
        {
        return RemoveElementsWithMissingAttributePrivate(source, attributeName);
    }

    public static XDocument RemoveElementsWithMissingAttribute(this HttpResponseMessage source, string attributeName)
        {
        return RemoveElementsWithMissingAttributePrivate(source, attributeName);
    }

    public static XDocument RemoveElementsWithMissingAttribute(this HttpContent source, string attributeName)
        {
        return RemoveElementsWithMissingAttributePrivate(source, attributeName);
    }

    public static XDocument RemoveElementsWithMissingAttribute(this DirectoryInfo source, string attributeName)
        {
        return RemoveElementsWithMissingAttributePrivate(source, attributeName);
    }

    public static XDocument RemoveElementsWithMissingAttribute(this JsonDocument source, string attributeName)
        {
        return RemoveElementsWithMissingAttributePrivate(source, attributeName);
    }

    public static XDocument RemoveElementsWithMissingAttribute(this object source, string attributeName)
        {
        return RemoveElementsWithMissingAttributePrivate(source, attributeName);
    }

    private static XDocument RemoveElementsWithMissingAttributePrivate(object? __xmlSource, string attributeName)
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
            return e.Attribute(attributeName) is null;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for RemoveElementsWithMissingAttribute was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RemoveElementsWithMissingAttribute is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RemoveElementsWithMissingAttribute.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RemoveElementsWithMissingAttribute.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RemoveElementsWithMissingAttribute.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RemoveElementsWithMissingAttribute completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RemoveElementsWithMissingAttribute.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RemoveElementsWithMissingAttribute could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RemoveElementsWithMissingAttribute could not complete the requested XML operation.", exception);
        }
    }
}