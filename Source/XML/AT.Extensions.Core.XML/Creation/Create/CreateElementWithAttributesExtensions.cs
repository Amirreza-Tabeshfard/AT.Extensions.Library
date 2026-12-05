using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Creation.Create;

public static class CreateElementWithAttributesExtensions
    {
    public static XElement CreateElementWithAttributes(this string elementName, IEnumerable<XAttribute> attributes)
        {
        return CreateElementWithAttributesPrivate(elementName, attributes);
    }

    public static XElement CreateElementWithAttributes(this StringBuilder elementName, IEnumerable<XAttribute> attributes)
        {
        return CreateElementWithAttributesPrivate(elementName, attributes);
    }

    public static XElement CreateElementWithAttributes(this char[] elementName, IEnumerable<XAttribute> attributes)
        {
        return CreateElementWithAttributesPrivate(elementName, attributes);
    }

    public static XElement CreateElementWithAttributes(this byte[] elementName, IEnumerable<XAttribute> attributes)
        {
        return CreateElementWithAttributesPrivate(elementName, attributes);
    }

    public static XElement CreateElementWithAttributes(this XDocument elementName, IEnumerable<XAttribute> attributes)
        {
        return CreateElementWithAttributesPrivate(elementName, attributes);
    }

    public static XElement CreateElementWithAttributes(this XElement elementName, IEnumerable<XAttribute> attributes)
        {
        return CreateElementWithAttributesPrivate(elementName, attributes);
    }

    public static XElement CreateElementWithAttributes(this XmlDocument elementName, IEnumerable<XAttribute> attributes)
        {
        return CreateElementWithAttributesPrivate(elementName, attributes);
    }

    public static XElement CreateElementWithAttributes(this XmlNode elementName, IEnumerable<XAttribute> attributes)
        {
        return CreateElementWithAttributesPrivate(elementName, attributes);
    }

    public static XElement CreateElementWithAttributes(this Stream elementName, IEnumerable<XAttribute> attributes)
        {
        return CreateElementWithAttributesPrivate(elementName, attributes);
    }

    public static XElement CreateElementWithAttributes(this MemoryStream elementName, IEnumerable<XAttribute> attributes)
        {
        return CreateElementWithAttributesPrivate(elementName, attributes);
    }

    public static XElement CreateElementWithAttributes(this TextReader elementName, IEnumerable<XAttribute> attributes)
        {
        return CreateElementWithAttributesPrivate(elementName, attributes);
    }

    public static XElement CreateElementWithAttributes(this FileInfo elementName, IEnumerable<XAttribute> attributes)
        {
        return CreateElementWithAttributesPrivate(elementName, attributes);
    }

    public static XElement CreateElementWithAttributes(this Uri elementName, IEnumerable<XAttribute> attributes)
        {
        return CreateElementWithAttributesPrivate(elementName, attributes);
    }

    public static XElement CreateElementWithAttributes(this object elementName, IEnumerable<XAttribute> attributes)
        {
        return CreateElementWithAttributesPrivate(elementName, attributes);
    }

    private static XElement CreateElementWithAttributesPrivate(object? __xmlSource, IEnumerable<XAttribute> attributes)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var elementName = __xmlSource as string;
            if (elementName is null) elementName = XmlExtensionRuntime.ToXmlString(__xmlSource);
            if (string.IsNullOrWhiteSpace(elementName)) throw new ArgumentException("A non-empty value is required.", nameof(elementName)); ArgumentNullException.ThrowIfNull(attributes); return new XElement(elementName, attributes.Select(__LocalFunction0));

            XAttribute __LocalFunction0(XAttribute a)
                {
            return new XAttribute(a);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for CreateElementWithAttributes was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to CreateElementWithAttributes is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for CreateElementWithAttributes.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for CreateElementWithAttributes.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during CreateElementWithAttributes.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before CreateElementWithAttributes completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by CreateElementWithAttributes.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation CreateElementWithAttributes could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("CreateElementWithAttributes could not complete the requested XML operation.", exception);
        }
    }
}