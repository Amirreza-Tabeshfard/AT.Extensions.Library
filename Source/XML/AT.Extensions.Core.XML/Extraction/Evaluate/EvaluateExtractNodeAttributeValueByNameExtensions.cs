using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Evaluate;

public static class EvaluateExtractNodeAttributeValueByNameExtensions
    {
    public static string? EvaluateExtractNodeAttributeValueByName(this XDocument source, string attributeName, string elementName, string value)
        {
        return EvaluateExtractNodeAttributeValueByNamePrivate(source, attributeName, elementName, value);
    }

    public static string? EvaluateExtractNodeAttributeValueByName(this XElement source, string attributeName, string elementName, string value)
        {
        return EvaluateExtractNodeAttributeValueByNamePrivate(source, attributeName, elementName, value);
    }

    public static string? EvaluateExtractNodeAttributeValueByName(this XNode source, string attributeName, string elementName, string value)
        {
        return EvaluateExtractNodeAttributeValueByNamePrivate(source, attributeName, elementName, value);
    }

    public static string? EvaluateExtractNodeAttributeValueByName(this XContainer source, string attributeName, string elementName, string value)
        {
        return EvaluateExtractNodeAttributeValueByNamePrivate(source, attributeName, elementName, value);
    }

    public static string? EvaluateExtractNodeAttributeValueByName(this XmlDocument source, string attributeName, string elementName, string value)
        {
        return EvaluateExtractNodeAttributeValueByNamePrivate(source, attributeName, elementName, value);
    }

    public static string? EvaluateExtractNodeAttributeValueByName(this XmlElement source, string attributeName, string elementName, string value)
        {
        return EvaluateExtractNodeAttributeValueByNamePrivate(source, attributeName, elementName, value);
    }

    public static string? EvaluateExtractNodeAttributeValueByName(this XmlNode source, string attributeName, string elementName, string value)
        {
        return EvaluateExtractNodeAttributeValueByNamePrivate(source, attributeName, elementName, value);
    }

    public static string? EvaluateExtractNodeAttributeValueByName(this string source, string attributeName, string elementName, string value)
        {
        return EvaluateExtractNodeAttributeValueByNamePrivate(source, attributeName, elementName, value);
    }

    public static string? EvaluateExtractNodeAttributeValueByName(this StringBuilder source, string attributeName, string elementName, string value)
        {
        return EvaluateExtractNodeAttributeValueByNamePrivate(source, attributeName, elementName, value);
    }

    public static string? EvaluateExtractNodeAttributeValueByName(this char[] source, string attributeName, string elementName, string value)
        {
        return EvaluateExtractNodeAttributeValueByNamePrivate(source, attributeName, elementName, value);
    }

    public static string? EvaluateExtractNodeAttributeValueByName(this byte[] source, string attributeName, string elementName, string value)
        {
        return EvaluateExtractNodeAttributeValueByNamePrivate(source, attributeName, elementName, value);
    }

    public static string? EvaluateExtractNodeAttributeValueByName(this Stream source, string attributeName, string elementName, string value)
        {
        return EvaluateExtractNodeAttributeValueByNamePrivate(source, attributeName, elementName, value);
    }

    public static string? EvaluateExtractNodeAttributeValueByName(this MemoryStream source, string attributeName, string elementName, string value)
        {
        return EvaluateExtractNodeAttributeValueByNamePrivate(source, attributeName, elementName, value);
    }

    public static string? EvaluateExtractNodeAttributeValueByName(this TextReader source, string attributeName, string elementName, string value)
        {
        return EvaluateExtractNodeAttributeValueByNamePrivate(source, attributeName, elementName, value);
    }

    public static string? EvaluateExtractNodeAttributeValueByName(this FileInfo source, string attributeName, string elementName, string value)
        {
        return EvaluateExtractNodeAttributeValueByNamePrivate(source, attributeName, elementName, value);
    }

    public static string? EvaluateExtractNodeAttributeValueByName(this Uri source, string attributeName, string elementName, string value)
        {
        return EvaluateExtractNodeAttributeValueByNamePrivate(source, attributeName, elementName, value);
    }

    public static string? EvaluateExtractNodeAttributeValueByName(this HttpResponseMessage source, string attributeName, string elementName, string value)
        {
        return EvaluateExtractNodeAttributeValueByNamePrivate(source, attributeName, elementName, value);
    }

    public static string? EvaluateExtractNodeAttributeValueByName(this HttpContent source, string attributeName, string elementName, string value)
        {
        return EvaluateExtractNodeAttributeValueByNamePrivate(source, attributeName, elementName, value);
    }

    public static string? EvaluateExtractNodeAttributeValueByName(this DirectoryInfo source, string attributeName, string elementName, string value)
        {
        return EvaluateExtractNodeAttributeValueByNamePrivate(source, attributeName, elementName, value);
    }

    public static string? EvaluateExtractNodeAttributeValueByName(this JsonDocument source, string attributeName, string elementName, string value)
        {
        return EvaluateExtractNodeAttributeValueByNamePrivate(source, attributeName, elementName, value);
    }

    public static string? EvaluateExtractNodeAttributeValueByName(this object source, string attributeName, string elementName, string value)
        {
        return EvaluateExtractNodeAttributeValueByNamePrivate(source, attributeName, elementName, value);
    }

    private static string? EvaluateExtractNodeAttributeValueByNamePrivate(object? __xmlSource, string attributeName, string elementName, string value)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).Where(__LocalFunction0).Where(__LocalFunction1).Where(__LocalFunction2).Select(__LocalFunction3).FirstOrDefault();

            Boolean __LocalFunction0(XElement e)
                {
            return e.Name.LocalName == elementName;
            }
            Boolean __LocalFunction1(XElement e)
                {
            return e.Attribute(attributeName) is not null;
            }
            Boolean __LocalFunction2(XElement e)
                {
            return e.Value.Contains(value, StringComparison.Ordinal);
            }
            String? __LocalFunction3(XElement e)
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
            throw new InvalidOperationException("A required argument for EvaluateExtractNodeAttributeValueByName was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to EvaluateExtractNodeAttributeValueByName is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for EvaluateExtractNodeAttributeValueByName.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for EvaluateExtractNodeAttributeValueByName.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during EvaluateExtractNodeAttributeValueByName.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before EvaluateExtractNodeAttributeValueByName completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by EvaluateExtractNodeAttributeValueByName.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation EvaluateExtractNodeAttributeValueByName could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("EvaluateExtractNodeAttributeValueByName could not complete the requested XML operation.", exception);
        }
    }
}