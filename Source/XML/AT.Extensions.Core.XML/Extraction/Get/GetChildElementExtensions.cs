using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Get;

public static class GetChildElementExtensions
    {
    public static XElement? GetChildElement(this XDocument source, string elementName)
        {
        return GetChildElementPrivate(source, elementName);
    }

    public static XElement? GetChildElement(this XElement source, string elementName)
        {
        return GetChildElementPrivate(source, elementName);
    }

    public static XElement? GetChildElement(this XNode source, string elementName)
        {
        return GetChildElementPrivate(source, elementName);
    }

    public static XElement? GetChildElement(this XContainer source, string elementName)
        {
        return GetChildElementPrivate(source, elementName);
    }

    public static XElement? GetChildElement(this XmlDocument source, string elementName)
        {
        return GetChildElementPrivate(source, elementName);
    }

    public static XElement? GetChildElement(this XmlElement source, string elementName)
        {
        return GetChildElementPrivate(source, elementName);
    }

    public static XElement? GetChildElement(this XmlNode source, string elementName)
        {
        return GetChildElementPrivate(source, elementName);
    }

    public static XElement? GetChildElement(this string source, string elementName)
        {
        return GetChildElementPrivate(source, elementName);
    }

    public static XElement? GetChildElement(this StringBuilder source, string elementName)
        {
        return GetChildElementPrivate(source, elementName);
    }

    public static XElement? GetChildElement(this char[] source, string elementName)
        {
        return GetChildElementPrivate(source, elementName);
    }

    public static XElement? GetChildElement(this byte[] source, string elementName)
        {
        return GetChildElementPrivate(source, elementName);
    }

    public static XElement? GetChildElement(this Stream source, string elementName)
        {
        return GetChildElementPrivate(source, elementName);
    }

    public static XElement? GetChildElement(this MemoryStream source, string elementName)
        {
        return GetChildElementPrivate(source, elementName);
    }

    public static XElement? GetChildElement(this TextReader source, string elementName)
        {
        return GetChildElementPrivate(source, elementName);
    }

    public static XElement? GetChildElement(this FileInfo source, string elementName)
        {
        return GetChildElementPrivate(source, elementName);
    }

    public static XElement? GetChildElement(this Uri source, string elementName)
        {
        return GetChildElementPrivate(source, elementName);
    }

    public static XElement? GetChildElement(this HttpResponseMessage source, string elementName)
        {
        return GetChildElementPrivate(source, elementName);
    }

    public static XElement? GetChildElement(this HttpContent source, string elementName)
        {
        return GetChildElementPrivate(source, elementName);
    }

    public static XElement? GetChildElement(this DirectoryInfo source, string elementName)
        {
        return GetChildElementPrivate(source, elementName);
    }

    public static XElement? GetChildElement(this JsonDocument source, string elementName)
        {
        return GetChildElementPrivate(source, elementName);
    }

    public static XElement? GetChildElement(this object source, string elementName)
        {
        return GetChildElementPrivate(source, elementName);
    }

    private static XElement? GetChildElementPrivate(object? __xmlSource, string elementName)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); if (string.IsNullOrWhiteSpace(elementName)) throw new ArgumentException("Value cannot be null or whitespace.", nameof(elementName)); return source.Elements().FirstOrDefault(__LocalFunction0);

            Boolean __LocalFunction0(XElement e)
                {
            return e.Name.LocalName == elementName;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for GetChildElement was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GetChildElement is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GetChildElement.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GetChildElement.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GetChildElement.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GetChildElement completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GetChildElement.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GetChildElement could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GetChildElement could not complete the requested XML operation.", exception);
        }
    }
}