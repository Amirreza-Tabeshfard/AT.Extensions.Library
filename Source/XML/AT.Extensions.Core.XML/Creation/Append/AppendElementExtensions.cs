using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Creation.Append;

public static class AppendElementExtensions
    {
    public static XElement AppendElement(this XDocument source, string elementName, string? text = null, string? namespaceUri = null)
        {
        return AppendElementPrivate(source, elementName, text, namespaceUri);
    }

    public static XElement AppendElement(this XElement source, string elementName, string? text = null, string? namespaceUri = null)
        {
        return AppendElementPrivate(source, elementName, text, namespaceUri);
    }

    public static XElement AppendElement(this XNode source, string elementName, string? text = null, string? namespaceUri = null)
        {
        return AppendElementPrivate(source, elementName, text, namespaceUri);
    }

    public static XElement AppendElement(this XContainer source, string elementName, string? text = null, string? namespaceUri = null)
        {
        return AppendElementPrivate(source, elementName, text, namespaceUri);
    }

    public static XElement AppendElement(this XmlDocument source, string elementName, string? text = null, string? namespaceUri = null)
        {
        return AppendElementPrivate(source, elementName, text, namespaceUri);
    }

    public static XElement AppendElement(this XmlElement source, string elementName, string? text = null, string? namespaceUri = null)
        {
        return AppendElementPrivate(source, elementName, text, namespaceUri);
    }

    public static XElement AppendElement(this XmlNode source, string elementName, string? text = null, string? namespaceUri = null)
        {
        return AppendElementPrivate(source, elementName, text, namespaceUri);
    }

    public static XElement AppendElement(this string source, string elementName, string? text = null, string? namespaceUri = null)
        {
        return AppendElementPrivate(source, elementName, text, namespaceUri);
    }

    public static XElement AppendElement(this StringBuilder source, string elementName, string? text = null, string? namespaceUri = null)
        {
        return AppendElementPrivate(source, elementName, text, namespaceUri);
    }

    public static XElement AppendElement(this char[] source, string elementName, string? text = null, string? namespaceUri = null)
        {
        return AppendElementPrivate(source, elementName, text, namespaceUri);
    }

    public static XElement AppendElement(this byte[] source, string elementName, string? text = null, string? namespaceUri = null)
        {
        return AppendElementPrivate(source, elementName, text, namespaceUri);
    }

    public static XElement AppendElement(this Stream source, string elementName, string? text = null, string? namespaceUri = null)
        {
        return AppendElementPrivate(source, elementName, text, namespaceUri);
    }

    public static XElement AppendElement(this MemoryStream source, string elementName, string? text = null, string? namespaceUri = null)
        {
        return AppendElementPrivate(source, elementName, text, namespaceUri);
    }

    public static XElement AppendElement(this TextReader source, string elementName, string? text = null, string? namespaceUri = null)
        {
        return AppendElementPrivate(source, elementName, text, namespaceUri);
    }

    public static XElement AppendElement(this FileInfo source, string elementName, string? text = null, string? namespaceUri = null)
        {
        return AppendElementPrivate(source, elementName, text, namespaceUri);
    }

    public static XElement AppendElement(this Uri source, string elementName, string? text = null, string? namespaceUri = null)
        {
        return AppendElementPrivate(source, elementName, text, namespaceUri);
    }

    public static XElement AppendElement(this HttpResponseMessage source, string elementName, string? text = null, string? namespaceUri = null)
        {
        return AppendElementPrivate(source, elementName, text, namespaceUri);
    }

    public static XElement AppendElement(this HttpContent source, string elementName, string? text = null, string? namespaceUri = null)
        {
        return AppendElementPrivate(source, elementName, text, namespaceUri);
    }

    public static XElement AppendElement(this DirectoryInfo source, string elementName, string? text = null, string? namespaceUri = null)
        {
        return AppendElementPrivate(source, elementName, text, namespaceUri);
    }

    public static XElement AppendElement(this JsonDocument source, string elementName, string? text = null, string? namespaceUri = null)
        {
        return AppendElementPrivate(source, elementName, text, namespaceUri);
    }

    public static XElement AppendElement(this object source, string elementName, string? text = null, string? namespaceUri = null)
        {
        return AppendElementPrivate(source, elementName, text, namespaceUri);
    }

    private static XElement AppendElementPrivate(object? __xmlSource, string elementName, string? text, string? namespaceUri)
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
            if (string.IsNullOrWhiteSpace(elementName)) throw new ArgumentException("A non-empty value is required.", nameof(elementName)); var ns = namespaceUri is null ? source.Name.Namespace : XNamespace.Get(namespaceUri); source.Add(new XElement(ns + elementName, text)); return source;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for AppendElement was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to AppendElement is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for AppendElement.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for AppendElement.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during AppendElement.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before AppendElement completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by AppendElement.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation AppendElement could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("AppendElement could not complete the requested XML operation.", exception);
        }
    }
}