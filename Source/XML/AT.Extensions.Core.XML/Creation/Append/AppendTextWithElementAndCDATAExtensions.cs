using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Creation.Append;

public static class AppendTextWithElementAndCDATAExtensions
    {
    public static XElement AppendTextWithElementAndCDATA(this XDocument source, string text, string elementName, string cdataText)
        {
        return AppendTextWithElementAndCDATAPrivate(source, text, elementName, cdataText);
    }

    public static XElement AppendTextWithElementAndCDATA(this XElement source, string text, string elementName, string cdataText)
        {
        return AppendTextWithElementAndCDATAPrivate(source, text, elementName, cdataText);
    }

    public static XElement AppendTextWithElementAndCDATA(this XNode source, string text, string elementName, string cdataText)
        {
        return AppendTextWithElementAndCDATAPrivate(source, text, elementName, cdataText);
    }

    public static XElement AppendTextWithElementAndCDATA(this XContainer source, string text, string elementName, string cdataText)
        {
        return AppendTextWithElementAndCDATAPrivate(source, text, elementName, cdataText);
    }

    public static XElement AppendTextWithElementAndCDATA(this XmlDocument source, string text, string elementName, string cdataText)
        {
        return AppendTextWithElementAndCDATAPrivate(source, text, elementName, cdataText);
    }

    public static XElement AppendTextWithElementAndCDATA(this XmlElement source, string text, string elementName, string cdataText)
        {
        return AppendTextWithElementAndCDATAPrivate(source, text, elementName, cdataText);
    }

    public static XElement AppendTextWithElementAndCDATA(this XmlNode source, string text, string elementName, string cdataText)
        {
        return AppendTextWithElementAndCDATAPrivate(source, text, elementName, cdataText);
    }

    public static XElement AppendTextWithElementAndCDATA(this string source, string text, string elementName, string cdataText)
        {
        return AppendTextWithElementAndCDATAPrivate(source, text, elementName, cdataText);
    }

    public static XElement AppendTextWithElementAndCDATA(this StringBuilder source, string text, string elementName, string cdataText)
        {
        return AppendTextWithElementAndCDATAPrivate(source, text, elementName, cdataText);
    }

    public static XElement AppendTextWithElementAndCDATA(this char[] source, string text, string elementName, string cdataText)
        {
        return AppendTextWithElementAndCDATAPrivate(source, text, elementName, cdataText);
    }

    public static XElement AppendTextWithElementAndCDATA(this byte[] source, string text, string elementName, string cdataText)
        {
        return AppendTextWithElementAndCDATAPrivate(source, text, elementName, cdataText);
    }

    public static XElement AppendTextWithElementAndCDATA(this Stream source, string text, string elementName, string cdataText)
        {
        return AppendTextWithElementAndCDATAPrivate(source, text, elementName, cdataText);
    }

    public static XElement AppendTextWithElementAndCDATA(this MemoryStream source, string text, string elementName, string cdataText)
        {
        return AppendTextWithElementAndCDATAPrivate(source, text, elementName, cdataText);
    }

    public static XElement AppendTextWithElementAndCDATA(this TextReader source, string text, string elementName, string cdataText)
        {
        return AppendTextWithElementAndCDATAPrivate(source, text, elementName, cdataText);
    }

    public static XElement AppendTextWithElementAndCDATA(this FileInfo source, string text, string elementName, string cdataText)
        {
        return AppendTextWithElementAndCDATAPrivate(source, text, elementName, cdataText);
    }

    public static XElement AppendTextWithElementAndCDATA(this Uri source, string text, string elementName, string cdataText)
        {
        return AppendTextWithElementAndCDATAPrivate(source, text, elementName, cdataText);
    }

    public static XElement AppendTextWithElementAndCDATA(this HttpResponseMessage source, string text, string elementName, string cdataText)
        {
        return AppendTextWithElementAndCDATAPrivate(source, text, elementName, cdataText);
    }

    public static XElement AppendTextWithElementAndCDATA(this HttpContent source, string text, string elementName, string cdataText)
        {
        return AppendTextWithElementAndCDATAPrivate(source, text, elementName, cdataText);
    }

    public static XElement AppendTextWithElementAndCDATA(this DirectoryInfo source, string text, string elementName, string cdataText)
        {
        return AppendTextWithElementAndCDATAPrivate(source, text, elementName, cdataText);
    }

    public static XElement AppendTextWithElementAndCDATA(this JsonDocument source, string text, string elementName, string cdataText)
        {
        return AppendTextWithElementAndCDATAPrivate(source, text, elementName, cdataText);
    }

    public static XElement AppendTextWithElementAndCDATA(this object source, string text, string elementName, string cdataText)
        {
        return AppendTextWithElementAndCDATAPrivate(source, text, elementName, cdataText);
    }

    private static XElement AppendTextWithElementAndCDATAPrivate(object? __xmlSource, string text, string elementName, string cdataText)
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
            ArgumentNullException.ThrowIfNull(text); if (string.IsNullOrWhiteSpace(elementName)) throw new ArgumentException("A non-empty value is required.", nameof(elementName)); ArgumentNullException.ThrowIfNull(cdataText); source.Add(new XText(text), new XElement(source.Name.Namespace + elementName, new XCData(cdataText))); return source;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for AppendTextWithElementAndCDATA was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to AppendTextWithElementAndCDATA is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for AppendTextWithElementAndCDATA.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for AppendTextWithElementAndCDATA.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during AppendTextWithElementAndCDATA.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before AppendTextWithElementAndCDATA completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by AppendTextWithElementAndCDATA.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation AppendTextWithElementAndCDATA could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("AppendTextWithElementAndCDATA could not complete the requested XML operation.", exception);
        }
    }
}