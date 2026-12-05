using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class XElementCollectionToListExtensions
    {
    public static List<XElement> XElementCollectionToList(this XDocument source)
        {
        return XElementCollectionToListPrivate(source);
    }

    public static List<XElement> XElementCollectionToList(this XElement source)
        {
        return XElementCollectionToListPrivate(source);
    }

    public static List<XElement> XElementCollectionToList(this XNode source)
        {
        return XElementCollectionToListPrivate(source);
    }

    public static List<XElement> XElementCollectionToList(this XContainer source)
        {
        return XElementCollectionToListPrivate(source);
    }

    public static List<XElement> XElementCollectionToList(this XmlDocument source)
        {
        return XElementCollectionToListPrivate(source);
    }

    public static List<XElement> XElementCollectionToList(this XmlElement source)
        {
        return XElementCollectionToListPrivate(source);
    }

    public static List<XElement> XElementCollectionToList(this XmlNode source)
        {
        return XElementCollectionToListPrivate(source);
    }

    public static List<XElement> XElementCollectionToList(this string source)
        {
        return XElementCollectionToListPrivate(source);
    }

    public static List<XElement> XElementCollectionToList(this StringBuilder source)
        {
        return XElementCollectionToListPrivate(source);
    }

    public static List<XElement> XElementCollectionToList(this char[] source)
        {
        return XElementCollectionToListPrivate(source);
    }

    public static List<XElement> XElementCollectionToList(this byte[] source)
        {
        return XElementCollectionToListPrivate(source);
    }

    public static List<XElement> XElementCollectionToList(this Stream source)
        {
        return XElementCollectionToListPrivate(source);
    }

    public static List<XElement> XElementCollectionToList(this MemoryStream source)
        {
        return XElementCollectionToListPrivate(source);
    }

    public static List<XElement> XElementCollectionToList(this TextReader source)
        {
        return XElementCollectionToListPrivate(source);
    }

    public static List<XElement> XElementCollectionToList(this FileInfo source)
        {
        return XElementCollectionToListPrivate(source);
    }

    public static List<XElement> XElementCollectionToList(this Uri source)
        {
        return XElementCollectionToListPrivate(source);
    }

    public static List<XElement> XElementCollectionToList(this HttpResponseMessage source)
        {
        return XElementCollectionToListPrivate(source);
    }

    public static List<XElement> XElementCollectionToList(this HttpContent source)
        {
        return XElementCollectionToListPrivate(source);
    }

    public static List<XElement> XElementCollectionToList(this DirectoryInfo source)
        {
        return XElementCollectionToListPrivate(source);
    }

    public static List<XElement> XElementCollectionToList(this JsonDocument source)
        {
        return XElementCollectionToListPrivate(source);
    }

    public static List<XElement> XElementCollectionToList(this object source)
        {
        return XElementCollectionToListPrivate(source);
    }

    private static List<XElement> XElementCollectionToListPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for XElementCollectionToList was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to XElementCollectionToList is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for XElementCollectionToList.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for XElementCollectionToList.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during XElementCollectionToList.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before XElementCollectionToList completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by XElementCollectionToList.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation XElementCollectionToList could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("XElementCollectionToList could not complete the requested XML operation.", exception);
        }
    }
}