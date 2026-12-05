using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Creation.Append;

public static class AppendElementWithAttributesExtensions
    {
    public static XElement AppendElementWithAttributes(this XDocument source, string elementName, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithAttributesPrivate(source, elementName, attributes);
    }

    public static XElement AppendElementWithAttributes(this XElement source, string elementName, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithAttributesPrivate(source, elementName, attributes);
    }

    public static XElement AppendElementWithAttributes(this XNode source, string elementName, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithAttributesPrivate(source, elementName, attributes);
    }

    public static XElement AppendElementWithAttributes(this XContainer source, string elementName, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithAttributesPrivate(source, elementName, attributes);
    }

    public static XElement AppendElementWithAttributes(this XmlDocument source, string elementName, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithAttributesPrivate(source, elementName, attributes);
    }

    public static XElement AppendElementWithAttributes(this XmlElement source, string elementName, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithAttributesPrivate(source, elementName, attributes);
    }

    public static XElement AppendElementWithAttributes(this XmlNode source, string elementName, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithAttributesPrivate(source, elementName, attributes);
    }

    public static XElement AppendElementWithAttributes(this string source, string elementName, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithAttributesPrivate(source, elementName, attributes);
    }

    public static XElement AppendElementWithAttributes(this StringBuilder source, string elementName, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithAttributesPrivate(source, elementName, attributes);
    }

    public static XElement AppendElementWithAttributes(this char[] source, string elementName, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithAttributesPrivate(source, elementName, attributes);
    }

    public static XElement AppendElementWithAttributes(this byte[] source, string elementName, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithAttributesPrivate(source, elementName, attributes);
    }

    public static XElement AppendElementWithAttributes(this Stream source, string elementName, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithAttributesPrivate(source, elementName, attributes);
    }

    public static XElement AppendElementWithAttributes(this MemoryStream source, string elementName, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithAttributesPrivate(source, elementName, attributes);
    }

    public static XElement AppendElementWithAttributes(this TextReader source, string elementName, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithAttributesPrivate(source, elementName, attributes);
    }

    public static XElement AppendElementWithAttributes(this FileInfo source, string elementName, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithAttributesPrivate(source, elementName, attributes);
    }

    public static XElement AppendElementWithAttributes(this Uri source, string elementName, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithAttributesPrivate(source, elementName, attributes);
    }

    public static XElement AppendElementWithAttributes(this HttpResponseMessage source, string elementName, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithAttributesPrivate(source, elementName, attributes);
    }

    public static XElement AppendElementWithAttributes(this HttpContent source, string elementName, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithAttributesPrivate(source, elementName, attributes);
    }

    public static XElement AppendElementWithAttributes(this DirectoryInfo source, string elementName, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithAttributesPrivate(source, elementName, attributes);
    }

    public static XElement AppendElementWithAttributes(this JsonDocument source, string elementName, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithAttributesPrivate(source, elementName, attributes);
    }

    public static XElement AppendElementWithAttributes(this object source, string elementName, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithAttributesPrivate(source, elementName, attributes);
    }

    private static XElement AppendElementWithAttributesPrivate(object? __xmlSource, string elementName, IEnumerable<XAttribute> attributes)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XElement;
            if (source is null)
                {
                var __document = XmlExtensionRuntime.ToDocument(__xmlSource);
                source = __document.Root;
                if (source is null) throw new InvalidOperationException("The XML input does not contain a root element.");
            }
            ArgumentNullException.ThrowIfNull(source);
            if (string.IsNullOrWhiteSpace(elementName)) throw new ArgumentException("A non-empty value is required.", nameof(elementName)); ArgumentNullException.ThrowIfNull(attributes); source.Add(new XElement(source.Name.Namespace + elementName, attributes.Select(__LocalFunction0))); return source;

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
            throw new InvalidOperationException("A required argument for AppendElementWithAttributes was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to AppendElementWithAttributes is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for AppendElementWithAttributes.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for AppendElementWithAttributes.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during AppendElementWithAttributes.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before AppendElementWithAttributes completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by AppendElementWithAttributes.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation AppendElementWithAttributes could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("AppendElementWithAttributes could not complete the requested XML operation.", exception);
        }
    }
}