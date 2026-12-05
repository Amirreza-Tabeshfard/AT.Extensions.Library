using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class FromXmlCollectionExtensions
    {
    public static List<XElement> FromXmlCollection(this object source)
        {
        return FromXmlCollectionPrivate(source);
    }

    public static List<XElement> FromXmlCollection(this XDocument source)
        {
        return FromXmlCollectionPrivate(source);
    }

    public static List<XElement> FromXmlCollection(this XElement source)
        {
        return FromXmlCollectionPrivate(source);
    }

    public static List<XElement> FromXmlCollection(this XNode source)
        {
        return FromXmlCollectionPrivate(source);
    }

    public static List<XElement> FromXmlCollection(this XContainer source)
        {
        return FromXmlCollectionPrivate(source);
    }

    public static List<XElement> FromXmlCollection(this XmlDocument source)
        {
        return FromXmlCollectionPrivate(source);
    }

    public static List<XElement> FromXmlCollection(this XmlElement source)
        {
        return FromXmlCollectionPrivate(source);
    }

    public static List<XElement> FromXmlCollection(this XmlNode source)
        {
        return FromXmlCollectionPrivate(source);
    }

    public static List<XElement> FromXmlCollection(this string source)
        {
        return FromXmlCollectionPrivate(source);
    }

    public static List<XElement> FromXmlCollection(this StringBuilder source)
        {
        return FromXmlCollectionPrivate(source);
    }

    public static List<XElement> FromXmlCollection(this char[] source)
        {
        return FromXmlCollectionPrivate(source);
    }

    public static List<XElement> FromXmlCollection(this byte[] source)
        {
        return FromXmlCollectionPrivate(source);
    }

    public static List<XElement> FromXmlCollection(this Stream source)
        {
        return FromXmlCollectionPrivate(source);
    }

    public static List<XElement> FromXmlCollection(this MemoryStream source)
        {
        return FromXmlCollectionPrivate(source);
    }

    public static List<XElement> FromXmlCollection(this TextReader source)
        {
        return FromXmlCollectionPrivate(source);
    }

    public static List<XElement> FromXmlCollection(this FileInfo source)
        {
        return FromXmlCollectionPrivate(source);
    }

    public static List<XElement> FromXmlCollection(this DirectoryInfo source)
        {
        return FromXmlCollectionPrivate(source);
    }

    public static List<XElement> FromXmlCollection(this Uri source)
        {
        return FromXmlCollectionPrivate(source);
    }

    public static List<XElement> FromXmlCollection(this HttpResponseMessage source)
        {
        return FromXmlCollectionPrivate(source);
    }

    public static List<XElement> FromXmlCollection(this HttpContent source)
        {
        return FromXmlCollectionPrivate(source);
    }

    public static List<XElement> FromXmlCollection(this JsonDocument source)
        {
        return FromXmlCollectionPrivate(source);
    }

    public static List<XElement> FromXmlCollection(this IEnumerable<XElement> source)
        {
        return FromXmlCollectionPrivate(source);
    }

    private static List<XElement> FromXmlCollectionPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(XmlExtensionRuntime.ToDocument(source)).Select(__LocalFunction0).ToList();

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
            throw new InvalidOperationException("A required argument for FromXmlCollection was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to FromXmlCollection is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for FromXmlCollection.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for FromXmlCollection.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during FromXmlCollection.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before FromXmlCollection completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by FromXmlCollection.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation FromXmlCollection could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("FromXmlCollection could not complete the requested XML operation.", exception);
        }
    }
}