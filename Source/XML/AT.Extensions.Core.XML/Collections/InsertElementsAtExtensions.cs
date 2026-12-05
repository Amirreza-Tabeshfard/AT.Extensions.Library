using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class InsertElementsAtExtensions
    {
    public static XElement InsertElementsAt(this XDocument source, IEnumerable<XElement> elements, int index = -1)
        {
        return InsertElementsAtPrivate(source, elements, index);
    }

    public static XElement InsertElementsAt(this XElement source, IEnumerable<XElement> elements, int index = -1)
        {
        return InsertElementsAtPrivate(source, elements, index);
    }

    public static XElement InsertElementsAt(this XNode source, IEnumerable<XElement> elements, int index = -1)
        {
        return InsertElementsAtPrivate(source, elements, index);
    }

    public static XElement InsertElementsAt(this XContainer source, IEnumerable<XElement> elements, int index = -1)
        {
        return InsertElementsAtPrivate(source, elements, index);
    }

    public static XElement InsertElementsAt(this XmlDocument source, IEnumerable<XElement> elements, int index = -1)
        {
        return InsertElementsAtPrivate(source, elements, index);
    }

    public static XElement InsertElementsAt(this XmlElement source, IEnumerable<XElement> elements, int index = -1)
        {
        return InsertElementsAtPrivate(source, elements, index);
    }

    public static XElement InsertElementsAt(this XmlNode source, IEnumerable<XElement> elements, int index = -1)
        {
        return InsertElementsAtPrivate(source, elements, index);
    }

    public static XElement InsertElementsAt(this string source, IEnumerable<XElement> elements, int index = -1)
        {
        return InsertElementsAtPrivate(source, elements, index);
    }

    public static XElement InsertElementsAt(this StringBuilder source, IEnumerable<XElement> elements, int index = -1)
        {
        return InsertElementsAtPrivate(source, elements, index);
    }

    public static XElement InsertElementsAt(this char[] source, IEnumerable<XElement> elements, int index = -1)
        {
        return InsertElementsAtPrivate(source, elements, index);
    }

    public static XElement InsertElementsAt(this byte[] source, IEnumerable<XElement> elements, int index = -1)
        {
        return InsertElementsAtPrivate(source, elements, index);
    }

    public static XElement InsertElementsAt(this Stream source, IEnumerable<XElement> elements, int index = -1)
        {
        return InsertElementsAtPrivate(source, elements, index);
    }

    public static XElement InsertElementsAt(this MemoryStream source, IEnumerable<XElement> elements, int index = -1)
        {
        return InsertElementsAtPrivate(source, elements, index);
    }

    public static XElement InsertElementsAt(this TextReader source, IEnumerable<XElement> elements, int index = -1)
        {
        return InsertElementsAtPrivate(source, elements, index);
    }

    public static XElement InsertElementsAt(this FileInfo source, IEnumerable<XElement> elements, int index = -1)
        {
        return InsertElementsAtPrivate(source, elements, index);
    }

    public static XElement InsertElementsAt(this Uri source, IEnumerable<XElement> elements, int index = -1)
        {
        return InsertElementsAtPrivate(source, elements, index);
    }

    public static XElement InsertElementsAt(this HttpResponseMessage source, IEnumerable<XElement> elements, int index = -1)
        {
        return InsertElementsAtPrivate(source, elements, index);
    }

    public static XElement InsertElementsAt(this HttpContent source, IEnumerable<XElement> elements, int index = -1)
        {
        return InsertElementsAtPrivate(source, elements, index);
    }

    public static XElement InsertElementsAt(this DirectoryInfo source, IEnumerable<XElement> elements, int index = -1)
        {
        return InsertElementsAtPrivate(source, elements, index);
    }

    public static XElement InsertElementsAt(this JsonDocument source, IEnumerable<XElement> elements, int index = -1)
        {
        return InsertElementsAtPrivate(source, elements, index);
    }

    public static XElement InsertElementsAt(this object source, IEnumerable<XElement> elements, int index = -1)
        {
        return InsertElementsAtPrivate(source, elements, index);
    }

    private static XElement InsertElementsAtPrivate(object? __xmlSource, IEnumerable<XElement> elements, int index)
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
            throw new InvalidOperationException("A required argument for InsertElementsAt was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to InsertElementsAt is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for InsertElementsAt.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for InsertElementsAt.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during InsertElementsAt.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before InsertElementsAt completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by InsertElementsAt.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation InsertElementsAt could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("InsertElementsAt could not complete the requested XML operation.", exception);
        }
    }
}