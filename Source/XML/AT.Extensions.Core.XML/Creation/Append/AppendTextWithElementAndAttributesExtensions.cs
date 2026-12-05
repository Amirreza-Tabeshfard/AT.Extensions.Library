using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Creation.Append;

public static class AppendTextWithElementAndAttributesExtensions
    {
    public static XElement AppendTextWithElementAndAttributes(this XDocument source, string text, string elementName, IEnumerable<XAttribute> attributes)
        {
        return AppendTextWithElementAndAttributesPrivate(source, text, elementName, attributes);
    }

    public static XElement AppendTextWithElementAndAttributes(this XElement source, string text, string elementName, IEnumerable<XAttribute> attributes)
        {
        return AppendTextWithElementAndAttributesPrivate(source, text, elementName, attributes);
    }

    public static XElement AppendTextWithElementAndAttributes(this XNode source, string text, string elementName, IEnumerable<XAttribute> attributes)
        {
        return AppendTextWithElementAndAttributesPrivate(source, text, elementName, attributes);
    }

    public static XElement AppendTextWithElementAndAttributes(this XContainer source, string text, string elementName, IEnumerable<XAttribute> attributes)
        {
        return AppendTextWithElementAndAttributesPrivate(source, text, elementName, attributes);
    }

    public static XElement AppendTextWithElementAndAttributes(this XmlDocument source, string text, string elementName, IEnumerable<XAttribute> attributes)
        {
        return AppendTextWithElementAndAttributesPrivate(source, text, elementName, attributes);
    }

    public static XElement AppendTextWithElementAndAttributes(this XmlElement source, string text, string elementName, IEnumerable<XAttribute> attributes)
        {
        return AppendTextWithElementAndAttributesPrivate(source, text, elementName, attributes);
    }

    public static XElement AppendTextWithElementAndAttributes(this XmlNode source, string text, string elementName, IEnumerable<XAttribute> attributes)
        {
        return AppendTextWithElementAndAttributesPrivate(source, text, elementName, attributes);
    }

    public static XElement AppendTextWithElementAndAttributes(this string source, string text, string elementName, IEnumerable<XAttribute> attributes)
        {
        return AppendTextWithElementAndAttributesPrivate(source, text, elementName, attributes);
    }

    public static XElement AppendTextWithElementAndAttributes(this StringBuilder source, string text, string elementName, IEnumerable<XAttribute> attributes)
        {
        return AppendTextWithElementAndAttributesPrivate(source, text, elementName, attributes);
    }

    public static XElement AppendTextWithElementAndAttributes(this char[] source, string text, string elementName, IEnumerable<XAttribute> attributes)
        {
        return AppendTextWithElementAndAttributesPrivate(source, text, elementName, attributes);
    }

    public static XElement AppendTextWithElementAndAttributes(this byte[] source, string text, string elementName, IEnumerable<XAttribute> attributes)
        {
        return AppendTextWithElementAndAttributesPrivate(source, text, elementName, attributes);
    }

    public static XElement AppendTextWithElementAndAttributes(this Stream source, string text, string elementName, IEnumerable<XAttribute> attributes)
        {
        return AppendTextWithElementAndAttributesPrivate(source, text, elementName, attributes);
    }

    public static XElement AppendTextWithElementAndAttributes(this MemoryStream source, string text, string elementName, IEnumerable<XAttribute> attributes)
        {
        return AppendTextWithElementAndAttributesPrivate(source, text, elementName, attributes);
    }

    public static XElement AppendTextWithElementAndAttributes(this TextReader source, string text, string elementName, IEnumerable<XAttribute> attributes)
        {
        return AppendTextWithElementAndAttributesPrivate(source, text, elementName, attributes);
    }

    public static XElement AppendTextWithElementAndAttributes(this FileInfo source, string text, string elementName, IEnumerable<XAttribute> attributes)
        {
        return AppendTextWithElementAndAttributesPrivate(source, text, elementName, attributes);
    }

    public static XElement AppendTextWithElementAndAttributes(this Uri source, string text, string elementName, IEnumerable<XAttribute> attributes)
        {
        return AppendTextWithElementAndAttributesPrivate(source, text, elementName, attributes);
    }

    public static XElement AppendTextWithElementAndAttributes(this HttpResponseMessage source, string text, string elementName, IEnumerable<XAttribute> attributes)
        {
        return AppendTextWithElementAndAttributesPrivate(source, text, elementName, attributes);
    }

    public static XElement AppendTextWithElementAndAttributes(this HttpContent source, string text, string elementName, IEnumerable<XAttribute> attributes)
        {
        return AppendTextWithElementAndAttributesPrivate(source, text, elementName, attributes);
    }

    public static XElement AppendTextWithElementAndAttributes(this DirectoryInfo source, string text, string elementName, IEnumerable<XAttribute> attributes)
        {
        return AppendTextWithElementAndAttributesPrivate(source, text, elementName, attributes);
    }

    public static XElement AppendTextWithElementAndAttributes(this JsonDocument source, string text, string elementName, IEnumerable<XAttribute> attributes)
        {
        return AppendTextWithElementAndAttributesPrivate(source, text, elementName, attributes);
    }

    public static XElement AppendTextWithElementAndAttributes(this object source, string text, string elementName, IEnumerable<XAttribute> attributes)
        {
        return AppendTextWithElementAndAttributesPrivate(source, text, elementName, attributes);
    }

    private static XElement AppendTextWithElementAndAttributesPrivate(object? __xmlSource, string text, string elementName, IEnumerable<XAttribute> attributes)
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
            ArgumentNullException.ThrowIfNull(text); if (string.IsNullOrWhiteSpace(elementName)) throw new ArgumentException("A non-empty value is required.", nameof(elementName)); ArgumentNullException.ThrowIfNull(attributes); source.Add(new XText(text), new XElement(source.Name.Namespace + elementName, attributes.Select(__LocalFunction0))); return source;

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
            throw new InvalidOperationException("A required argument for AppendTextWithElementAndAttributes was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to AppendTextWithElementAndAttributes is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for AppendTextWithElementAndAttributes.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for AppendTextWithElementAndAttributes.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during AppendTextWithElementAndAttributes.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before AppendTextWithElementAndAttributes completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by AppendTextWithElementAndAttributes.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation AppendTextWithElementAndAttributes could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("AppendTextWithElementAndAttributes could not complete the requested XML operation.", exception);
        }
    }
}