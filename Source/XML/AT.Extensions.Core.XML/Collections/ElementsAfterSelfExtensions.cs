using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class ElementsAfterSelfExtensions
    {
    public static IEnumerable<XElement> ElementsAfterSelf(this XDocument source)
        {
        return ElementsAfterSelfPrivate(source);
    }

    public static IEnumerable<XElement> ElementsAfterSelf(this XElement source)
        {
        return ElementsAfterSelfPrivate(source);
    }

    public static IEnumerable<XElement> ElementsAfterSelf(this XNode source)
        {
        return ElementsAfterSelfPrivate(source);
    }

    public static IEnumerable<XElement> ElementsAfterSelf(this XContainer source)
        {
        return ElementsAfterSelfPrivate(source);
    }

    public static IEnumerable<XElement> ElementsAfterSelf(this XmlDocument source)
        {
        return ElementsAfterSelfPrivate(source);
    }

    public static IEnumerable<XElement> ElementsAfterSelf(this XmlElement source)
        {
        return ElementsAfterSelfPrivate(source);
    }

    public static IEnumerable<XElement> ElementsAfterSelf(this XmlNode source)
        {
        return ElementsAfterSelfPrivate(source);
    }

    public static IEnumerable<XElement> ElementsAfterSelf(this string source)
        {
        return ElementsAfterSelfPrivate(source);
    }

    public static IEnumerable<XElement> ElementsAfterSelf(this StringBuilder source)
        {
        return ElementsAfterSelfPrivate(source);
    }

    public static IEnumerable<XElement> ElementsAfterSelf(this char[] source)
        {
        return ElementsAfterSelfPrivate(source);
    }

    public static IEnumerable<XElement> ElementsAfterSelf(this byte[] source)
        {
        return ElementsAfterSelfPrivate(source);
    }

    public static IEnumerable<XElement> ElementsAfterSelf(this Stream source)
        {
        return ElementsAfterSelfPrivate(source);
    }

    public static IEnumerable<XElement> ElementsAfterSelf(this MemoryStream source)
        {
        return ElementsAfterSelfPrivate(source);
    }

    public static IEnumerable<XElement> ElementsAfterSelf(this TextReader source)
        {
        return ElementsAfterSelfPrivate(source);
    }

    public static IEnumerable<XElement> ElementsAfterSelf(this FileInfo source)
        {
        return ElementsAfterSelfPrivate(source);
    }

    public static IEnumerable<XElement> ElementsAfterSelf(this Uri source)
        {
        return ElementsAfterSelfPrivate(source);
    }

    public static IEnumerable<XElement> ElementsAfterSelf(this HttpResponseMessage source)
        {
        return ElementsAfterSelfPrivate(source);
    }

    public static IEnumerable<XElement> ElementsAfterSelf(this HttpContent source)
        {
        return ElementsAfterSelfPrivate(source);
    }

    public static IEnumerable<XElement> ElementsAfterSelf(this DirectoryInfo source)
        {
        return ElementsAfterSelfPrivate(source);
    }

    public static IEnumerable<XElement> ElementsAfterSelf(this JsonDocument source)
        {
        return ElementsAfterSelfPrivate(source);
    }

    public static IEnumerable<XElement> ElementsAfterSelf(this object source)
        {
        return ElementsAfterSelfPrivate(source);
    }

    private static IEnumerable<XElement> ElementsAfterSelfPrivate(object? __xmlSource)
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
            return source.ElementsAfterSelf();

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ElementsAfterSelf was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ElementsAfterSelf is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ElementsAfterSelf.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ElementsAfterSelf.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ElementsAfterSelf.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ElementsAfterSelf completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ElementsAfterSelf.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ElementsAfterSelf could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ElementsAfterSelf could not complete the requested XML operation.", exception);
        }
    }
}