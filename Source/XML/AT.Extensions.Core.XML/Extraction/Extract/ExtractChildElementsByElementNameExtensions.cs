using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Extract;

public static class ExtractChildElementsByElementNameExtensions
    {
    public static IEnumerable<XElement> ExtractChildElementsByElementName(this XDocument source, string elementName)
        {
        return ExtractChildElementsByElementNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> ExtractChildElementsByElementName(this XElement source, string elementName)
        {
        return ExtractChildElementsByElementNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> ExtractChildElementsByElementName(this XNode source, string elementName)
        {
        return ExtractChildElementsByElementNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> ExtractChildElementsByElementName(this XContainer source, string elementName)
        {
        return ExtractChildElementsByElementNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> ExtractChildElementsByElementName(this XmlDocument source, string elementName)
        {
        return ExtractChildElementsByElementNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> ExtractChildElementsByElementName(this XmlElement source, string elementName)
        {
        return ExtractChildElementsByElementNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> ExtractChildElementsByElementName(this XmlNode source, string elementName)
        {
        return ExtractChildElementsByElementNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> ExtractChildElementsByElementName(this string source, string elementName)
        {
        return ExtractChildElementsByElementNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> ExtractChildElementsByElementName(this StringBuilder source, string elementName)
        {
        return ExtractChildElementsByElementNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> ExtractChildElementsByElementName(this char[] source, string elementName)
        {
        return ExtractChildElementsByElementNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> ExtractChildElementsByElementName(this byte[] source, string elementName)
        {
        return ExtractChildElementsByElementNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> ExtractChildElementsByElementName(this Stream source, string elementName)
        {
        return ExtractChildElementsByElementNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> ExtractChildElementsByElementName(this MemoryStream source, string elementName)
        {
        return ExtractChildElementsByElementNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> ExtractChildElementsByElementName(this TextReader source, string elementName)
        {
        return ExtractChildElementsByElementNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> ExtractChildElementsByElementName(this FileInfo source, string elementName)
        {
        return ExtractChildElementsByElementNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> ExtractChildElementsByElementName(this Uri source, string elementName)
        {
        return ExtractChildElementsByElementNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> ExtractChildElementsByElementName(this HttpResponseMessage source, string elementName)
        {
        return ExtractChildElementsByElementNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> ExtractChildElementsByElementName(this HttpContent source, string elementName)
        {
        return ExtractChildElementsByElementNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> ExtractChildElementsByElementName(this DirectoryInfo source, string elementName)
        {
        return ExtractChildElementsByElementNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> ExtractChildElementsByElementName(this JsonDocument source, string elementName)
        {
        return ExtractChildElementsByElementNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> ExtractChildElementsByElementName(this object source, string elementName)
        {
        return ExtractChildElementsByElementNamePrivate(source, elementName);
    }

    private static IEnumerable<XElement> ExtractChildElementsByElementNamePrivate(object? __xmlSource, string elementName)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).Where(__LocalFunction0);

            Boolean __LocalFunction0(XElement e)
                {
            return e.Name.LocalName == elementName;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ExtractChildElementsByElementName was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ExtractChildElementsByElementName is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ExtractChildElementsByElementName.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ExtractChildElementsByElementName.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ExtractChildElementsByElementName.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ExtractChildElementsByElementName completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ExtractChildElementsByElementName.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ExtractChildElementsByElementName could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ExtractChildElementsByElementName could not complete the requested XML operation.", exception);
        }
    }
}