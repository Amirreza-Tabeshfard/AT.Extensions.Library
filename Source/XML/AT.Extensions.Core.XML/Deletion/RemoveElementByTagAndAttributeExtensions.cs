using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Deletion;

public static class RemoveElementByTagAndAttributeExtensions
    {
    public static XDocument RemoveElementByTagAndAttribute(this XDocument source, string elementName, string attributeName, string expectedValue)
        {
        return RemoveElementByTagAndAttributePrivate(source, elementName, attributeName, expectedValue);
    }

    public static XDocument RemoveElementByTagAndAttribute(this XElement source, string elementName, string attributeName, string expectedValue)
        {
        return RemoveElementByTagAndAttributePrivate(source, elementName, attributeName, expectedValue);
    }

    public static XDocument RemoveElementByTagAndAttribute(this XNode source, string elementName, string attributeName, string expectedValue)
        {
        return RemoveElementByTagAndAttributePrivate(source, elementName, attributeName, expectedValue);
    }

    public static XDocument RemoveElementByTagAndAttribute(this XContainer source, string elementName, string attributeName, string expectedValue)
        {
        return RemoveElementByTagAndAttributePrivate(source, elementName, attributeName, expectedValue);
    }

    public static XDocument RemoveElementByTagAndAttribute(this XmlDocument source, string elementName, string attributeName, string expectedValue)
        {
        return RemoveElementByTagAndAttributePrivate(source, elementName, attributeName, expectedValue);
    }

    public static XDocument RemoveElementByTagAndAttribute(this XmlElement source, string elementName, string attributeName, string expectedValue)
        {
        return RemoveElementByTagAndAttributePrivate(source, elementName, attributeName, expectedValue);
    }

    public static XDocument RemoveElementByTagAndAttribute(this XmlNode source, string elementName, string attributeName, string expectedValue)
        {
        return RemoveElementByTagAndAttributePrivate(source, elementName, attributeName, expectedValue);
    }

    public static XDocument RemoveElementByTagAndAttribute(this string source, string elementName, string attributeName, string expectedValue)
        {
        return RemoveElementByTagAndAttributePrivate(source, elementName, attributeName, expectedValue);
    }

    public static XDocument RemoveElementByTagAndAttribute(this StringBuilder source, string elementName, string attributeName, string expectedValue)
        {
        return RemoveElementByTagAndAttributePrivate(source, elementName, attributeName, expectedValue);
    }

    public static XDocument RemoveElementByTagAndAttribute(this char[] source, string elementName, string attributeName, string expectedValue)
        {
        return RemoveElementByTagAndAttributePrivate(source, elementName, attributeName, expectedValue);
    }

    public static XDocument RemoveElementByTagAndAttribute(this byte[] source, string elementName, string attributeName, string expectedValue)
        {
        return RemoveElementByTagAndAttributePrivate(source, elementName, attributeName, expectedValue);
    }

    public static XDocument RemoveElementByTagAndAttribute(this Stream source, string elementName, string attributeName, string expectedValue)
        {
        return RemoveElementByTagAndAttributePrivate(source, elementName, attributeName, expectedValue);
    }

    public static XDocument RemoveElementByTagAndAttribute(this MemoryStream source, string elementName, string attributeName, string expectedValue)
        {
        return RemoveElementByTagAndAttributePrivate(source, elementName, attributeName, expectedValue);
    }

    public static XDocument RemoveElementByTagAndAttribute(this TextReader source, string elementName, string attributeName, string expectedValue)
        {
        return RemoveElementByTagAndAttributePrivate(source, elementName, attributeName, expectedValue);
    }

    public static XDocument RemoveElementByTagAndAttribute(this FileInfo source, string elementName, string attributeName, string expectedValue)
        {
        return RemoveElementByTagAndAttributePrivate(source, elementName, attributeName, expectedValue);
    }

    public static XDocument RemoveElementByTagAndAttribute(this Uri source, string elementName, string attributeName, string expectedValue)
        {
        return RemoveElementByTagAndAttributePrivate(source, elementName, attributeName, expectedValue);
    }

    public static XDocument RemoveElementByTagAndAttribute(this HttpResponseMessage source, string elementName, string attributeName, string expectedValue)
        {
        return RemoveElementByTagAndAttributePrivate(source, elementName, attributeName, expectedValue);
    }

    public static XDocument RemoveElementByTagAndAttribute(this HttpContent source, string elementName, string attributeName, string expectedValue)
        {
        return RemoveElementByTagAndAttributePrivate(source, elementName, attributeName, expectedValue);
    }

    public static XDocument RemoveElementByTagAndAttribute(this DirectoryInfo source, string elementName, string attributeName, string expectedValue)
        {
        return RemoveElementByTagAndAttributePrivate(source, elementName, attributeName, expectedValue);
    }

    public static XDocument RemoveElementByTagAndAttribute(this JsonDocument source, string elementName, string attributeName, string expectedValue)
        {
        return RemoveElementByTagAndAttributePrivate(source, elementName, attributeName, expectedValue);
    }

    public static XDocument RemoveElementByTagAndAttribute(this object source, string elementName, string attributeName, string expectedValue)
        {
        return RemoveElementByTagAndAttributePrivate(source, elementName, attributeName, expectedValue);
    }

    private static XDocument RemoveElementByTagAndAttributePrivate(object? __xmlSource, string elementName, string attributeName, string expectedValue)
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
            return e.Name.LocalName == elementName && string.Equals(e.Attribute(attributeName)?.Value, expectedValue, StringComparison.Ordinal);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for RemoveElementByTagAndAttribute was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RemoveElementByTagAndAttribute is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RemoveElementByTagAndAttribute.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RemoveElementByTagAndAttribute.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RemoveElementByTagAndAttribute.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RemoveElementByTagAndAttribute completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RemoveElementByTagAndAttribute.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RemoveElementByTagAndAttribute could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RemoveElementByTagAndAttribute could not complete the requested XML operation.", exception);
        }
    }
}