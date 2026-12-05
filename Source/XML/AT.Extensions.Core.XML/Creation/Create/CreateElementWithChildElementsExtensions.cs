using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Creation.Create;

public static class CreateElementWithChildElementsExtensions
    {
    public static XElement CreateElementWithChildElements(this string elementName, IEnumerable<XElement> children)
        {
        return CreateElementWithChildElementsPrivate(elementName, children);
    }

    public static XElement CreateElementWithChildElements(this StringBuilder elementName, IEnumerable<XElement> children)
        {
        return CreateElementWithChildElementsPrivate(elementName, children);
    }

    public static XElement CreateElementWithChildElements(this char[] elementName, IEnumerable<XElement> children)
        {
        return CreateElementWithChildElementsPrivate(elementName, children);
    }

    public static XElement CreateElementWithChildElements(this byte[] elementName, IEnumerable<XElement> children)
        {
        return CreateElementWithChildElementsPrivate(elementName, children);
    }

    public static XElement CreateElementWithChildElements(this XDocument elementName, IEnumerable<XElement> children)
        {
        return CreateElementWithChildElementsPrivate(elementName, children);
    }

    public static XElement CreateElementWithChildElements(this XElement elementName, IEnumerable<XElement> children)
        {
        return CreateElementWithChildElementsPrivate(elementName, children);
    }

    public static XElement CreateElementWithChildElements(this XmlDocument elementName, IEnumerable<XElement> children)
        {
        return CreateElementWithChildElementsPrivate(elementName, children);
    }

    public static XElement CreateElementWithChildElements(this XmlNode elementName, IEnumerable<XElement> children)
        {
        return CreateElementWithChildElementsPrivate(elementName, children);
    }

    public static XElement CreateElementWithChildElements(this Stream elementName, IEnumerable<XElement> children)
        {
        return CreateElementWithChildElementsPrivate(elementName, children);
    }

    public static XElement CreateElementWithChildElements(this MemoryStream elementName, IEnumerable<XElement> children)
        {
        return CreateElementWithChildElementsPrivate(elementName, children);
    }

    public static XElement CreateElementWithChildElements(this TextReader elementName, IEnumerable<XElement> children)
        {
        return CreateElementWithChildElementsPrivate(elementName, children);
    }

    public static XElement CreateElementWithChildElements(this FileInfo elementName, IEnumerable<XElement> children)
        {
        return CreateElementWithChildElementsPrivate(elementName, children);
    }

    public static XElement CreateElementWithChildElements(this Uri elementName, IEnumerable<XElement> children)
        {
        return CreateElementWithChildElementsPrivate(elementName, children);
    }

    public static XElement CreateElementWithChildElements(this object elementName, IEnumerable<XElement> children)
        {
        return CreateElementWithChildElementsPrivate(elementName, children);
    }

    private static XElement CreateElementWithChildElementsPrivate(object? __xmlSource, IEnumerable<XElement> children)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var elementName = __xmlSource as string;
            if (elementName is null) elementName = XmlExtensionRuntime.ToXmlString(__xmlSource);
            if (string.IsNullOrWhiteSpace(elementName)) throw new ArgumentException("A non-empty value is required.", nameof(elementName)); ArgumentNullException.ThrowIfNull(children); return new XElement(elementName, children.Select(__LocalFunction0));

            XElement __LocalFunction0(XElement e)
                {
            return new XElement(e);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for CreateElementWithChildElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to CreateElementWithChildElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for CreateElementWithChildElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for CreateElementWithChildElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during CreateElementWithChildElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before CreateElementWithChildElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by CreateElementWithChildElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation CreateElementWithChildElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("CreateElementWithChildElements could not complete the requested XML operation.", exception);
        }
    }
}