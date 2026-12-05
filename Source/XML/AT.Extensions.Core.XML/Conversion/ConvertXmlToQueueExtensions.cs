using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Conversion;

public static class ConvertXmlToQueueExtensions
    {
    public static Queue<XElement> ConvertXmlToQueue(this object source)
        {
        return ConvertXmlToQueuePrivate(source);
    }

    public static Queue<XElement> ConvertXmlToQueue(this XDocument source)
        {
        return ConvertXmlToQueuePrivate(source);
    }

    public static Queue<XElement> ConvertXmlToQueue(this XElement source)
        {
        return ConvertXmlToQueuePrivate(source);
    }

    public static Queue<XElement> ConvertXmlToQueue(this XNode source)
        {
        return ConvertXmlToQueuePrivate(source);
    }

    public static Queue<XElement> ConvertXmlToQueue(this XContainer source)
        {
        return ConvertXmlToQueuePrivate(source);
    }

    public static Queue<XElement> ConvertXmlToQueue(this XmlDocument source)
        {
        return ConvertXmlToQueuePrivate(source);
    }

    public static Queue<XElement> ConvertXmlToQueue(this XmlElement source)
        {
        return ConvertXmlToQueuePrivate(source);
    }

    public static Queue<XElement> ConvertXmlToQueue(this XmlNode source)
        {
        return ConvertXmlToQueuePrivate(source);
    }

    public static Queue<XElement> ConvertXmlToQueue(this string source)
        {
        return ConvertXmlToQueuePrivate(source);
    }

    public static Queue<XElement> ConvertXmlToQueue(this StringBuilder source)
        {
        return ConvertXmlToQueuePrivate(source);
    }

    public static Queue<XElement> ConvertXmlToQueue(this char[] source)
        {
        return ConvertXmlToQueuePrivate(source);
    }

    public static Queue<XElement> ConvertXmlToQueue(this byte[] source)
        {
        return ConvertXmlToQueuePrivate(source);
    }

    public static Queue<XElement> ConvertXmlToQueue(this Stream source)
        {
        return ConvertXmlToQueuePrivate(source);
    }

    public static Queue<XElement> ConvertXmlToQueue(this MemoryStream source)
        {
        return ConvertXmlToQueuePrivate(source);
    }

    public static Queue<XElement> ConvertXmlToQueue(this TextReader source)
        {
        return ConvertXmlToQueuePrivate(source);
    }

    public static Queue<XElement> ConvertXmlToQueue(this FileInfo source)
        {
        return ConvertXmlToQueuePrivate(source);
    }

    public static Queue<XElement> ConvertXmlToQueue(this DirectoryInfo source)
        {
        return ConvertXmlToQueuePrivate(source);
    }

    public static Queue<XElement> ConvertXmlToQueue(this Uri source)
        {
        return ConvertXmlToQueuePrivate(source);
    }

    public static Queue<XElement> ConvertXmlToQueue(this HttpResponseMessage source)
        {
        return ConvertXmlToQueuePrivate(source);
    }

    public static Queue<XElement> ConvertXmlToQueue(this HttpContent source)
        {
        return ConvertXmlToQueuePrivate(source);
    }

    public static Queue<XElement> ConvertXmlToQueue(this JsonDocument source)
        {
        return ConvertXmlToQueuePrivate(source);
    }

    public static Queue<XElement> ConvertXmlToQueue(this IEnumerable<XElement> source)
        {
        return ConvertXmlToQueuePrivate(source);
    }

    private static Queue<XElement> ConvertXmlToQueuePrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            return new Queue<XElement>(XmlExtensionRuntime.AllElements(XmlExtensionRuntime.ToDocument(source)).ToList());

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ConvertXmlToQueue was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ConvertXmlToQueue is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ConvertXmlToQueue.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ConvertXmlToQueue.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ConvertXmlToQueue.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ConvertXmlToQueue completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ConvertXmlToQueue.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ConvertXmlToQueue could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ConvertXmlToQueue could not complete the requested XML operation.", exception);
        }
    }
}