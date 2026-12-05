using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class ElementsReduceExtensions
    {
    public static IEnumerable<XElement> ElementsReduce(this XDocument source)
        {
        return ElementsReducePrivate(source);
    }

    public static IEnumerable<XElement> ElementsReduce(this XElement source)
        {
        return ElementsReducePrivate(source);
    }

    public static IEnumerable<XElement> ElementsReduce(this XNode source)
        {
        return ElementsReducePrivate(source);
    }

    public static IEnumerable<XElement> ElementsReduce(this XContainer source)
        {
        return ElementsReducePrivate(source);
    }

    public static IEnumerable<XElement> ElementsReduce(this XmlDocument source)
        {
        return ElementsReducePrivate(source);
    }

    public static IEnumerable<XElement> ElementsReduce(this XmlElement source)
        {
        return ElementsReducePrivate(source);
    }

    public static IEnumerable<XElement> ElementsReduce(this XmlNode source)
        {
        return ElementsReducePrivate(source);
    }

    public static IEnumerable<XElement> ElementsReduce(this string source)
        {
        return ElementsReducePrivate(source);
    }

    public static IEnumerable<XElement> ElementsReduce(this StringBuilder source)
        {
        return ElementsReducePrivate(source);
    }

    public static IEnumerable<XElement> ElementsReduce(this char[] source)
        {
        return ElementsReducePrivate(source);
    }

    public static IEnumerable<XElement> ElementsReduce(this byte[] source)
        {
        return ElementsReducePrivate(source);
    }

    public static IEnumerable<XElement> ElementsReduce(this Stream source)
        {
        return ElementsReducePrivate(source);
    }

    public static IEnumerable<XElement> ElementsReduce(this MemoryStream source)
        {
        return ElementsReducePrivate(source);
    }

    public static IEnumerable<XElement> ElementsReduce(this TextReader source)
        {
        return ElementsReducePrivate(source);
    }

    public static IEnumerable<XElement> ElementsReduce(this FileInfo source)
        {
        return ElementsReducePrivate(source);
    }

    public static IEnumerable<XElement> ElementsReduce(this Uri source)
        {
        return ElementsReducePrivate(source);
    }

    public static IEnumerable<XElement> ElementsReduce(this HttpResponseMessage source)
        {
        return ElementsReducePrivate(source);
    }

    public static IEnumerable<XElement> ElementsReduce(this HttpContent source)
        {
        return ElementsReducePrivate(source);
    }

    public static IEnumerable<XElement> ElementsReduce(this DirectoryInfo source)
        {
        return ElementsReducePrivate(source);
    }

    public static IEnumerable<XElement> ElementsReduce(this JsonDocument source)
        {
        return ElementsReducePrivate(source);
    }

    public static IEnumerable<XElement> ElementsReduce(this object source)
        {
        return ElementsReducePrivate(source);
    }

    private static IEnumerable<XElement> ElementsReducePrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ElementsReduce was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ElementsReduce is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ElementsReduce.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ElementsReduce.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ElementsReduce.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ElementsReduce completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ElementsReduce.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ElementsReduce could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ElementsReduce could not complete the requested XML operation.", exception);
        }
    }
}