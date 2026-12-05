using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Deletion;

public static class RemoveElementsByExactAttributeExtensions
    {
    public static XDocument RemoveElementsByExactAttribute(this XDocument source, string attributeName, string expectedValue)
        {
        return RemoveElementsByExactAttributePrivate(source, attributeName, expectedValue);
    }

    public static XDocument RemoveElementsByExactAttribute(this XElement source, string attributeName, string expectedValue)
        {
        return RemoveElementsByExactAttributePrivate(source, attributeName, expectedValue);
    }

    public static XDocument RemoveElementsByExactAttribute(this XNode source, string attributeName, string expectedValue)
        {
        return RemoveElementsByExactAttributePrivate(source, attributeName, expectedValue);
    }

    public static XDocument RemoveElementsByExactAttribute(this XContainer source, string attributeName, string expectedValue)
        {
        return RemoveElementsByExactAttributePrivate(source, attributeName, expectedValue);
    }

    public static XDocument RemoveElementsByExactAttribute(this XmlDocument source, string attributeName, string expectedValue)
        {
        return RemoveElementsByExactAttributePrivate(source, attributeName, expectedValue);
    }

    public static XDocument RemoveElementsByExactAttribute(this XmlElement source, string attributeName, string expectedValue)
        {
        return RemoveElementsByExactAttributePrivate(source, attributeName, expectedValue);
    }

    public static XDocument RemoveElementsByExactAttribute(this XmlNode source, string attributeName, string expectedValue)
        {
        return RemoveElementsByExactAttributePrivate(source, attributeName, expectedValue);
    }

    public static XDocument RemoveElementsByExactAttribute(this string source, string attributeName, string expectedValue)
        {
        return RemoveElementsByExactAttributePrivate(source, attributeName, expectedValue);
    }

    public static XDocument RemoveElementsByExactAttribute(this StringBuilder source, string attributeName, string expectedValue)
        {
        return RemoveElementsByExactAttributePrivate(source, attributeName, expectedValue);
    }

    public static XDocument RemoveElementsByExactAttribute(this char[] source, string attributeName, string expectedValue)
        {
        return RemoveElementsByExactAttributePrivate(source, attributeName, expectedValue);
    }

    public static XDocument RemoveElementsByExactAttribute(this byte[] source, string attributeName, string expectedValue)
        {
        return RemoveElementsByExactAttributePrivate(source, attributeName, expectedValue);
    }

    public static XDocument RemoveElementsByExactAttribute(this Stream source, string attributeName, string expectedValue)
        {
        return RemoveElementsByExactAttributePrivate(source, attributeName, expectedValue);
    }

    public static XDocument RemoveElementsByExactAttribute(this MemoryStream source, string attributeName, string expectedValue)
        {
        return RemoveElementsByExactAttributePrivate(source, attributeName, expectedValue);
    }

    public static XDocument RemoveElementsByExactAttribute(this TextReader source, string attributeName, string expectedValue)
        {
        return RemoveElementsByExactAttributePrivate(source, attributeName, expectedValue);
    }

    public static XDocument RemoveElementsByExactAttribute(this FileInfo source, string attributeName, string expectedValue)
        {
        return RemoveElementsByExactAttributePrivate(source, attributeName, expectedValue);
    }

    public static XDocument RemoveElementsByExactAttribute(this Uri source, string attributeName, string expectedValue)
        {
        return RemoveElementsByExactAttributePrivate(source, attributeName, expectedValue);
    }

    public static XDocument RemoveElementsByExactAttribute(this HttpResponseMessage source, string attributeName, string expectedValue)
        {
        return RemoveElementsByExactAttributePrivate(source, attributeName, expectedValue);
    }

    public static XDocument RemoveElementsByExactAttribute(this HttpContent source, string attributeName, string expectedValue)
        {
        return RemoveElementsByExactAttributePrivate(source, attributeName, expectedValue);
    }

    public static XDocument RemoveElementsByExactAttribute(this DirectoryInfo source, string attributeName, string expectedValue)
        {
        return RemoveElementsByExactAttributePrivate(source, attributeName, expectedValue);
    }

    public static XDocument RemoveElementsByExactAttribute(this JsonDocument source, string attributeName, string expectedValue)
        {
        return RemoveElementsByExactAttributePrivate(source, attributeName, expectedValue);
    }

    public static XDocument RemoveElementsByExactAttribute(this object source, string attributeName, string expectedValue)
        {
        return RemoveElementsByExactAttributePrivate(source, attributeName, expectedValue);
    }

    private static XDocument RemoveElementsByExactAttributePrivate(object? __xmlSource, string attributeName, string expectedValue)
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
            return string.Equals(e.Attribute(attributeName)?.Value, expectedValue, StringComparison.Ordinal);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for RemoveElementsByExactAttribute was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RemoveElementsByExactAttribute is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RemoveElementsByExactAttribute.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RemoveElementsByExactAttribute.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RemoveElementsByExactAttribute.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RemoveElementsByExactAttribute completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RemoveElementsByExactAttribute.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RemoveElementsByExactAttribute could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RemoveElementsByExactAttribute could not complete the requested XML operation.", exception);
        }
    }
}