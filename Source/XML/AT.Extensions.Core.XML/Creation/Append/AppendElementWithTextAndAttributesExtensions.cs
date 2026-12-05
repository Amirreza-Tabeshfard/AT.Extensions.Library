using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Creation.Append;

public static class AppendElementWithTextAndAttributesExtensions
    {
    public static XElement AppendElementWithTextAndAttributes(this XDocument source, string elementName, string text, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithTextAndAttributesPrivate(source, elementName, text, attributes);
    }

    public static XElement AppendElementWithTextAndAttributes(this XElement source, string elementName, string text, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithTextAndAttributesPrivate(source, elementName, text, attributes);
    }

    public static XElement AppendElementWithTextAndAttributes(this XNode source, string elementName, string text, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithTextAndAttributesPrivate(source, elementName, text, attributes);
    }

    public static XElement AppendElementWithTextAndAttributes(this XContainer source, string elementName, string text, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithTextAndAttributesPrivate(source, elementName, text, attributes);
    }

    public static XElement AppendElementWithTextAndAttributes(this XmlDocument source, string elementName, string text, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithTextAndAttributesPrivate(source, elementName, text, attributes);
    }

    public static XElement AppendElementWithTextAndAttributes(this XmlElement source, string elementName, string text, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithTextAndAttributesPrivate(source, elementName, text, attributes);
    }

    public static XElement AppendElementWithTextAndAttributes(this XmlNode source, string elementName, string text, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithTextAndAttributesPrivate(source, elementName, text, attributes);
    }

    public static XElement AppendElementWithTextAndAttributes(this string source, string elementName, string text, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithTextAndAttributesPrivate(source, elementName, text, attributes);
    }

    public static XElement AppendElementWithTextAndAttributes(this StringBuilder source, string elementName, string text, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithTextAndAttributesPrivate(source, elementName, text, attributes);
    }

    public static XElement AppendElementWithTextAndAttributes(this char[] source, string elementName, string text, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithTextAndAttributesPrivate(source, elementName, text, attributes);
    }

    public static XElement AppendElementWithTextAndAttributes(this byte[] source, string elementName, string text, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithTextAndAttributesPrivate(source, elementName, text, attributes);
    }

    public static XElement AppendElementWithTextAndAttributes(this Stream source, string elementName, string text, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithTextAndAttributesPrivate(source, elementName, text, attributes);
    }

    public static XElement AppendElementWithTextAndAttributes(this MemoryStream source, string elementName, string text, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithTextAndAttributesPrivate(source, elementName, text, attributes);
    }

    public static XElement AppendElementWithTextAndAttributes(this TextReader source, string elementName, string text, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithTextAndAttributesPrivate(source, elementName, text, attributes);
    }

    public static XElement AppendElementWithTextAndAttributes(this FileInfo source, string elementName, string text, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithTextAndAttributesPrivate(source, elementName, text, attributes);
    }

    public static XElement AppendElementWithTextAndAttributes(this Uri source, string elementName, string text, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithTextAndAttributesPrivate(source, elementName, text, attributes);
    }

    public static XElement AppendElementWithTextAndAttributes(this HttpResponseMessage source, string elementName, string text, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithTextAndAttributesPrivate(source, elementName, text, attributes);
    }

    public static XElement AppendElementWithTextAndAttributes(this HttpContent source, string elementName, string text, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithTextAndAttributesPrivate(source, elementName, text, attributes);
    }

    public static XElement AppendElementWithTextAndAttributes(this DirectoryInfo source, string elementName, string text, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithTextAndAttributesPrivate(source, elementName, text, attributes);
    }

    public static XElement AppendElementWithTextAndAttributes(this JsonDocument source, string elementName, string text, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithTextAndAttributesPrivate(source, elementName, text, attributes);
    }

    public static XElement AppendElementWithTextAndAttributes(this object source, string elementName, string text, IEnumerable<XAttribute> attributes)
        {
        return AppendElementWithTextAndAttributesPrivate(source, elementName, text, attributes);
    }

    private static XElement AppendElementWithTextAndAttributesPrivate(object? __xmlSource, string elementName, string text, IEnumerable<XAttribute> attributes)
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
            if (string.IsNullOrWhiteSpace(elementName)) throw new ArgumentException("A non-empty value is required.", nameof(elementName)); ArgumentNullException.ThrowIfNull(attributes); source.Add(new XElement(source.Name.Namespace + elementName, attributes.Select(__LocalFunction0), new XText(text ?? string.Empty))); return source;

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
            throw new InvalidOperationException("A required argument for AppendElementWithTextAndAttributes was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to AppendElementWithTextAndAttributes is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for AppendElementWithTextAndAttributes.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for AppendElementWithTextAndAttributes.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during AppendElementWithTextAndAttributes.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before AppendElementWithTextAndAttributes completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by AppendElementWithTextAndAttributes.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation AppendElementWithTextAndAttributes could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("AppendElementWithTextAndAttributes could not complete the requested XML operation.", exception);
        }
    }
}