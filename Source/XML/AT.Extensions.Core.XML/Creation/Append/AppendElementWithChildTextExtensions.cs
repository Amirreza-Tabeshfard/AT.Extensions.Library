using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Creation.Append;

public static class AppendElementWithChildTextExtensions
    {
    public static XElement AppendElementWithChildText(this XDocument source, string elementName, string childText)
        {
        return AppendElementWithChildTextPrivate(source, elementName, childText);
    }

    public static XElement AppendElementWithChildText(this XElement source, string elementName, string childText)
        {
        return AppendElementWithChildTextPrivate(source, elementName, childText);
    }

    public static XElement AppendElementWithChildText(this XNode source, string elementName, string childText)
        {
        return AppendElementWithChildTextPrivate(source, elementName, childText);
    }

    public static XElement AppendElementWithChildText(this XContainer source, string elementName, string childText)
        {
        return AppendElementWithChildTextPrivate(source, elementName, childText);
    }

    public static XElement AppendElementWithChildText(this XmlDocument source, string elementName, string childText)
        {
        return AppendElementWithChildTextPrivate(source, elementName, childText);
    }

    public static XElement AppendElementWithChildText(this XmlElement source, string elementName, string childText)
        {
        return AppendElementWithChildTextPrivate(source, elementName, childText);
    }

    public static XElement AppendElementWithChildText(this XmlNode source, string elementName, string childText)
        {
        return AppendElementWithChildTextPrivate(source, elementName, childText);
    }

    public static XElement AppendElementWithChildText(this string source, string elementName, string childText)
        {
        return AppendElementWithChildTextPrivate(source, elementName, childText);
    }

    public static XElement AppendElementWithChildText(this StringBuilder source, string elementName, string childText)
        {
        return AppendElementWithChildTextPrivate(source, elementName, childText);
    }

    public static XElement AppendElementWithChildText(this char[] source, string elementName, string childText)
        {
        return AppendElementWithChildTextPrivate(source, elementName, childText);
    }

    public static XElement AppendElementWithChildText(this byte[] source, string elementName, string childText)
        {
        return AppendElementWithChildTextPrivate(source, elementName, childText);
    }

    public static XElement AppendElementWithChildText(this Stream source, string elementName, string childText)
        {
        return AppendElementWithChildTextPrivate(source, elementName, childText);
    }

    public static XElement AppendElementWithChildText(this MemoryStream source, string elementName, string childText)
        {
        return AppendElementWithChildTextPrivate(source, elementName, childText);
    }

    public static XElement AppendElementWithChildText(this TextReader source, string elementName, string childText)
        {
        return AppendElementWithChildTextPrivate(source, elementName, childText);
    }

    public static XElement AppendElementWithChildText(this FileInfo source, string elementName, string childText)
        {
        return AppendElementWithChildTextPrivate(source, elementName, childText);
    }

    public static XElement AppendElementWithChildText(this Uri source, string elementName, string childText)
        {
        return AppendElementWithChildTextPrivate(source, elementName, childText);
    }

    public static XElement AppendElementWithChildText(this HttpResponseMessage source, string elementName, string childText)
        {
        return AppendElementWithChildTextPrivate(source, elementName, childText);
    }

    public static XElement AppendElementWithChildText(this HttpContent source, string elementName, string childText)
        {
        return AppendElementWithChildTextPrivate(source, elementName, childText);
    }

    public static XElement AppendElementWithChildText(this DirectoryInfo source, string elementName, string childText)
        {
        return AppendElementWithChildTextPrivate(source, elementName, childText);
    }

    public static XElement AppendElementWithChildText(this JsonDocument source, string elementName, string childText)
        {
        return AppendElementWithChildTextPrivate(source, elementName, childText);
    }

    public static XElement AppendElementWithChildText(this object source, string elementName, string childText)
        {
        return AppendElementWithChildTextPrivate(source, elementName, childText);
    }

    private static XElement AppendElementWithChildTextPrivate(object? __xmlSource, string elementName, string childText)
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
            if (string.IsNullOrWhiteSpace(elementName)) throw new ArgumentException("A non-empty value is required.", nameof(elementName)); source.Add(new XElement(source.Name.Namespace + elementName, new XElement(source.Name.Namespace + "value", childText))); return source;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for AppendElementWithChildText was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to AppendElementWithChildText is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for AppendElementWithChildText.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for AppendElementWithChildText.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during AppendElementWithChildText.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before AppendElementWithChildText completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by AppendElementWithChildText.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation AppendElementWithChildText could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("AppendElementWithChildText could not complete the requested XML operation.", exception);
        }
    }
}