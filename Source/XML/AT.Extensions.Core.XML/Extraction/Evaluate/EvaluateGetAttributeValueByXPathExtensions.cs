using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using System.Xml.XPath;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Evaluate;

public static class EvaluateGetAttributeValueByXPathExtensions
    {
    public static string? EvaluateGetAttributeValueByXPath(this XDocument source, string xpath, string attributeName, string value)
        {
        return EvaluateGetAttributeValueByXPathPrivate(source, xpath, attributeName, value);
    }

    public static string? EvaluateGetAttributeValueByXPath(this XElement source, string xpath, string attributeName, string value)
        {
        return EvaluateGetAttributeValueByXPathPrivate(source, xpath, attributeName, value);
    }

    public static string? EvaluateGetAttributeValueByXPath(this XNode source, string xpath, string attributeName, string value)
        {
        return EvaluateGetAttributeValueByXPathPrivate(source, xpath, attributeName, value);
    }

    public static string? EvaluateGetAttributeValueByXPath(this XContainer source, string xpath, string attributeName, string value)
        {
        return EvaluateGetAttributeValueByXPathPrivate(source, xpath, attributeName, value);
    }

    public static string? EvaluateGetAttributeValueByXPath(this XmlDocument source, string xpath, string attributeName, string value)
        {
        return EvaluateGetAttributeValueByXPathPrivate(source, xpath, attributeName, value);
    }

    public static string? EvaluateGetAttributeValueByXPath(this XmlElement source, string xpath, string attributeName, string value)
        {
        return EvaluateGetAttributeValueByXPathPrivate(source, xpath, attributeName, value);
    }

    public static string? EvaluateGetAttributeValueByXPath(this XmlNode source, string xpath, string attributeName, string value)
        {
        return EvaluateGetAttributeValueByXPathPrivate(source, xpath, attributeName, value);
    }

    public static string? EvaluateGetAttributeValueByXPath(this string source, string xpath, string attributeName, string value)
        {
        return EvaluateGetAttributeValueByXPathPrivate(source, xpath, attributeName, value);
    }

    public static string? EvaluateGetAttributeValueByXPath(this StringBuilder source, string xpath, string attributeName, string value)
        {
        return EvaluateGetAttributeValueByXPathPrivate(source, xpath, attributeName, value);
    }

    public static string? EvaluateGetAttributeValueByXPath(this char[] source, string xpath, string attributeName, string value)
        {
        return EvaluateGetAttributeValueByXPathPrivate(source, xpath, attributeName, value);
    }

    public static string? EvaluateGetAttributeValueByXPath(this byte[] source, string xpath, string attributeName, string value)
        {
        return EvaluateGetAttributeValueByXPathPrivate(source, xpath, attributeName, value);
    }

    public static string? EvaluateGetAttributeValueByXPath(this Stream source, string xpath, string attributeName, string value)
        {
        return EvaluateGetAttributeValueByXPathPrivate(source, xpath, attributeName, value);
    }

    public static string? EvaluateGetAttributeValueByXPath(this MemoryStream source, string xpath, string attributeName, string value)
        {
        return EvaluateGetAttributeValueByXPathPrivate(source, xpath, attributeName, value);
    }

    public static string? EvaluateGetAttributeValueByXPath(this TextReader source, string xpath, string attributeName, string value)
        {
        return EvaluateGetAttributeValueByXPathPrivate(source, xpath, attributeName, value);
    }

    public static string? EvaluateGetAttributeValueByXPath(this FileInfo source, string xpath, string attributeName, string value)
        {
        return EvaluateGetAttributeValueByXPathPrivate(source, xpath, attributeName, value);
    }

    public static string? EvaluateGetAttributeValueByXPath(this Uri source, string xpath, string attributeName, string value)
        {
        return EvaluateGetAttributeValueByXPathPrivate(source, xpath, attributeName, value);
    }

    public static string? EvaluateGetAttributeValueByXPath(this HttpResponseMessage source, string xpath, string attributeName, string value)
        {
        return EvaluateGetAttributeValueByXPathPrivate(source, xpath, attributeName, value);
    }

    public static string? EvaluateGetAttributeValueByXPath(this HttpContent source, string xpath, string attributeName, string value)
        {
        return EvaluateGetAttributeValueByXPathPrivate(source, xpath, attributeName, value);
    }

    public static string? EvaluateGetAttributeValueByXPath(this DirectoryInfo source, string xpath, string attributeName, string value)
        {
        return EvaluateGetAttributeValueByXPathPrivate(source, xpath, attributeName, value);
    }

    public static string? EvaluateGetAttributeValueByXPath(this JsonDocument source, string xpath, string attributeName, string value)
        {
        return EvaluateGetAttributeValueByXPathPrivate(source, xpath, attributeName, value);
    }

    public static string? EvaluateGetAttributeValueByXPath(this object source, string xpath, string attributeName, string value)
        {
        return EvaluateGetAttributeValueByXPathPrivate(source, xpath, attributeName, value);
    }

    private static string? EvaluateGetAttributeValueByXPathPrivate(object? __xmlSource, string xpath, string attributeName, string value)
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
            throw new InvalidOperationException("A required argument for EvaluateGetAttributeValueByXPath was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to EvaluateGetAttributeValueByXPath is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for EvaluateGetAttributeValueByXPath.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for EvaluateGetAttributeValueByXPath.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during EvaluateGetAttributeValueByXPath.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before EvaluateGetAttributeValueByXPath completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by EvaluateGetAttributeValueByXPath.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation EvaluateGetAttributeValueByXPath could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("EvaluateGetAttributeValueByXPath could not complete the requested XML operation.", exception);
        }
    }
}