using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Creation.Create;

public static class CreateNestedElementWithAttributesExtensions
    {
    public static XElement CreateNestedElementWithAttributes(this string elementName, string childName, IEnumerable<XAttribute> attributes)
        {
        return CreateNestedElementWithAttributesPrivate(elementName, childName, attributes);
    }

    public static XElement CreateNestedElementWithAttributes(this StringBuilder elementName, string childName, IEnumerable<XAttribute> attributes)
        {
        return CreateNestedElementWithAttributesPrivate(elementName, childName, attributes);
    }

    public static XElement CreateNestedElementWithAttributes(this char[] elementName, string childName, IEnumerable<XAttribute> attributes)
        {
        return CreateNestedElementWithAttributesPrivate(elementName, childName, attributes);
    }

    public static XElement CreateNestedElementWithAttributes(this byte[] elementName, string childName, IEnumerable<XAttribute> attributes)
        {
        return CreateNestedElementWithAttributesPrivate(elementName, childName, attributes);
    }

    public static XElement CreateNestedElementWithAttributes(this XDocument elementName, string childName, IEnumerable<XAttribute> attributes)
        {
        return CreateNestedElementWithAttributesPrivate(elementName, childName, attributes);
    }

    public static XElement CreateNestedElementWithAttributes(this XElement elementName, string childName, IEnumerable<XAttribute> attributes)
        {
        return CreateNestedElementWithAttributesPrivate(elementName, childName, attributes);
    }

    public static XElement CreateNestedElementWithAttributes(this XmlDocument elementName, string childName, IEnumerable<XAttribute> attributes)
        {
        return CreateNestedElementWithAttributesPrivate(elementName, childName, attributes);
    }

    public static XElement CreateNestedElementWithAttributes(this XmlNode elementName, string childName, IEnumerable<XAttribute> attributes)
        {
        return CreateNestedElementWithAttributesPrivate(elementName, childName, attributes);
    }

    public static XElement CreateNestedElementWithAttributes(this Stream elementName, string childName, IEnumerable<XAttribute> attributes)
        {
        return CreateNestedElementWithAttributesPrivate(elementName, childName, attributes);
    }

    public static XElement CreateNestedElementWithAttributes(this MemoryStream elementName, string childName, IEnumerable<XAttribute> attributes)
        {
        return CreateNestedElementWithAttributesPrivate(elementName, childName, attributes);
    }

    public static XElement CreateNestedElementWithAttributes(this TextReader elementName, string childName, IEnumerable<XAttribute> attributes)
        {
        return CreateNestedElementWithAttributesPrivate(elementName, childName, attributes);
    }

    public static XElement CreateNestedElementWithAttributes(this FileInfo elementName, string childName, IEnumerable<XAttribute> attributes)
        {
        return CreateNestedElementWithAttributesPrivate(elementName, childName, attributes);
    }

    public static XElement CreateNestedElementWithAttributes(this Uri elementName, string childName, IEnumerable<XAttribute> attributes)
        {
        return CreateNestedElementWithAttributesPrivate(elementName, childName, attributes);
    }

    public static XElement CreateNestedElementWithAttributes(this object elementName, string childName, IEnumerable<XAttribute> attributes)
        {
        return CreateNestedElementWithAttributesPrivate(elementName, childName, attributes);
    }

    private static XElement CreateNestedElementWithAttributesPrivate(object? __xmlSource, string childName, IEnumerable<XAttribute> attributes)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var elementName = __xmlSource as string;
            if (elementName is null) elementName = XmlExtensionRuntime.ToXmlString(__xmlSource);
            if (string.IsNullOrWhiteSpace(elementName)) throw new ArgumentException("A non-empty value is required.", nameof(elementName)); if (string.IsNullOrWhiteSpace(childName)) throw new ArgumentException("A non-empty value is required.", nameof(childName)); ArgumentNullException.ThrowIfNull(attributes); return new XElement(elementName, new XElement(childName, attributes.Select(__LocalFunction0)));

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
            throw new InvalidOperationException("A required argument for CreateNestedElementWithAttributes was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to CreateNestedElementWithAttributes is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for CreateNestedElementWithAttributes.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for CreateNestedElementWithAttributes.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during CreateNestedElementWithAttributes.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before CreateNestedElementWithAttributes completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by CreateNestedElementWithAttributes.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation CreateNestedElementWithAttributes could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("CreateNestedElementWithAttributes could not complete the requested XML operation.", exception);
        }
    }
}