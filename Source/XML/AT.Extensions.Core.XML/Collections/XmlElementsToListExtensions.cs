using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class XmlElementsToListExtensions
    {
    public static List<XElement> XmlElementsToList(this XDocument source)
        {
        return XmlElementsToListPrivate(source);
    }

    public static List<XElement> XmlElementsToList(this XElement source)
        {
        return XmlElementsToListPrivate(source);
    }

    public static List<XElement> XmlElementsToList(this XNode source)
        {
        return XmlElementsToListPrivate(source);
    }

    public static List<XElement> XmlElementsToList(this XContainer source)
        {
        return XmlElementsToListPrivate(source);
    }

    public static List<XElement> XmlElementsToList(this XmlDocument source)
        {
        return XmlElementsToListPrivate(source);
    }

    public static List<XElement> XmlElementsToList(this XmlElement source)
        {
        return XmlElementsToListPrivate(source);
    }

    public static List<XElement> XmlElementsToList(this XmlNode source)
        {
        return XmlElementsToListPrivate(source);
    }

    public static List<XElement> XmlElementsToList(this string source)
        {
        return XmlElementsToListPrivate(source);
    }

    public static List<XElement> XmlElementsToList(this StringBuilder source)
        {
        return XmlElementsToListPrivate(source);
    }

    public static List<XElement> XmlElementsToList(this char[] source)
        {
        return XmlElementsToListPrivate(source);
    }

    public static List<XElement> XmlElementsToList(this byte[] source)
        {
        return XmlElementsToListPrivate(source);
    }

    public static List<XElement> XmlElementsToList(this Stream source)
        {
        return XmlElementsToListPrivate(source);
    }

    public static List<XElement> XmlElementsToList(this MemoryStream source)
        {
        return XmlElementsToListPrivate(source);
    }

    public static List<XElement> XmlElementsToList(this TextReader source)
        {
        return XmlElementsToListPrivate(source);
    }

    public static List<XElement> XmlElementsToList(this FileInfo source)
        {
        return XmlElementsToListPrivate(source);
    }

    public static List<XElement> XmlElementsToList(this Uri source)
        {
        return XmlElementsToListPrivate(source);
    }

    public static List<XElement> XmlElementsToList(this HttpResponseMessage source)
        {
        return XmlElementsToListPrivate(source);
    }

    public static List<XElement> XmlElementsToList(this HttpContent source)
        {
        return XmlElementsToListPrivate(source);
    }

    public static List<XElement> XmlElementsToList(this DirectoryInfo source)
        {
        return XmlElementsToListPrivate(source);
    }

    public static List<XElement> XmlElementsToList(this JsonDocument source)
        {
        return XmlElementsToListPrivate(source);
    }

    public static List<XElement> XmlElementsToList(this object source)
        {
        return XmlElementsToListPrivate(source);
    }

    private static List<XElement> XmlElementsToListPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for XmlElementsToList was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to XmlElementsToList is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for XmlElementsToList.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for XmlElementsToList.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during XmlElementsToList.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before XmlElementsToList completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by XmlElementsToList.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation XmlElementsToList could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("XmlElementsToList could not complete the requested XML operation.", exception);
        }
    }
}