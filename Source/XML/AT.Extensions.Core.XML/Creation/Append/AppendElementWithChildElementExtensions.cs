using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Creation.Append;

public static class AppendElementWithChildElementExtensions
    {
    public static XElement AppendElementWithChildElement(this XDocument source, string elementName, string childName, string? childText = null)
        {
        return AppendElementWithChildElementPrivate(source, elementName, childName, childText);
    }

    public static XElement AppendElementWithChildElement(this XElement source, string elementName, string childName, string? childText = null)
        {
        return AppendElementWithChildElementPrivate(source, elementName, childName, childText);
    }

    public static XElement AppendElementWithChildElement(this XNode source, string elementName, string childName, string? childText = null)
        {
        return AppendElementWithChildElementPrivate(source, elementName, childName, childText);
    }

    public static XElement AppendElementWithChildElement(this XContainer source, string elementName, string childName, string? childText = null)
        {
        return AppendElementWithChildElementPrivate(source, elementName, childName, childText);
    }

    public static XElement AppendElementWithChildElement(this XmlDocument source, string elementName, string childName, string? childText = null)
        {
        return AppendElementWithChildElementPrivate(source, elementName, childName, childText);
    }

    public static XElement AppendElementWithChildElement(this XmlElement source, string elementName, string childName, string? childText = null)
        {
        return AppendElementWithChildElementPrivate(source, elementName, childName, childText);
    }

    public static XElement AppendElementWithChildElement(this XmlNode source, string elementName, string childName, string? childText = null)
        {
        return AppendElementWithChildElementPrivate(source, elementName, childName, childText);
    }

    public static XElement AppendElementWithChildElement(this string source, string elementName, string childName, string? childText = null)
        {
        return AppendElementWithChildElementPrivate(source, elementName, childName, childText);
    }

    public static XElement AppendElementWithChildElement(this StringBuilder source, string elementName, string childName, string? childText = null)
        {
        return AppendElementWithChildElementPrivate(source, elementName, childName, childText);
    }

    public static XElement AppendElementWithChildElement(this char[] source, string elementName, string childName, string? childText = null)
        {
        return AppendElementWithChildElementPrivate(source, elementName, childName, childText);
    }

    public static XElement AppendElementWithChildElement(this byte[] source, string elementName, string childName, string? childText = null)
        {
        return AppendElementWithChildElementPrivate(source, elementName, childName, childText);
    }

    public static XElement AppendElementWithChildElement(this Stream source, string elementName, string childName, string? childText = null)
        {
        return AppendElementWithChildElementPrivate(source, elementName, childName, childText);
    }

    public static XElement AppendElementWithChildElement(this MemoryStream source, string elementName, string childName, string? childText = null)
        {
        return AppendElementWithChildElementPrivate(source, elementName, childName, childText);
    }

    public static XElement AppendElementWithChildElement(this TextReader source, string elementName, string childName, string? childText = null)
        {
        return AppendElementWithChildElementPrivate(source, elementName, childName, childText);
    }

    public static XElement AppendElementWithChildElement(this FileInfo source, string elementName, string childName, string? childText = null)
        {
        return AppendElementWithChildElementPrivate(source, elementName, childName, childText);
    }

    public static XElement AppendElementWithChildElement(this Uri source, string elementName, string childName, string? childText = null)
        {
        return AppendElementWithChildElementPrivate(source, elementName, childName, childText);
    }

    public static XElement AppendElementWithChildElement(this HttpResponseMessage source, string elementName, string childName, string? childText = null)
        {
        return AppendElementWithChildElementPrivate(source, elementName, childName, childText);
    }

    public static XElement AppendElementWithChildElement(this HttpContent source, string elementName, string childName, string? childText = null)
        {
        return AppendElementWithChildElementPrivate(source, elementName, childName, childText);
    }

    public static XElement AppendElementWithChildElement(this DirectoryInfo source, string elementName, string childName, string? childText = null)
        {
        return AppendElementWithChildElementPrivate(source, elementName, childName, childText);
    }

    public static XElement AppendElementWithChildElement(this JsonDocument source, string elementName, string childName, string? childText = null)
        {
        return AppendElementWithChildElementPrivate(source, elementName, childName, childText);
    }

    public static XElement AppendElementWithChildElement(this object source, string elementName, string childName, string? childText = null)
        {
        return AppendElementWithChildElementPrivate(source, elementName, childName, childText);
    }

    private static XElement AppendElementWithChildElementPrivate(object? __xmlSource, string elementName, string childName, string? childText)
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
            if (string.IsNullOrWhiteSpace(elementName)) throw new ArgumentException("A non-empty value is required.", nameof(elementName)); if (string.IsNullOrWhiteSpace(childName)) throw new ArgumentException("A non-empty value is required.", nameof(childName)); source.Add(new XElement(source.Name.Namespace + elementName, new XElement(source.Name.Namespace + childName, childText))); return source;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for AppendElementWithChildElement was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to AppendElementWithChildElement is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for AppendElementWithChildElement.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for AppendElementWithChildElement.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during AppendElementWithChildElement.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before AppendElementWithChildElement completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by AppendElementWithChildElement.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation AppendElementWithChildElement could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("AppendElementWithChildElement could not complete the requested XML operation.", exception);
        }
    }
}