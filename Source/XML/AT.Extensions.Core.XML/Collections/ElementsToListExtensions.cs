using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class ElementsToListExtensions
    {
    public static List<XElement> ElementsToList(this XDocument source)
        {
        return ElementsToListPrivate(source);
    }

    public static List<XElement> ElementsToList(this XElement source)
        {
        return ElementsToListPrivate(source);
    }

    public static List<XElement> ElementsToList(this XNode source)
        {
        return ElementsToListPrivate(source);
    }

    public static List<XElement> ElementsToList(this XContainer source)
        {
        return ElementsToListPrivate(source);
    }

    public static List<XElement> ElementsToList(this XmlDocument source)
        {
        return ElementsToListPrivate(source);
    }

    public static List<XElement> ElementsToList(this XmlElement source)
        {
        return ElementsToListPrivate(source);
    }

    public static List<XElement> ElementsToList(this XmlNode source)
        {
        return ElementsToListPrivate(source);
    }

    public static List<XElement> ElementsToList(this string source)
        {
        return ElementsToListPrivate(source);
    }

    public static List<XElement> ElementsToList(this StringBuilder source)
        {
        return ElementsToListPrivate(source);
    }

    public static List<XElement> ElementsToList(this char[] source)
        {
        return ElementsToListPrivate(source);
    }

    public static List<XElement> ElementsToList(this byte[] source)
        {
        return ElementsToListPrivate(source);
    }

    public static List<XElement> ElementsToList(this Stream source)
        {
        return ElementsToListPrivate(source);
    }

    public static List<XElement> ElementsToList(this MemoryStream source)
        {
        return ElementsToListPrivate(source);
    }

    public static List<XElement> ElementsToList(this TextReader source)
        {
        return ElementsToListPrivate(source);
    }

    public static List<XElement> ElementsToList(this FileInfo source)
        {
        return ElementsToListPrivate(source);
    }

    public static List<XElement> ElementsToList(this Uri source)
        {
        return ElementsToListPrivate(source);
    }

    public static List<XElement> ElementsToList(this HttpResponseMessage source)
        {
        return ElementsToListPrivate(source);
    }

    public static List<XElement> ElementsToList(this HttpContent source)
        {
        return ElementsToListPrivate(source);
    }

    public static List<XElement> ElementsToList(this DirectoryInfo source)
        {
        return ElementsToListPrivate(source);
    }

    public static List<XElement> ElementsToList(this JsonDocument source)
        {
        return ElementsToListPrivate(source);
    }

    public static List<XElement> ElementsToList(this object source)
        {
        return ElementsToListPrivate(source);
    }

    private static List<XElement> ElementsToListPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).Select(__LocalFunction0).ToList();

            XElement __LocalFunction0(XElement e)
                {
            return new XElement(e);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ElementsToList was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ElementsToList is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ElementsToList.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ElementsToList.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ElementsToList.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ElementsToList completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ElementsToList.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ElementsToList could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ElementsToList could not complete the requested XML operation.", exception);
        }
    }
}