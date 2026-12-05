using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class PrependElementsExtensions
    {
    public static XElement PrependElements(this XDocument source, IEnumerable<XElement> elements, int index = -1)
        {
        return PrependElementsPrivate(source, elements, index);
    }

    public static XElement PrependElements(this XElement source, IEnumerable<XElement> elements, int index = -1)
        {
        return PrependElementsPrivate(source, elements, index);
    }

    public static XElement PrependElements(this XNode source, IEnumerable<XElement> elements, int index = -1)
        {
        return PrependElementsPrivate(source, elements, index);
    }

    public static XElement PrependElements(this XContainer source, IEnumerable<XElement> elements, int index = -1)
        {
        return PrependElementsPrivate(source, elements, index);
    }

    public static XElement PrependElements(this XmlDocument source, IEnumerable<XElement> elements, int index = -1)
        {
        return PrependElementsPrivate(source, elements, index);
    }

    public static XElement PrependElements(this XmlElement source, IEnumerable<XElement> elements, int index = -1)
        {
        return PrependElementsPrivate(source, elements, index);
    }

    public static XElement PrependElements(this XmlNode source, IEnumerable<XElement> elements, int index = -1)
        {
        return PrependElementsPrivate(source, elements, index);
    }

    public static XElement PrependElements(this string source, IEnumerable<XElement> elements, int index = -1)
        {
        return PrependElementsPrivate(source, elements, index);
    }

    public static XElement PrependElements(this StringBuilder source, IEnumerable<XElement> elements, int index = -1)
        {
        return PrependElementsPrivate(source, elements, index);
    }

    public static XElement PrependElements(this char[] source, IEnumerable<XElement> elements, int index = -1)
        {
        return PrependElementsPrivate(source, elements, index);
    }

    public static XElement PrependElements(this byte[] source, IEnumerable<XElement> elements, int index = -1)
        {
        return PrependElementsPrivate(source, elements, index);
    }

    public static XElement PrependElements(this Stream source, IEnumerable<XElement> elements, int index = -1)
        {
        return PrependElementsPrivate(source, elements, index);
    }

    public static XElement PrependElements(this MemoryStream source, IEnumerable<XElement> elements, int index = -1)
        {
        return PrependElementsPrivate(source, elements, index);
    }

    public static XElement PrependElements(this TextReader source, IEnumerable<XElement> elements, int index = -1)
        {
        return PrependElementsPrivate(source, elements, index);
    }

    public static XElement PrependElements(this FileInfo source, IEnumerable<XElement> elements, int index = -1)
        {
        return PrependElementsPrivate(source, elements, index);
    }

    public static XElement PrependElements(this Uri source, IEnumerable<XElement> elements, int index = -1)
        {
        return PrependElementsPrivate(source, elements, index);
    }

    public static XElement PrependElements(this HttpResponseMessage source, IEnumerable<XElement> elements, int index = -1)
        {
        return PrependElementsPrivate(source, elements, index);
    }

    public static XElement PrependElements(this HttpContent source, IEnumerable<XElement> elements, int index = -1)
        {
        return PrependElementsPrivate(source, elements, index);
    }

    public static XElement PrependElements(this DirectoryInfo source, IEnumerable<XElement> elements, int index = -1)
        {
        return PrependElementsPrivate(source, elements, index);
    }

    public static XElement PrependElements(this JsonDocument source, IEnumerable<XElement> elements, int index = -1)
        {
        return PrependElementsPrivate(source, elements, index);
    }

    public static XElement PrependElements(this object source, IEnumerable<XElement> elements, int index = -1)
        {
        return PrependElementsPrivate(source, elements, index);
    }

    private static XElement PrependElementsPrivate(object? __xmlSource, IEnumerable<XElement> elements, int index)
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
            ArgumentNullException.ThrowIfNull(elements);
            var copies = elements.Select(__LocalFunction0).ToList();
            if (index < 0 || index >= source.Elements().Count()) source.Add(copies);
            else source.Elements().ElementAt(index).AddBeforeSelf(copies);
            return source;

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
            throw new InvalidOperationException("A required argument for PrependElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to PrependElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for PrependElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for PrependElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during PrependElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before PrependElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by PrependElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation PrependElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("PrependElements could not complete the requested XML operation.", exception);
        }
    }
}