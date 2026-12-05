using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Get;

public static class GetElementsByTagNameExtensions
    {
    public static IEnumerable<XElement> GetElementsByTagName(this XDocument source, string elementName)
        {
        return GetElementsByTagNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> GetElementsByTagName(this XElement source, string elementName)
        {
        return GetElementsByTagNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> GetElementsByTagName(this XNode source, string elementName)
        {
        return GetElementsByTagNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> GetElementsByTagName(this XContainer source, string elementName)
        {
        return GetElementsByTagNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> GetElementsByTagName(this XmlDocument source, string elementName)
        {
        return GetElementsByTagNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> GetElementsByTagName(this XmlElement source, string elementName)
        {
        return GetElementsByTagNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> GetElementsByTagName(this XmlNode source, string elementName)
        {
        return GetElementsByTagNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> GetElementsByTagName(this string source, string elementName)
        {
        return GetElementsByTagNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> GetElementsByTagName(this StringBuilder source, string elementName)
        {
        return GetElementsByTagNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> GetElementsByTagName(this char[] source, string elementName)
        {
        return GetElementsByTagNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> GetElementsByTagName(this byte[] source, string elementName)
        {
        return GetElementsByTagNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> GetElementsByTagName(this Stream source, string elementName)
        {
        return GetElementsByTagNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> GetElementsByTagName(this MemoryStream source, string elementName)
        {
        return GetElementsByTagNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> GetElementsByTagName(this TextReader source, string elementName)
        {
        return GetElementsByTagNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> GetElementsByTagName(this FileInfo source, string elementName)
        {
        return GetElementsByTagNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> GetElementsByTagName(this Uri source, string elementName)
        {
        return GetElementsByTagNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> GetElementsByTagName(this HttpResponseMessage source, string elementName)
        {
        return GetElementsByTagNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> GetElementsByTagName(this HttpContent source, string elementName)
        {
        return GetElementsByTagNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> GetElementsByTagName(this DirectoryInfo source, string elementName)
        {
        return GetElementsByTagNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> GetElementsByTagName(this JsonDocument source, string elementName)
        {
        return GetElementsByTagNamePrivate(source, elementName);
    }

    public static IEnumerable<XElement> GetElementsByTagName(this object source, string elementName)
        {
        return GetElementsByTagNamePrivate(source, elementName);
    }

    private static IEnumerable<XElement> GetElementsByTagNamePrivate(object? __xmlSource, string elementName)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); if (string.IsNullOrWhiteSpace(elementName)) throw new ArgumentException("Value cannot be null or whitespace.", nameof(elementName)); return XmlExtensionRuntime.AllElements(source).Where(__LocalFunction0);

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
            throw new InvalidOperationException("A required argument for GetElementsByTagName was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GetElementsByTagName is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GetElementsByTagName.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GetElementsByTagName.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GetElementsByTagName.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GetElementsByTagName completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GetElementsByTagName.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GetElementsByTagName could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GetElementsByTagName could not complete the requested XML operation.", exception);
        }
    }
}