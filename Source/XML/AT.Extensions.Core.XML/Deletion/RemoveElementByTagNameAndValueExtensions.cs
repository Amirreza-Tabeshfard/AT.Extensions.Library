using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Deletion;

public static class RemoveElementByTagNameAndValueExtensions
    {
    public static XDocument RemoveElementByTagNameAndValue(this XDocument source, string elementName, string value)
        {
        return RemoveElementByTagNameAndValuePrivate(source, elementName, value);
    }

    public static XDocument RemoveElementByTagNameAndValue(this XElement source, string elementName, string value)
        {
        return RemoveElementByTagNameAndValuePrivate(source, elementName, value);
    }

    public static XDocument RemoveElementByTagNameAndValue(this XNode source, string elementName, string value)
        {
        return RemoveElementByTagNameAndValuePrivate(source, elementName, value);
    }

    public static XDocument RemoveElementByTagNameAndValue(this XContainer source, string elementName, string value)
        {
        return RemoveElementByTagNameAndValuePrivate(source, elementName, value);
    }

    public static XDocument RemoveElementByTagNameAndValue(this XmlDocument source, string elementName, string value)
        {
        return RemoveElementByTagNameAndValuePrivate(source, elementName, value);
    }

    public static XDocument RemoveElementByTagNameAndValue(this XmlElement source, string elementName, string value)
        {
        return RemoveElementByTagNameAndValuePrivate(source, elementName, value);
    }

    public static XDocument RemoveElementByTagNameAndValue(this XmlNode source, string elementName, string value)
        {
        return RemoveElementByTagNameAndValuePrivate(source, elementName, value);
    }

    public static XDocument RemoveElementByTagNameAndValue(this string source, string elementName, string value)
        {
        return RemoveElementByTagNameAndValuePrivate(source, elementName, value);
    }

    public static XDocument RemoveElementByTagNameAndValue(this StringBuilder source, string elementName, string value)
        {
        return RemoveElementByTagNameAndValuePrivate(source, elementName, value);
    }

    public static XDocument RemoveElementByTagNameAndValue(this char[] source, string elementName, string value)
        {
        return RemoveElementByTagNameAndValuePrivate(source, elementName, value);
    }

    public static XDocument RemoveElementByTagNameAndValue(this byte[] source, string elementName, string value)
        {
        return RemoveElementByTagNameAndValuePrivate(source, elementName, value);
    }

    public static XDocument RemoveElementByTagNameAndValue(this Stream source, string elementName, string value)
        {
        return RemoveElementByTagNameAndValuePrivate(source, elementName, value);
    }

    public static XDocument RemoveElementByTagNameAndValue(this MemoryStream source, string elementName, string value)
        {
        return RemoveElementByTagNameAndValuePrivate(source, elementName, value);
    }

    public static XDocument RemoveElementByTagNameAndValue(this TextReader source, string elementName, string value)
        {
        return RemoveElementByTagNameAndValuePrivate(source, elementName, value);
    }

    public static XDocument RemoveElementByTagNameAndValue(this FileInfo source, string elementName, string value)
        {
        return RemoveElementByTagNameAndValuePrivate(source, elementName, value);
    }

    public static XDocument RemoveElementByTagNameAndValue(this Uri source, string elementName, string value)
        {
        return RemoveElementByTagNameAndValuePrivate(source, elementName, value);
    }

    public static XDocument RemoveElementByTagNameAndValue(this HttpResponseMessage source, string elementName, string value)
        {
        return RemoveElementByTagNameAndValuePrivate(source, elementName, value);
    }

    public static XDocument RemoveElementByTagNameAndValue(this HttpContent source, string elementName, string value)
        {
        return RemoveElementByTagNameAndValuePrivate(source, elementName, value);
    }

    public static XDocument RemoveElementByTagNameAndValue(this DirectoryInfo source, string elementName, string value)
        {
        return RemoveElementByTagNameAndValuePrivate(source, elementName, value);
    }

    public static XDocument RemoveElementByTagNameAndValue(this JsonDocument source, string elementName, string value)
        {
        return RemoveElementByTagNameAndValuePrivate(source, elementName, value);
    }

    public static XDocument RemoveElementByTagNameAndValue(this object source, string elementName, string value)
        {
        return RemoveElementByTagNameAndValuePrivate(source, elementName, value);
    }

    private static XDocument RemoveElementByTagNameAndValuePrivate(object? __xmlSource, string elementName, string value)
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
            return e.Name.LocalName == elementName && e.Value.Contains(value, StringComparison.Ordinal);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for RemoveElementByTagNameAndValue was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RemoveElementByTagNameAndValue is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RemoveElementByTagNameAndValue.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RemoveElementByTagNameAndValue.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RemoveElementByTagNameAndValue.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RemoveElementByTagNameAndValue completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RemoveElementByTagNameAndValue.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RemoveElementByTagNameAndValue could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RemoveElementByTagNameAndValue could not complete the requested XML operation.", exception);
        }
    }
}