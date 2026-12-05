using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Conversion;

public static class ConvertXmlToLinkedListExtensions
    {
    public static LinkedList<XElement> ConvertXmlToLinkedList(this object source)
        {
        return ConvertXmlToLinkedListPrivate(source);
    }

    public static LinkedList<XElement> ConvertXmlToLinkedList(this XDocument source)
        {
        return ConvertXmlToLinkedListPrivate(source);
    }

    public static LinkedList<XElement> ConvertXmlToLinkedList(this XElement source)
        {
        return ConvertXmlToLinkedListPrivate(source);
    }

    public static LinkedList<XElement> ConvertXmlToLinkedList(this XNode source)
        {
        return ConvertXmlToLinkedListPrivate(source);
    }

    public static LinkedList<XElement> ConvertXmlToLinkedList(this XContainer source)
        {
        return ConvertXmlToLinkedListPrivate(source);
    }

    public static LinkedList<XElement> ConvertXmlToLinkedList(this XmlDocument source)
        {
        return ConvertXmlToLinkedListPrivate(source);
    }

    public static LinkedList<XElement> ConvertXmlToLinkedList(this XmlElement source)
        {
        return ConvertXmlToLinkedListPrivate(source);
    }

    public static LinkedList<XElement> ConvertXmlToLinkedList(this XmlNode source)
        {
        return ConvertXmlToLinkedListPrivate(source);
    }

    public static LinkedList<XElement> ConvertXmlToLinkedList(this string source)
        {
        return ConvertXmlToLinkedListPrivate(source);
    }

    public static LinkedList<XElement> ConvertXmlToLinkedList(this StringBuilder source)
        {
        return ConvertXmlToLinkedListPrivate(source);
    }

    public static LinkedList<XElement> ConvertXmlToLinkedList(this char[] source)
        {
        return ConvertXmlToLinkedListPrivate(source);
    }

    public static LinkedList<XElement> ConvertXmlToLinkedList(this byte[] source)
        {
        return ConvertXmlToLinkedListPrivate(source);
    }

    public static LinkedList<XElement> ConvertXmlToLinkedList(this Stream source)
        {
        return ConvertXmlToLinkedListPrivate(source);
    }

    public static LinkedList<XElement> ConvertXmlToLinkedList(this MemoryStream source)
        {
        return ConvertXmlToLinkedListPrivate(source);
    }

    public static LinkedList<XElement> ConvertXmlToLinkedList(this TextReader source)
        {
        return ConvertXmlToLinkedListPrivate(source);
    }

    public static LinkedList<XElement> ConvertXmlToLinkedList(this FileInfo source)
        {
        return ConvertXmlToLinkedListPrivate(source);
    }

    public static LinkedList<XElement> ConvertXmlToLinkedList(this DirectoryInfo source)
        {
        return ConvertXmlToLinkedListPrivate(source);
    }

    public static LinkedList<XElement> ConvertXmlToLinkedList(this Uri source)
        {
        return ConvertXmlToLinkedListPrivate(source);
    }

    public static LinkedList<XElement> ConvertXmlToLinkedList(this HttpResponseMessage source)
        {
        return ConvertXmlToLinkedListPrivate(source);
    }

    public static LinkedList<XElement> ConvertXmlToLinkedList(this HttpContent source)
        {
        return ConvertXmlToLinkedListPrivate(source);
    }

    public static LinkedList<XElement> ConvertXmlToLinkedList(this JsonDocument source)
        {
        return ConvertXmlToLinkedListPrivate(source);
    }

    public static LinkedList<XElement> ConvertXmlToLinkedList(this IEnumerable<XElement> source)
        {
        return ConvertXmlToLinkedListPrivate(source);
    }

    private static LinkedList<XElement> ConvertXmlToLinkedListPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            return new LinkedList<XElement>(XmlExtensionRuntime.AllElements(XmlExtensionRuntime.ToDocument(source)).ToList());

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ConvertXmlToLinkedList was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ConvertXmlToLinkedList is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ConvertXmlToLinkedList.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ConvertXmlToLinkedList.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ConvertXmlToLinkedList.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ConvertXmlToLinkedList completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ConvertXmlToLinkedList.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ConvertXmlToLinkedList could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ConvertXmlToLinkedList could not complete the requested XML operation.", exception);
        }
    }
}