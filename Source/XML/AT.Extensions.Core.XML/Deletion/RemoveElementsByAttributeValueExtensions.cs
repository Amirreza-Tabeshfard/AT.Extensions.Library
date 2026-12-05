using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Deletion;

public static class RemoveElementsByAttributeValueExtensions
    {
    public static XDocument RemoveElementsByAttributeValue(this XDocument source, string attributeName, string expectedValue)
        {
        return RemoveElementsByAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static XDocument RemoveElementsByAttributeValue(this XElement source, string attributeName, string expectedValue)
        {
        return RemoveElementsByAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static XDocument RemoveElementsByAttributeValue(this XNode source, string attributeName, string expectedValue)
        {
        return RemoveElementsByAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static XDocument RemoveElementsByAttributeValue(this XContainer source, string attributeName, string expectedValue)
        {
        return RemoveElementsByAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static XDocument RemoveElementsByAttributeValue(this XmlDocument source, string attributeName, string expectedValue)
        {
        return RemoveElementsByAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static XDocument RemoveElementsByAttributeValue(this XmlElement source, string attributeName, string expectedValue)
        {
        return RemoveElementsByAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static XDocument RemoveElementsByAttributeValue(this XmlNode source, string attributeName, string expectedValue)
        {
        return RemoveElementsByAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static XDocument RemoveElementsByAttributeValue(this string source, string attributeName, string expectedValue)
        {
        return RemoveElementsByAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static XDocument RemoveElementsByAttributeValue(this StringBuilder source, string attributeName, string expectedValue)
        {
        return RemoveElementsByAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static XDocument RemoveElementsByAttributeValue(this char[] source, string attributeName, string expectedValue)
        {
        return RemoveElementsByAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static XDocument RemoveElementsByAttributeValue(this byte[] source, string attributeName, string expectedValue)
        {
        return RemoveElementsByAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static XDocument RemoveElementsByAttributeValue(this Stream source, string attributeName, string expectedValue)
        {
        return RemoveElementsByAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static XDocument RemoveElementsByAttributeValue(this MemoryStream source, string attributeName, string expectedValue)
        {
        return RemoveElementsByAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static XDocument RemoveElementsByAttributeValue(this TextReader source, string attributeName, string expectedValue)
        {
        return RemoveElementsByAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static XDocument RemoveElementsByAttributeValue(this FileInfo source, string attributeName, string expectedValue)
        {
        return RemoveElementsByAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static XDocument RemoveElementsByAttributeValue(this Uri source, string attributeName, string expectedValue)
        {
        return RemoveElementsByAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static XDocument RemoveElementsByAttributeValue(this HttpResponseMessage source, string attributeName, string expectedValue)
        {
        return RemoveElementsByAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static XDocument RemoveElementsByAttributeValue(this HttpContent source, string attributeName, string expectedValue)
        {
        return RemoveElementsByAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static XDocument RemoveElementsByAttributeValue(this DirectoryInfo source, string attributeName, string expectedValue)
        {
        return RemoveElementsByAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static XDocument RemoveElementsByAttributeValue(this JsonDocument source, string attributeName, string expectedValue)
        {
        return RemoveElementsByAttributeValuePrivate(source, attributeName, expectedValue);
    }

    public static XDocument RemoveElementsByAttributeValue(this object source, string attributeName, string expectedValue)
        {
        return RemoveElementsByAttributeValuePrivate(source, attributeName, expectedValue);
    }

    private static XDocument RemoveElementsByAttributeValuePrivate(object? __xmlSource, string attributeName, string expectedValue)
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
            throw new InvalidOperationException("A required argument for RemoveElementsByAttributeValue was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RemoveElementsByAttributeValue is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RemoveElementsByAttributeValue.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RemoveElementsByAttributeValue.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RemoveElementsByAttributeValue.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RemoveElementsByAttributeValue completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RemoveElementsByAttributeValue.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RemoveElementsByAttributeValue could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RemoveElementsByAttributeValue could not complete the requested XML operation.", exception);
        }
    }
}