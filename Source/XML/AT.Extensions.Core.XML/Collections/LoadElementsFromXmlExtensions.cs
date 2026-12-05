using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class LoadElementsFromXmlExtensions
    {
    public static List<XElement> LoadElementsFromXml(this object source)
        {
        return LoadElementsFromXmlPrivate(source);
    }

    public static List<XElement> LoadElementsFromXml(this XDocument source)
        {
        return LoadElementsFromXmlPrivate(source);
    }

    public static List<XElement> LoadElementsFromXml(this XElement source)
        {
        return LoadElementsFromXmlPrivate(source);
    }

    public static List<XElement> LoadElementsFromXml(this XNode source)
        {
        return LoadElementsFromXmlPrivate(source);
    }

    public static List<XElement> LoadElementsFromXml(this XContainer source)
        {
        return LoadElementsFromXmlPrivate(source);
    }

    public static List<XElement> LoadElementsFromXml(this XmlDocument source)
        {
        return LoadElementsFromXmlPrivate(source);
    }

    public static List<XElement> LoadElementsFromXml(this XmlElement source)
        {
        return LoadElementsFromXmlPrivate(source);
    }

    public static List<XElement> LoadElementsFromXml(this XmlNode source)
        {
        return LoadElementsFromXmlPrivate(source);
    }

    public static List<XElement> LoadElementsFromXml(this string source)
        {
        return LoadElementsFromXmlPrivate(source);
    }

    public static List<XElement> LoadElementsFromXml(this StringBuilder source)
        {
        return LoadElementsFromXmlPrivate(source);
    }

    public static List<XElement> LoadElementsFromXml(this char[] source)
        {
        return LoadElementsFromXmlPrivate(source);
    }

    public static List<XElement> LoadElementsFromXml(this byte[] source)
        {
        return LoadElementsFromXmlPrivate(source);
    }

    public static List<XElement> LoadElementsFromXml(this Stream source)
        {
        return LoadElementsFromXmlPrivate(source);
    }

    public static List<XElement> LoadElementsFromXml(this MemoryStream source)
        {
        return LoadElementsFromXmlPrivate(source);
    }

    public static List<XElement> LoadElementsFromXml(this TextReader source)
        {
        return LoadElementsFromXmlPrivate(source);
    }

    public static List<XElement> LoadElementsFromXml(this FileInfo source)
        {
        return LoadElementsFromXmlPrivate(source);
    }

    public static List<XElement> LoadElementsFromXml(this DirectoryInfo source)
        {
        return LoadElementsFromXmlPrivate(source);
    }

    public static List<XElement> LoadElementsFromXml(this Uri source)
        {
        return LoadElementsFromXmlPrivate(source);
    }

    public static List<XElement> LoadElementsFromXml(this HttpResponseMessage source)
        {
        return LoadElementsFromXmlPrivate(source);
    }

    public static List<XElement> LoadElementsFromXml(this HttpContent source)
        {
        return LoadElementsFromXmlPrivate(source);
    }

    public static List<XElement> LoadElementsFromXml(this JsonDocument source)
        {
        return LoadElementsFromXmlPrivate(source);
    }

    public static List<XElement> LoadElementsFromXml(this IEnumerable<XElement> source)
        {
        return LoadElementsFromXmlPrivate(source);
    }

    private static List<XElement> LoadElementsFromXmlPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadElementsFromXml was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadElementsFromXml is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadElementsFromXml.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadElementsFromXml.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadElementsFromXml.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadElementsFromXml completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadElementsFromXml.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadElementsFromXml could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadElementsFromXml could not complete the requested XML operation.", exception);
        }
    }
}