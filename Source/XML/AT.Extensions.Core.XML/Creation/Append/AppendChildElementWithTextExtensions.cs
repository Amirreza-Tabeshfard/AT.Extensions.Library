using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Creation.Append;

public static class AppendChildElementWithTextExtensions
    {
    public static XElement AppendChildElementWithText(this XDocument source, string elementName, string? text = null)
        {
        return AppendChildElementWithTextPrivate(source, elementName, text);
    }

    public static XElement AppendChildElementWithText(this XElement source, string elementName, string? text = null)
        {
        return AppendChildElementWithTextPrivate(source, elementName, text);
    }

    public static XElement AppendChildElementWithText(this XNode source, string elementName, string? text = null)
        {
        return AppendChildElementWithTextPrivate(source, elementName, text);
    }

    public static XElement AppendChildElementWithText(this XContainer source, string elementName, string? text = null)
        {
        return AppendChildElementWithTextPrivate(source, elementName, text);
    }

    public static XElement AppendChildElementWithText(this XmlDocument source, string elementName, string? text = null)
        {
        return AppendChildElementWithTextPrivate(source, elementName, text);
    }

    public static XElement AppendChildElementWithText(this XmlElement source, string elementName, string? text = null)
        {
        return AppendChildElementWithTextPrivate(source, elementName, text);
    }

    public static XElement AppendChildElementWithText(this XmlNode source, string elementName, string? text = null)
        {
        return AppendChildElementWithTextPrivate(source, elementName, text);
    }

    public static XElement AppendChildElementWithText(this string source, string elementName, string? text = null)
        {
        return AppendChildElementWithTextPrivate(source, elementName, text);
    }

    public static XElement AppendChildElementWithText(this StringBuilder source, string elementName, string? text = null)
        {
        return AppendChildElementWithTextPrivate(source, elementName, text);
    }

    public static XElement AppendChildElementWithText(this char[] source, string elementName, string? text = null)
        {
        return AppendChildElementWithTextPrivate(source, elementName, text);
    }

    public static XElement AppendChildElementWithText(this byte[] source, string elementName, string? text = null)
        {
        return AppendChildElementWithTextPrivate(source, elementName, text);
    }

    public static XElement AppendChildElementWithText(this Stream source, string elementName, string? text = null)
        {
        return AppendChildElementWithTextPrivate(source, elementName, text);
    }

    public static XElement AppendChildElementWithText(this MemoryStream source, string elementName, string? text = null)
        {
        return AppendChildElementWithTextPrivate(source, elementName, text);
    }

    public static XElement AppendChildElementWithText(this TextReader source, string elementName, string? text = null)
        {
        return AppendChildElementWithTextPrivate(source, elementName, text);
    }

    public static XElement AppendChildElementWithText(this FileInfo source, string elementName, string? text = null)
        {
        return AppendChildElementWithTextPrivate(source, elementName, text);
    }

    public static XElement AppendChildElementWithText(this Uri source, string elementName, string? text = null)
        {
        return AppendChildElementWithTextPrivate(source, elementName, text);
    }

    public static XElement AppendChildElementWithText(this HttpResponseMessage source, string elementName, string? text = null)
        {
        return AppendChildElementWithTextPrivate(source, elementName, text);
    }

    public static XElement AppendChildElementWithText(this HttpContent source, string elementName, string? text = null)
        {
        return AppendChildElementWithTextPrivate(source, elementName, text);
    }

    public static XElement AppendChildElementWithText(this DirectoryInfo source, string elementName, string? text = null)
        {
        return AppendChildElementWithTextPrivate(source, elementName, text);
    }

    public static XElement AppendChildElementWithText(this JsonDocument source, string elementName, string? text = null)
        {
        return AppendChildElementWithTextPrivate(source, elementName, text);
    }

    public static XElement AppendChildElementWithText(this object source, string elementName, string? text = null)
        {
        return AppendChildElementWithTextPrivate(source, elementName, text);
    }

    private static XElement AppendChildElementWithTextPrivate(object? __xmlSource, string elementName, string? text)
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
            if (string.IsNullOrWhiteSpace(elementName)) throw new ArgumentException("A non-empty value is required.", nameof(elementName)); source.Add(new XElement(source.Name.Namespace + elementName, text)); return source;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for AppendChildElementWithText was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to AppendChildElementWithText is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for AppendChildElementWithText.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for AppendChildElementWithText.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during AppendChildElementWithText.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before AppendChildElementWithText completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by AppendChildElementWithText.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation AppendChildElementWithText could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("AppendChildElementWithText could not complete the requested XML operation.", exception);
        }
    }
}