using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using System.Xml.XPath;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Extract;

public static class ExtractElementsByXPathAndAttributeExtensions
    {
    public static IEnumerable<XElement> ExtractElementsByXPathAndAttribute(this XDocument source, string xpath, string attributeName)
        {
        return ExtractElementsByXPathAndAttributePrivate(source, xpath, attributeName);
    }

    public static IEnumerable<XElement> ExtractElementsByXPathAndAttribute(this XElement source, string xpath, string attributeName)
        {
        return ExtractElementsByXPathAndAttributePrivate(source, xpath, attributeName);
    }

    public static IEnumerable<XElement> ExtractElementsByXPathAndAttribute(this XNode source, string xpath, string attributeName)
        {
        return ExtractElementsByXPathAndAttributePrivate(source, xpath, attributeName);
    }

    public static IEnumerable<XElement> ExtractElementsByXPathAndAttribute(this XContainer source, string xpath, string attributeName)
        {
        return ExtractElementsByXPathAndAttributePrivate(source, xpath, attributeName);
    }

    public static IEnumerable<XElement> ExtractElementsByXPathAndAttribute(this XmlDocument source, string xpath, string attributeName)
        {
        return ExtractElementsByXPathAndAttributePrivate(source, xpath, attributeName);
    }

    public static IEnumerable<XElement> ExtractElementsByXPathAndAttribute(this XmlElement source, string xpath, string attributeName)
        {
        return ExtractElementsByXPathAndAttributePrivate(source, xpath, attributeName);
    }

    public static IEnumerable<XElement> ExtractElementsByXPathAndAttribute(this XmlNode source, string xpath, string attributeName)
        {
        return ExtractElementsByXPathAndAttributePrivate(source, xpath, attributeName);
    }

    public static IEnumerable<XElement> ExtractElementsByXPathAndAttribute(this string source, string xpath, string attributeName)
        {
        return ExtractElementsByXPathAndAttributePrivate(source, xpath, attributeName);
    }

    public static IEnumerable<XElement> ExtractElementsByXPathAndAttribute(this StringBuilder source, string xpath, string attributeName)
        {
        return ExtractElementsByXPathAndAttributePrivate(source, xpath, attributeName);
    }

    public static IEnumerable<XElement> ExtractElementsByXPathAndAttribute(this char[] source, string xpath, string attributeName)
        {
        return ExtractElementsByXPathAndAttributePrivate(source, xpath, attributeName);
    }

    public static IEnumerable<XElement> ExtractElementsByXPathAndAttribute(this byte[] source, string xpath, string attributeName)
        {
        return ExtractElementsByXPathAndAttributePrivate(source, xpath, attributeName);
    }

    public static IEnumerable<XElement> ExtractElementsByXPathAndAttribute(this Stream source, string xpath, string attributeName)
        {
        return ExtractElementsByXPathAndAttributePrivate(source, xpath, attributeName);
    }

    public static IEnumerable<XElement> ExtractElementsByXPathAndAttribute(this MemoryStream source, string xpath, string attributeName)
        {
        return ExtractElementsByXPathAndAttributePrivate(source, xpath, attributeName);
    }

    public static IEnumerable<XElement> ExtractElementsByXPathAndAttribute(this TextReader source, string xpath, string attributeName)
        {
        return ExtractElementsByXPathAndAttributePrivate(source, xpath, attributeName);
    }

    public static IEnumerable<XElement> ExtractElementsByXPathAndAttribute(this FileInfo source, string xpath, string attributeName)
        {
        return ExtractElementsByXPathAndAttributePrivate(source, xpath, attributeName);
    }

    public static IEnumerable<XElement> ExtractElementsByXPathAndAttribute(this Uri source, string xpath, string attributeName)
        {
        return ExtractElementsByXPathAndAttributePrivate(source, xpath, attributeName);
    }

    public static IEnumerable<XElement> ExtractElementsByXPathAndAttribute(this HttpResponseMessage source, string xpath, string attributeName)
        {
        return ExtractElementsByXPathAndAttributePrivate(source, xpath, attributeName);
    }

    public static IEnumerable<XElement> ExtractElementsByXPathAndAttribute(this HttpContent source, string xpath, string attributeName)
        {
        return ExtractElementsByXPathAndAttributePrivate(source, xpath, attributeName);
    }

    public static IEnumerable<XElement> ExtractElementsByXPathAndAttribute(this DirectoryInfo source, string xpath, string attributeName)
        {
        return ExtractElementsByXPathAndAttributePrivate(source, xpath, attributeName);
    }

    public static IEnumerable<XElement> ExtractElementsByXPathAndAttribute(this JsonDocument source, string xpath, string attributeName)
        {
        return ExtractElementsByXPathAndAttributePrivate(source, xpath, attributeName);
    }

    public static IEnumerable<XElement> ExtractElementsByXPathAndAttribute(this object source, string xpath, string attributeName)
        {
        return ExtractElementsByXPathAndAttributePrivate(source, xpath, attributeName);
    }

    private static IEnumerable<XElement> ExtractElementsByXPathAndAttributePrivate(object? __xmlSource, string xpath, string attributeName)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return source.XPathSelectElements(xpath).Where(__LocalFunction0);

            Boolean __LocalFunction0(XElement e)
                {
            return e.Attribute(attributeName) is not null;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ExtractElementsByXPathAndAttribute was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ExtractElementsByXPathAndAttribute is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ExtractElementsByXPathAndAttribute.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ExtractElementsByXPathAndAttribute.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ExtractElementsByXPathAndAttribute.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ExtractElementsByXPathAndAttribute completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ExtractElementsByXPathAndAttribute.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ExtractElementsByXPathAndAttribute could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ExtractElementsByXPathAndAttribute could not complete the requested XML operation.", exception);
        }
    }
}