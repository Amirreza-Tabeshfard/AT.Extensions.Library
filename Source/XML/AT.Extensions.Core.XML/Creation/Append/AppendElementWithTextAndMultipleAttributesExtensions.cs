using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Creation.Append;

public static class AppendElementWithTextAndMultipleAttributesExtensions
    {
    public static XElement AppendElementWithTextAndMultipleAttributes(this XDocument source, string elementName, string text, IReadOnlyDictionary<string, string> attributes)
        {
        return AppendElementWithTextAndMultipleAttributesPrivate(source, elementName, text, attributes);
    }

    public static XElement AppendElementWithTextAndMultipleAttributes(this XElement source, string elementName, string text, IReadOnlyDictionary<string, string> attributes)
        {
        return AppendElementWithTextAndMultipleAttributesPrivate(source, elementName, text, attributes);
    }

    public static XElement AppendElementWithTextAndMultipleAttributes(this XNode source, string elementName, string text, IReadOnlyDictionary<string, string> attributes)
        {
        return AppendElementWithTextAndMultipleAttributesPrivate(source, elementName, text, attributes);
    }

    public static XElement AppendElementWithTextAndMultipleAttributes(this XContainer source, string elementName, string text, IReadOnlyDictionary<string, string> attributes)
        {
        return AppendElementWithTextAndMultipleAttributesPrivate(source, elementName, text, attributes);
    }

    public static XElement AppendElementWithTextAndMultipleAttributes(this XmlDocument source, string elementName, string text, IReadOnlyDictionary<string, string> attributes)
        {
        return AppendElementWithTextAndMultipleAttributesPrivate(source, elementName, text, attributes);
    }

    public static XElement AppendElementWithTextAndMultipleAttributes(this XmlElement source, string elementName, string text, IReadOnlyDictionary<string, string> attributes)
        {
        return AppendElementWithTextAndMultipleAttributesPrivate(source, elementName, text, attributes);
    }

    public static XElement AppendElementWithTextAndMultipleAttributes(this XmlNode source, string elementName, string text, IReadOnlyDictionary<string, string> attributes)
        {
        return AppendElementWithTextAndMultipleAttributesPrivate(source, elementName, text, attributes);
    }

    public static XElement AppendElementWithTextAndMultipleAttributes(this string source, string elementName, string text, IReadOnlyDictionary<string, string> attributes)
        {
        return AppendElementWithTextAndMultipleAttributesPrivate(source, elementName, text, attributes);
    }

    public static XElement AppendElementWithTextAndMultipleAttributes(this StringBuilder source, string elementName, string text, IReadOnlyDictionary<string, string> attributes)
        {
        return AppendElementWithTextAndMultipleAttributesPrivate(source, elementName, text, attributes);
    }

    public static XElement AppendElementWithTextAndMultipleAttributes(this char[] source, string elementName, string text, IReadOnlyDictionary<string, string> attributes)
        {
        return AppendElementWithTextAndMultipleAttributesPrivate(source, elementName, text, attributes);
    }

    public static XElement AppendElementWithTextAndMultipleAttributes(this byte[] source, string elementName, string text, IReadOnlyDictionary<string, string> attributes)
        {
        return AppendElementWithTextAndMultipleAttributesPrivate(source, elementName, text, attributes);
    }

    public static XElement AppendElementWithTextAndMultipleAttributes(this Stream source, string elementName, string text, IReadOnlyDictionary<string, string> attributes)
        {
        return AppendElementWithTextAndMultipleAttributesPrivate(source, elementName, text, attributes);
    }

    public static XElement AppendElementWithTextAndMultipleAttributes(this MemoryStream source, string elementName, string text, IReadOnlyDictionary<string, string> attributes)
        {
        return AppendElementWithTextAndMultipleAttributesPrivate(source, elementName, text, attributes);
    }

    public static XElement AppendElementWithTextAndMultipleAttributes(this TextReader source, string elementName, string text, IReadOnlyDictionary<string, string> attributes)
        {
        return AppendElementWithTextAndMultipleAttributesPrivate(source, elementName, text, attributes);
    }

    public static XElement AppendElementWithTextAndMultipleAttributes(this FileInfo source, string elementName, string text, IReadOnlyDictionary<string, string> attributes)
        {
        return AppendElementWithTextAndMultipleAttributesPrivate(source, elementName, text, attributes);
    }

    public static XElement AppendElementWithTextAndMultipleAttributes(this Uri source, string elementName, string text, IReadOnlyDictionary<string, string> attributes)
        {
        return AppendElementWithTextAndMultipleAttributesPrivate(source, elementName, text, attributes);
    }

    public static XElement AppendElementWithTextAndMultipleAttributes(this HttpResponseMessage source, string elementName, string text, IReadOnlyDictionary<string, string> attributes)
        {
        return AppendElementWithTextAndMultipleAttributesPrivate(source, elementName, text, attributes);
    }

    public static XElement AppendElementWithTextAndMultipleAttributes(this HttpContent source, string elementName, string text, IReadOnlyDictionary<string, string> attributes)
        {
        return AppendElementWithTextAndMultipleAttributesPrivate(source, elementName, text, attributes);
    }

    public static XElement AppendElementWithTextAndMultipleAttributes(this DirectoryInfo source, string elementName, string text, IReadOnlyDictionary<string, string> attributes)
        {
        return AppendElementWithTextAndMultipleAttributesPrivate(source, elementName, text, attributes);
    }

    public static XElement AppendElementWithTextAndMultipleAttributes(this JsonDocument source, string elementName, string text, IReadOnlyDictionary<string, string> attributes)
        {
        return AppendElementWithTextAndMultipleAttributesPrivate(source, elementName, text, attributes);
    }

    public static XElement AppendElementWithTextAndMultipleAttributes(this object source, string elementName, string text, IReadOnlyDictionary<string, string> attributes)
        {
        return AppendElementWithTextAndMultipleAttributesPrivate(source, elementName, text, attributes);
    }

    private static XElement AppendElementWithTextAndMultipleAttributesPrivate(object? __xmlSource, string elementName, string text, IReadOnlyDictionary<string, string> attributes)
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
            throw new InvalidOperationException("A required argument for AppendElementWithTextAndMultipleAttributes was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to AppendElementWithTextAndMultipleAttributes is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for AppendElementWithTextAndMultipleAttributes.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for AppendElementWithTextAndMultipleAttributes.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during AppendElementWithTextAndMultipleAttributes.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before AppendElementWithTextAndMultipleAttributes completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by AppendElementWithTextAndMultipleAttributes.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation AppendElementWithTextAndMultipleAttributes could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("AppendElementWithTextAndMultipleAttributes could not complete the requested XML operation.", exception);
        }
    }
}