using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class LoadXmlAsCollectionExtensions
    {
    public static List<XElement> LoadXmlAsCollection(this object source)
        {
        return LoadXmlAsCollectionPrivate(source);
    }

    public static List<XElement> LoadXmlAsCollection(this XDocument source)
        {
        return LoadXmlAsCollectionPrivate(source);
    }

    public static List<XElement> LoadXmlAsCollection(this XElement source)
        {
        return LoadXmlAsCollectionPrivate(source);
    }

    public static List<XElement> LoadXmlAsCollection(this XNode source)
        {
        return LoadXmlAsCollectionPrivate(source);
    }

    public static List<XElement> LoadXmlAsCollection(this XContainer source)
        {
        return LoadXmlAsCollectionPrivate(source);
    }

    public static List<XElement> LoadXmlAsCollection(this XmlDocument source)
        {
        return LoadXmlAsCollectionPrivate(source);
    }

    public static List<XElement> LoadXmlAsCollection(this XmlElement source)
        {
        return LoadXmlAsCollectionPrivate(source);
    }

    public static List<XElement> LoadXmlAsCollection(this XmlNode source)
        {
        return LoadXmlAsCollectionPrivate(source);
    }

    public static List<XElement> LoadXmlAsCollection(this string source)
        {
        return LoadXmlAsCollectionPrivate(source);
    }

    public static List<XElement> LoadXmlAsCollection(this StringBuilder source)
        {
        return LoadXmlAsCollectionPrivate(source);
    }

    public static List<XElement> LoadXmlAsCollection(this char[] source)
        {
        return LoadXmlAsCollectionPrivate(source);
    }

    public static List<XElement> LoadXmlAsCollection(this byte[] source)
        {
        return LoadXmlAsCollectionPrivate(source);
    }

    public static List<XElement> LoadXmlAsCollection(this Stream source)
        {
        return LoadXmlAsCollectionPrivate(source);
    }

    public static List<XElement> LoadXmlAsCollection(this MemoryStream source)
        {
        return LoadXmlAsCollectionPrivate(source);
    }

    public static List<XElement> LoadXmlAsCollection(this TextReader source)
        {
        return LoadXmlAsCollectionPrivate(source);
    }

    public static List<XElement> LoadXmlAsCollection(this FileInfo source)
        {
        return LoadXmlAsCollectionPrivate(source);
    }

    public static List<XElement> LoadXmlAsCollection(this DirectoryInfo source)
        {
        return LoadXmlAsCollectionPrivate(source);
    }

    public static List<XElement> LoadXmlAsCollection(this Uri source)
        {
        return LoadXmlAsCollectionPrivate(source);
    }

    public static List<XElement> LoadXmlAsCollection(this HttpResponseMessage source)
        {
        return LoadXmlAsCollectionPrivate(source);
    }

    public static List<XElement> LoadXmlAsCollection(this HttpContent source)
        {
        return LoadXmlAsCollectionPrivate(source);
    }

    public static List<XElement> LoadXmlAsCollection(this JsonDocument source)
        {
        return LoadXmlAsCollectionPrivate(source);
    }

    public static List<XElement> LoadXmlAsCollection(this IEnumerable<XElement> source)
        {
        return LoadXmlAsCollectionPrivate(source);
    }

    private static List<XElement> LoadXmlAsCollectionPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadXmlAsCollection was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadXmlAsCollection is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadXmlAsCollection.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadXmlAsCollection.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadXmlAsCollection.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadXmlAsCollection completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadXmlAsCollection.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadXmlAsCollection could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadXmlAsCollection could not complete the requested XML operation.", exception);
        }
    }
}