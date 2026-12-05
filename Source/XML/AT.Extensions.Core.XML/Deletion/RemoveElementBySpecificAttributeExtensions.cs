using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Deletion;

public static class RemoveElementBySpecificAttributeExtensions
    {
    public static XDocument RemoveElementBySpecificAttribute(this XDocument source, string attributeName)
        {
        return RemoveElementBySpecificAttributePrivate(source, attributeName);
    }

    public static XDocument RemoveElementBySpecificAttribute(this XElement source, string attributeName)
        {
        return RemoveElementBySpecificAttributePrivate(source, attributeName);
    }

    public static XDocument RemoveElementBySpecificAttribute(this XNode source, string attributeName)
        {
        return RemoveElementBySpecificAttributePrivate(source, attributeName);
    }

    public static XDocument RemoveElementBySpecificAttribute(this XContainer source, string attributeName)
        {
        return RemoveElementBySpecificAttributePrivate(source, attributeName);
    }

    public static XDocument RemoveElementBySpecificAttribute(this XmlDocument source, string attributeName)
        {
        return RemoveElementBySpecificAttributePrivate(source, attributeName);
    }

    public static XDocument RemoveElementBySpecificAttribute(this XmlElement source, string attributeName)
        {
        return RemoveElementBySpecificAttributePrivate(source, attributeName);
    }

    public static XDocument RemoveElementBySpecificAttribute(this XmlNode source, string attributeName)
        {
        return RemoveElementBySpecificAttributePrivate(source, attributeName);
    }

    public static XDocument RemoveElementBySpecificAttribute(this string source, string attributeName)
        {
        return RemoveElementBySpecificAttributePrivate(source, attributeName);
    }

    public static XDocument RemoveElementBySpecificAttribute(this StringBuilder source, string attributeName)
        {
        return RemoveElementBySpecificAttributePrivate(source, attributeName);
    }

    public static XDocument RemoveElementBySpecificAttribute(this char[] source, string attributeName)
        {
        return RemoveElementBySpecificAttributePrivate(source, attributeName);
    }

    public static XDocument RemoveElementBySpecificAttribute(this byte[] source, string attributeName)
        {
        return RemoveElementBySpecificAttributePrivate(source, attributeName);
    }

    public static XDocument RemoveElementBySpecificAttribute(this Stream source, string attributeName)
        {
        return RemoveElementBySpecificAttributePrivate(source, attributeName);
    }

    public static XDocument RemoveElementBySpecificAttribute(this MemoryStream source, string attributeName)
        {
        return RemoveElementBySpecificAttributePrivate(source, attributeName);
    }

    public static XDocument RemoveElementBySpecificAttribute(this TextReader source, string attributeName)
        {
        return RemoveElementBySpecificAttributePrivate(source, attributeName);
    }

    public static XDocument RemoveElementBySpecificAttribute(this FileInfo source, string attributeName)
        {
        return RemoveElementBySpecificAttributePrivate(source, attributeName);
    }

    public static XDocument RemoveElementBySpecificAttribute(this Uri source, string attributeName)
        {
        return RemoveElementBySpecificAttributePrivate(source, attributeName);
    }

    public static XDocument RemoveElementBySpecificAttribute(this HttpResponseMessage source, string attributeName)
        {
        return RemoveElementBySpecificAttributePrivate(source, attributeName);
    }

    public static XDocument RemoveElementBySpecificAttribute(this HttpContent source, string attributeName)
        {
        return RemoveElementBySpecificAttributePrivate(source, attributeName);
    }

    public static XDocument RemoveElementBySpecificAttribute(this DirectoryInfo source, string attributeName)
        {
        return RemoveElementBySpecificAttributePrivate(source, attributeName);
    }

    public static XDocument RemoveElementBySpecificAttribute(this JsonDocument source, string attributeName)
        {
        return RemoveElementBySpecificAttributePrivate(source, attributeName);
    }

    public static XDocument RemoveElementBySpecificAttribute(this object source, string attributeName)
        {
        return RemoveElementBySpecificAttributePrivate(source, attributeName);
    }

    private static XDocument RemoveElementBySpecificAttributePrivate(object? __xmlSource, string attributeName)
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
            return e.Attribute(attributeName) is not null;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for RemoveElementBySpecificAttribute was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RemoveElementBySpecificAttribute is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RemoveElementBySpecificAttribute.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RemoveElementBySpecificAttribute.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RemoveElementBySpecificAttribute.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RemoveElementBySpecificAttribute completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RemoveElementBySpecificAttribute.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RemoveElementBySpecificAttribute could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RemoveElementBySpecificAttribute could not complete the requested XML operation.", exception);
        }
    }
}