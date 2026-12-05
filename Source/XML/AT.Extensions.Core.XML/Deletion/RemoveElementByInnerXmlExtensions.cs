using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Deletion;

public static class RemoveElementByInnerXmlExtensions
    {
    public static XDocument RemoveElementByInnerXml(this XDocument source, string innerXml)
        {
        return RemoveElementByInnerXmlPrivate(source, innerXml);
    }

    public static XDocument RemoveElementByInnerXml(this XElement source, string innerXml)
        {
        return RemoveElementByInnerXmlPrivate(source, innerXml);
    }

    public static XDocument RemoveElementByInnerXml(this XNode source, string innerXml)
        {
        return RemoveElementByInnerXmlPrivate(source, innerXml);
    }

    public static XDocument RemoveElementByInnerXml(this XContainer source, string innerXml)
        {
        return RemoveElementByInnerXmlPrivate(source, innerXml);
    }

    public static XDocument RemoveElementByInnerXml(this XmlDocument source, string innerXml)
        {
        return RemoveElementByInnerXmlPrivate(source, innerXml);
    }

    public static XDocument RemoveElementByInnerXml(this XmlElement source, string innerXml)
        {
        return RemoveElementByInnerXmlPrivate(source, innerXml);
    }

    public static XDocument RemoveElementByInnerXml(this XmlNode source, string innerXml)
        {
        return RemoveElementByInnerXmlPrivate(source, innerXml);
    }

    public static XDocument RemoveElementByInnerXml(this string source, string innerXml)
        {
        return RemoveElementByInnerXmlPrivate(source, innerXml);
    }

    public static XDocument RemoveElementByInnerXml(this StringBuilder source, string innerXml)
        {
        return RemoveElementByInnerXmlPrivate(source, innerXml);
    }

    public static XDocument RemoveElementByInnerXml(this char[] source, string innerXml)
        {
        return RemoveElementByInnerXmlPrivate(source, innerXml);
    }

    public static XDocument RemoveElementByInnerXml(this byte[] source, string innerXml)
        {
        return RemoveElementByInnerXmlPrivate(source, innerXml);
    }

    public static XDocument RemoveElementByInnerXml(this Stream source, string innerXml)
        {
        return RemoveElementByInnerXmlPrivate(source, innerXml);
    }

    public static XDocument RemoveElementByInnerXml(this MemoryStream source, string innerXml)
        {
        return RemoveElementByInnerXmlPrivate(source, innerXml);
    }

    public static XDocument RemoveElementByInnerXml(this TextReader source, string innerXml)
        {
        return RemoveElementByInnerXmlPrivate(source, innerXml);
    }

    public static XDocument RemoveElementByInnerXml(this FileInfo source, string innerXml)
        {
        return RemoveElementByInnerXmlPrivate(source, innerXml);
    }

    public static XDocument RemoveElementByInnerXml(this Uri source, string innerXml)
        {
        return RemoveElementByInnerXmlPrivate(source, innerXml);
    }

    public static XDocument RemoveElementByInnerXml(this HttpResponseMessage source, string innerXml)
        {
        return RemoveElementByInnerXmlPrivate(source, innerXml);
    }

    public static XDocument RemoveElementByInnerXml(this HttpContent source, string innerXml)
        {
        return RemoveElementByInnerXmlPrivate(source, innerXml);
    }

    public static XDocument RemoveElementByInnerXml(this DirectoryInfo source, string innerXml)
        {
        return RemoveElementByInnerXmlPrivate(source, innerXml);
    }

    public static XDocument RemoveElementByInnerXml(this JsonDocument source, string innerXml)
        {
        return RemoveElementByInnerXmlPrivate(source, innerXml);
    }

    public static XDocument RemoveElementByInnerXml(this object source, string innerXml)
        {
        return RemoveElementByInnerXmlPrivate(source, innerXml);
    }

    private static XDocument RemoveElementByInnerXmlPrivate(object? __xmlSource, string innerXml)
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
            return string.Equals(string.Concat(e.Nodes()), innerXml, StringComparison.Ordinal);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for RemoveElementByInnerXml was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RemoveElementByInnerXml is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RemoveElementByInnerXml.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RemoveElementByInnerXml.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RemoveElementByInnerXml.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RemoveElementByInnerXml completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RemoveElementByInnerXml.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RemoveElementByInnerXml could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RemoveElementByInnerXml could not complete the requested XML operation.", exception);
        }
    }
}