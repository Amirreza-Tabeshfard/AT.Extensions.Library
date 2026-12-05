using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class ElementsReverseExtensions
    {
    public static IEnumerable<XElement> ElementsReverse(this XDocument source)
        {
        return ElementsReversePrivate(source);
    }

    public static IEnumerable<XElement> ElementsReverse(this XElement source)
        {
        return ElementsReversePrivate(source);
    }

    public static IEnumerable<XElement> ElementsReverse(this XNode source)
        {
        return ElementsReversePrivate(source);
    }

    public static IEnumerable<XElement> ElementsReverse(this XContainer source)
        {
        return ElementsReversePrivate(source);
    }

    public static IEnumerable<XElement> ElementsReverse(this XmlDocument source)
        {
        return ElementsReversePrivate(source);
    }

    public static IEnumerable<XElement> ElementsReverse(this XmlElement source)
        {
        return ElementsReversePrivate(source);
    }

    public static IEnumerable<XElement> ElementsReverse(this XmlNode source)
        {
        return ElementsReversePrivate(source);
    }

    public static IEnumerable<XElement> ElementsReverse(this string source)
        {
        return ElementsReversePrivate(source);
    }

    public static IEnumerable<XElement> ElementsReverse(this StringBuilder source)
        {
        return ElementsReversePrivate(source);
    }

    public static IEnumerable<XElement> ElementsReverse(this char[] source)
        {
        return ElementsReversePrivate(source);
    }

    public static IEnumerable<XElement> ElementsReverse(this byte[] source)
        {
        return ElementsReversePrivate(source);
    }

    public static IEnumerable<XElement> ElementsReverse(this Stream source)
        {
        return ElementsReversePrivate(source);
    }

    public static IEnumerable<XElement> ElementsReverse(this MemoryStream source)
        {
        return ElementsReversePrivate(source);
    }

    public static IEnumerable<XElement> ElementsReverse(this TextReader source)
        {
        return ElementsReversePrivate(source);
    }

    public static IEnumerable<XElement> ElementsReverse(this FileInfo source)
        {
        return ElementsReversePrivate(source);
    }

    public static IEnumerable<XElement> ElementsReverse(this Uri source)
        {
        return ElementsReversePrivate(source);
    }

    public static IEnumerable<XElement> ElementsReverse(this HttpResponseMessage source)
        {
        return ElementsReversePrivate(source);
    }

    public static IEnumerable<XElement> ElementsReverse(this HttpContent source)
        {
        return ElementsReversePrivate(source);
    }

    public static IEnumerable<XElement> ElementsReverse(this DirectoryInfo source)
        {
        return ElementsReversePrivate(source);
    }

    public static IEnumerable<XElement> ElementsReverse(this JsonDocument source)
        {
        return ElementsReversePrivate(source);
    }

    public static IEnumerable<XElement> ElementsReverse(this object source)
        {
        return ElementsReversePrivate(source);
    }

    private static IEnumerable<XElement> ElementsReversePrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).Reverse();

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ElementsReverse was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ElementsReverse is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ElementsReverse.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ElementsReverse.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ElementsReverse.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ElementsReverse completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ElementsReverse.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ElementsReverse could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ElementsReverse could not complete the requested XML operation.", exception);
        }
    }
}