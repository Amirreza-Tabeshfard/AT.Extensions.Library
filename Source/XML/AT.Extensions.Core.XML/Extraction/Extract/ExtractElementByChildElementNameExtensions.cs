using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Extract;

public static class ExtractElementByChildElementNameExtensions
    {
    public static XElement? ExtractElementByChildElementName(this XDocument source, string elementName)
        {
        return ExtractElementByChildElementNamePrivate(source, elementName);
    }

    public static XElement? ExtractElementByChildElementName(this XElement source, string elementName)
        {
        return ExtractElementByChildElementNamePrivate(source, elementName);
    }

    public static XElement? ExtractElementByChildElementName(this XNode source, string elementName)
        {
        return ExtractElementByChildElementNamePrivate(source, elementName);
    }

    public static XElement? ExtractElementByChildElementName(this XContainer source, string elementName)
        {
        return ExtractElementByChildElementNamePrivate(source, elementName);
    }

    public static XElement? ExtractElementByChildElementName(this XmlDocument source, string elementName)
        {
        return ExtractElementByChildElementNamePrivate(source, elementName);
    }

    public static XElement? ExtractElementByChildElementName(this XmlElement source, string elementName)
        {
        return ExtractElementByChildElementNamePrivate(source, elementName);
    }

    public static XElement? ExtractElementByChildElementName(this XmlNode source, string elementName)
        {
        return ExtractElementByChildElementNamePrivate(source, elementName);
    }

    public static XElement? ExtractElementByChildElementName(this string source, string elementName)
        {
        return ExtractElementByChildElementNamePrivate(source, elementName);
    }

    public static XElement? ExtractElementByChildElementName(this StringBuilder source, string elementName)
        {
        return ExtractElementByChildElementNamePrivate(source, elementName);
    }

    public static XElement? ExtractElementByChildElementName(this char[] source, string elementName)
        {
        return ExtractElementByChildElementNamePrivate(source, elementName);
    }

    public static XElement? ExtractElementByChildElementName(this byte[] source, string elementName)
        {
        return ExtractElementByChildElementNamePrivate(source, elementName);
    }

    public static XElement? ExtractElementByChildElementName(this Stream source, string elementName)
        {
        return ExtractElementByChildElementNamePrivate(source, elementName);
    }

    public static XElement? ExtractElementByChildElementName(this MemoryStream source, string elementName)
        {
        return ExtractElementByChildElementNamePrivate(source, elementName);
    }

    public static XElement? ExtractElementByChildElementName(this TextReader source, string elementName)
        {
        return ExtractElementByChildElementNamePrivate(source, elementName);
    }

    public static XElement? ExtractElementByChildElementName(this FileInfo source, string elementName)
        {
        return ExtractElementByChildElementNamePrivate(source, elementName);
    }

    public static XElement? ExtractElementByChildElementName(this Uri source, string elementName)
        {
        return ExtractElementByChildElementNamePrivate(source, elementName);
    }

    public static XElement? ExtractElementByChildElementName(this HttpResponseMessage source, string elementName)
        {
        return ExtractElementByChildElementNamePrivate(source, elementName);
    }

    public static XElement? ExtractElementByChildElementName(this HttpContent source, string elementName)
        {
        return ExtractElementByChildElementNamePrivate(source, elementName);
    }

    public static XElement? ExtractElementByChildElementName(this DirectoryInfo source, string elementName)
        {
        return ExtractElementByChildElementNamePrivate(source, elementName);
    }

    public static XElement? ExtractElementByChildElementName(this JsonDocument source, string elementName)
        {
        return ExtractElementByChildElementNamePrivate(source, elementName);
    }

    public static XElement? ExtractElementByChildElementName(this object source, string elementName)
        {
        return ExtractElementByChildElementNamePrivate(source, elementName);
    }

    private static XElement? ExtractElementByChildElementNamePrivate(object? __xmlSource, string elementName)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).Where(__LocalFunction0).FirstOrDefault();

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
            throw new InvalidOperationException("A required argument for ExtractElementByChildElementName was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ExtractElementByChildElementName is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ExtractElementByChildElementName.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ExtractElementByChildElementName.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ExtractElementByChildElementName.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ExtractElementByChildElementName completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ExtractElementByChildElementName.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ExtractElementByChildElementName could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ExtractElementByChildElementName could not complete the requested XML operation.", exception);
        }
    }
}