using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Creation.Append;

public static class AppendElementWithTextExtensions
    {
    public static XElement AppendElementWithText(this XDocument source, string elementName, string text)
        {
        return AppendElementWithTextPrivate(source, elementName, text);
    }

    public static XElement AppendElementWithText(this XElement source, string elementName, string text)
        {
        return AppendElementWithTextPrivate(source, elementName, text);
    }

    public static XElement AppendElementWithText(this XNode source, string elementName, string text)
        {
        return AppendElementWithTextPrivate(source, elementName, text);
    }

    public static XElement AppendElementWithText(this XContainer source, string elementName, string text)
        {
        return AppendElementWithTextPrivate(source, elementName, text);
    }

    public static XElement AppendElementWithText(this XmlDocument source, string elementName, string text)
        {
        return AppendElementWithTextPrivate(source, elementName, text);
    }

    public static XElement AppendElementWithText(this XmlElement source, string elementName, string text)
        {
        return AppendElementWithTextPrivate(source, elementName, text);
    }

    public static XElement AppendElementWithText(this XmlNode source, string elementName, string text)
        {
        return AppendElementWithTextPrivate(source, elementName, text);
    }

    public static XElement AppendElementWithText(this string source, string elementName, string text)
        {
        return AppendElementWithTextPrivate(source, elementName, text);
    }

    public static XElement AppendElementWithText(this StringBuilder source, string elementName, string text)
        {
        return AppendElementWithTextPrivate(source, elementName, text);
    }

    public static XElement AppendElementWithText(this char[] source, string elementName, string text)
        {
        return AppendElementWithTextPrivate(source, elementName, text);
    }

    public static XElement AppendElementWithText(this byte[] source, string elementName, string text)
        {
        return AppendElementWithTextPrivate(source, elementName, text);
    }

    public static XElement AppendElementWithText(this Stream source, string elementName, string text)
        {
        return AppendElementWithTextPrivate(source, elementName, text);
    }

    public static XElement AppendElementWithText(this MemoryStream source, string elementName, string text)
        {
        return AppendElementWithTextPrivate(source, elementName, text);
    }

    public static XElement AppendElementWithText(this TextReader source, string elementName, string text)
        {
        return AppendElementWithTextPrivate(source, elementName, text);
    }

    public static XElement AppendElementWithText(this FileInfo source, string elementName, string text)
        {
        return AppendElementWithTextPrivate(source, elementName, text);
    }

    public static XElement AppendElementWithText(this Uri source, string elementName, string text)
        {
        return AppendElementWithTextPrivate(source, elementName, text);
    }

    public static XElement AppendElementWithText(this HttpResponseMessage source, string elementName, string text)
        {
        return AppendElementWithTextPrivate(source, elementName, text);
    }

    public static XElement AppendElementWithText(this HttpContent source, string elementName, string text)
        {
        return AppendElementWithTextPrivate(source, elementName, text);
    }

    public static XElement AppendElementWithText(this DirectoryInfo source, string elementName, string text)
        {
        return AppendElementWithTextPrivate(source, elementName, text);
    }

    public static XElement AppendElementWithText(this JsonDocument source, string elementName, string text)
        {
        return AppendElementWithTextPrivate(source, elementName, text);
    }

    public static XElement AppendElementWithText(this object source, string elementName, string text)
        {
        return AppendElementWithTextPrivate(source, elementName, text);
    }

    private static XElement AppendElementWithTextPrivate(object? __xmlSource, string elementName, string text)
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
            throw new InvalidOperationException("A required argument for AppendElementWithText was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to AppendElementWithText is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for AppendElementWithText.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for AppendElementWithText.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during AppendElementWithText.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before AppendElementWithText completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by AppendElementWithText.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation AppendElementWithText could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("AppendElementWithText could not complete the requested XML operation.", exception);
        }
    }
}