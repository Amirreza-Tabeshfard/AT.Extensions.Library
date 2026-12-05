using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Conversion;

public static class ConvertXmlToReversedListExtensions
    {
    public static List<XElement> ConvertXmlToReversedList(this object source)
        {
        return ConvertXmlToReversedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToReversedList(this XDocument source)
        {
        return ConvertXmlToReversedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToReversedList(this XElement source)
        {
        return ConvertXmlToReversedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToReversedList(this XNode source)
        {
        return ConvertXmlToReversedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToReversedList(this XContainer source)
        {
        return ConvertXmlToReversedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToReversedList(this XmlDocument source)
        {
        return ConvertXmlToReversedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToReversedList(this XmlElement source)
        {
        return ConvertXmlToReversedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToReversedList(this XmlNode source)
        {
        return ConvertXmlToReversedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToReversedList(this string source)
        {
        return ConvertXmlToReversedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToReversedList(this StringBuilder source)
        {
        return ConvertXmlToReversedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToReversedList(this char[] source)
        {
        return ConvertXmlToReversedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToReversedList(this byte[] source)
        {
        return ConvertXmlToReversedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToReversedList(this Stream source)
        {
        return ConvertXmlToReversedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToReversedList(this MemoryStream source)
        {
        return ConvertXmlToReversedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToReversedList(this TextReader source)
        {
        return ConvertXmlToReversedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToReversedList(this FileInfo source)
        {
        return ConvertXmlToReversedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToReversedList(this DirectoryInfo source)
        {
        return ConvertXmlToReversedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToReversedList(this Uri source)
        {
        return ConvertXmlToReversedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToReversedList(this HttpResponseMessage source)
        {
        return ConvertXmlToReversedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToReversedList(this HttpContent source)
        {
        return ConvertXmlToReversedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToReversedList(this JsonDocument source)
        {
        return ConvertXmlToReversedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToReversedList(this IEnumerable<XElement> source)
        {
        return ConvertXmlToReversedListPrivate(source);
    }

    private static List<XElement> ConvertXmlToReversedListPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(XmlExtensionRuntime.ToDocument(source)).ToList().AsEnumerable().Reverse().ToList();

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ConvertXmlToReversedList was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ConvertXmlToReversedList is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ConvertXmlToReversedList.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ConvertXmlToReversedList.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ConvertXmlToReversedList.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ConvertXmlToReversedList completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ConvertXmlToReversedList.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ConvertXmlToReversedList could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ConvertXmlToReversedList could not complete the requested XML operation.", exception);
        }
    }
}