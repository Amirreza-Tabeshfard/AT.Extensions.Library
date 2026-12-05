using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Creation.Append;

public static class AppendElementWithMultipleAttributesAndTextExtensions
    {
    public static XElement AppendElementWithMultipleAttributesAndText(this XDocument source, string elementName, IReadOnlyDictionary<string, string> attributes, string text)
        {
        return AppendElementWithMultipleAttributesAndTextPrivate(source, elementName, attributes, text);
    }

    public static XElement AppendElementWithMultipleAttributesAndText(this XElement source, string elementName, IReadOnlyDictionary<string, string> attributes, string text)
        {
        return AppendElementWithMultipleAttributesAndTextPrivate(source, elementName, attributes, text);
    }

    public static XElement AppendElementWithMultipleAttributesAndText(this XNode source, string elementName, IReadOnlyDictionary<string, string> attributes, string text)
        {
        return AppendElementWithMultipleAttributesAndTextPrivate(source, elementName, attributes, text);
    }

    public static XElement AppendElementWithMultipleAttributesAndText(this XContainer source, string elementName, IReadOnlyDictionary<string, string> attributes, string text)
        {
        return AppendElementWithMultipleAttributesAndTextPrivate(source, elementName, attributes, text);
    }

    public static XElement AppendElementWithMultipleAttributesAndText(this XmlDocument source, string elementName, IReadOnlyDictionary<string, string> attributes, string text)
        {
        return AppendElementWithMultipleAttributesAndTextPrivate(source, elementName, attributes, text);
    }

    public static XElement AppendElementWithMultipleAttributesAndText(this XmlElement source, string elementName, IReadOnlyDictionary<string, string> attributes, string text)
        {
        return AppendElementWithMultipleAttributesAndTextPrivate(source, elementName, attributes, text);
    }

    public static XElement AppendElementWithMultipleAttributesAndText(this XmlNode source, string elementName, IReadOnlyDictionary<string, string> attributes, string text)
        {
        return AppendElementWithMultipleAttributesAndTextPrivate(source, elementName, attributes, text);
    }

    public static XElement AppendElementWithMultipleAttributesAndText(this string source, string elementName, IReadOnlyDictionary<string, string> attributes, string text)
        {
        return AppendElementWithMultipleAttributesAndTextPrivate(source, elementName, attributes, text);
    }

    public static XElement AppendElementWithMultipleAttributesAndText(this StringBuilder source, string elementName, IReadOnlyDictionary<string, string> attributes, string text)
        {
        return AppendElementWithMultipleAttributesAndTextPrivate(source, elementName, attributes, text);
    }

    public static XElement AppendElementWithMultipleAttributesAndText(this char[] source, string elementName, IReadOnlyDictionary<string, string> attributes, string text)
        {
        return AppendElementWithMultipleAttributesAndTextPrivate(source, elementName, attributes, text);
    }

    public static XElement AppendElementWithMultipleAttributesAndText(this byte[] source, string elementName, IReadOnlyDictionary<string, string> attributes, string text)
        {
        return AppendElementWithMultipleAttributesAndTextPrivate(source, elementName, attributes, text);
    }

    public static XElement AppendElementWithMultipleAttributesAndText(this Stream source, string elementName, IReadOnlyDictionary<string, string> attributes, string text)
        {
        return AppendElementWithMultipleAttributesAndTextPrivate(source, elementName, attributes, text);
    }

    public static XElement AppendElementWithMultipleAttributesAndText(this MemoryStream source, string elementName, IReadOnlyDictionary<string, string> attributes, string text)
        {
        return AppendElementWithMultipleAttributesAndTextPrivate(source, elementName, attributes, text);
    }

    public static XElement AppendElementWithMultipleAttributesAndText(this TextReader source, string elementName, IReadOnlyDictionary<string, string> attributes, string text)
        {
        return AppendElementWithMultipleAttributesAndTextPrivate(source, elementName, attributes, text);
    }

    public static XElement AppendElementWithMultipleAttributesAndText(this FileInfo source, string elementName, IReadOnlyDictionary<string, string> attributes, string text)
        {
        return AppendElementWithMultipleAttributesAndTextPrivate(source, elementName, attributes, text);
    }

    public static XElement AppendElementWithMultipleAttributesAndText(this Uri source, string elementName, IReadOnlyDictionary<string, string> attributes, string text)
        {
        return AppendElementWithMultipleAttributesAndTextPrivate(source, elementName, attributes, text);
    }

    public static XElement AppendElementWithMultipleAttributesAndText(this HttpResponseMessage source, string elementName, IReadOnlyDictionary<string, string> attributes, string text)
        {
        return AppendElementWithMultipleAttributesAndTextPrivate(source, elementName, attributes, text);
    }

    public static XElement AppendElementWithMultipleAttributesAndText(this HttpContent source, string elementName, IReadOnlyDictionary<string, string> attributes, string text)
        {
        return AppendElementWithMultipleAttributesAndTextPrivate(source, elementName, attributes, text);
    }

    public static XElement AppendElementWithMultipleAttributesAndText(this DirectoryInfo source, string elementName, IReadOnlyDictionary<string, string> attributes, string text)
        {
        return AppendElementWithMultipleAttributesAndTextPrivate(source, elementName, attributes, text);
    }

    public static XElement AppendElementWithMultipleAttributesAndText(this JsonDocument source, string elementName, IReadOnlyDictionary<string, string> attributes, string text)
        {
        return AppendElementWithMultipleAttributesAndTextPrivate(source, elementName, attributes, text);
    }

    public static XElement AppendElementWithMultipleAttributesAndText(this object source, string elementName, IReadOnlyDictionary<string, string> attributes, string text)
        {
        return AppendElementWithMultipleAttributesAndTextPrivate(source, elementName, attributes, text);
    }

    private static XElement AppendElementWithMultipleAttributesAndTextPrivate(object? __xmlSource, string elementName, IReadOnlyDictionary<string, string> attributes, string text)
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
            if (string.IsNullOrWhiteSpace(elementName)) throw new ArgumentException("A non-empty value is required.", nameof(elementName)); ArgumentNullException.ThrowIfNull(attributes); var child = new XElement(source.Name.Namespace + elementName, attributes.Select(__LocalFunction0), new XText(text ?? string.Empty)); source.Add(child); return source;

            XAttribute __LocalFunction0(KeyValuePair<String, String> p)
                {
            return new XAttribute(p.Key, p.Value);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for AppendElementWithMultipleAttributesAndText was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to AppendElementWithMultipleAttributesAndText is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for AppendElementWithMultipleAttributesAndText.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for AppendElementWithMultipleAttributesAndText.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during AppendElementWithMultipleAttributesAndText.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before AppendElementWithMultipleAttributesAndText completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by AppendElementWithMultipleAttributesAndText.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation AppendElementWithMultipleAttributesAndText could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("AppendElementWithMultipleAttributesAndText could not complete the requested XML operation.", exception);
        }
    }
}