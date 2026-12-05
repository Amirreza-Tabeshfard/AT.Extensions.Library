using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class ElementsBeforeSelfExtensions
    {
    public static IEnumerable<XElement> ElementsBeforeSelf(this XDocument source)
        {
        return ElementsBeforeSelfPrivate(source);
    }

    public static IEnumerable<XElement> ElementsBeforeSelf(this XElement source)
        {
        return ElementsBeforeSelfPrivate(source);
    }

    public static IEnumerable<XElement> ElementsBeforeSelf(this XNode source)
        {
        return ElementsBeforeSelfPrivate(source);
    }

    public static IEnumerable<XElement> ElementsBeforeSelf(this XContainer source)
        {
        return ElementsBeforeSelfPrivate(source);
    }

    public static IEnumerable<XElement> ElementsBeforeSelf(this XmlDocument source)
        {
        return ElementsBeforeSelfPrivate(source);
    }

    public static IEnumerable<XElement> ElementsBeforeSelf(this XmlElement source)
        {
        return ElementsBeforeSelfPrivate(source);
    }

    public static IEnumerable<XElement> ElementsBeforeSelf(this XmlNode source)
        {
        return ElementsBeforeSelfPrivate(source);
    }

    public static IEnumerable<XElement> ElementsBeforeSelf(this string source)
        {
        return ElementsBeforeSelfPrivate(source);
    }

    public static IEnumerable<XElement> ElementsBeforeSelf(this StringBuilder source)
        {
        return ElementsBeforeSelfPrivate(source);
    }

    public static IEnumerable<XElement> ElementsBeforeSelf(this char[] source)
        {
        return ElementsBeforeSelfPrivate(source);
    }

    public static IEnumerable<XElement> ElementsBeforeSelf(this byte[] source)
        {
        return ElementsBeforeSelfPrivate(source);
    }

    public static IEnumerable<XElement> ElementsBeforeSelf(this Stream source)
        {
        return ElementsBeforeSelfPrivate(source);
    }

    public static IEnumerable<XElement> ElementsBeforeSelf(this MemoryStream source)
        {
        return ElementsBeforeSelfPrivate(source);
    }

    public static IEnumerable<XElement> ElementsBeforeSelf(this TextReader source)
        {
        return ElementsBeforeSelfPrivate(source);
    }

    public static IEnumerable<XElement> ElementsBeforeSelf(this FileInfo source)
        {
        return ElementsBeforeSelfPrivate(source);
    }

    public static IEnumerable<XElement> ElementsBeforeSelf(this Uri source)
        {
        return ElementsBeforeSelfPrivate(source);
    }

    public static IEnumerable<XElement> ElementsBeforeSelf(this HttpResponseMessage source)
        {
        return ElementsBeforeSelfPrivate(source);
    }

    public static IEnumerable<XElement> ElementsBeforeSelf(this HttpContent source)
        {
        return ElementsBeforeSelfPrivate(source);
    }

    public static IEnumerable<XElement> ElementsBeforeSelf(this DirectoryInfo source)
        {
        return ElementsBeforeSelfPrivate(source);
    }

    public static IEnumerable<XElement> ElementsBeforeSelf(this JsonDocument source)
        {
        return ElementsBeforeSelfPrivate(source);
    }

    public static IEnumerable<XElement> ElementsBeforeSelf(this object source)
        {
        return ElementsBeforeSelfPrivate(source);
    }

    private static IEnumerable<XElement> ElementsBeforeSelfPrivate(object? __xmlSource)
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
            return source.ElementsBeforeSelf();

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ElementsBeforeSelf was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ElementsBeforeSelf is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ElementsBeforeSelf.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ElementsBeforeSelf.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ElementsBeforeSelf.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ElementsBeforeSelf completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ElementsBeforeSelf.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ElementsBeforeSelf could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ElementsBeforeSelf could not complete the requested XML operation.", exception);
        }
    }
}