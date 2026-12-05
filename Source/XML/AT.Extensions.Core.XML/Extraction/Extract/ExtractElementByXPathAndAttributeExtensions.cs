using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using System.Xml.XPath;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Extract;

public static class ExtractElementByXPathAndAttributeExtensions
    {
    public static XElement? ExtractElementByXPathAndAttribute(this XDocument source, string xpath, string attributeName)
        {
        return ExtractElementByXPathAndAttributePrivate(source, xpath, attributeName);
    }

    public static XElement? ExtractElementByXPathAndAttribute(this XElement source, string xpath, string attributeName)
        {
        return ExtractElementByXPathAndAttributePrivate(source, xpath, attributeName);
    }

    public static XElement? ExtractElementByXPathAndAttribute(this XNode source, string xpath, string attributeName)
        {
        return ExtractElementByXPathAndAttributePrivate(source, xpath, attributeName);
    }

    public static XElement? ExtractElementByXPathAndAttribute(this XContainer source, string xpath, string attributeName)
        {
        return ExtractElementByXPathAndAttributePrivate(source, xpath, attributeName);
    }

    public static XElement? ExtractElementByXPathAndAttribute(this XmlDocument source, string xpath, string attributeName)
        {
        return ExtractElementByXPathAndAttributePrivate(source, xpath, attributeName);
    }

    public static XElement? ExtractElementByXPathAndAttribute(this XmlElement source, string xpath, string attributeName)
        {
        return ExtractElementByXPathAndAttributePrivate(source, xpath, attributeName);
    }

    public static XElement? ExtractElementByXPathAndAttribute(this XmlNode source, string xpath, string attributeName)
        {
        return ExtractElementByXPathAndAttributePrivate(source, xpath, attributeName);
    }

    public static XElement? ExtractElementByXPathAndAttribute(this string source, string xpath, string attributeName)
        {
        return ExtractElementByXPathAndAttributePrivate(source, xpath, attributeName);
    }

    public static XElement? ExtractElementByXPathAndAttribute(this StringBuilder source, string xpath, string attributeName)
        {
        return ExtractElementByXPathAndAttributePrivate(source, xpath, attributeName);
    }

    public static XElement? ExtractElementByXPathAndAttribute(this char[] source, string xpath, string attributeName)
        {
        return ExtractElementByXPathAndAttributePrivate(source, xpath, attributeName);
    }

    public static XElement? ExtractElementByXPathAndAttribute(this byte[] source, string xpath, string attributeName)
        {
        return ExtractElementByXPathAndAttributePrivate(source, xpath, attributeName);
    }

    public static XElement? ExtractElementByXPathAndAttribute(this Stream source, string xpath, string attributeName)
        {
        return ExtractElementByXPathAndAttributePrivate(source, xpath, attributeName);
    }

    public static XElement? ExtractElementByXPathAndAttribute(this MemoryStream source, string xpath, string attributeName)
        {
        return ExtractElementByXPathAndAttributePrivate(source, xpath, attributeName);
    }

    public static XElement? ExtractElementByXPathAndAttribute(this TextReader source, string xpath, string attributeName)
        {
        return ExtractElementByXPathAndAttributePrivate(source, xpath, attributeName);
    }

    public static XElement? ExtractElementByXPathAndAttribute(this FileInfo source, string xpath, string attributeName)
        {
        return ExtractElementByXPathAndAttributePrivate(source, xpath, attributeName);
    }

    public static XElement? ExtractElementByXPathAndAttribute(this Uri source, string xpath, string attributeName)
        {
        return ExtractElementByXPathAndAttributePrivate(source, xpath, attributeName);
    }

    public static XElement? ExtractElementByXPathAndAttribute(this HttpResponseMessage source, string xpath, string attributeName)
        {
        return ExtractElementByXPathAndAttributePrivate(source, xpath, attributeName);
    }

    public static XElement? ExtractElementByXPathAndAttribute(this HttpContent source, string xpath, string attributeName)
        {
        return ExtractElementByXPathAndAttributePrivate(source, xpath, attributeName);
    }

    public static XElement? ExtractElementByXPathAndAttribute(this DirectoryInfo source, string xpath, string attributeName)
        {
        return ExtractElementByXPathAndAttributePrivate(source, xpath, attributeName);
    }

    public static XElement? ExtractElementByXPathAndAttribute(this JsonDocument source, string xpath, string attributeName)
        {
        return ExtractElementByXPathAndAttributePrivate(source, xpath, attributeName);
    }

    public static XElement? ExtractElementByXPathAndAttribute(this object source, string xpath, string attributeName)
        {
        return ExtractElementByXPathAndAttributePrivate(source, xpath, attributeName);
    }

    private static XElement? ExtractElementByXPathAndAttributePrivate(object? __xmlSource, string xpath, string attributeName)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return source.XPathSelectElements(xpath).Where(__LocalFunction0).FirstOrDefault();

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
            throw new InvalidOperationException("A required argument for ExtractElementByXPathAndAttribute was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ExtractElementByXPathAndAttribute is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ExtractElementByXPathAndAttribute.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ExtractElementByXPathAndAttribute.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ExtractElementByXPathAndAttribute.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ExtractElementByXPathAndAttribute completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ExtractElementByXPathAndAttribute.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ExtractElementByXPathAndAttribute could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ExtractElementByXPathAndAttribute could not complete the requested XML operation.", exception);
        }
    }
}