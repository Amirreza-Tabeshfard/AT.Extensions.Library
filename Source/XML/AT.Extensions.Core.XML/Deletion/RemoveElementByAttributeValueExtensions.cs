using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Deletion;

public static class RemoveElementByAttributeValueExtensions
    {
    public static XDocument RemoveElementByAttributeValue(this XDocument source, string attributeName, string expectedValue)
        {
        return RemoveElementByAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static XDocument RemoveElementByAttributeValue(this XElement source, string attributeName, string expectedValue)
        {
        return RemoveElementByAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static XDocument RemoveElementByAttributeValue(this XNode source, string attributeName, string expectedValue)
        {
        return RemoveElementByAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static XDocument RemoveElementByAttributeValue(this XContainer source, string attributeName, string expectedValue)
        {
        return RemoveElementByAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static XDocument RemoveElementByAttributeValue(this XmlDocument source, string attributeName, string expectedValue)
        {
        return RemoveElementByAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static XDocument RemoveElementByAttributeValue(this XmlElement source, string attributeName, string expectedValue)
        {
        return RemoveElementByAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static XDocument RemoveElementByAttributeValue(this XmlNode source, string attributeName, string expectedValue)
        {
        return RemoveElementByAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static XDocument RemoveElementByAttributeValue(this string source, string attributeName, string expectedValue)
        {
        return RemoveElementByAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static XDocument RemoveElementByAttributeValue(this StringBuilder source, string attributeName, string expectedValue)
        {
        return RemoveElementByAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static XDocument RemoveElementByAttributeValue(this char[] source, string attributeName, string expectedValue)
        {
        return RemoveElementByAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static XDocument RemoveElementByAttributeValue(this byte[] source, string attributeName, string expectedValue)
        {
        return RemoveElementByAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static XDocument RemoveElementByAttributeValue(this Stream source, string attributeName, string expectedValue)
        {
        return RemoveElementByAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static XDocument RemoveElementByAttributeValue(this MemoryStream source, string attributeName, string expectedValue)
        {
        return RemoveElementByAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static XDocument RemoveElementByAttributeValue(this TextReader source, string attributeName, string expectedValue)
        {
        return RemoveElementByAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static XDocument RemoveElementByAttributeValue(this FileInfo source, string attributeName, string expectedValue)
        {
        return RemoveElementByAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static XDocument RemoveElementByAttributeValue(this Uri source, string attributeName, string expectedValue)
        {
        return RemoveElementByAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static XDocument RemoveElementByAttributeValue(this HttpResponseMessage source, string attributeName, string expectedValue)
        {
        return RemoveElementByAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static XDocument RemoveElementByAttributeValue(this HttpContent source, string attributeName, string expectedValue)
        {
        return RemoveElementByAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static XDocument RemoveElementByAttributeValue(this DirectoryInfo source, string attributeName, string expectedValue)
        {
        return RemoveElementByAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static XDocument RemoveElementByAttributeValue(this JsonDocument source, string attributeName, string expectedValue)
        {
        return RemoveElementByAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static XDocument RemoveElementByAttributeValue(this object source, string attributeName, string expectedValue)
        {
        return RemoveElementByAttributeValuePrivate(source, attributeName, expectedValue);
    }

    private static XDocument RemoveElementByAttributeValuePrivate(object? __xmlSource, string attributeName, string expectedValue)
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
            throw new InvalidOperationException("A required argument for RemoveElementByAttributeValue was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RemoveElementByAttributeValue is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RemoveElementByAttributeValue.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RemoveElementByAttributeValue.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RemoveElementByAttributeValue.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RemoveElementByAttributeValue completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RemoveElementByAttributeValue.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RemoveElementByAttributeValue could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RemoveElementByAttributeValue could not complete the requested XML operation.", exception);
        }
    }
}