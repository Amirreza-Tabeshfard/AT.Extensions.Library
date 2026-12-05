using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Creation.Create;

public static class CreateElementWithTextContentExtensions
    {
    public static XElement CreateElementWithTextContent(this string elementName, string content)
        {
        return CreateElementWithTextContentPrivate(elementName, content);
    }

    public static XElement CreateElementWithTextContent(this StringBuilder elementName, string content)
        {
        return CreateElementWithTextContentPrivate(elementName, content);
    }

    public static XElement CreateElementWithTextContent(this char[] elementName, string content)
        {
        return CreateElementWithTextContentPrivate(elementName, content);
    }

    public static XElement CreateElementWithTextContent(this byte[] elementName, string content)
        {
        return CreateElementWithTextContentPrivate(elementName, content);
    }

    public static XElement CreateElementWithTextContent(this XDocument elementName, string content)
        {
        return CreateElementWithTextContentPrivate(elementName, content);
    }

    public static XElement CreateElementWithTextContent(this XElement elementName, string content)
        {
        return CreateElementWithTextContentPrivate(elementName, content);
    }

    public static XElement CreateElementWithTextContent(this XmlDocument elementName, string content)
        {
        return CreateElementWithTextContentPrivate(elementName, content);
    }

    public static XElement CreateElementWithTextContent(this XmlNode elementName, string content)
        {
        return CreateElementWithTextContentPrivate(elementName, content);
    }

    public static XElement CreateElementWithTextContent(this Stream elementName, string content)
        {
        return CreateElementWithTextContentPrivate(elementName, content);
    }

    public static XElement CreateElementWithTextContent(this MemoryStream elementName, string content)
        {
        return CreateElementWithTextContentPrivate(elementName, content);
    }

    public static XElement CreateElementWithTextContent(this TextReader elementName, string content)
        {
        return CreateElementWithTextContentPrivate(elementName, content);
    }

    public static XElement CreateElementWithTextContent(this FileInfo elementName, string content)
        {
        return CreateElementWithTextContentPrivate(elementName, content);
    }

    public static XElement CreateElementWithTextContent(this Uri elementName, string content)
        {
        return CreateElementWithTextContentPrivate(elementName, content);
    }

    public static XElement CreateElementWithTextContent(this object elementName, string content)
        {
        return CreateElementWithTextContentPrivate(elementName, content);
    }

    private static XElement CreateElementWithTextContentPrivate(object? __xmlSource, string content)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var elementName = __xmlSource as string;
            if (elementName is null) elementName = XmlExtensionRuntime.ToXmlString(__xmlSource);
            if (string.IsNullOrWhiteSpace(elementName)) throw new ArgumentException("A non-empty value is required.", nameof(elementName)); ArgumentNullException.ThrowIfNull(content); return new XElement(elementName, new XText(content));

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for CreateElementWithTextContent was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to CreateElementWithTextContent is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for CreateElementWithTextContent.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for CreateElementWithTextContent.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during CreateElementWithTextContent.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before CreateElementWithTextContent completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by CreateElementWithTextContent.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation CreateElementWithTextContent could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("CreateElementWithTextContent could not complete the requested XML operation.", exception);
        }
    }
}