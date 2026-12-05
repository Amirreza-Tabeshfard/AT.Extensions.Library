using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class ElementsUnionExtensions
    {
    public static IEnumerable<XElement> ElementsUnion(this XDocument source)
        {
        return ElementsUnionPrivate(source);
    }

    public static IEnumerable<XElement> ElementsUnion(this XElement source)
        {
        return ElementsUnionPrivate(source);
    }

    public static IEnumerable<XElement> ElementsUnion(this XNode source)
        {
        return ElementsUnionPrivate(source);
    }

    public static IEnumerable<XElement> ElementsUnion(this XContainer source)
        {
        return ElementsUnionPrivate(source);
    }

    public static IEnumerable<XElement> ElementsUnion(this XmlDocument source)
        {
        return ElementsUnionPrivate(source);
    }

    public static IEnumerable<XElement> ElementsUnion(this XmlElement source)
        {
        return ElementsUnionPrivate(source);
    }

    public static IEnumerable<XElement> ElementsUnion(this XmlNode source)
        {
        return ElementsUnionPrivate(source);
    }

    public static IEnumerable<XElement> ElementsUnion(this string source)
        {
        return ElementsUnionPrivate(source);
    }

    public static IEnumerable<XElement> ElementsUnion(this StringBuilder source)
        {
        return ElementsUnionPrivate(source);
    }

    public static IEnumerable<XElement> ElementsUnion(this char[] source)
        {
        return ElementsUnionPrivate(source);
    }

    public static IEnumerable<XElement> ElementsUnion(this byte[] source)
        {
        return ElementsUnionPrivate(source);
    }

    public static IEnumerable<XElement> ElementsUnion(this Stream source)
        {
        return ElementsUnionPrivate(source);
    }

    public static IEnumerable<XElement> ElementsUnion(this MemoryStream source)
        {
        return ElementsUnionPrivate(source);
    }

    public static IEnumerable<XElement> ElementsUnion(this TextReader source)
        {
        return ElementsUnionPrivate(source);
    }

    public static IEnumerable<XElement> ElementsUnion(this FileInfo source)
        {
        return ElementsUnionPrivate(source);
    }

    public static IEnumerable<XElement> ElementsUnion(this Uri source)
        {
        return ElementsUnionPrivate(source);
    }

    public static IEnumerable<XElement> ElementsUnion(this HttpResponseMessage source)
        {
        return ElementsUnionPrivate(source);
    }

    public static IEnumerable<XElement> ElementsUnion(this HttpContent source)
        {
        return ElementsUnionPrivate(source);
    }

    public static IEnumerable<XElement> ElementsUnion(this DirectoryInfo source)
        {
        return ElementsUnionPrivate(source);
    }

    public static IEnumerable<XElement> ElementsUnion(this JsonDocument source)
        {
        return ElementsUnionPrivate(source);
    }

    public static IEnumerable<XElement> ElementsUnion(this object source)
        {
        return ElementsUnionPrivate(source);
    }

    private static IEnumerable<XElement> ElementsUnionPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for ElementsUnion was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ElementsUnion is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ElementsUnion.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ElementsUnion.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ElementsUnion.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ElementsUnion completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ElementsUnion.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ElementsUnion could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ElementsUnion could not complete the requested XML operation.", exception);
        }
    }
}