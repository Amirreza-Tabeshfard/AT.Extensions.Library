using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Creation.Append;

public static class AppendElementWithMultipleAttributesExtensions
    {
    public static XElement AppendElementWithMultipleAttributes(this XDocument source, string elementName, IReadOnlyDictionary<string, string> attributes)
        {
        return AppendElementWithMultipleAttributesPrivate(source, elementName, attributes);
    }

    public static XElement AppendElementWithMultipleAttributes(this XElement source, string elementName, IReadOnlyDictionary<string, string> attributes)
        {
        return AppendElementWithMultipleAttributesPrivate(source, elementName, attributes);
    }

    public static XElement AppendElementWithMultipleAttributes(this XNode source, string elementName, IReadOnlyDictionary<string, string> attributes)
        {
        return AppendElementWithMultipleAttributesPrivate(source, elementName, attributes);
    }

    public static XElement AppendElementWithMultipleAttributes(this XContainer source, string elementName, IReadOnlyDictionary<string, string> attributes)
        {
        return AppendElementWithMultipleAttributesPrivate(source, elementName, attributes);
    }

    public static XElement AppendElementWithMultipleAttributes(this XmlDocument source, string elementName, IReadOnlyDictionary<string, string> attributes)
        {
        return AppendElementWithMultipleAttributesPrivate(source, elementName, attributes);
    }

    public static XElement AppendElementWithMultipleAttributes(this XmlElement source, string elementName, IReadOnlyDictionary<string, string> attributes)
        {
        return AppendElementWithMultipleAttributesPrivate(source, elementName, attributes);
    }

    public static XElement AppendElementWithMultipleAttributes(this XmlNode source, string elementName, IReadOnlyDictionary<string, string> attributes)
        {
        return AppendElementWithMultipleAttributesPrivate(source, elementName, attributes);
    }

    public static XElement AppendElementWithMultipleAttributes(this string source, string elementName, IReadOnlyDictionary<string, string> attributes)
        {
        return AppendElementWithMultipleAttributesPrivate(source, elementName, attributes);
    }

    public static XElement AppendElementWithMultipleAttributes(this StringBuilder source, string elementName, IReadOnlyDictionary<string, string> attributes)
        {
        return AppendElementWithMultipleAttributesPrivate(source, elementName, attributes);
    }

    public static XElement AppendElementWithMultipleAttributes(this char[] source, string elementName, IReadOnlyDictionary<string, string> attributes)
        {
        return AppendElementWithMultipleAttributesPrivate(source, elementName, attributes);
    }

    public static XElement AppendElementWithMultipleAttributes(this byte[] source, string elementName, IReadOnlyDictionary<string, string> attributes)
        {
        return AppendElementWithMultipleAttributesPrivate(source, elementName, attributes);
    }

    public static XElement AppendElementWithMultipleAttributes(this Stream source, string elementName, IReadOnlyDictionary<string, string> attributes)
        {
        return AppendElementWithMultipleAttributesPrivate(source, elementName, attributes);
    }

    public static XElement AppendElementWithMultipleAttributes(this MemoryStream source, string elementName, IReadOnlyDictionary<string, string> attributes)
        {
        return AppendElementWithMultipleAttributesPrivate(source, elementName, attributes);
    }

    public static XElement AppendElementWithMultipleAttributes(this TextReader source, string elementName, IReadOnlyDictionary<string, string> attributes)
        {
        return AppendElementWithMultipleAttributesPrivate(source, elementName, attributes);
    }

    public static XElement AppendElementWithMultipleAttributes(this FileInfo source, string elementName, IReadOnlyDictionary<string, string> attributes)
        {
        return AppendElementWithMultipleAttributesPrivate(source, elementName, attributes);
    }

    public static XElement AppendElementWithMultipleAttributes(this Uri source, string elementName, IReadOnlyDictionary<string, string> attributes)
        {
        return AppendElementWithMultipleAttributesPrivate(source, elementName, attributes);
    }

    public static XElement AppendElementWithMultipleAttributes(this HttpResponseMessage source, string elementName, IReadOnlyDictionary<string, string> attributes)
        {
        return AppendElementWithMultipleAttributesPrivate(source, elementName, attributes);
    }

    public static XElement AppendElementWithMultipleAttributes(this HttpContent source, string elementName, IReadOnlyDictionary<string, string> attributes)
        {
        return AppendElementWithMultipleAttributesPrivate(source, elementName, attributes);
    }

    public static XElement AppendElementWithMultipleAttributes(this DirectoryInfo source, string elementName, IReadOnlyDictionary<string, string> attributes)
        {
        return AppendElementWithMultipleAttributesPrivate(source, elementName, attributes);
    }

    public static XElement AppendElementWithMultipleAttributes(this JsonDocument source, string elementName, IReadOnlyDictionary<string, string> attributes)
        {
        return AppendElementWithMultipleAttributesPrivate(source, elementName, attributes);
    }

    public static XElement AppendElementWithMultipleAttributes(this object source, string elementName, IReadOnlyDictionary<string, string> attributes)
        {
        return AppendElementWithMultipleAttributesPrivate(source, elementName, attributes);
    }

    private static XElement AppendElementWithMultipleAttributesPrivate(object? __xmlSource, string elementName, IReadOnlyDictionary<string, string> attributes)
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
            throw new InvalidOperationException("A required argument for AppendElementWithMultipleAttributes was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to AppendElementWithMultipleAttributes is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for AppendElementWithMultipleAttributes.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for AppendElementWithMultipleAttributes.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during AppendElementWithMultipleAttributes.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before AppendElementWithMultipleAttributes completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by AppendElementWithMultipleAttributes.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation AppendElementWithMultipleAttributes could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("AppendElementWithMultipleAttributes could not complete the requested XML operation.", exception);
        }
    }
}