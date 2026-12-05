using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Creation.Append;

public static class AppendTextWithMultipleElementsExtensions
    {
    public static XElement AppendTextWithMultipleElements(this XDocument source, string text, IEnumerable<XElement> elements)
        {
        return AppendTextWithMultipleElementsPrivate(source, text, elements);
    }

    public static XElement AppendTextWithMultipleElements(this XElement source, string text, IEnumerable<XElement> elements)
        {
        return AppendTextWithMultipleElementsPrivate(source, text, elements);
    }

    public static XElement AppendTextWithMultipleElements(this XNode source, string text, IEnumerable<XElement> elements)
        {
        return AppendTextWithMultipleElementsPrivate(source, text, elements);
    }

    public static XElement AppendTextWithMultipleElements(this XContainer source, string text, IEnumerable<XElement> elements)
        {
        return AppendTextWithMultipleElementsPrivate(source, text, elements);
    }

    public static XElement AppendTextWithMultipleElements(this XmlDocument source, string text, IEnumerable<XElement> elements)
        {
        return AppendTextWithMultipleElementsPrivate(source, text, elements);
    }

    public static XElement AppendTextWithMultipleElements(this XmlElement source, string text, IEnumerable<XElement> elements)
        {
        return AppendTextWithMultipleElementsPrivate(source, text, elements);
    }

    public static XElement AppendTextWithMultipleElements(this XmlNode source, string text, IEnumerable<XElement> elements)
        {
        return AppendTextWithMultipleElementsPrivate(source, text, elements);
    }

    public static XElement AppendTextWithMultipleElements(this string source, string text, IEnumerable<XElement> elements)
        {
        return AppendTextWithMultipleElementsPrivate(source, text, elements);
    }

    public static XElement AppendTextWithMultipleElements(this StringBuilder source, string text, IEnumerable<XElement> elements)
        {
        return AppendTextWithMultipleElementsPrivate(source, text, elements);
    }

    public static XElement AppendTextWithMultipleElements(this char[] source, string text, IEnumerable<XElement> elements)
        {
        return AppendTextWithMultipleElementsPrivate(source, text, elements);
    }

    public static XElement AppendTextWithMultipleElements(this byte[] source, string text, IEnumerable<XElement> elements)
        {
        return AppendTextWithMultipleElementsPrivate(source, text, elements);
    }

    public static XElement AppendTextWithMultipleElements(this Stream source, string text, IEnumerable<XElement> elements)
        {
        return AppendTextWithMultipleElementsPrivate(source, text, elements);
    }

    public static XElement AppendTextWithMultipleElements(this MemoryStream source, string text, IEnumerable<XElement> elements)
        {
        return AppendTextWithMultipleElementsPrivate(source, text, elements);
    }

    public static XElement AppendTextWithMultipleElements(this TextReader source, string text, IEnumerable<XElement> elements)
        {
        return AppendTextWithMultipleElementsPrivate(source, text, elements);
    }

    public static XElement AppendTextWithMultipleElements(this FileInfo source, string text, IEnumerable<XElement> elements)
        {
        return AppendTextWithMultipleElementsPrivate(source, text, elements);
    }

    public static XElement AppendTextWithMultipleElements(this Uri source, string text, IEnumerable<XElement> elements)
        {
        return AppendTextWithMultipleElementsPrivate(source, text, elements);
    }

    public static XElement AppendTextWithMultipleElements(this HttpResponseMessage source, string text, IEnumerable<XElement> elements)
        {
        return AppendTextWithMultipleElementsPrivate(source, text, elements);
    }

    public static XElement AppendTextWithMultipleElements(this HttpContent source, string text, IEnumerable<XElement> elements)
        {
        return AppendTextWithMultipleElementsPrivate(source, text, elements);
    }

    public static XElement AppendTextWithMultipleElements(this DirectoryInfo source, string text, IEnumerable<XElement> elements)
        {
        return AppendTextWithMultipleElementsPrivate(source, text, elements);
    }

    public static XElement AppendTextWithMultipleElements(this JsonDocument source, string text, IEnumerable<XElement> elements)
        {
        return AppendTextWithMultipleElementsPrivate(source, text, elements);
    }

    public static XElement AppendTextWithMultipleElements(this object source, string text, IEnumerable<XElement> elements)
        {
        return AppendTextWithMultipleElementsPrivate(source, text, elements);
    }

    private static XElement AppendTextWithMultipleElementsPrivate(object? __xmlSource, string text, IEnumerable<XElement> elements)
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
            ArgumentNullException.ThrowIfNull(text); ArgumentNullException.ThrowIfNull(elements); source.Add(new XText(text), elements.Select(__LocalFunction0)); return source;

            XElement __LocalFunction0(XElement e)
                {
            return new XElement(e);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for AppendTextWithMultipleElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to AppendTextWithMultipleElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for AppendTextWithMultipleElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for AppendTextWithMultipleElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during AppendTextWithMultipleElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before AppendTextWithMultipleElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by AppendTextWithMultipleElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation AppendTextWithMultipleElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("AppendTextWithMultipleElements could not complete the requested XML operation.", exception);
        }
    }
}