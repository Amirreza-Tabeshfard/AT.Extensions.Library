using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class ElementsToQueueExtensions
    {
    public static Queue<XElement> ElementsToQueue(this XDocument source)
        {
        return ElementsToQueuePrivate(source);
    }

    public static Queue<XElement> ElementsToQueue(this XElement source)
        {
        return ElementsToQueuePrivate(source);
    }

    public static Queue<XElement> ElementsToQueue(this XNode source)
        {
        return ElementsToQueuePrivate(source);
    }

    public static Queue<XElement> ElementsToQueue(this XContainer source)
        {
        return ElementsToQueuePrivate(source);
    }

    public static Queue<XElement> ElementsToQueue(this XmlDocument source)
        {
        return ElementsToQueuePrivate(source);
    }

    public static Queue<XElement> ElementsToQueue(this XmlElement source)
        {
        return ElementsToQueuePrivate(source);
    }

    public static Queue<XElement> ElementsToQueue(this XmlNode source)
        {
        return ElementsToQueuePrivate(source);
    }

    public static Queue<XElement> ElementsToQueue(this string source)
        {
        return ElementsToQueuePrivate(source);
    }

    public static Queue<XElement> ElementsToQueue(this StringBuilder source)
        {
        return ElementsToQueuePrivate(source);
    }

    public static Queue<XElement> ElementsToQueue(this char[] source)
        {
        return ElementsToQueuePrivate(source);
    }

    public static Queue<XElement> ElementsToQueue(this byte[] source)
        {
        return ElementsToQueuePrivate(source);
    }

    public static Queue<XElement> ElementsToQueue(this Stream source)
        {
        return ElementsToQueuePrivate(source);
    }

    public static Queue<XElement> ElementsToQueue(this MemoryStream source)
        {
        return ElementsToQueuePrivate(source);
    }

    public static Queue<XElement> ElementsToQueue(this TextReader source)
        {
        return ElementsToQueuePrivate(source);
    }

    public static Queue<XElement> ElementsToQueue(this FileInfo source)
        {
        return ElementsToQueuePrivate(source);
    }

    public static Queue<XElement> ElementsToQueue(this Uri source)
        {
        return ElementsToQueuePrivate(source);
    }

    public static Queue<XElement> ElementsToQueue(this HttpResponseMessage source)
        {
        return ElementsToQueuePrivate(source);
    }

    public static Queue<XElement> ElementsToQueue(this HttpContent source)
        {
        return ElementsToQueuePrivate(source);
    }

    public static Queue<XElement> ElementsToQueue(this DirectoryInfo source)
        {
        return ElementsToQueuePrivate(source);
    }

    public static Queue<XElement> ElementsToQueue(this JsonDocument source)
        {
        return ElementsToQueuePrivate(source);
    }

    public static Queue<XElement> ElementsToQueue(this object source)
        {
        return ElementsToQueuePrivate(source);
    }

    private static Queue<XElement> ElementsToQueuePrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return new Queue<XElement>(XmlExtensionRuntime.AllElements(source));

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ElementsToQueue was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ElementsToQueue is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ElementsToQueue.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ElementsToQueue.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ElementsToQueue.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ElementsToQueue completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ElementsToQueue.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ElementsToQueue could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ElementsToQueue could not complete the requested XML operation.", exception);
        }
    }
}