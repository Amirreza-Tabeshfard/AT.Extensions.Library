using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Deletion;

public static class RemoveElementByTagAndTextExtensions
    {
    public static XDocument RemoveElementByTagAndText(this XDocument source, string elementName, string value)
        {
        return RemoveElementByTagAndTextPrivate(source, elementName, value);
    }

    public static XDocument RemoveElementByTagAndText(this XElement source, string elementName, string value)
        {
        return RemoveElementByTagAndTextPrivate(source, elementName, value);
    }

    public static XDocument RemoveElementByTagAndText(this XNode source, string elementName, string value)
        {
        return RemoveElementByTagAndTextPrivate(source, elementName, value);
    }

    public static XDocument RemoveElementByTagAndText(this XContainer source, string elementName, string value)
        {
        return RemoveElementByTagAndTextPrivate(source, elementName, value);
    }

    public static XDocument RemoveElementByTagAndText(this XmlDocument source, string elementName, string value)
        {
        return RemoveElementByTagAndTextPrivate(source, elementName, value);
    }

    public static XDocument RemoveElementByTagAndText(this XmlElement source, string elementName, string value)
        {
        return RemoveElementByTagAndTextPrivate(source, elementName, value);
    }

    public static XDocument RemoveElementByTagAndText(this XmlNode source, string elementName, string value)
        {
        return RemoveElementByTagAndTextPrivate(source, elementName, value);
    }

    public static XDocument RemoveElementByTagAndText(this string source, string elementName, string value)
        {
        return RemoveElementByTagAndTextPrivate(source, elementName, value);
    }

    public static XDocument RemoveElementByTagAndText(this StringBuilder source, string elementName, string value)
        {
        return RemoveElementByTagAndTextPrivate(source, elementName, value);
    }

    public static XDocument RemoveElementByTagAndText(this char[] source, string elementName, string value)
        {
        return RemoveElementByTagAndTextPrivate(source, elementName, value);
    }

    public static XDocument RemoveElementByTagAndText(this byte[] source, string elementName, string value)
        {
        return RemoveElementByTagAndTextPrivate(source, elementName, value);
    }

    public static XDocument RemoveElementByTagAndText(this Stream source, string elementName, string value)
        {
        return RemoveElementByTagAndTextPrivate(source, elementName, value);
    }

    public static XDocument RemoveElementByTagAndText(this MemoryStream source, string elementName, string value)
        {
        return RemoveElementByTagAndTextPrivate(source, elementName, value);
    }

    public static XDocument RemoveElementByTagAndText(this TextReader source, string elementName, string value)
        {
        return RemoveElementByTagAndTextPrivate(source, elementName, value);
    }

    public static XDocument RemoveElementByTagAndText(this FileInfo source, string elementName, string value)
        {
        return RemoveElementByTagAndTextPrivate(source, elementName, value);
    }

    public static XDocument RemoveElementByTagAndText(this Uri source, string elementName, string value)
        {
        return RemoveElementByTagAndTextPrivate(source, elementName, value);
    }

    public static XDocument RemoveElementByTagAndText(this HttpResponseMessage source, string elementName, string value)
        {
        return RemoveElementByTagAndTextPrivate(source, elementName, value);
    }

    public static XDocument RemoveElementByTagAndText(this HttpContent source, string elementName, string value)
        {
        return RemoveElementByTagAndTextPrivate(source, elementName, value);
    }

    public static XDocument RemoveElementByTagAndText(this DirectoryInfo source, string elementName, string value)
        {
        return RemoveElementByTagAndTextPrivate(source, elementName, value);
    }

    public static XDocument RemoveElementByTagAndText(this JsonDocument source, string elementName, string value)
        {
        return RemoveElementByTagAndTextPrivate(source, elementName, value);
    }

    public static XDocument RemoveElementByTagAndText(this object source, string elementName, string value)
        {
        return RemoveElementByTagAndTextPrivate(source, elementName, value);
    }

    private static XDocument RemoveElementByTagAndTextPrivate(object? __xmlSource, string elementName, string value)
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
            throw new InvalidOperationException("A required argument for RemoveElementByTagAndText was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RemoveElementByTagAndText is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RemoveElementByTagAndText.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RemoveElementByTagAndText.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RemoveElementByTagAndText.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RemoveElementByTagAndText completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RemoveElementByTagAndText.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RemoveElementByTagAndText could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RemoveElementByTagAndText could not complete the requested XML operation.", exception);
        }
    }
}