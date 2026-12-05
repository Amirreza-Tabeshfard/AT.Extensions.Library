using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using System.Xml.XPath;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Extract;

public static class ExtractAttributeValueByXPathAndNameExtensions
    {
    public static string? ExtractAttributeValueByXPathAndName(this XDocument source, string xpath, string attributeName, string value)
        {
        return ExtractAttributeValueByXPathAndNamePrivate(source, xpath, attributeName, value);
    }

    public static string? ExtractAttributeValueByXPathAndName(this XElement source, string xpath, string attributeName, string value)
        {
        return ExtractAttributeValueByXPathAndNamePrivate(source, xpath, attributeName, value);
    }

    public static string? ExtractAttributeValueByXPathAndName(this XNode source, string xpath, string attributeName, string value)
        {
        return ExtractAttributeValueByXPathAndNamePrivate(source, xpath, attributeName, value);
    }

    public static string? ExtractAttributeValueByXPathAndName(this XContainer source, string xpath, string attributeName, string value)
        {
        return ExtractAttributeValueByXPathAndNamePrivate(source, xpath, attributeName, value);
    }

    public static string? ExtractAttributeValueByXPathAndName(this XmlDocument source, string xpath, string attributeName, string value)
        {
        return ExtractAttributeValueByXPathAndNamePrivate(source, xpath, attributeName, value);
    }

    public static string? ExtractAttributeValueByXPathAndName(this XmlElement source, string xpath, string attributeName, string value)
        {
        return ExtractAttributeValueByXPathAndNamePrivate(source, xpath, attributeName, value);
    }

    public static string? ExtractAttributeValueByXPathAndName(this XmlNode source, string xpath, string attributeName, string value)
        {
        return ExtractAttributeValueByXPathAndNamePrivate(source, xpath, attributeName, value);
    }

    public static string? ExtractAttributeValueByXPathAndName(this string source, string xpath, string attributeName, string value)
        {
        return ExtractAttributeValueByXPathAndNamePrivate(source, xpath, attributeName, value);
    }

    public static string? ExtractAttributeValueByXPathAndName(this StringBuilder source, string xpath, string attributeName, string value)
        {
        return ExtractAttributeValueByXPathAndNamePrivate(source, xpath, attributeName, value);
    }

    public static string? ExtractAttributeValueByXPathAndName(this char[] source, string xpath, string attributeName, string value)
        {
        return ExtractAttributeValueByXPathAndNamePrivate(source, xpath, attributeName, value);
    }

    public static string? ExtractAttributeValueByXPathAndName(this byte[] source, string xpath, string attributeName, string value)
        {
        return ExtractAttributeValueByXPathAndNamePrivate(source, xpath, attributeName, value);
    }

    public static string? ExtractAttributeValueByXPathAndName(this Stream source, string xpath, string attributeName, string value)
        {
        return ExtractAttributeValueByXPathAndNamePrivate(source, xpath, attributeName, value);
    }

    public static string? ExtractAttributeValueByXPathAndName(this MemoryStream source, string xpath, string attributeName, string value)
        {
        return ExtractAttributeValueByXPathAndNamePrivate(source, xpath, attributeName, value);
    }

    public static string? ExtractAttributeValueByXPathAndName(this TextReader source, string xpath, string attributeName, string value)
        {
        return ExtractAttributeValueByXPathAndNamePrivate(source, xpath, attributeName, value);
    }

    public static string? ExtractAttributeValueByXPathAndName(this FileInfo source, string xpath, string attributeName, string value)
        {
        return ExtractAttributeValueByXPathAndNamePrivate(source, xpath, attributeName, value);
    }

    public static string? ExtractAttributeValueByXPathAndName(this Uri source, string xpath, string attributeName, string value)
        {
        return ExtractAttributeValueByXPathAndNamePrivate(source, xpath, attributeName, value);
    }

    public static string? ExtractAttributeValueByXPathAndName(this HttpResponseMessage source, string xpath, string attributeName, string value)
        {
        return ExtractAttributeValueByXPathAndNamePrivate(source, xpath, attributeName, value);
    }

    public static string? ExtractAttributeValueByXPathAndName(this HttpContent source, string xpath, string attributeName, string value)
        {
        return ExtractAttributeValueByXPathAndNamePrivate(source, xpath, attributeName, value);
    }

    public static string? ExtractAttributeValueByXPathAndName(this DirectoryInfo source, string xpath, string attributeName, string value)
        {
        return ExtractAttributeValueByXPathAndNamePrivate(source, xpath, attributeName, value);
    }

    public static string? ExtractAttributeValueByXPathAndName(this JsonDocument source, string xpath, string attributeName, string value)
        {
        return ExtractAttributeValueByXPathAndNamePrivate(source, xpath, attributeName, value);
    }

    public static string? ExtractAttributeValueByXPathAndName(this object source, string xpath, string attributeName, string value)
        {
        return ExtractAttributeValueByXPathAndNamePrivate(source, xpath, attributeName, value);
    }

    private static string? ExtractAttributeValueByXPathAndNamePrivate(object? __xmlSource, string xpath, string attributeName, string value)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return source.XPathSelectElements(xpath).Where(__LocalFunction0).Where(__LocalFunction1).Select(__LocalFunction2).FirstOrDefault();

            Boolean __LocalFunction0(XElement e)
                {
            return e.Attribute(attributeName) is not null;
            }
            Boolean __LocalFunction1(XElement e)
                {
            return e.Value.Contains(value, StringComparison.Ordinal);
            }
            String? __LocalFunction2(XElement e)
                {
            return e.Attribute(attributeName)?.Value;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ExtractAttributeValueByXPathAndName was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ExtractAttributeValueByXPathAndName is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ExtractAttributeValueByXPathAndName.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ExtractAttributeValueByXPathAndName.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ExtractAttributeValueByXPathAndName.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ExtractAttributeValueByXPathAndName completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ExtractAttributeValueByXPathAndName.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ExtractAttributeValueByXPathAndName could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ExtractAttributeValueByXPathAndName could not complete the requested XML operation.", exception);
        }
    }
}