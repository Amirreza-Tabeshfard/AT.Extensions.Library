using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class ElementNamesCollectionExtensions
    {
    public static IEnumerable<string> ElementNamesCollection(this XDocument source)
        {
        return ElementNamesCollectionPrivate(source);
    }

    public static IEnumerable<string> ElementNamesCollection(this XElement source)
        {
        return ElementNamesCollectionPrivate(source);
    }

    public static IEnumerable<string> ElementNamesCollection(this XNode source)
        {
        return ElementNamesCollectionPrivate(source);
    }

    public static IEnumerable<string> ElementNamesCollection(this XContainer source)
        {
        return ElementNamesCollectionPrivate(source);
    }

    public static IEnumerable<string> ElementNamesCollection(this XmlDocument source)
        {
        return ElementNamesCollectionPrivate(source);
    }

    public static IEnumerable<string> ElementNamesCollection(this XmlElement source)
        {
        return ElementNamesCollectionPrivate(source);
    }

    public static IEnumerable<string> ElementNamesCollection(this XmlNode source)
        {
        return ElementNamesCollectionPrivate(source);
    }

    public static IEnumerable<string> ElementNamesCollection(this string source)
        {
        return ElementNamesCollectionPrivate(source);
    }

    public static IEnumerable<string> ElementNamesCollection(this StringBuilder source)
        {
        return ElementNamesCollectionPrivate(source);
    }

    public static IEnumerable<string> ElementNamesCollection(this char[] source)
        {
        return ElementNamesCollectionPrivate(source);
    }

    public static IEnumerable<string> ElementNamesCollection(this byte[] source)
        {
        return ElementNamesCollectionPrivate(source);
    }

    public static IEnumerable<string> ElementNamesCollection(this Stream source)
        {
        return ElementNamesCollectionPrivate(source);
    }

    public static IEnumerable<string> ElementNamesCollection(this MemoryStream source)
        {
        return ElementNamesCollectionPrivate(source);
    }

    public static IEnumerable<string> ElementNamesCollection(this TextReader source)
        {
        return ElementNamesCollectionPrivate(source);
    }

    public static IEnumerable<string> ElementNamesCollection(this FileInfo source)
        {
        return ElementNamesCollectionPrivate(source);
    }

    public static IEnumerable<string> ElementNamesCollection(this Uri source)
        {
        return ElementNamesCollectionPrivate(source);
    }

    public static IEnumerable<string> ElementNamesCollection(this HttpResponseMessage source)
        {
        return ElementNamesCollectionPrivate(source);
    }

    public static IEnumerable<string> ElementNamesCollection(this HttpContent source)
        {
        return ElementNamesCollectionPrivate(source);
    }

    public static IEnumerable<string> ElementNamesCollection(this DirectoryInfo source)
        {
        return ElementNamesCollectionPrivate(source);
    }

    public static IEnumerable<string> ElementNamesCollection(this JsonDocument source)
        {
        return ElementNamesCollectionPrivate(source);
    }

    public static IEnumerable<string> ElementNamesCollection(this object source)
        {
        return ElementNamesCollectionPrivate(source);
    }

    private static IEnumerable<string> ElementNamesCollectionPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).Select(__LocalFunction0);

            String __LocalFunction0(XElement e)
                {
            return e.Name.LocalName;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ElementNamesCollection was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ElementNamesCollection is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ElementNamesCollection.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ElementNamesCollection.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ElementNamesCollection.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ElementNamesCollection completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ElementNamesCollection.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ElementNamesCollection could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ElementNamesCollection could not complete the requested XML operation.", exception);
        }
    }
}